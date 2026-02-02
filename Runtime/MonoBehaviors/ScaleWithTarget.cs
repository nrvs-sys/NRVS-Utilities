using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScaleWithTarget : MonoBehaviour
{
	[Header("Settings")]
	[Tooltip("Offset for the target visual size as determined by its extents magnitude")]
	public float targetScaleMultiplier = 1f;


	private Transform _target;
	public Transform target
	{
		get => _target;
		set
		{
			_target = value;

			var scale = Vector3.one;

			if (_target != null && _target.gameObject.TryGetComponent(out VisualSizeUtility visualSizeUtility))
			{
				scale = Vector3.one * visualSizeUtility.magnitude * targetScaleMultiplier;
			}

			transform.localScale = scale;
		}
	}

	private void OnDisable()
	{
		// Reset scale for pooling
		transform.localScale = Vector3.one;
	}


	public void SetTarget(GameObject targetGameObject) => target = targetGameObject?.transform;
}