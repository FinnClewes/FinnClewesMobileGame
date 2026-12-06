using UnityEngine;
using UnityEngine.AdaptivePerformance;
using UnityEngine.Rendering.Universal;

public class AdaptiveBootstrap : MonoBehaviour
{
    IAdaptivePerformance ap;
    [SerializeField] float hotRenderScale = 0.7f;
    bool throttled;

    void Start()
    {
        ap = Holder.Instance;
        if (ap == null || !ap.Active)
        {
            Debug.Log("[AP] provider inactive on this device");
            return;
        }
        ap.ThermalStatus.ThermalEvent += OnThermal;
        ap.PerformanceStatus.PerformanceBottleneckChangeEvent += OnBottleneck;
        var m = ap.ThermalStatus.ThermalMetrics;
        Debug.Log($"[AP] active warning={m.WarningLevel} level={m.TemperatureLevel:0.00}");
    }

    void OnDestroy()
    {
        if (ap == null) return;
        ap.ThermalStatus.ThermalEvent -= OnThermal;
        ap.PerformanceStatus.PerformanceBottleneckChangeEvent -= OnBottleneck;
    }

    void OnThermal(ThermalMetrics m)
    {
        Debug.Log($"[AP] thermal warning={m.WarningLevel} " +
                  $"level={m.TemperatureLevel:0.00} trend={m.TemperatureTrend:0.00}");

        bool hot = m.WarningLevel != WarningLevel.NoWarning;   // ThrottlingImminent or Throttling
        var urp = UniversalRenderPipeline.asset;

        if (hot && !throttled)
        {
            throttled = true;
            float before = urp != null ? urp.renderScale : 1f;
            if (urp != null) urp.renderScale = Mathf.Min(before, hotRenderScale);
            Application.targetFrameRate = 60;                    // drop High FPS while hot
            Debug.Log($"[AP] thermal downshift scale {before:0.00}->{hotRenderScale:0.00}, fps 60");
        }
        else if (!hot && throttled)
        {
            throttled = false;
            // re-apply the player's chosen mode (Balanced/High FPS) to restore scale and fps
            PerformanceMode.Instance?.Apply((PerfMode)PlayerPrefs.GetInt("perf_mode", 0));
            Debug.Log("[AP] thermal restore to player's perf mode");
        }
    }

    void OnBottleneck(PerformanceBottleneckChangeEventArgs e)
    {
        Debug.Log($"[AP] bottleneck={e.PerformanceBottleneck}");
    }
}
