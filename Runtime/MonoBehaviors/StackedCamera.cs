using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Linq;

[RequireComponent(typeof(Camera))]
public class StackedCamera : MonoBehaviour
{
	public int stackOrder = 0;

	private void Start()
	{
		// Add this camera to the main camera's stack
		var camera = GetComponent<Camera>();
		var mainCameraData = Camera.main.GetUniversalAdditionalCameraData();

		mainCameraData.cameraStack.Add(camera);

		// Sort the stack by stackOrder
		mainCameraData.cameraStack.Sort((cam1, cam2) =>
		{
			var stacked1 = cam1.GetComponent<StackedCamera>();
			var stacked2 = cam2.GetComponent<StackedCamera>();

			int order1 = stacked1 ? stacked1.stackOrder : 0;
			int order2 = stacked2 ? stacked2.stackOrder : 0;

			return order1.CompareTo(order2);
		});

	}
}