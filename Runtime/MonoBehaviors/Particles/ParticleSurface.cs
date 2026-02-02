using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Manages GameObject contacts to create particles on impact and over distance
/// </summary>
public class ParticleSurface : MonoBehaviour
{
	[Header("Settings")]
	public LayerMask contactLayers;
	public float impactBaseSpeedMagnitude = 10f;
	public float impactBaseCountMagnitude = 10;
	public float rateOverDistance = 1f;

	[Header("Components")]
	public ParticleSystem particleSystem;


	private Dictionary<GameObject, ContactState> contacts = new Dictionary<GameObject, ContactState>();
	private List<GameObject> keysToRemove = new List<GameObject>();

	private class ContactState
	{
		public Vector3 lastPosition;
		public float distanceTraveled;
		public float colliderBoundsSize;
		public float lastImpactTime;
		public bool isContacting;

		public ContactState(Vector3 lastPosition, float distanceTraveled, float colliderBoundsSize, float lastImpactTime, bool isContacting)
		{
			this.lastPosition = lastPosition;
			this.distanceTraveled = distanceTraveled;
			this.colliderBoundsSize = colliderBoundsSize;
			this.lastImpactTime = lastImpactTime;
			this.isContacting = isContacting;
		}
	}

	private const float impactRetriggerThreshold = 0.3f;


	private void OnCollisionEnter(Collision collision)
	{
		if (contactLayers.Contains(collision.gameObject))
		{
			// Create a new entry if one doesn't exist, otherwise reset the existing one
			if (!contacts.ContainsKey(collision.gameObject))
			{
				var colliderBoundsSize = collision.collider.bounds.size.x;

				contacts.Add(collision.gameObject, new(collision.transform.position, 0f, colliderBoundsSize, 0f, true));
			}
			else
			{
				contacts[collision.gameObject].lastPosition = collision.transform.position;
				contacts[collision.gameObject].distanceTraveled = 0f;
				contacts[collision.gameObject].isContacting = true;
			}

			// Create impact particles if the GameObject hasn't created them recently
			bool isImpactReady = Time.time - contacts[collision.gameObject].lastImpactTime >= impactRetriggerThreshold;

			if (isImpactReady)
			{
				var impactMagnitude = collision.impulse.magnitude;
				var impactPosition = collision.contacts[0].point;
				var impactParticleSpeed = impactBaseSpeedMagnitude > 0 ? impactMagnitude / impactBaseSpeedMagnitude : 0;
				var impactParticleCount = impactBaseCountMagnitude > 0 ? (int)(impactMagnitude / impactBaseCountMagnitude) : 0;

				Emit(impactPosition, impactParticleSpeed, contacts[collision.gameObject].colliderBoundsSize, impactParticleCount);
			}

			// Reset the impact time regardless of impact particles being created because some objects can repeatedly enter and exit collision
			contacts[collision.gameObject].lastImpactTime = Time.time;
		}
	}

	private void OnCollisionExit(Collision collision)
	{
		// Manage a contact state instead of removing the entry so the contact state can persist between contacts
		if (contacts.ContainsKey(collision.gameObject))
		{
			contacts[collision.gameObject].isContacting = false;
		}
	}

	private void Update()
	{
		// Track the movement of contacting GameObject's to create particles over distance
		// Copy keys to a list so null entries can be removed
		foreach (var contact in contacts.Keys.ToList())
		{
			if (contact == null)
			{
				keysToRemove.Add(contact);
				continue;
			}

			if (!contacts[contact].isContacting)
				continue;


			var contactState = contacts[contact];
			var currentPosition = contact.transform.position;
			var delta = currentPosition - contactState.lastPosition;
			var distance = delta.magnitude;

			contactState.lastPosition = currentPosition;
			contactState.distanceTraveled += distance;			

			if (contactState.distanceTraveled > 1 / rateOverDistance)
			{
				var particleCount = Mathf.RoundToInt(contactState.distanceTraveled * rateOverDistance);

				Emit(currentPosition, 1f, contactState.colliderBoundsSize, particleCount);

				contactState.distanceTraveled = 0f;
			}

			contacts[contact] = contactState;
		}

		foreach (var key in keysToRemove)
			contacts.Remove(key);

		keysToRemove.Clear();
	}


	/// <summary>
	/// Emit particles at a world position
	/// </summary>
	/// <param name="position"></param>
	/// <param name="startSpeedMultiplier"></param>
	/// <param name="shapeScale"></param>
	/// <param name="count"></param>
	private void Emit(Vector3 position, float startSpeedMultiplier, float shapeScale, int count)
	{
		var main = particleSystem.main;
		var shape = particleSystem.shape;
		var emitParams = new ParticleSystem.EmitParams();

		emitParams.position = position;
		emitParams.applyShapeToPosition = true;

		main.startSpeedMultiplier = startSpeedMultiplier;
		shape.scale = Vector3.one * shapeScale;

		particleSystem.Emit(emitParams, count);
	}
}