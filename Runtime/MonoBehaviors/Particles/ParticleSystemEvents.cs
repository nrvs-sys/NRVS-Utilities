using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class ParticleEvent : UnityEvent<Vector3, Quaternion> { }

public class ParticleSystemEvents : MonoBehaviour
{
    public ParticleEvent onBirth;

    private ParticleSystem particleSystem;
    private ParticleSystem.Particle[] particles;
    private float[] lastParticleLifetime;

    private void Start()
    {
        particleSystem = GetComponent<ParticleSystem>();
        int maxParticles = particleSystem.main.maxParticles;
        particles = new ParticleSystem.Particle[maxParticles];
        lastParticleLifetime = new float[maxParticles];
    }

    private void Update()
    {
        int particleCount = particleSystem.GetParticles(particles);

        for (int i = 0; i < particleCount; i++)
        {
            if (particles[i].remainingLifetime > lastParticleLifetime[i])
            {
                Vector3 position = particles[i].position;
                Quaternion rotation = Quaternion.Euler(particles[i].rotation3D);
                Vector3 worldPosition = transform.TransformPoint(particles[i].position);
                Quaternion worldRotation = transform.rotation * Quaternion.Euler(particles[i].rotation3D);
                onBirth.Invoke(worldPosition, worldRotation);
            }

            lastParticleLifetime[i] = particles[i].remainingLifetime;
        }
    }
}