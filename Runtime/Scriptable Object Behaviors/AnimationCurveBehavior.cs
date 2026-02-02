using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "Behavior_ Animation Curve_ New", menuName = "Behaviors/Animation Curve")]
public class AnimationCurveBehavior : ScriptableObject
{
    [SerializeField]
    AnimationCurve animationCurve;

    [Header("Events")]

    public UnityEvent<float> onEvaluate;

    public UnityEvent<float> onInverseEvaluate;

    public float Evaluate(float time)
    {
        float value = animationCurve.Evaluate(time);

        onEvaluate?.Invoke(value);

        return value;
    }

    public float InverseEvaluate(float value)
    {
        float time = animationCurve.InverseEvaluate(value);

        onInverseEvaluate?.Invoke(time);

        return time;
    }

    public float GetDuration() => animationCurve.GetDuration();
}
