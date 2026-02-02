using FishNet.Object;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Fire an event after time between a range
/// </summary>
public class LifetimeRangeUtility : MonoBehaviour
{
    [Header("Settings")]
    public Vector2 lifetimeDurationRange = new Vector2(5, 10);

    [Header("Events")]
    [Tooltip("Trigged 70% through the lifetime duration")]
    public UnityEvent onEndNear;
    public GameObjectEvent onLifetimeEnd;

    float lifetimeDuration;
    float elapsedTime;
    bool isActive;
    bool nearEndFired;

    void OnEnable()
    {
        StartLifetime();
    }

    void OnDisable()
    {
        CancelLifetime();
    }

    void Update()
    {
        if (!isActive || lifetimeDuration <= 0f)
            return;

        elapsedTime += Time.deltaTime;

        if (!nearEndFired && elapsedTime >= lifetimeDuration * 0.7f)
        {
            onEndNear?.Invoke();
            nearEndFired = true;
        }

        if (elapsedTime >= lifetimeDuration)
        {
            onLifetimeEnd?.Invoke(gameObject);
            CancelLifetime();
        }
    }

    public void StartLifetime()
    {
        CancelLifetime();
        lifetimeDuration = Random.Range(lifetimeDurationRange.x, lifetimeDurationRange.y);
        
        if (lifetimeDuration > 0f)
        {
            isActive = true;
            elapsedTime = 0f;
            nearEndFired = false;
        }
    }

    public void CancelLifetime()
    {
        isActive = false;
        elapsedTime = 0f;
        nearEndFired = false;
    }
}
