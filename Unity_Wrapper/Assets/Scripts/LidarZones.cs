using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

public class LidarZone
{
    public string name;
    public Vector2[] pts = new Vector2[4];
    public int threshold;
    public int count;
    public bool active;

    public bool Contains(Vector2 p)
    {
        bool inside = false;
        for (int i = 0, j = 3; i < 4; j = i++)
        {
            Vector2 a = pts[i], b = pts[j];
            if ((a.y > p.y) != (b.y > p.y) &&
                p.x < (b.x - a.x) * (p.y - a.y) / (b.y - a.y) + a.x)
                inside = !inside;
        }
        return inside;
    }
}

public static class ZoneConfig
{
    public static List<LidarZone> Load(string path)
    {
        var zones = new List<LidarZone>();
        if (!File.Exists(path)) { Debug.LogError("Zone config not found: " + path); return zones; }

        int ln = 0;
        foreach (string raw in File.ReadAllLines(path))
        {
            ln++;
            string s = raw.Trim();
            if (s.Length == 0 || s.StartsWith("#")) continue;

            string[] f = s.Split(',');
            if (f.Length != 10) { Debug.LogWarning($"zones.txt line {ln}: expected 10 fields, got {f.Length}"); continue; }
            try
            {
                var z = new LidarZone { name = f[0].Trim() };
                for (int i = 0; i < 4; i++)
                    z.pts[i] = new Vector2(
                        float.Parse(f[1 + 2 * i], CultureInfo.InvariantCulture),
                        float.Parse(f[2 + 2 * i], CultureInfo.InvariantCulture));
                z.threshold = int.Parse(f[9].Trim(), CultureInfo.InvariantCulture);
                zones.Add(z);
            }
            catch { Debug.LogWarning($"zones.txt line {ln}: parse error"); }
        }
        return zones;
    }
}