using UnityEngine;

[RequireComponent(typeof(Camera))]
public sealed class CameraFarClipUtility : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Pixels dimmer than this fraction of their original value are treated as invisible (0.01 = 1 %).")]
    [Range(0.0001f, 0.5f)]
    [SerializeField] float visibilityThreshold = 0.01f;

    [Tooltip("Extra meters beyond the computed distance to avoid visible clipping.")]
    [Min(0f)]
    [SerializeField] float safetyMargin = 5f;

    [Tooltip("Far clip is clamped to this max distance.")]
    [Min(0.1f)]
    [SerializeField] float maxFarClip = 1000f;

    Camera cam;

    // cached fog parameters so we only recompute when something actually changes
    FogMode lastMode;
    float lastDensity;
    float lastEndDistance;
    float cachedMaxVisibleDist;

    void Awake()
    {
        cam = GetComponent<Camera>();
        CacheFogValues();
        ApplyFarClip();
    }

    void OnPreCull()          // called once per eye in VR, once per frame otherwise
    {
        if (!RenderSettings.fog) return;

        if (RenderSettings.fogMode != lastMode ||
            !Mathf.Approximately(RenderSettings.fogDensity, lastDensity) ||
            !Mathf.Approximately(RenderSettings.fogEndDistance, lastEndDistance))
        {
            CacheFogValues();
        }

        ApplyFarClip();
    }

    // -----------------------------------------------------------------------

    void CacheFogValues()
    {
        lastMode = RenderSettings.fogMode;
        lastDensity = RenderSettings.fogDensity;
        lastEndDistance = RenderSettings.fogEndDistance;

        cachedMaxVisibleDist = lastMode switch
        {
            FogMode.Exponential => -Mathf.Log(visibilityThreshold) / lastDensity,
            FogMode.ExponentialSquared => Mathf.Sqrt(-Mathf.Log(visibilityThreshold)) / lastDensity,
            _ => lastEndDistance
        };
    }

    void ApplyFarClip()
    {
        float desired = cachedMaxVisibleDist + safetyMargin;

        // clamp if you have a hard project limit (optional)
        desired = Mathf.Min(desired, maxFarClip);

        if (Mathf.Abs(cam.farClipPlane - desired) > 0.5f)   // quantise to avoid tiny updates
            cam.farClipPlane = desired;
    }
}
