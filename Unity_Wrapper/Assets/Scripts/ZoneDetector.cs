using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Events;

public class ZoneDetector : MonoBehaviour
{
    public string configFile = "zones.txt";
    public float scale = 0.001f;
    public bool debugLog = false;            // log zone counts to Console
    public UnityEvent<string> onZoneEnter;   // zone name
    public UnityEvent<string> onZoneExit;
    public static event System.Action<LidarZone, bool> ZoneChanged;

    // zone name -> number of points currently inside. Only zones with points > 0 are present.
    public static readonly ConcurrentDictionary<string, int> ZoneCounts = new ConcurrentDictionary<string, int>();

    List<LidarZone> zones = new List<LidarZone>();
    List<Vector2> pts = new List<Vector2>();
    StringBuilder sb = new StringBuilder();
    int frames, lastPts;
    string cfgPath;

    void Start()
    {
        ZoneCounts.Clear();
        cfgPath = Path.Combine(Application.streamingAssetsPath, configFile);
        zones = ZoneConfig.Load(cfgPath);
        Debug.Log($"ZoneDetector: {zones.Count} zones from {cfgPath}, debugLog={debugLog}");
    }

    void Update()
    {
        string lidar_data_frame = null;
        while (LiDARService.LiDAR_data.TryDequeue(out string curr_lidar_data_frame)) lidar_data_frame = curr_lidar_data_frame;
        if (lidar_data_frame == null) return;

        LiDARDataParse.ToPoints(lidar_data_frame, scale, pts);
        frames++; lastPts = pts.Count;

        sb.Clear();
        foreach (var z in zones)
        {
            int c = 0;
            foreach (var p in pts) if (z.Contains(p)) c++;
            z.count = c;

            if (c > 0)
            {
                ZoneCounts[z.name] = c;
                if (sb.Length > 0) sb.Append(" | ");
                sb.Append(z.name).Append(": ").Append(c).Append(" pts (thr ").Append(z.threshold).Append(')');
                if (c >= z.threshold) sb.Append(" ACTIVE");
            }
            else ZoneCounts.TryRemove(z.name, out _);

            bool now = c >= z.threshold;
            if (now == z.active) continue;
            z.active = now;

            if (now) onZoneEnter?.Invoke(z.name); else onZoneExit?.Invoke(z.name);
            ZoneChanged?.Invoke(z, now);
        }

        if (debugLog && sb.Length > 0)
            Debug.Log($"[LiDAR frame {frames} | Unity {Time.frameCount}] {sb}");
    }

    void OnDestroy() { ZoneCounts.Clear(); }

    void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 900, 20),
            $"cfg exists={File.Exists(cfgPath)} zones={zones.Count} frames={frames} points={lastPts}");
        int y = 10;
        foreach (var z in zones)
            GUI.Label(new Rect(10, y += 20, 400, 20), $"{z.name}: {z.count}/{z.threshold} {(z.active ? "ACTIVE" : "")}");
    }

    void OnDrawGizmos()
    {
        if (zones == null) return;
        foreach (var z in zones)
        {
            Gizmos.color = z.active ? Color.green : Color.yellow;
            for (int i = 0; i < 4; i++)
                Gizmos.DrawLine(z.pts[i], z.pts[(i + 1) % 4]);
        }
    }
}


/*
    Access ZoneCounts in other scripts as,
    
    foreach (var kv in ZoneDetector.ZoneCounts)
        Debug.Log($"{kv.Key}: {kv.Value}");

    if (ZoneDetector.ZoneCounts.TryGetValue("KeyA", out int n)) {
    // Your CODE GOES HERE 
    }

*/