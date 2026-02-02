using FishNet;
using NaughtyAttributes;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "Delay_ New", menuName = "Behaviors/Delay")]
public class DelayBehavior : ScriptableObject
{
    public enum DelayType
    {
        Seconds,
        Frames,
        Condition,
        Ticks
    }

    [Header("Settings")]

    [SerializeField]
    DelayType delayType = DelayType.Seconds;

    bool isSeconds => delayType == DelayType.Seconds;
    bool isFrames => delayType == DelayType.Frames;

    bool isCondition => delayType == DelayType.Condition;

    bool isTicks => delayType == DelayType.Ticks;

    [SerializeField, ShowIf(nameof(isSeconds))]
    float duration = 1f;

    [SerializeField, ShowIf(nameof(isSeconds))]
    float randomDurationVariation = 0f;

    [SerializeField, ShowIf(nameof(isFrames))]
    int frames = 1;

    [SerializeField, ShowIf(nameof(isFrames))]
    int randomFramesVariation = 0;

    [SerializeField, ShowIf(nameof(isCondition)), Expandable]
    ConditionBehavior condition;

    [SerializeField, ShowIf(nameof(isTicks))]
    int ticks = 1;

    [SerializeField, ShowIf(nameof (isTicks))]
    int randomTicksVariation = 0;

    [SerializeField]
    bool forceRestart = true;

    [Header("Events")]

    [Tooltip("Event invoked when the delay is started. This is called before the delay coroutine is started.")]
    public UnityEvent onDelayStart;

    [Tooltip("Event invoked when the delay is started. This is called after the delay coroutine starts. If the delay coroutine completes/cancels immediately, this event may trigger after the respective OnComplete/OnCancel events")]
    public UnityEvent onDelayPostStart;

    public UnityEvent onDelayComplete;

    public UnityEvent onDelayCancel;

    public bool isRunning => coroutine != null;

    Coroutine coroutine;

    public void Delay()
    {
        switch (delayType)
        {
            case DelayType.Seconds:
                Delay(out float duration);
                break;
            case DelayType.Frames:
                Delay(out int frames);
                break;
            case DelayType.Condition:
                Delay(out ConditionBehavior condition);
                break;
            case DelayType.Ticks:
                DelayTicks(out int ticks);
                break;
        }
    }

    public Coroutine Delay(out float duration)
    {
        duration = randomDurationVariation > 0 ?
                this.duration + Random.Range(randomDurationVariation, -randomDurationVariation) :
                this.duration;

        if (coroutine != null)
        {
            if (forceRestart)
            {
                CoWorker.Stop(coroutine);
                coroutine = null;
            }
            else
                return coroutine;
        }

        onDelayStart?.Invoke();

        coroutine = CoWorker.Work(DelayRoutine(duration));

        onDelayPostStart?.Invoke();

        return coroutine;
    }

    public Coroutine Delay(out int frames)
    {
        frames = randomFramesVariation > 0 ?
                this.frames + Random.Range(randomFramesVariation, -randomFramesVariation) :
                this.frames;

        if (coroutine != null)
        {
            if (forceRestart)
            {
                CoWorker.Stop(coroutine);
                coroutine = null;
            }
            else
                return coroutine;
        }

        onDelayStart?.Invoke();

        coroutine = CoWorker.Work(DelayRoutine(frames));

        onDelayPostStart?.Invoke();

        return coroutine;
    }

    public Coroutine Delay(out ConditionBehavior condition)
    {
        condition = this.condition;

        if (coroutine != null)
        {
            if (forceRestart)
            {
                CoWorker.Stop(coroutine);
                coroutine = null;
            }
            else
                return coroutine;
        }

        onDelayStart?.Invoke();

        coroutine = CoWorker.Work(DelayRoutine(condition));

        onDelayPostStart?.Invoke();

        return coroutine;
    }

    public Coroutine DelayTicks(out int ticks)
    {
        ticks = randomFramesVariation > 0 ?
                this.ticks + Random.Range(randomTicksVariation, -randomTicksVariation) :
                this.ticks;

        if (coroutine != null)
        {
            if (forceRestart)
            {
                CoWorker.Stop(coroutine);
                coroutine = null;
            }
            else
                return coroutine;
        }

        onDelayStart?.Invoke();

        coroutine = CoWorker.Work(DelayTicksRoutine(ticks));

        onDelayPostStart?.Invoke();

        return coroutine;
    }

    public void CancelDelay()
    {
        if (coroutine != null)
        {
            CoWorker.Stop(coroutine);
            coroutine = null;
            onDelayCancel?.Invoke();
        }
    }

    public void CompleteDelay()
    {
        if (coroutine != null)
        {
            CoWorker.Stop(coroutine);
            coroutine = null;
            // Invoke the completion event immediately
            onDelayComplete?.Invoke();
        }
    }

    IEnumerator DelayRoutine(float duration)
    {
        yield return new WaitForSeconds(duration);

        coroutine = null;

        onDelayComplete?.Invoke();
    }

    IEnumerator DelayRoutine(int frames)
    {
        for (int i = 0; i < frames; i++)
            yield return null;

        coroutine = null;

        onDelayComplete?.Invoke();
    }

    IEnumerator DelayRoutine(ConditionBehavior condition)
    {
        while (!condition.If())
            yield return null;

        coroutine = null;

        onDelayComplete?.Invoke();
    }

    IEnumerator DelayTicksRoutine(int ticks)
    {
        var start = InstanceFinder.TimeManager.LocalTick;

        while(InstanceFinder.TimeManager.LocalTick - start >= ticks)
            yield return null;

        coroutine = null;

        onDelayComplete?.Invoke();
    }
}
