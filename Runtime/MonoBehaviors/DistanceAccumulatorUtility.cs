using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// A utility which measures how far a target has moved from its initial position 
/// (or since last ResetDistance), optionally restricting motion to a single local axis,
/// and accumulates total distance.
/// </summary>
public class DistanceAccumulatorUtility : MonoBehaviour
{
    public enum Direction
    {
        Any,
        Forward,
        Backward,
        Left,
        Right,
        Up,
        Down
    }

    public enum UpdateType
    {
        Manual,
        Update,
        FixedUpdate
    }

    [Header("References")]

    [SerializeField]
    Transform target;

    [Header("Settings")]

    [SerializeField, Tooltip("Which update loop to run in. 'Manual' requires you call CheckMovement().")]
    UpdateType updateType = UpdateType.Update;

    [SerializeField, Tooltip("If direction != Any, we measure motion along that local axis.")]
    Extensions.Direction direction = Extensions.Direction.Any;

    [Space(10)]

    [SerializeField, Min(0f), Tooltip("Total distance threshold until onDistanceThresholdReached() is invoked.")]
    float distanceThreshold = 0f;
    [SerializeField, Tooltip("If true, onDistanceThresholdReached only fires once. Call ResetDistanceThreshold() to allow it again.")]
    bool onlyTriggerOnThresholdOnce = false;

    [Space(10)]

    [SerializeField, Min(0f), Tooltip("If greater than 0, an event will be called every time the step interval is reached. This also restrains the onDistanceChanged event to only be called on this interval")]
    float stepInterval = 0f;

    [Header("Events")]
    public UnityEvent<float> onDistanceChanged;
    public UnityEvent<float> onDistanceStepDelta;
    [Tooltip("This fires when the distance changes, but only if the distance threshold is set.")]
    public UnityEvent<float> onDistanceChangedNormalized;
    public UnityEvent onDistanceThresholdReached;

    // We track total distance traveled in squared form for threshold checks
    float totalSqrDistance = 0f;
    // The last real distance we triggered an event at
    float lastEventDistance = 0f;

    float thresholdSq = 0f;
    bool thresholdReached = false;

    // We store the target's previous position
    Vector3 previousPosition;

    void Start()
    {
        ResetPreviousDistance();
    }

    private void OnEnable()
    {
        ResetPreviousDistance();
    }

    void OnValidate()
    {
        distanceThreshold = Mathf.Max(0f, distanceThreshold);
        stepInterval = Mathf.Max(0f, stepInterval);
        thresholdSq = distanceThreshold * distanceThreshold;
    }

    void Update()
    {
        if (updateType == UpdateType.Update)
            CheckMovement();
    }

    void FixedUpdate()
    {
        if (updateType == UpdateType.FixedUpdate)
            CheckMovement();
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        ResetPreviousDistance();
    }

    /// <summary>
    /// Resets the total traveled distance to 0. 
    /// Also resets thresholdReached if onlyTriggerOnThresholdOnce is used.
    /// </summary>
    public void ResetDistance()
    {
        totalSqrDistance = 0f;
        lastEventDistance = 0f;
        thresholdReached = false;
        ResetPreviousDistance();
    }

    /// <summary>
    /// Allows onDistanceThresholdReached to fire again if it was previously triggered.
    /// </summary>
    public void ResetDistanceThreshold() => thresholdReached = false;

    public void CheckMovement()
    {
        if (!target)
            return;

        // measure displacement
        Vector3 currentPos = target.position;
        Vector3 displacement = currentPos - previousPosition;
        previousPosition = currentPos;

        float dsq = transform.GetSqrMagnitude(displacement, direction);

        totalSqrDistance += dsq;

        float currentDist = Mathf.Sqrt(totalSqrDistance);

        // 1) Step-based event logic
        if (stepInterval > 0f)
        {
            // If we jumped multiple intervals in one frame, we want to fire multiple times
            while (currentDist >= (lastEventDistance + stepInterval))
            {
                float oldDist = lastEventDistance;
                lastEventDistance += stepInterval;
                if (lastEventDistance > currentDist)
                    lastEventDistance = currentDist; // clamp if we overshoot in the loop

                // onDistanceChanged => pass the total distance so far
                onDistanceChanged?.Invoke(lastEventDistance);

                // onDistanceStepDelta => pass how much distance was covered in that step
                float stepCovered = lastEventDistance - oldDist;
                onDistanceStepDelta?.Invoke(stepCovered);

                // normalized => pass ratio if threshold>0
                if (distanceThreshold > 0f)
                {
                    float ratio = lastEventDistance / distanceThreshold;
                    onDistanceChangedNormalized?.Invoke(ratio);
                }

                // if we've somehow reached the end exactly, break
                if (lastEventDistance >= currentDist)
                    break;
            }
        }
        else
        {
            // stepInterval=0 => we call events each frame if there's displacement
            // if dsq>0 => we had some movement
            if (dsq > 0f)
            {
                float distanceDelta = currentDist - lastEventDistance;
                if (distanceDelta < 0f) // if it somehow reset or shrank
                    distanceDelta = currentDist;

                onDistanceChanged?.Invoke(currentDist);
                onDistanceStepDelta?.Invoke(distanceDelta);

                if (distanceThreshold > 0f)
                {
                    float ratio = currentDist / distanceThreshold;
                    onDistanceChangedNormalized?.Invoke(ratio);
                }

                lastEventDistance = currentDist;
            }
        }

        // 2) threshold check
        if (!thresholdReached && (totalSqrDistance >= thresholdSq))
        {
            onDistanceThresholdReached?.Invoke();
            if (onlyTriggerOnThresholdOnce)
                thresholdReached = true;
        }
    }

    void ResetPreviousDistance()
    {
        if (target)
            previousPosition = target.position;
        else
            previousPosition = transform.position;
    }
}
