using System;
using System.Collections.Generic;

namespace Townfolk
{
    public enum NpcAction { Idle, Patrol, Buy, Eat, Rest, Custom }
    public enum NpcState { Idle, Walking, Purchasing, Eating, Resting, Custom }

    /// <summary>Engine-independent state machine. Advance with positive elapsed seconds.</summary>
    public sealed class NpcBrain
    {
        public readonly Village Map;
        public readonly NpcProfile Profile;
        public double X { get; private set; }
        public double Y { get; private set; }
        public bool FacingLeft { get; private set; }
        public int Coins { get; private set; }
        public int Apples { get; private set; }
        public double Hunger { get; private set; }
        public bool Automatic { get; private set; }
        public NpcState State { get; private set; }
        public NpcAction Action { get; private set; }
        public string Goal { get; private set; }
        public string AnimationKey => State == NpcState.Custom ? customKey : State.ToString();
        public double StateSeconds { get; private set; }
        public IReadOnlyList<int> Path => path;
        public int PathIndex { get; private set; }
        public event Action<string> Activity;
        public event Action<NpcState> StateChanged;
        public event Action Purchased;
        public event Action<string> CustomCompleted;

        int at, patrolIndex;
        int[] path = Array.Empty<int>();
        double duration;
        string customKey;

        public NpcBrain(Village map, NpcProfile profile, bool automatic = true)
        {
            Map = map ?? throw new ArgumentNullException(nameof(map));
            Map.Validate(profile);
            Profile = profile;
            at = profile.start;
            X = map.points[at].x;
            Y = map.points[at].y;
            Hunger = profile.hunger;
            Coins = profile.coins;
            SetAutomatic(automatic);
        }

        public void SetAutomatic(bool value)
        {
            Automatic = value;
            Command(value ? NpcAction.Patrol : NpcAction.Idle);
        }

        void Enter(NpcState state, double seconds = 0)
        {
            bool changed = State != state;
            State = state;
            duration = seconds;
            StateSeconds = 0;
            if (changed) StateChanged?.Invoke(state);
        }

        bool Reject(string reason)
        {
            Activity?.Invoke(reason);
            return false;
        }

        public bool Command(NpcAction action)
        {
            if (action == NpcAction.Buy && Coins < Map.price) return Reject($"Need {Map.price} coins to buy");
            if (action == NpcAction.Eat && Apples == 0) return Reject("Buy an apple first");
            if (action < NpcAction.Idle || action >= NpcAction.Custom) return Reject("Use PlayAction for a custom action.");

            Action = action;
            switch (action)
            {
                case NpcAction.Buy:
                case NpcAction.Patrol:
                    bool buying = action == NpcAction.Buy;
                    int target = buying ? Map.shop : Profile.patrol[patrolIndex];
                    Goal = buying ? "Buy an apple" : "Patrol · " + Map.points[target].label;
                    Activity?.Invoke(buying ? "Heading to market" : "Patrol to " + Map.points[target].label);
                    int toward = PathIndex < path.Length ? path[PathIndex] : at;
                    path = Map.Plan(at, toward, X, Y, target);
                    PathIndex = 0;
                    if (path.Length == 0) Arrive();
                    else Enter(NpcState.Walking);
                    break;
                case NpcAction.Rest:
                    Goal = "Take a break";
                    Enter(NpcState.Resting, 4);
                    Activity?.Invoke(Goal);
                    break;
                case NpcAction.Eat:
                    Goal = "Eat an apple";
                    Enter(NpcState.Eating, 1.6);
                    Activity?.Invoke(Goal);
                    break;
                default:
                    Goal = "Awaiting orders";
                    Enter(NpcState.Idle);
                    Activity?.Invoke(Goal);
                    break;
            }
            return true;
        }

        /// <summary>Play a named, interruptible action. Completion fires only if it finishes.</summary>
        public void PlayAction(string key, double seconds)
        {
            if (string.IsNullOrWhiteSpace(key)) throw new ArgumentException("Set an animation key.", nameof(key));
            if (!(seconds > 0) || double.IsInfinity(seconds)) throw new ArgumentOutOfRangeException(nameof(seconds));
            Action = NpcAction.Custom;
            Goal = customKey = key;
            Enter(NpcState.Custom, seconds);
            Activity?.Invoke(key);
        }

        void Arrive()
        {
            if (Action == NpcAction.Buy)
            {
                Enter(NpcState.Purchasing, 2);
                Activity?.Invoke("Trading with merchant");
            }
            else
            {
                patrolIndex = (patrolIndex + 1) % Profile.patrol.Length;
                if (Coins < Math.Max(12, Map.price))
                {
                    Coins++;
                    Activity?.Invoke("Patrol earned 1 coin");
                }
                Enter(NpcState.Idle, 1);
            }
        }

        void Walk(double delta)
        {
            var p = Map.points[path[PathIndex]];
            double length = p.Distance(X, Y), step = Profile.speed * delta;
            if (p.x != X) FacingLeft = p.x < X;
            if (length > step)
            {
                X += (p.x - X) * step / length;
                Y += (p.y - Y) * step / length;
                return;
            }
            X = p.x;
            Y = p.y;
            at = path[PathIndex++];
            if (PathIndex == path.Length) Arrive();
        }

        public void Tick(double seconds)
        {
            if (!(seconds > 0) || double.IsInfinity(seconds)) return;
            Hunger = Math.Min(100, Hunger + seconds * Map.hungerRate);
            if (Automatic && Action == NpcAction.Patrol && Hunger >= Map.threshold)
            {
                if (Apples > 0) Command(NpcAction.Eat);
                else if (Coins >= Map.price) Command(NpcAction.Buy);
            }
            StateSeconds += seconds;
            if (State == NpcState.Walking)
            {
                Walk(seconds);
                return;
            }
            if (Action == NpcAction.Idle || StateSeconds < duration) return;

            // Commit once, only after the timed animation completes. Cancelling is free.
            var finished = Action;
            string completedKey = customKey;
            if (finished == NpcAction.Buy)
            {
                Coins -= Map.price;
                Apples++;
                Activity?.Invoke($"Bought apple · −{Map.price} coins");
            }
            else if (finished == NpcAction.Eat)
            {
                Apples--;
                Hunger = Math.Max(0, Hunger - 55);
                Activity?.Invoke("Ate apple · −55 hunger");
            }
            if (Automatic && Apples > 0 && Hunger >= Map.threshold) Command(NpcAction.Eat);
            else Command(Automatic || finished == NpcAction.Patrol ? NpcAction.Patrol : NpcAction.Idle);
            if (finished == NpcAction.Buy) Purchased?.Invoke();
            if (finished == NpcAction.Custom) CustomCompleted?.Invoke(completedKey);
        }
    }
}
