using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class LineRendererUtility : MonoBehaviour
{
	[Header("Settings")]
	public string lineLengthMaterialPropertyName = "_Line_Length";

	[Header("Events")]
	public UnityEvent<float> onLineLengthUpdate;


	private LineRenderer lineRenderer;


	private void Awake()
	{
		lineRenderer = GetComponent<LineRenderer>();
	}

	private void Update()
	{
		if (lineRenderer != null)
		{
			float lineLength = lineRenderer.GetLineLength();

			onLineLengthUpdate?.Invoke(lineLength);
		}
	}

	public void SetLineLengthMaterialProperty(float lineLength)
	{
		if (lineRenderer != null)
		{
			lineRenderer.material.SetFloat(lineLengthMaterialPropertyName, lineLength);
		}
	}
}