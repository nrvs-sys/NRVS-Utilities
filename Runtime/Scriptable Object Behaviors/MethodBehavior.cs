using NaughtyAttributes;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


[CreateAssetMenu(fileName = "Method Behavior_ New", menuName = "Behaviors/Method")]
public class MethodBehavior : ScriptableObjectBehavior
{
    public UnityEvent onExecute;

    protected override void Execute() => onExecute?.Invoke();

    [Button("Invoke Methods")]
    void InvokeButton() => Invoke();
}
