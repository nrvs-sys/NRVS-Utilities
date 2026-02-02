using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Works with <see cref="EnvironmentColliderRegistry" to ignore collisions on this collider with the environment
/// </summary>
[RequireComponent(typeof(Collider))]
[DisallowMultipleComponent]
public class IgnoreEnvironmentCollisionsUtility : MonoBehaviour
{
	private void Awake()
	{
		var self = GetComponent<Collider>();
		IReadOnlyList<Collider> env = EnvironmentColliderRegistry.Colliders;

		if (env == null)
		{
			Debug.LogWarning($"No {nameof(EnvironmentColliderRegistry)} in scene \"{gameObject.scene.name}\" — environment collisions will NOT be ignored", this);
			return;
		}

		for (int i = 0; i < env.Count; i++)
		{
			Collider col = env[i];
			if (col) Physics.IgnoreCollision(self, col, true);
		}
	}
}