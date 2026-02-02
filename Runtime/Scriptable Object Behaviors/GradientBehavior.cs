using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "Behavior_ Gradient_ New", menuName = "Behaviors/Gradient")]
public class GradientBehavior : ScriptableObject
{
    [SerializeField]
    Gradient gradient;

    [Header("Events")]

    public UnityEvent<Color> onEvaluate;

    public Color Evaluate(float time)
    {
        Color value = gradient.Evaluate(time);

        onEvaluate?.Invoke(value);

        return value;
    }
}
