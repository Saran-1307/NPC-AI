using System;
using UnityEngine;

namespace Townfolk
{
    [Serializable]
    public sealed class AnimationSlot
    {
        public string key;
        [Min(0.1f)] public float framesPerSecond = 8;
        public Sprite[] frames = Array.Empty<Sprite>();
        public AnimationSlot(string name) { key = name; }
    }

    [DisallowMultipleComponent]
    public sealed class NpcAgent : MonoBehaviour
    {
        public NpcRoute route;
        [Tooltip("Use -1 for the local profile. Otherwise choose an index in the route's villagers array.")]
        public int mapProfile = -1;
        public NpcProfile profile = new NpcProfile();
        public bool automatic = true;
        [Header("Character")]
        [Tooltip("Can be on a child. Leave empty to use the renderer on this object.")]
        public SpriteRenderer character;
        [Tooltip("Optional row of eight square frames. A placeholder is supplied when blank.")]
        public Texture2D sheet;
        [Min(0.01f)] public float pixelsPerUnit = 32;
        [Tooltip("Assign sprites to override any default. Add more slots for PlayAction keys.")]
        public AnimationSlot[] animations = {
            new AnimationSlot("Idle"), new AnimationSlot("Walking"),
            new AnimationSlot("Purchasing"), new AnimationSlot("Eating"),
            new AnimationSlot("Resting")
        };

        public NpcBrain Brain { get; private set; }
        public float PlaybackSpeed { get; set; } = 1;
        Sprite[] generated;
        Sprite original;
        double elapsed;
        const double Step = 1.0 / 60;

        void Start()
        {
            if (Brain == null) Restart();
        }

        public void Restart()
        {
            if (!route) throw new InvalidOperationException("Assign an NpcRoute to " + name);
            var data = route.Data;
            if (mapProfile >= 0 && (data.villagers == null || mapProfile >= data.villagers.Length))
                throw new ArgumentException("Choose an existing map profile or use -1.");
            Brain = new NpcBrain(data, mapProfile < 0 ? profile : data.villagers[mapProfile], automatic);
            if (!character) character = GetComponent<SpriteRenderer>();
            if (!character) character = gameObject.AddComponent<SpriteRenderer>();
            if (generated == null)
            {
                original = character.sprite;
                generated = new Sprite[8];
                if (sheet || !original)
                {
                    var source = sheet ? sheet : Resources.Load<Texture2D>("Townfolk2D/Placeholder");
                    if (!source || source.width != source.height * 8)
                        throw new ArgumentException("Use a row of eight square frames.");
                    for (int i = 0; i < 8; i++)
                        generated[i] = CreateFrame(source, i, pixelsPerUnit);
                }
            }
            elapsed = 0;
            RefreshView();
        }

        static Sprite CreateFrame(Texture2D texture, int i, float ppu)
        {
            int size = texture.height;
            return Sprite.Create(texture, new Rect(i * size, 0, size, size), new Vector2(0.5f, 0), ppu, 0, SpriteMeshType.FullRect);
        }

        public Sprite[] FramesFor(string key)
        {
            if (animations == null) return null;
            foreach (var slot in animations)
                if (slot != null && slot.key == key && slot.frames != null && slot.frames.Length > 0)
                    return slot.frames;
            return null;
        }

        public static int SheetFrame(string key, double time)
        {
            switch (key)
            {
                case "Walking": int f = (int)(time * 8) % 4; return f == 0 ? 0 : f + 1;
                case "Purchasing": return 5;
                case "Eating": return 6;
                case "Resting": return 7;
                default: return (int)(time * 2) % 2;
            }
        }

        Sprite ResolveFrame()
        {
            string key = Brain.AnimationKey;
            double time = Brain.StateSeconds;
            if (animations != null)
                foreach (var slot in animations)
                    if (slot != null && slot.key == key && slot.frames != null && slot.frames.Length > 0)
                        return slot.frames[(int)(time * slot.framesPerSecond) % slot.frames.Length];
            var idle = FramesFor("Idle");
            if (!sheet && idle != null) return idle[0];
            return generated[SheetFrame(key, time)] ?? original;
        }

        void Update()
        {
            if (Brain == null) return;
            elapsed += Time.deltaTime * Mathf.Clamp(PlaybackSpeed, 0, 16);
            while (elapsed >= Step)
            {
                Brain.Tick(Step);
                elapsed -= Step;
            }
            RefreshView();
        }

        void RefreshView()
        {
            transform.position = route.Position(Brain.X, Brain.Y);
            character.flipX = Brain.FacingLeft;
            character.sprite = ResolveFrame();
        }

        void OnDestroy()
        {
            if (generated == null) return;
            foreach (var frame in generated)
                if (frame) Destroy(frame);
        }
    }
}
