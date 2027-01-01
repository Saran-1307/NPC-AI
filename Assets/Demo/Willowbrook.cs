using System.Collections.Generic;
using Townfolk;
using UnityEngine;

// Sample only. The package itself has no UI, scene or input dependencies.
public sealed class Willowbrook : MonoBehaviour
{
    public Texture2D landscape;
    public NpcAgent[] villagers;
    Camera view;
    Sprite background;
    int selected, speed = 1;
    bool paused, showRoute = true;
    float elapsed;
    readonly Dictionary<NpcAgent, List<string>> history = new Dictionary<NpcAgent, List<string>>();
    readonly Color panel = new Color32(27, 32, 44, 255);
    readonly Color muted = new Color32(172, 186, 210, 255);
    readonly Color mint = new Color32(140, 230, 181, 255);
    readonly Color button = new Color32(44, 53, 71, 255);
    readonly Color active = new Color32(40, 78, 72, 255);
    GUIStyle text;
    NpcAgent Selected => villagers[selected];

    void Awake()
    {
        view = gameObject.AddComponent<Camera>();
        view.orthographic = true;
        view.clearFlags = CameraClearFlags.SolidColor;
        view.backgroundColor = new Color32(16, 19, 28, 255);
        transform.position = new Vector3(320, -140, -10);
        Resize();
        background = Sprite.Create(landscape, new Rect(0, 0, 480, 320), new Vector2(0, 1), 1, 0, SpriteMeshType.FullRect);
        var ground = new GameObject("Willowbrook map").AddComponent<SpriteRenderer>();
        ground.sprite = background;
        ground.sortingOrder = -1;
        ResetVillage();
    }

    void ResetVillage()
    {
        elapsed = 0;
        speed = 1;
        paused = false;
        selected = 0;
        foreach (var agent in villagers)
        {
            agent.Restart();
            history[agent] = new List<string>();
            Log(agent, "Joined Willowbrook");
            Log(agent, agent.Brain.Goal);
            agent.Brain.Activity += message => Log(agent, message);
        }
        SetRate();
    }

    void Log(NpcAgent agent, string message)
    {
        var messages = history[agent];
        messages.Insert(0, Clock() + "   " + message);
        if (messages.Count > 3) messages.RemoveAt(3);
    }

    string Clock() => $"{(int)elapsed / 60:00}:{(int)elapsed % 60:00}";

    void SetRate()
    {
        foreach (var agent in villagers) agent.PlaybackSpeed = paused ? 0 : speed;
    }

    float Scale => Mathf.Min(Screen.width / 1280f, Screen.height / 720f);

    void Resize()
    {
        view.orthographicSize = Screen.height / (4 * Scale);
    }

    void LateUpdate()
    {
        Resize();
        if (!paused) elapsed += Time.deltaTime * speed;
        foreach (var agent in villagers)
            agent.character.sortingOrder = 1 + (int)agent.Brain.Y;
    }

