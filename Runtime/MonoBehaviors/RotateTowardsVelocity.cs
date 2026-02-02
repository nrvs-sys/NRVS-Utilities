using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateTowardsVelocity : MonoBehaviour
{
	[Header("Settings")]
	[Tooltip("Angular speed in radians per second")]
	public float rotationSpeed = 1f;


	private Vector3 lastPosition;


	private void Start()
	{
		lastPosition = transform.position;
	}

	private void Update()
	{
		if (transform.position != lastPosition)
		{
			var movementDirection = (transform.position - lastPosition).normalized;

			transform.forward = Vector3.RotateTowards(transform.forward, movementDirection, rotationSpeed * Time.deltaTime, 0f);

			lastPosition = transform.position;
		}
	}
}