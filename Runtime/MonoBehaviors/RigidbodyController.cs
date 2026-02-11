using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RigidbodyController : MonoBehaviour
{
	public enum UseGravitySetting
	{
		Off,
		On,
		UseRigidbodySetting
	}

	List<Collider> ignoredColliders = new List<Collider>();

	[Header("Gravity Settings")]
	[SerializeField]
	UseGravitySetting initialGravitySetting = UseGravitySetting.UseRigidbodySetting;

	public float gravityScale = 1f;

	public bool useGravity { get; set; }

	public bool isPhysicsEnabled { get; private set; }

	public bool isCollidersEnabled { get; private set; }

	new Rigidbody rigidbody;
	Vector3 preDisabledVelocity;
	Vector3 preDisabledAngularVelocity;

	bool rigidbodyInitializedWithGravity;

	List<Collider> colliders = new List<Collider>();

	void Awake()
	{
		isPhysicsEnabled = true;
		isCollidersEnabled = true;

		rigidbody = GetComponent<Rigidbody>();

		AddColliders(GetComponentsInChildren<Collider>());

		// Gravity will be applied through this component
		rigidbodyInitializedWithGravity = rigidbody.useGravity;
		rigidbody.useGravity = false;

		switch (initialGravitySetting)
		{
			case UseGravitySetting.Off:
				useGravity = false;
				break;
			case UseGravitySetting.On:
				useGravity = true;
				break;
			case UseGravitySetting.UseRigidbodySetting:
				useGravity = rigidbodyInitializedWithGravity;
				break;
		}
	}

	void FixedUpdate()
	{
		if (rigidbody == null || rigidbody.isKinematic)
			return;

		if (!isPhysicsEnabled)
		{
			rigidbody.linearVelocity = Vector3.zero;
			rigidbody.angularVelocity = Vector3.zero;
			return;
		}
		else if (useGravity)
		{
			rigidbody.AddForce(Physics.gravity * gravityScale, ForceMode.Acceleration);
		}
	}

    /// <summary>
    /// Enables or disables physics on the rigidbody. When disabled, the velocity and angular velocity are stored and can be optionally retained when re-enabled.
    /// </summary>
    /// <param name="enabled"></param>
    /// <param name="retainVelocity"></param>
    public void SetPhysicsEnabled(bool enabled, bool retainVelocity)
	{
		SetCollidersEnabled(enabled);

		if (isPhysicsEnabled == enabled)
			return;

		if (!enabled)
		{
			preDisabledVelocity = rigidbody.linearVelocity;
			preDisabledAngularVelocity = rigidbody.angularVelocity;

		}

		isPhysicsEnabled = enabled;

		if (enabled)
		{
			if (retainVelocity)
			{
				rigidbody.linearVelocity = preDisabledVelocity;
				rigidbody.angularVelocity = preDisabledAngularVelocity;
			}
		}
	}

    /// <summary>
    /// Enables or disables physics on the rigidbody. When disabled, the velocity and angular velocity are stored and will be retained when re-enabled.
    /// </summary>
    /// <param name="enabled"></param>
    public void SetPhysicsEnabled(bool enabled) => SetPhysicsEnabled(enabled, true);

	public void SetCollidersEnabled(bool active)
	{
		foreach (Collider c in colliders)
			c.enabled = active;

		isCollidersEnabled = active;
	}

	public void AddColliders(Collider[] newColliders)
	{
		foreach (Collider c in newColliders)
		{
			if (!colliders.Contains(c) && !ignoredColliders.Contains(c))
			{
				colliders.Add(c);
				c.enabled = isCollidersEnabled;
			}
		}
	}

	public void RemoveColliders(Collider[] removedColliders)
	{
		foreach (Collider c in removedColliders)
		{
			if (colliders.Contains(c))
			{
				colliders.Remove(c);
				c.enabled = true;
			}
		}
	}
}
