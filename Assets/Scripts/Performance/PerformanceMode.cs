using UnityEngine;
using UnityEngine.Rendering.Universal;

public enum PerfMode { Balanced = 0, HighFps = 1 };
public class PerformanceMode : MonoBehaviour
{
    const string Key = "perf_mode";
    float baseScale = -1f;

    public static PerformanceMode Instance { get; private set; }

    void Awake() => Instance = this;

    void Start()
    {
        Apply((PerfMode)PlayerPrefs.GetInt(Key, 0));
    }

    public void Apply(PerfMode mode)
    {
        bool high = mode == PerfMode.HighFps;
        Application.targetFrameRate = high ? 120 : 60;
        var urp = UniversalRenderPipeline.asset;
        if (urp != null)
        {
            if (baseScale < 0f) baseScale = urp.renderScale;
            urp.renderScale = high ? baseScale * 0.8f : baseScale;
        }
        PlayerPrefs.SetInt(Key, (int)mode);
        PlayerPrefs.Save();
        Debug.Log($"perf_mode={mode} high={high}");
    }
    public void SetHighFps(bool on) =>
    Apply(on ? PerfMode.HighFps : PerfMode.Balanced);

}
