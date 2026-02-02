using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhysicsUpdater : MonoBehaviour
{
	[Header("Settings")]
	public bool simulateInUpdate;
	public bool simulateInFixedUpdate;


	private void Update()
	{
		if (simulateInUpdate)
			Physics.Simulate(Time.deltaTime);
	}

	private void FixedUpdate()
	{
		if (simulateInFixedUpdate)
			Physics.Simulate(Time.fixedDeltaTime);
	}
}
