using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

public class TimeIntervalUtility : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField, Tooltip("The target value to reach.")]
    float targetValue = 5f;

    [SerializeField, Tooltip("The interval at which OnValueIncremented is fired (e.g., every 1.0).")]
    float incrementInterval = 1f;

    [SerializeField, Tooltip("If true, the accumulator will begin on Start."), FormerlySerializedAs("startAutomatically")]
    bool beginOnStart = false;

    [Header("Events")]

    [Tooltip("Fired when the accumulated value changes.")]
    public UnityEvent<float> onValueChanged;
    [Tooltip("Fired when the accumulated value changes.")]
    public UnityEvent<float> onValueChangedNormalized;
    [Tooltip("Fired when the accumulated value reaches an interval.")]
    public UnityEvent<int> onInterval;
    [Tooltip("Fired when the target value is reached.")]
    public UnityEvent<float> onTargetReached;

    float accumulatedValue = 0f;
    bool isCounting = false;
    bool targetReached = false;

    float nextIncrementThreshold = 0f;

    void Start()
    {
        if (beginOnStart)
            StartCounting();
    }

    void Update()
    {
        if (isCounting && !targetReached)
        {
            float deltaTime = Time.deltaTime;
            AddValue(deltaTime);
        }
    }

    public void StartCounting()
    {
        isCounting = true;
    }

    public void StopCounting()
    {
        isCounting = false;
    }

    public void ResetAccumulator()
    {
        accumulatedValue = 0f;
        targetReached = false;
        nextIncrementThreshold = incrementInterval;
        onValueChanged?.Invoke(accumulatedValue);
        onValueChangedNormalized?.Invoke(accumulatedValue / targetValue);
    }

    public void AddValue(float value)
    {
        if (targetReached)
            return;

        accumulatedValue += value;
        onValueChanged?.Invoke(accumulatedValue);
        onValueChangedNormalized?.Invoke(accumulatedValue / targetValue);

        // Check if we have passed the next increment threshold
        while (accumulatedValue >= nextIncrementThreshold)
        {
            onInterval?.Invoke((int)nextIncrementThreshold);
            nextIncrementThreshold += incrementInterval;
        }

        // Check if target is reached
        if (accumulatedValue >= targetValue)
        {
            targetReached = true;
            onTargetReached?.Invoke(targetValue);
        }
    }

    public void SubtractValue(float value)
    {
        accumulatedValue -= value;
        if (accumulatedValue < 0f)
            accumulatedValue = 0f;

        onValueChanged?.Invoke(accumulatedValue);
        onValueChangedNormalized?.Invoke(accumulatedValue / targetValue);

        // Adjust next increment threshold
        nextIncrementThreshold = Mathf.Max(nextIncrementThreshold - incrementInterval, incrementInterval);

        // Reset targetReached if necessary
        if (targetReached && accumulatedValue < targetValue)
        {
            targetReached = false;
        }
    }

}
