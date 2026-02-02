using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ContactUtility : MonoBehaviour
{
	[Header("Settings")]
	public LayerMask layerMask;

	public ContactVelocityMode contactVelocityMode;
	public enum ContactVelocityMode
	{
		ContactImpulse,
		PreviousVelocity,
        ContactedRigidbodyVelocity,
    }

	[Tooltip("Inverts the normal and velocity of the contact. Useful for stationary environment features, like a bounce pad.")]
	public bool invertContact;

	public bool onlyUseFirstContact = true;

	[Tooltip("Seconds between successive onContactStay callbacks while the collision persists.")]
	[Min(0.01f)]
	public float contactStayInterval = 0.10f;

	[Header("Events")]
	public ContactEvent onContact;
	public ContactEvent onContactStay;

	new private Rigidbody rigidbody;
	private Vector3 previousVelocity;
	float stayTimer;
	bool fireStayThisStep;


	private void Awake()
	{
		rigidbody = GetComponent<Rigidbody>();
	}


	// This is here to expose the enabled toggle in the inspector
	private void Start() { }

	private void FixedUpdate()
	{
		fireStayThisStep = false;

		if (rigidbody != null)
			previousVelocity = rigidbody.linearVelocity;

		stayTimer -= Time.fixedDeltaTime;
		if (stayTimer <= 0f)
		{
			fireStayThisStep = true;
			stayTimer += contactStayInterval;
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (!enabled || !layerMask.Contains(collision.gameObject))
			return;

		FireContactEvent(collision, onContact);
	}

	private void OnCollisionStay(Collision collision)
	{
		if (!fireStayThisStep)
			return;

		if (!enabled || !layerMask.Contains(collision.gameObject)) 
			return;

		FireContactEvent(collision, onContactStay);
	}

	void FireContactEvent(Collision col, ContactEvent evt)
	{
		int count = onlyUseFirstContact ? 1 : col.contactCount;

		for (int i = 0; i < count; ++i)
		{
			var contact = col.GetContact(i);
			var velocity = GetContactVelocity(contact);
			if (invertContact) velocity = -velocity;

			ContactInfo info = ContactInfo.FromContactPointWithVelocity(contact, velocity, gameObject);
			if (invertContact) info.normal = -info.normal;

			evt?.Invoke(info);
		}
	}

	private Vector3 GetContactVelocity(ContactPoint contactPoint)
	{
		switch (contactVelocityMode)
		{
			case ContactVelocityMode.ContactImpulse:
				return contactPoint.impulse;
			case ContactVelocityMode.PreviousVelocity:
				return previousVelocity;
            case ContactVelocityMode.ContactedRigidbodyVelocity:
                return contactPoint.otherCollider.attachedRigidbody?.linearVelocity ?? Vector3.zero;
            default:
				return contactPoint.impulse;
		}
	}	
}