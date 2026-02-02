using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

/// <summary>holds every collider on the specified “environment” layers. Place ONE of these in every scene that needs “ignore world” hit-boxes</summary>
[ExecuteAlways]
public class EnvironmentColliderRegistry : Singleton<EnvironmentColliderRegistry>
{
	[Header("Settings")]
	[SerializeField] private LayerMask environmentMask = ~0;

	[SerializeField, HideInInspector] private List<Collider> colliders = new();

	public static IReadOnlyList<Collider> Colliders => Instance?.colliders;

	
	#region life-cycle

	protected override void OnSingletonInitialized()
	{
#if UNITY_EDITOR
		if (!Application.isPlaying)
			RebuildNow();
#endif
	}

#if UNITY_EDITOR
	void OnEnable() => EditorSceneManager.sceneSaving += OnSceneSaving;
	void OnDisable() => EditorSceneManager.sceneSaving -= OnSceneSaving;
#endif

	#endregion

	
	#region build + editor hooks

#if UNITY_EDITOR
	void OnValidate()
	{
		if (!Application.isPlaying)
			RebuildNow();
	}

	// rebuild right before the scene gets written to disk
	void OnSceneSaving(UnityEngine.SceneManagement.Scene scene, string path) => RebuildNow(markSceneDirty: false);
#endif

	/// <summary>clears &amp; repopulates the list. runs in editor only.</summary>
	[ContextMenu("Rebuild Registry")]
	private void RebuildNow(bool markSceneDirty = true)
	{
#if UNITY_EDITOR
		colliders.Clear();
		
		foreach (var col in FindObjectsByType<Collider>(FindObjectsInactive.Include, FindObjectsSortMode.None))
		{
			if (environmentMask.Contains(col.gameObject))
				colliders.Add(col);
		}

		if (markSceneDirty)
			EditorUtility.SetDirty(this);    // mark scene dirty so the list persists
#endif
	}

	#endregion
}