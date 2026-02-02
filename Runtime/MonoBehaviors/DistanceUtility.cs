using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// A utility which measures distance to a target
/// 
/// Features:
/// - Step-based event firing (only triggers onDistanceChanged if the sqr distance changed by at least stepSq).
/// - Threshold check (onDistanceThresholdReached if sqrDistance <= thresholdSq).
/// - Normalized event for changes, passing (currentSqrDist / thresholdSq) if thresholdSq > 0.
/// - Direction-based measuring (Forward, Up, etc.) uses a dot-projection approach, ignoring lateral offset.
/// - Update type (Manual, Update, FixedUpdate).
/// </summary>
public class DistanceUtility : MonoBehaviour
{
    public enum UpdateType
    {
        Manual,
        Update,
        FixedUpdate,
    }

    [Header("References")]
    [SerializeField]
    Transform target;

    [Header("Settings")]

    [SerializeField]
    UpdateType updateType = UpdateType.Update;

    [Space(10)]

    [Tooltip("Measure distance purely in the chosen local axis. If behind or negative side, treat as 0.")]
    [SerializeField]
    Extensions.Direction direction = Extensions.Direction.Any;

    [Space(10)]

    [SerializeField, Min(0f)]
    [Tooltip("The distance threshold in real units.")]
    float distanceThreshold = 0f;

    [SerializeField]
    [Tooltip("If true, onDistanceThresholdReached will only fire once when the threshold is first reached. This can be reset by invoking ResetDistanceThreshold()")]
    bool onlyTriggerOnThresholdOnce = false;

    [Space(10)]

    [SerializeField, Min(0f)]
    [Tooltip("Only trigger onDistanceChanged if the distance changes by at least this amount.")]
    float minimumChangedAmount = 0.01f;

    [Header("Events")]

    public UnityEvent<float> onDistanceChanged;
    public UnityEvent<float> onDistanceChangedNormalized;
    public UnityEvent onDistanceThresholdReached;

    // The last sqrDistance at which we triggered onDistanceChanged
    float lastEventDist = 0;
    bool thresholdReached = false;

    void Update()
    {
        if (updateType == UpdateType.Update)
            CheckDistance();
    }

    void FixedUpdate()
    {
        if (updateType == UpdateType.FixedUpdate)
            CheckDistance();
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        lastEventDist = 0; // reset the last event distance
    }

    public void ResetDistanceThresholdReached() => thresholdReached = false;

    public void CheckDistance()
    {
        if (!target)
            return;

        // Compute the squared distance or projected distance based on direction
        // Will be 0 if direction is constrained and the target is behind us
        var displacement = target.position - transform.position;
        float currentSqrDist = transform.GetSqrMagnitude(displacement, direction);

        float currentDist = currentSqrDist <= 0 ? 0 : Mathf.Sqrt(currentSqrDist);

        // 1) If changed beyond step, fire onDistanceChanged
        float delta = Mathf.Abs(currentDist - lastEventDist);
        if (delta >= minimumChangedAmount)
        {
            // get the distance in real units to pass to the events
            var distance = Mathf.Sqrt(currentSqrDist);

            onDistanceChanged?.Invoke(distance);

            // Also fire normalized if threshold > 0
            if (distanceThreshold > 0f)
            {
                float ratio = distance / distanceThreshold;
                onDistanceChangedNormalized?.Invoke(ratio);
            }

            lastEventDist = currentDist;
        }

        // 2) If exceeded threshold
        if (!thresholdReached && currentDist >= distanceThreshold)
        {
            onDistanceThresholdReached?.Invoke();

            if (onlyTriggerOnThresholdOnce)
                thresholdReached = true;
        }
    }
}
