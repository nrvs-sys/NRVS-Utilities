using System.Collections;
using System.Collections.Generic;
using UnityAtoms.BaseAtoms;
using UnityEngine;
using UnityEngine.Events;

public class BoolUtility : MonoBehaviour
{
    [SerializeField, TextArea]
    string developerNote;

    [Header("Events")]

	public UnityEvent onTrue;
	public UnityEvent onFalse;

	public void SetBoolFromInt(int value) => SetBool(value.ToBool());

	public void SetBool(bool value)
	{
		if (value)
			onTrue?.Invoke();
		else
			onFalse?.Invoke();
	}

	public void SetBool(BoolConstant boolConstant)
	{
		if (boolConstant == null)
			return;

		SetBool(boolConstant.Value);
    }

	public void SetBool(BoolVariable boolVariable)
	{
		if (boolVariable == null)
			return;

		SetBool(boolVariable.Value);
    }

	public void SetBool(BoolReference boolReference)
	{
		if (boolReference == null)
			return;
		SetBool(boolReference.Value);
	}
}