    void Box(float x, float y, float width, float height, Color color)
    {
        if (Event.current.type != EventType.Repaint) return;
        GUI.color = color;
        GUI.DrawTexture(new Rect(x,y,width,height), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    void Label(float x, float y, string value, int fontSize, Color color, float width = 280, bool center = false)
    {
        text.alignment = center ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
        text.normal.textColor = color;
        text.fontSize = fontSize;
        text.fontStyle = fontSize >= 18 ? FontStyle.Bold : FontStyle.Normal;
        GUI.Label(new Rect(x, y, width, 34), value, text);
    }

    bool Button(float x, float y, float width, string label, bool on = false)
    {
        Box(x, y, width, 38, on ? active : button);
        Label(x, y+2, label, 16, on ? mint : Color.white, width, true);
        return GUI.Button(new Rect(x,y,width,38), GUIContent.none, GUIStyle.none);
    }

    void DrawRoute(NpcBrain brain)
    {
        if (!showRoute || brain.State != NpcState.Walking) return;
        Vector2 p = new Vector2((float)brain.X, (float)brain.Y);
        for (int i = brain.PathIndex; i < brain.Path.Count; i++)
        {
            var target = brain.Map.points[brain.Path[i]];
            Vector2 q = new Vector2(target.x, target.y);
            float d = Vector2.Distance(p,q);
            for (float t = 15; t < d; t += 7)
            {
                Vector2 v = Vector2.Lerp(p,q,t/d) * 2;
                Box(v.x-3, 77+v.y, 6, 6, panel);
                Box(v.x-2, 78+v.y, 4, 4, Color.white);
            }
            p = q;
        }
        Box(p.x*2-6, 74+p.y*2, 12, 12, panel);
        Box(p.x*2-4, 76+p.y*2, 8, 8, mint);
    }

    void DrawMap()
    {
        DrawRoute(Selected.Brain);
        for (int i = 0; i < villagers.Length; i++)
        {
            var agent = villagers[i];
            float x = (float)agent.Brain.X * 2, y = 80 + (float)agent.Brain.Y * 2;
            if (GUI.Button(new Rect(x-30,y-64,60,68), GUIContent.none, GUIStyle.none)) selected = i;
            if (i != selected) continue;
            float nameY = y < 356 && x > 620 ? y + 12 : y - 98;
            Box(x-35, nameY, 70, 27, panel);
            Label(x-35, nameY-4, agent.Brain.Profile.name, 16, mint, 70, true);
            Box(x-15,y+3,30,4,mint);
        }
    }

    void OnGUI()
    {
        if (text == null) text = new GUIStyle(GUI.skin.label) { clipping = TextClipping.Clip };
        float scale = Scale;
        Matrix4x4 previous = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2, (Screen.height-720*scale)/2, 0),
            Quaternion.identity, Vector3.one * scale);
        Box(0,0,1280,80,panel);
        Label(24,23,"Townfolk 2D",26,mint);
        Label(209,23,"Willowbrook",18,muted);
        if (Button(690,21,108,paused ? "Play" : "Pause",paused))
        {
            paused = !paused;
            SetRate();
        }
        for (int i = 0; i < 3; i++)
        {
            int rate = 1 << i;
            if (Button(812+i*56,21,52,rate+"x",speed == rate))
            {
                speed = rate;
                SetRate();
            }
        }
        if (Button(992,21,116,"Show route",showRoute)) showRoute = !showRoute;
        if (Button(1120,21,136,"Restart")) ResetVillage();
        DrawMap();

        Box(960,80,320,640,panel);
        for (int i = 0; i < villagers.Length; i++)
            if (Button(980+i*96,95,88,villagers[i].Brain.Profile.name,i == selected)) selected = i;
        var agent = Selected;
        var brain = agent.Brain;
        if (agent.sheet)
            GUI.DrawTextureWithTexCoords(new Rect(982,152,64,64),agent.sheet,new Rect(0,0,0.125f,1));
        Label(1052,148,brain.Profile.name,24,Color.white,200);
        Label(1052,180,brain.AnimationKey,17,mint,200);
        Label(982,228,brain.Goal,18,Color.white);
        Label(982,270,"Hunger",16,muted);
        Label(1212,270,$"{(int)brain.Hunger}%",16,Color.white,62);
        Box(982,309,272,8,button);
        Box(982,309,(float)brain.Hunger * 2.72f,8,new Color32(245,184,103,255));
        Label(982,334,"Coins   "+brain.Coins,18,Color.white);
        Label(1128,334,"Apples   "+brain.Apples,18,Color.white,148);
        Label(982,388,"Actions",18,Color.white);
        if (Button(1150,386,104,brain.Automatic ? "Auto on" : "Auto off",brain.Automatic))
            brain.SetAutomatic(!brain.Automatic);
        if (Button(982,442,132,"Patrol",brain.Action == NpcAction.Patrol)) brain.Command(NpcAction.Patrol);
        if (Button(1124,442,132,"Buy apple",brain.Action == NpcAction.Buy)) brain.Command(NpcAction.Buy);
        if (Button(982,490,132,"Eat",brain.Action == NpcAction.Eat)) brain.Command(NpcAction.Eat);
        if (Button(1124,490,132,"Rest",brain.Action == NpcAction.Rest)) brain.Command(NpcAction.Rest);
        Label(982,551,"Activity",18,Color.white);
        Label(1200,551,Clock(),16,muted,72);
        var messages = history[agent];
        for (int i = 0; i < messages.Count; i++)
            Label(982,590+i*32,messages[i],15,i == 0 ? mint : muted);
        GUI.matrix = previous;
    }

    void OnDestroy()
    {
        if (background) Destroy(background);
    }
}
