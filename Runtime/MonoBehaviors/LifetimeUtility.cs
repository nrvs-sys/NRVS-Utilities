using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Fire an event after time
/// </summary>
public class LifetimeUtility : MonoBehaviour
{
    [Header("Settings")]
    public float lifetimeDuration = 5f;
    public bool startLifetimeOnEnable = true;

    [Header("Events")]
    public UnityEvent<float> onLifetimeUpdateNormalized;
    public UnityEvent<float> onLifetimeUpdateNormalizedInverse;
    public UnityEvent onLifetimeStart;
    [Tooltip("Trigged 70% through the lifetime duration")]
    public UnityEvent onEndNear;
    public GameObjectEvent onLifetimeEnd;
    public UnityEvent onLifetimeCancel;

    private float progress;
    private bool isLifetimeActive;
    private bool hasTriggeredEndNear;

    private void OnEnable()
    {
        if (startLifetimeOnEnable)
            StartLifetime();
    }

    private void OnDisable()
    {
        CancelLifetime();
    }

    private void Update()
    {
        if (isLifetimeActive)
            TickLifetime(Time.deltaTime);
    }

    /// <summary>
    /// Begins the lifetime countdown.
    /// </summary>
    public void StartLifetime()
    {
        CancelLifetime(); // Reset first

        if (lifetimeDuration > 0f)
        {
            progress = 0f;
            hasTriggeredEndNear = false;
            isLifetimeActive = true;
            onLifetimeStart?.Invoke();
        }
    }

    /// <summary>
    /// Cancels the lifetime countdown.
    /// </summary>
    public void CancelLifetime()
    {
        if (isLifetimeActive)
        {
            isLifetimeActive = false;
            onLifetimeCancel?.Invoke();
        }
    }

    /// <summary>
    /// Ticks the lifetime forward by a given delta time.
    /// </summary>
    public void TickLifetime(float delta)
    {
        progress += delta;

        float normalized = progress / lifetimeDuration;
        onLifetimeUpdateNormalized?.Invoke(normalized);
        onLifetimeUpdateNormalizedInverse?.Invoke(1f - normalized);

        if (!hasTriggeredEndNear && progress >= lifetimeDuration * 0.7f)
        {
            hasTriggeredEndNear = true;
            onEndNear?.Invoke();
        }

        if (progress >= lifetimeDuration)
        {
            onLifetimeUpdateNormalized?.Invoke(1f);
            onLifetimeUpdateNormalizedInverse?.Invoke(0f);
            onLifetimeEnd?.Invoke(gameObject);

            isLifetimeActive = false;
        }
    }
}