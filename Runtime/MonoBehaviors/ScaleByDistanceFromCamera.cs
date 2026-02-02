using UnityEngine;

[DisallowMultipleComponent]
public class ScaleByDistanceFromCamera : MonoBehaviour
{
    [Header("Settings")]
    public Vector2 distanceRange = new Vector2(1f, 5f);   // linear distances
    public Vector2 scaleRange = new Vector2(0.2f, 1f);

    [Space(10)]

    [Tooltip("Update every Nth frame (1=every frame, 2=every other frame, etc).")]
    [Min(1)] public int updateEveryNthFrame = 1;

    [Space(10)]

    [Tooltip("If true, hold min/max scale when outside distanceRange. If false, do nothing when out of range.")]
    public bool clampOutsideRange = false;

    [Tooltip("If true, maps using squared distance (faster, but different curve). Leave OFF to keep original look.")]
    public bool fastSquaredFalloff = false;

    [Header("Components")]
    [Tooltip("Object to scale. If null, scales this object.")]
    public Transform target;
    [Tooltip("Reference point (camera/HMD). If null, falls back to Camera.main.")]
    public Transform cameraReference;

    // cached
    Transform _self, _scaleTarget, _ref;
    float _distMin, _distMax, _invDistSpan;
    float _sqrDistMin, _sqrDistMax, _invSqrSpan;
    float _scaleMin, _scaleMax, _scaleSpan;
    float _lastAppliedScale = float.NaN;
    int _frame;

    void Awake()
    {
        _self = transform;
        _scaleTarget = target ? target : _self;
        _lastAppliedScale = _scaleTarget.localScale.x; // assume uniform scale
        RecomputeCached();
    }

    void OnEnable() => _ref = cameraReference ? cameraReference : (Camera.main ? Camera.main.transform : null);

    void OnValidate()
    {
        if (distanceRange.y < distanceRange.x) distanceRange.y = distanceRange.x;
        _scaleTarget = target ? target : transform;
        RecomputeCached();
    }

    void RecomputeCached()
    {
        _distMin = distanceRange.x;
        _distMax = distanceRange.y;
        _invDistSpan = 1f / Mathf.Max(1e-6f, _distMax - _distMin);

        _sqrDistMin = _distMin * _distMin;
        _sqrDistMax = _distMax * _distMax;
        _invSqrSpan = 1f / Mathf.Max(1e-6f, _sqrDistMax - _sqrDistMin);

        _scaleMin = scaleRange.x;
        _scaleMax = scaleRange.y;
        _scaleSpan = scaleRange.y - scaleRange.x;
    }

    void Update()
    {
        if ((++_frame % updateEveryNthFrame) != 0) return;

        if (!_ref)
        {
            _ref = cameraReference ? cameraReference : (Camera.main ? Camera.main.transform : null);
            if (!_ref) return;
        }

        Vector3 dp = _scaleTarget.position - _ref.position;
        float sqrD = dp.sqrMagnitude;

        if (clampOutsideRange)
        {
            // If outside, snap to min/max scale explicitly and early-return.
            if (sqrD <= _sqrDistMin) { ApplyScale(_scaleMin); return; }
            if (sqrD >= _sqrDistMax) { ApplyScale(_scaleMax); return; }
            // Otherwise fall through and compute in-range interpolation.
        }
        else
        {
            // Original behavior: do nothing when out of range.
            if (sqrD < _sqrDistMin || sqrD > _sqrDistMax) return;
        }

        float t;
        if (fastSquaredFalloff)
        {
            // Quadratic curve (no sqrt)
            t = (sqrD - _sqrDistMin) * _invSqrSpan;
        }
        else
        {
            // Preserve original linear-in-distance look (single sqrt when in range)
            float d = Mathf.Sqrt(sqrD);
            t = (d - _distMin) * _invDistSpan;
        }

        if (t < 0f) t = 0f; else if (t > 1f) t = 1f;
        ApplyScale(_scaleMin + _scaleSpan * t);
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void ApplyScale(float s, bool force = false)
    {
        if (force || Mathf.Abs(s - _lastAppliedScale) > 0.0001f)
        {
            _scaleTarget.localScale = new Vector3(s, s, s);
            _lastAppliedScale = s;
        }
    }
}
