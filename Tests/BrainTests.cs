using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Townfolk;

static class BrainTests
{
    static void Check(bool ok, string message)
    {
        if (!ok) throw new Exception(message);
    }

    static void Advance(NpcBrain npc, double seconds)
    {
        for (int i = 0; i < (int)Math.Round(seconds * 60); i++) npc.Tick(1.0 / 60);
    }

    static void Main()
    {
        var config = JsonConvert.DeserializeObject<Village>(File.ReadAllText("Assets/Resources/Willow/VillageConfig.json"));
        var pip = new NpcBrain(config, config.villagers[0], false);
        Check(pip.State == NpcState.Idle && !pip.Command(NpcAction.Eat), "Cannot eat an empty inventory");
        int purchases = 0;
        pip.Purchased += () => purchases++;
        pip.Command(NpcAction.Buy);
        Advance(pip, 7);
        Check(pip.State == NpcState.Purchasing && pip.X == 334 && pip.Y == 126, "Must reach shop");
        pip.Command(NpcAction.Rest);
        Advance(pip, 4.1);
        Check(purchases == 0 && pip.Apples == 0 && pip.Coins == 12, "Interrupted purchase must be free");
        pip.Command(NpcAction.Buy);
        Advance(pip, 2.2);
        Check(purchases == 1 && pip.Apples == 1 && pip.Coins == 9, "Exactly one charge");
        double before = pip.Hunger;
        pip.Command(NpcAction.Eat);
        Advance(pip, 2);
        Check(pip.Apples == 0 && pip.Hunger < before - 50, "Consume one apple");
        for (int i = 0; i < 3; i++)
        {
            pip.Command(NpcAction.Buy);
            Advance(pip, 2.2);
        }
        Check(!pip.Command(NpcAction.Buy) && pip.Coins == 0 && pip.Apples == 3, "No debt");
        var events = new List<string>();
        pip.CustomCompleted += events.Add;
        pip.PlayAction("Wave", 2);
        Advance(pip, 1);
        Check(pip.AnimationKey == "Wave", "Custom animation");
        pip.PlayAction("Fish", 2);
        Advance(pip, 3);
        Check(events.Count == 1 && events[0] == "Fish" && pip.State == NpcState.Idle, "Custom completion");
        Advance(pip, 10);
        Check(pip.Hunger >= config.threshold, "Hungry in manual mode");
        pip.SetAutomatic(true);
        Advance(pip, 2);
        Check(pip.Apples == 2 && pip.Action == NpcAction.Patrol, "Resume patrol after eating");

        var broken = new Village();
        broken.points[1].links = Array.Empty<int>();
        try
        {
            new NpcBrain(broken, new NpcProfile());
            throw new Exception("Accepted one-way edge");
        }
        catch (ArgumentException) { }

        var trace = new List<object>();
        foreach (var profile in config.villagers)
        {
            var actor = new NpcBrain(config, profile);
            int count = 0;
            actor.Purchased += () => count++;
            for (int i = 0; i < 120; i++)
            {
                Advance(actor, 1);
                Check(actor.Hunger >= 0 && actor.Hunger <= 100 && actor.Coins >= 0 && actor.Apples >= 0,
                    "Invalid needs or inventory");
                trace.Add(new {profile.name, actor.X, actor.Y, actor.Coins, actor.Apples, actor.Hunger,
                    state = actor.State.ToString(), action = actor.Action.ToString()});
            }
            Check(count >= 3, "Autonomous loop stopped for " + profile.name);
        }
        File.WriteAllText("Builds/trace.json", JsonConvert.SerializeObject(trace));
        Console.WriteLine("C# tests passed. Exported 360 samples of the Unity simulation.");
    }
}
