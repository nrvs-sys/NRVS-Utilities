using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatorUtility : MonoBehaviour
{
	[Header("Settings")]
	public string integerPropertyName = "State";
	public string boolPropertyName = "isActive";
	public string floatPropertyName = "Float";
	public string triggerPropertyName = "Trigger";

	private Animator _animator;
	private Animator animator
	{
		get
		{
			if (_animator == null)
				_animator = GetComponentInChildren<Animator>();

			return _animator;
		}
	}


	public void SetInteger(int value)      => animator?.SetInteger(integerPropertyName, value);
	public void SetBool(bool value)        => animator?.SetBool(boolPropertyName, value);
	public void SetBoolInverse(bool value) => animator?.SetBool(boolPropertyName, !value);
	public void SetBool(int value)         => animator?.SetBool(boolPropertyName, value.ToBool());
	public void SetBoolInverse(int value)  => animator?.SetBool(boolPropertyName, !value.ToBool());
	public void SetFloat(float value)      => animator?.SetFloat(floatPropertyName, value);
	public void SetTrigger()               => animator?.SetTrigger(triggerPropertyName);

	public void SetAnimationController(RuntimeAnimatorController animatorController) => animator.runtimeAnimatorController = animatorController;
}
