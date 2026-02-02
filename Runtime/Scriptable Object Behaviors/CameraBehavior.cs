using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Camera Behavior_ New", menuName = "Behaviors/Camera Behavior")]
public class CameraBehavior : ScriptableObject
{
	public void SetMainCameraFarClip(float value)
	{
		if (Camera.main != null)
			Camera.main.farClipPlane = value;
	}
}