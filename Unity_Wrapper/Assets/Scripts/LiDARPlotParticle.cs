using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class LidarPolarPlot : MonoBehaviour
{
    public float scale = 0.001f;
    public float pointSize = 0.05f;

    ParticleSystem ps;
    ParticleSystem.Particle[] pts = new ParticleSystem.Particle[0];
    List<float> vals = new List<float>();
    char[] seps = { '[', ']', ',', ' ', '\t', '\r', '\n' };

    void Awake()
    {
        ps = GetComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = false;
        main.playOnAwake = false;
        main.maxParticles = 20000;
        var em = ps.emission;
        em.enabled = false;
        ps.Play();
    }

    void Update()
    {
        string last = null;
        while (LiDARService.LiDAR_data.TryDequeue(out string line)) last = line;
        if (last == null) return;

        string[] tokens = last.Split(seps, System.StringSplitOptions.RemoveEmptyEntries);
        vals.Clear();
        foreach (string t in tokens) {
            bool ok = float.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out float f);
            if (ok) vals.Add(f);
        }

        int n = vals.Count / 3;
        if (n == 0) return;
        if (pts.Length < n) pts = new ParticleSystem.Particle[n];

        for (int i = 0; i < n; i++)
        {
            float r = vals[i] * scale;
            float th = vals[n + i] * Mathf.Deg2Rad;
            pts[i].position = new Vector3(r * Mathf.Cos(th), r * Mathf.Sin(th), 0f);
            pts[i].startColor = Color.white;
            pts[i].startSize = pointSize;
            pts[i].remainingLifetime = 1f;
            pts[i].startLifetime = 1f;
        }
        ps.SetParticles(pts, n);
    }
}