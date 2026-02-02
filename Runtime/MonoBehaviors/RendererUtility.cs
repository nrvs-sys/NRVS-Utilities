using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RendererUtility : MonoBehaviour
{
	public void SetChildRenderersEnabled() => SetChildRenderers(true);
	public void SetChildRenderersDisabled() => SetChildRenderers(false);
	public void SetChildRenderers(bool enabled)
	{
		foreach (var renderer in gameObject.GetComponentsInChildren<Renderer>())
		{
			renderer.enabled = enabled;
		}
	}
	public void SetChildRenderersInverse(bool enabled) => SetChildRenderers(!enabled);
}