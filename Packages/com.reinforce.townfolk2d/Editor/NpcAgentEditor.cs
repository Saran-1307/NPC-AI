using UnityEditor;
using UnityEngine;

namespace Townfolk.Editor
{
    [CustomEditor(typeof(NpcAgent))]
    public sealed class NpcAgentEditor : UnityEditor.Editor
    {
        int index;

        public override void OnInspectorGUI()
        {
            var agent = (NpcAgent)target;
            DrawDefaultInspector();
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Animation preview", EditorStyles.boldLabel);
            var slots = agent.animations;
            if (slots == null || slots.Length == 0) return;
            index = Mathf.Clamp(index, 0, slots.Length - 1);
            string[] labels = System.Array.ConvertAll(slots, s => string.IsNullOrEmpty(s?.key) ? "(unnamed)" : s.key);
            index = EditorGUILayout.Popup("State", index, labels);
            var slot = slots[index];
            if (slot == null) return;
            var area = GUILayoutUtility.GetRect(120, 128, GUILayout.ExpandWidth(true));
            EditorGUI.DrawRect(area, new Color(0.09f, 0.13f, 0.17f));
            if (Event.current.type == EventType.Repaint)
            {
                double time = EditorApplication.timeSinceStartup;
                var frames = agent.FramesFor(slot.key);
                Sprite sprite = frames != null ? frames[(int)(time * slot.framesPerSecond) % frames.Length] : null;
                if (!sprite && !agent.sheet && agent.FramesFor("Idle") is Sprite[] idle) sprite = idle[0];
                var renderer = agent.character ? agent.character : agent.GetComponent<SpriteRenderer>();
                if (!sprite && !agent.sheet && renderer) sprite = renderer.sprite;
                if (sprite)
                {
                    var size = sprite.rect.size;
                    size *= 112 / Mathf.Max(size.x, size.y);
                    var rect = new Rect(area.center - size * 0.5f, size);
                    var tex = AssetPreview.GetAssetPreview(sprite);
                    if (tex) GUI.DrawTexture(rect, tex, ScaleMode.ScaleToFit);
                    else if (!sprite.packed)
                    {
                        var r = sprite.rect;
                        var t = sprite.texture;
                        GUI.DrawTextureWithTexCoords(rect, t, new Rect(r.x/t.width, r.y/t.height, r.width/t.width, r.height/t.height));
                    }
                }
                else
                {
                    var tex = agent.sheet ? agent.sheet : Resources.Load<Texture2D>("Townfolk2D/Placeholder");
                    int f = NpcAgent.SheetFrame(slot.key, time);
                    if (tex) GUI.DrawTextureWithTexCoords(new Rect(area.center.x-56,area.y+8,112,112), tex,
                        new Rect(f/8f,0,1/8f,1));
                }
            }
            if (Application.isPlaying && agent.Brain != null)
            {
                EditorGUILayout.LabelField("Live state", agent.Brain.AnimationKey);
                EditorGUILayout.LabelField("Goal", agent.Brain.Goal);
                if (GUILayout.Button("Play selected animation for 2 seconds"))
                    agent.Brain.PlayAction(slot.key, 2);
            }
        }

        public override bool RequiresConstantRepaint() => true;
    }
}
