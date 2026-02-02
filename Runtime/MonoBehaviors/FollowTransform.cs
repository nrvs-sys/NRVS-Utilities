using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowTransform : MonoBehaviour
{
	[Header("Settings")]
	public Transform target;

	[Space(10)]

	public bool manualUpdate = false;
	public bool smoothFollow = false;

	[Space(10)]
	public bool followPosition = true;
	public bool followRotation = true;

	[Space(10)]

	public Vector3 positionOffset;
	public Vector3 rotationOffset;

	[Space(10)]

	public float positionLerpSpeed = 10f;
	public float rotationLerpSpeed = 10f;


	private void LateUpdate()
	{
		if (!manualUpdate)
			Follow();
	}

	public void Follow() => Follow(target);

	public void Follow(Transform target)
	{
		if (target == null)
			return;

		if (smoothFollow)
		{
			if (followPosition)
			{
				Vector3 targetPosition = target.TransformPoint(positionOffset);
				transform.position = Vector3.Lerp(transform.position, targetPosition, positionLerpSpeed * Time.deltaTime);
			}

			if (followRotation)
			{
				Quaternion targetRotation = target.rotation * Quaternion.Euler(rotationOffset);
				transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationLerpSpeed * Time.deltaTime);
			}
		}
		else
		{
			if (followPosition)
				transform.position = target.TransformPoint(positionOffset);

			if (followRotation)
				transform.rotation = target.rotation * Quaternion.Euler(rotationOffset);
		}
    }
}