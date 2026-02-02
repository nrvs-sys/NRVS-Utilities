using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class RaycastUtility : MonoBehaviour
{
	[Header("Settings")]
	public LayerMask layerMask;
	public float maxDistance = 100f;
	public bool fixedReticleScale;

	[Header("Components")]
	public GameObject reticle;
	public GameObject laser;

	[Header("Events")]
	public UnityEvent<Vector3> onSetEnd;


	private const float reticleScale = 0.005f;


	private void Update()
	{
		Vector3 start = transform.position;
		Vector3 end = transform.position + transform.forward * maxDistance;
		
		if (Physics.Raycast(new Ray(start, transform.forward), out RaycastHit hitInfo, maxDistance, layerMask))
		{
			end = hitInfo.point;
		}

		SetReticlePosition(end);
		SetLaserStartEnd(start, end);

		onSetEnd?.Invoke(end);
	}


	public void SetLaserStartEnd(Vector3 start, Vector3 end)
	{
		if (laser == null)
			return;

		laser.transform.position = start;

		Vector3 direction = end - start;

		laser.transform.rotation = Quaternion.LookRotation(direction.magnitude > 0 ? direction : transform.forward);
		laser.transform.localScale = new Vector3(1f, 1f, direction.magnitude);
	}

	public void SetReticlePosition(Vector3 position)
	{
		if (reticle == null || Camera.main == null)
			return;

		Transform cameraTransform = Camera.main.transform;
		float distanceFromCamera = Vector3.Distance(cameraTransform.position, position);

		reticle.transform.position = position;

		if (fixedReticleScale)
			reticle.transform.localScale = Vector3.one * reticleScale * distanceFromCamera;
	}
}