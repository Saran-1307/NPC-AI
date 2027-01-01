using System;
using System.Collections.Generic;

namespace Townfolk
{
    [Serializable]
    public sealed class Waypoint
    {
        public string label = "Waypoint";
        public float x, y;
        public int[] links = Array.Empty<int>();

        public double Distance(double fromX, double fromY)
        {
            double dx = x - fromX, dy = y - fromY;
            return Math.Sqrt(dx * dx + dy * dy);
        }
    }

    [Serializable]
    public sealed class NpcProfile
    {
        public string name = "Villager";
        public int start, coins = 9;
        public float speed = 2, hunger = 15;
        public int[] patrol = { 1, 0 };
    }

    [Serializable]
    public sealed class Village
    {
        public Waypoint[] points = {
            new Waypoint { label = "Home", links = new[] { 1 } },
            new Waypoint { label = "Market", x = 4, links = new[] { 0 } }
        };
        public int shop = 1, price = 3;
        public float threshold = 65, hungerRate = 2;
        public NpcProfile[] villagers = Array.Empty<NpcProfile>();

        public void Validate(NpcProfile profile)
        {
            if (points == null || points.Length == 0 || profile == null)
                throw new ArgumentException("Provide a village and character profile.");
            if (profile.patrol == null || profile.patrol.Length == 0 || !(profile.speed > 0)
                || float.IsInfinity(profile.speed) || profile.coins < 0 || !(profile.hunger >= 0 && profile.hunger <= 100)
                || !(threshold > 0 && threshold <= 100) || !(hungerRate >= 0) || float.IsInfinity(hungerRate) || price < 1)
                throw new ArgumentException("Check patrol, speed, price, starting coins and hunger settings.");
            void Check(int id)
            {
                if (id < 0 || id >= points.Length)
                    throw new ArgumentException($"Waypoint {id} is outside the village.");
            }
            Check(shop);
            Check(profile.start);
            foreach (int stop in profile.patrol) Check(stop);
            foreach (Waypoint p in points)
            {
                if (p == null || p.links == null || float.IsNaN(p.x) || float.IsInfinity(p.x)
                    || float.IsNaN(p.y) || float.IsInfinity(p.y))
                    throw new ArgumentException("Check the waypoint coordinates and links.");
                foreach (int next in p.links) Check(next);
            }
            // Every link can be traversed in reverse when an NPC changes its mind mid-step.
            for (int i = 0; i < points.Length; i++)
                foreach (int j in points[i].links)
                    if (Array.IndexOf(points[j].links, i) < 0)
                        throw new ArgumentException($"Link {i} to {j} needs a return link.");

            var seen = new HashSet<int> { profile.start };
            var queue = new Queue<int>();
            queue.Enqueue(profile.start);
            while (queue.Count > 0)
                foreach (int next in points[queue.Dequeue()].links)
                    if (seen.Add(next)) queue.Enqueue(next);
            if (!seen.Contains(shop) || Array.Exists(profile.patrol, id => !seen.Contains(id)))
                throw new ArgumentException("Connect the spawn, shop and patrol stops.");
        }

        // Dijkstra from the destination. An interrupted walk can continue via either endpoint.
        internal int[] Plan(int from, int toward, double x, double y, int destination)
        {
            int n = points.Length;
            var distance = new double[n];
            var next = new int[n];
            var visited = new bool[n];
            for (int i = 0; i < n; i++) distance[i] = double.PositiveInfinity;
            distance[destination] = 0;
            for (int step = 0; step < n; step++)
            {
                int at = -1;
                for (int i = 0; i < n; i++)
                    if (!visited[i] && (at < 0 || distance[i] < distance[at])) at = i;
                if (at < 0 || double.IsInfinity(distance[at])) break;
                visited[at] = true;
                if (visited[from] && visited[toward]) break;
                var p = points[at];
                foreach (int j in p.links)
                {
                    double cost = distance[at] + points[j].Distance(p.x, p.y);
                    if (cost >= distance[j]) continue;
                    distance[j] = cost;
                    next[j] = at;
                }
            }

            double Cost(int id) => points[id].Distance(x, y) + distance[id];
            int cursor = Cost(from) <= Cost(toward) ? from : toward;
            if (double.IsInfinity(distance[cursor])) throw new InvalidOperationException("Unreachable waypoint.");
            var path = new List<int>();
            if (points[cursor].Distance(x, y) > 0) path.Add(cursor);
            while (cursor != destination)
            {
                cursor = next[cursor];
                path.Add(cursor);
            }
            return path.ToArray();
        }
    }
}
