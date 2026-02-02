using NaughtyAttributes;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DelayUtility : MonoBehaviour
{
    [SerializeField, Expandable]
    DelayBehavior delayBehavior;

    [SerializeField]
    bool delayOnStart = false;

    [Header("Events")]

    public UnityEvent onDelayStart;
    public UnityEvent onDelayPostStart;
    public UnityEvent onDelayComplete;
    public UnityEvent onDelayCancel;

    void Start()
    {
        if (delayOnStart)
            Delay();
    }

    void OnEnable()
    {
        delayBehavior.onDelayStart.AddListener(Delay_onDelayStart);
        delayBehavior.onDelayPostStart.AddListener(Delay_onDelayPostStart);
        delayBehavior.onDelayComplete.AddListener(Delay_onDelayComplete);
        delayBehavior.onDelayCancel.AddListener(Delay_onDelayCancel);

        if (delayBehavior.isRunning)
        {
            onDelayStart.Invoke();
            onDelayPostStart.Invoke();
        }
    }

    void OnDisable()
    {
        delayBehavior.onDelayStart.RemoveListener(Delay_onDelayStart);
        delayBehavior.onDelayPostStart.RemoveListener(Delay_onDelayPostStart);
        delayBehavior.onDelayComplete.RemoveListener(Delay_onDelayComplete);
        delayBehavior.onDelayCancel.RemoveListener(Delay_onDelayCancel);
    }

    public void Delay() => delayBehavior.Delay();
    public void CompleteDelay() => delayBehavior.CompleteDelay();
    public void CancelDelay() => delayBehavior.CancelDelay();

    void Delay_onDelayStart() => onDelayStart.Invoke();
    void Delay_onDelayPostStart() => onDelayPostStart.Invoke();
    void Delay_onDelayComplete() => onDelayComplete.Invoke();
    void Delay_onDelayCancel() => onDelayCancel.Invoke();
}
