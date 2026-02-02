using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class LerpUtility : MonoBehaviour
{
	[Header("Settings")]
	public float lerpMin = 0f;
	public float lerpMax = 1f;

	[Header("Events")]
	public UnityEvent<float> onLerpSet;


	private float _lerpValue;
	public float lerpValue
	{
		get => _lerpValue;
		set
		{
			_lerpValue = value;

			onLerpSet?.Invoke(_lerpValue);
		}
	}


	public void SetLerp(float valueNormalized) => lerpValue = Mathf.Lerp(lerpMin, lerpMax, valueNormalized);
}