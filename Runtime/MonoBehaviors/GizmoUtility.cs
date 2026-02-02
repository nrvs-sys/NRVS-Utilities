using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GizmoUtility : MonoBehaviour
{
	[Header("Settings")]
	public Color color = new Color(1,1,1, 0.1f);
	public Color selectedColor = Color.white;
	
	[Space(10)]
	public bool drawSphere;
	public bool drawCube;

	[Space(10)]
	public float scale = 1f;


	private void OnDrawGizmos()
	{
		Gizmos.color = color;

		if (drawSphere)
			Gizmos.DrawWireSphere(transform.position, transform.localScale.y * scale);

		if (drawCube)
			Gizmos.DrawWireCube(transform.position, transform.localScale * scale);
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = selectedColor;

		if (drawSphere)
			Gizmos.DrawWireSphere(transform.position, transform.localScale.y * scale);

		if (drawCube)
			Gizmos.DrawWireCube(transform.position, transform.localScale * scale);
	}
}