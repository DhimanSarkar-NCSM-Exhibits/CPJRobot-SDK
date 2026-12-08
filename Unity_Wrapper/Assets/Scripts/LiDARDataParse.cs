using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

public static class LiDARDataParse
{
    static readonly char[] seps = { '[', ']', ',', ' ', '\t', '\r', '\n' };
    static readonly List<float> vals = new List<float>();

    // lidar_data_frame Frame format: [[r...],[theta_deg...],[intensity...]]
    public static void ToPoints(string lidar_data_frame, float scale, List<Vector2> outPts)
    {
        outPts.Clear();
        vals.Clear();
        foreach (string t in lidar_data_frame.Split(seps, System.StringSplitOptions.RemoveEmptyEntries))
        /*
            splits [[r...],[theta_deg...],[intensity...]] to continous string 
            withtout any grouping or separating characters.
        */
            if (float.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out float f)) vals.Add(f);

        int n = vals.Count / 3; // Since the grouped data has been ungroupped, there exists 3x contious data points 
        for (int i = 0; i < n; i++)
        {
            if (vals[i] <= 0f) continue; // no return
            float r = vals[i] * scale;
            float th = vals[n + i] * Mathf.Deg2Rad;
            outPts.Add(new Vector2(r * Mathf.Cos(th), r * Mathf.Sin(th)));
        }
    }
}