using UnityEngine;

namespace Townfolk
{
    [DisallowMultipleComponent]
    public sealed class NpcRoute : MonoBehaviour
    {
        [Tooltip("Optional Village JSON. When supplied, it replaces the settings below.")]
        public TextAsset configuration;
        public Village settings = new Village();
        Village loaded;

        public Village Data => configuration ? loaded ?? (loaded = JsonUtility.FromJson<Village>(configuration.text)) : settings;
        public Vector3 Position(double x, double y) => transform.TransformPoint((float)x, (float)y, 0);

        void OnValidate() => loaded = null;

        void OnDrawGizmosSelected()
        {
            var points = Data?.points;
            if (points == null) return;
            for (int i = 0; i < points.Length; i++)
            {
                var p = points[i];
                if (p == null) continue;
                var pos = Position(p.x, p.y);
                Gizmos.color = i == Data.shop ? Color.yellow : Color.cyan;
                Gizmos.DrawSphere(pos, 0.13f);
                if (p.links == null) continue;
                foreach (int link in p.links)
                {
                    if (link < 0 || link >= points.Length || points[link] == null) continue;
                    Gizmos.DrawLine(pos, Position(points[link].x, points[link].y));
                }
            }
        }
    }
}
