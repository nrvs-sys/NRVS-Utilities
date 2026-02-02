using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateTowards : MonoBehaviour
{
	[Header("Settings")]
	[Tooltip("Angular speed in radians per second")]
	public float rotationSpeed = 1f;


	public Transform target
	{
		get;
		set;
	}

	public GameObject targetObject
	{
		get => target?.gameObject;
		set => target = value?.transform;
	}


	private void Update()
	{
		if (target != null)
		{
			Vector3 targetDirection = target.transform.position - transform.position;
			Vector3 goalDirection = Vector3.RotateTowards(transform.forward, targetDirection, rotationSpeed * Time.deltaTime, 0f);

			transform.rotation = Quaternion.LookRotation(goalDirection);
		}
	}
}