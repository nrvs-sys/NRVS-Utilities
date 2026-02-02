using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleSystemGroupUtility : MonoBehaviour
{
    private ParticleSystem[] particleSystems;

    void Awake()
    {
        particleSystems = GetComponentsInChildren<ParticleSystem>(true);
    }

    public void StopAllParticles()
    {
        foreach (ParticleSystem ps in particleSystems)
        {
            if (ps.isPlaying)
            {
                ps.Stop();
            }
        }
    }
}