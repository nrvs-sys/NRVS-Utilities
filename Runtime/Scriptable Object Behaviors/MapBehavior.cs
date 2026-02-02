using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "Behavior_ Map_ New", menuName = "Behaviors/Map")]
public class MapBehavior : ScriptableObject
{
    [SerializeField]
    [Tooltip("The minimum input value for mapping")]
    float minInput;

    [SerializeField]
    [Tooltip("The maximum input value for mapping")]
    float maxInput;

    [Space(10)]

    [SerializeField]
    [Tooltip("The minimum output value for mapping")]
    float minOutput;

    [SerializeField]
    [Tooltip("The maximum output value for mapping")]
    float maxOutput;

    [Space(10)]

    [SerializeField]
    [Tooltip("Whether to clamp the output value within the specified range")]
    bool clampOutput;

    [Header("Events")]

    public UnityEvent<float> onMap;

    /// <summary>
    /// Maps the given value from the input range to the output range.
    /// </summary>
    /// <param name="value">The value to be mapped</param>
    /// <returns>The mapped value</returns>
    public float Map(float value)
    {
        var mappedValue = value.Map(minInput, maxInput, minOutput, maxOutput, clampOutput);

        onMap?.Invoke(mappedValue);

        return mappedValue;
    }
}
