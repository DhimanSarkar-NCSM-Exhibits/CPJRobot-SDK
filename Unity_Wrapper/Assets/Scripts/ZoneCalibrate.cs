using System.Collections.Generic;
using UnityEngine;

public class ZoneCalibrator : MonoBehaviour
{
    public Camera cam;
    public LidarPolarPlot plot;
    public bool hideCursor = true;
    public bool fullScreenCrosshair = false;   // true = lines span the whole screen
    public float crossArm = 100f;               // px, used when fullScreenCrosshair is false
    public float dotSize = 20f;
    public Color crossColor = Color.red;
    public Color dotColor = Color.cyan;

    Vector2 hover;
    List<Vector2> clicks = new List<Vector2>();
    bool paused;
    ParticleSystem ps;

    void Start()
    {
        if (!cam) cam = Camera.main;
        ps = plot.GetComponent<ParticleSystem>();
        if (hideCursor) Cursor.visible = false;
    }

    void OnDestroy() { Cursor.visible = true; }

    void Update()
    {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (new Plane(Vector3.forward, Vector3.zero).Raycast(ray, out float t))
            hover = ray.GetPoint(t);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            paused = !paused;
            plot.enabled = !paused;
            if (paused) ps.Pause(); else ps.Play();
        }

        if (Input.GetKeyDown(KeyCode.R)) clicks.Clear();

        if (Input.GetMouseButtonDown(0))
        {
            if (clicks.Count == 4) clicks.Clear();
            clicks.Add(hover);
            if (clicks.Count == 4)
            {
                string s = "ZoneName";
                foreach (var c in clicks) s += $", {c.x:F3},{c.y:F3}";
                Debug.Log(s + ", 5");
            }
        }
    }

    Vector2 ToGui(Vector2 world)
    {
        Vector3 sp = cam.WorldToScreenPoint(world);
        return new Vector2(sp.x, Screen.height - sp.y);
    }

    static void Line(Vector2 a, Vector2 b, Color c, float w = 1f)
    {
        // axis-aligned lines only (crosshair)
        Color old = GUI.color; GUI.color = c;
        float x = Mathf.Min(a.x, b.x), y = Mathf.Min(a.y, b.y);
        GUI.DrawTexture(new Rect(x - (a.x == b.x ? w * 0.5f : 0), y - (a.y == b.y ? w * 0.5f : 0),
            Mathf.Abs(b.x - a.x) + (a.x == b.x ? w : 0), Mathf.Abs(b.y - a.y) + (a.y == b.y ? w : 0)),
            Texture2D.whiteTexture);
        GUI.color = old;
    }

    static void Dot(Vector2 p, float size, Color c)
    {
        Color old = GUI.color; GUI.color = c;
        GUI.DrawTexture(new Rect(p.x - size * 0.5f, p.y - size * 0.5f, size, size), Texture2D.whiteTexture);
        GUI.color = old;
    }

    void OnGUI()
    {
        // hover crosshair follows the mouse, snapped to the world point under it
        Vector2 h = ToGui(hover);
        if (fullScreenCrosshair)
        {
            Line(new Vector2(0, h.y), new Vector2(Screen.width, h.y), crossColor);
            Line(new Vector2(h.x, 0), new Vector2(h.x, Screen.height), crossColor);
        }
        else
        {
            Line(new Vector2(h.x - crossArm, h.y), new Vector2(h.x + crossArm, h.y), crossColor);
            Line(new Vector2(h.x, h.y - crossArm), new Vector2(h.x, h.y + crossArm), crossColor);
        }

        GUI.Label(new Rect(10, 10, 700, 25),
            $"x={hover.x:F3}  y={hover.y:F3}   [LMB] add point  [R] reset  [Space] {(paused ? "resume" : "freeze")}");

        // clicked points as dots with index
        for (int i = 0; i < clicks.Count; i++)
        {
            Vector2 p = ToGui(clicks[i]);
            Dot(p, dotSize, dotColor);
            GUI.Label(new Rect(p.x + 8, p.y - 10, 200, 20), $"{i + 1} ({clicks[i].x:F2},{clicks[i].y:F2})");
        }
    }
}