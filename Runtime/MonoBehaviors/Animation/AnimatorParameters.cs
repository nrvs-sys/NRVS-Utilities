using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AnimatorParameters : MonoBehaviour
{
	[Header("Events")]
	public List<ParameterEvent> parameterEvents;
	public List<UnityEvent> animationEvents;


	[Serializable]
	public class ParameterEvent
	{
		public string parameterName;
		public UnityEvent<float> parameterEvent;
	}


	private Animator animator;


	private void Awake()
	{
		animator = GetComponent<Animator>();
	}

	private void Update()
	{
		foreach (ParameterEvent parameterEvent in parameterEvents)
		{
			var parameterValue = animator.GetFloat(parameterEvent.parameterName);

			parameterEvent.parameterEvent.Invoke(parameterValue);
		}
	}


	public void TriggerEvent(int index) => animationEvents[index].Invoke();
}