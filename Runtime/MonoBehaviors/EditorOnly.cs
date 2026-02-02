using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Disables the game object unless running in the editor
/// </summary>
public class EditorOnly : MonoBehaviour
{
	private void OnEnable()
	{
#if !UNITY_EDITOR
		gameObject.SetActive(false);
#endif
    }
}