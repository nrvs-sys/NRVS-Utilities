using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityAtoms.BaseAtoms;
using UnityEngine;

public class Hitscan : MonoBehaviour
{
	[Header("General Settings")]
	public bool runInUpdate = true;

	[Header("Hitscan Settings")]
	[SerializeField]
	private float hitscanRange = 1000f;

	[SerializeField, Tooltip("Bullet collision layer mask")]
	private SerializableLayerMaskReference hitMask;

	[SerializeField, Tooltip("Use RaycastAll and SphereCastAll methods and always perform aim assist. Used to hitscan multiple targets.")]
	private bool raycastAll;

	[Header("Aim Assist Settings")]

	[SerializeField, Tooltip("The radius of each aim assist spherecast (x), fired from the desired range (y), ending at the bullets `Aim Assist Range`")]
	private Vector2[] aimAssistRadiusAtRange = { };

	[Header("Events")]
	public ContactEvent onContact;


	private Vector3 hitscanPosition => transform.position;
	private Vector3 hitscanDirection => transform.forward;



	private void Update()
	{
		if (runInUpdate)
			FireHitscan();
	}

	private void OnDrawGizmosSelected()
	{
		// Raycast
		Gizmos.color = new Color(0, 1, 0, 1f);

		Gizmos.DrawLine(hitscanPosition, hitscanPosition + hitscanDirection * hitscanRange);

		// Sphere Cast
		Gizmos.color = new Color(1, 0, 0, 0.4f);

		if (aimAssistRadiusAtRange.Length > 0)
		{
			float range = hitscanRange;

			for (int i = 0; i < aimAssistRadiusAtRange.Length; i++)
			{
				float startY = aimAssistRadiusAtRange[i].y;
				float endY = i < aimAssistRadiusAtRange.Length - 1 ? aimAssistRadiusAtRange[i + 1].y : range;
				float dist = endY - startY;
				Vector3 startPos = hitscanPosition + hitscanDirection * startY;
				float sphereRadius = aimAssistRadiusAtRange[i].x;
				int sphereCount = Mathf.CeilToInt(dist / (sphereRadius * 2));

				for (int j = 0; j < sphereCount; j++)
				{
					Vector3 position = startPos + (hitscanDirection * sphereRadius * 2 * j);

					// Pulls the wire sphere back to Make sure it doesn't extend beyond the actual range
					{
						float maxRange = Vector3.Distance(hitscanPosition, position + (hitscanDirection * sphereRadius));

						if (maxRange > range)
						{
							float distanceOffset = maxRange - range;

							position -= hitscanDirection * distanceOffset;
						}
					}

					Gizmos.DrawWireSphere(position, sphereRadius);
				}
			}
		}
	}


	public void FireHitscan()
	{
		// Don't perform hitscans if the behavior isn't enabled
		if (!enabled)
			return;


		RaycastHit[] hits = PerformHitscan(hitscanPosition, hitscanDirection, hitscanRange, hitMask.Value.layerMask, aimAssistRadiusAtRange, raycastAll);


		// TODO - determine if this is needed when used with client prediction
		// Return Rollback colliders back to the correct position
		//gun.RollbackManager.Return();

		foreach (RaycastHit hitInfo in hits)
		{
			ContactInfo contactInfo = new ContactInfo()
			{
				point = hitInfo.point,
				normal = hitInfo.normal,
				velocity = hitscanDirection,
				contactedCollider = hitInfo.collider
			};

			onContact?.Invoke(contactInfo);
		}
	}

	public static RaycastHit[] PerformHitscan(Vector3 position, Vector3 direction, float range, LayerMask layerMask, Vector2[] aimAssistRadiusAtRange, bool raycastAll = false)
	{
		// Use a raycast to find collisions then handle the collision


		// Rollback colliders before checking for raycasts
		// TODO - determine if this is needed when used with client prediction
		// TODO - port over swarm 1 Rollback Queue Job for better perf
		// gun.RollbackManager.Rollback(spawnTick, RollbackManager.PhysicsType.ThreeDimensional);

		// TODO - Aim Assist should be moved into Gun's FireProjectile method.
		//		  A side-effect of doing this here means that remote clients will preform these extra raycasts/spherecasts, wasting perf and causing potential position wrong-ness


		RaycastHit[] hits;

		if (!raycastAll)
		{
			// Raycast for any hits
			bool hit = Physics.Raycast(position, direction, out RaycastHit hitInfo, range, layerMask);

			// if no hits were found, try firing with a bigger radius
			if (!hit && aimAssistRadiusAtRange.Length > 0)
			{
				for (int i = 0; !hit && i < aimAssistRadiusAtRange.Length; i++)
				{
					float startY = aimAssistRadiusAtRange[i].y;
					float endY = i < aimAssistRadiusAtRange.Length - 1 ? aimAssistRadiusAtRange[i + 1].y : range;
					float dist = endY - startY;
					Vector3 startPos = position + direction * startY;
					float sphereRadius = aimAssistRadiusAtRange[i].x;

					hit = Physics.SphereCast(startPos, sphereRadius, direction, out hitInfo, dist, layerMask);
				}
			}

			hits = hit ? new RaycastHit[1] { hitInfo } : new RaycastHit[0];
		}
		else
		{
			// Only perform a raycast if there are no aim assist settings
			// TODO: Do duplicate hits for the same collider need to be removed?
			// TODO: raycast for visibility/blocking layers
			if (aimAssistRadiusAtRange.Length > 0)
			{
				hits = new RaycastHit[0];

				for (int i = 0; i < aimAssistRadiusAtRange.Length; i++)
				{
					float startY = aimAssistRadiusAtRange[i].y;
					float endY = i < aimAssistRadiusAtRange.Length - 1 ? aimAssistRadiusAtRange[i + 1].y : range;
					float dist = endY - startY;
					Vector3 startPos = position + direction * startY;
					float sphereRadius = aimAssistRadiusAtRange[i].x;

					RaycastHit[] sphereCastHits = Physics.SphereCastAll(startPos, sphereRadius, direction, dist, layerMask);

					hits = hits.Concat(sphereCastHits).ToArray();
				}
			}
			else
			{
				hits = Physics.RaycastAll(position, direction, range, layerMask);
			}
		}

		return hits;
	}
}