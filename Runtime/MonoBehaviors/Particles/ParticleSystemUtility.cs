using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class ParticleSystemUtility : MonoBehaviour
{
	[Header("Settings")]
	public float emissionRateBase = 10;


	private ParticleSystem _particleSystem;
	new private ParticleSystem particleSystem
	{
		get
		{ 
			if (_particleSystem == null)
				_particleSystem = GetComponent<ParticleSystem>();

			return _particleSystem;
		}
	}

	public void SetEmissionRate(float emissionRate)
	{
		var emission = particleSystem.emission;

		emission.rateOverTime = emissionRate;
	}

	public void SetEmissionRateNormalized(float emissionRateNormalized) => SetEmissionRate(emissionRateBase * emissionRateNormalized);

	public void SetParticleSystemActive(bool active)
	{
		if (active)
			particleSystem.Play();
		else
			particleSystem.Stop();
	}

	public void SetCustomEmitterVelocity(Vector3 velocity)
	{
		var main = particleSystem.main;
		main.emitterVelocity = velocity; // flips mode to Custom internally
	}
}