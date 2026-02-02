using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(ParticleSystem))]
public class ParticleMeshEmitterUtility : MonoBehaviour
{
    [Header("Mesh Emission Settings")]
    [Tooltip("If true, automatically emit particles when the ParticleSystem is playing")]
    public bool autoEmit = true;

    private ParticleSystem ps;
    // Accumulator for continuous emission (based on rate over time).
    private float continuousAccumulator = 0f;
    // Record when we started emitting to check burst timings.
    private float emitterStartTime = 0f;
    // Track which bursts have been triggered.
    private bool[] burstsTriggered;
    // Track the previous ParticleSystem time to reset bursts when the system loops.
    private float previousSystemTime = 0f;

    private void Awake()
    {
        ps = GetComponent<ParticleSystem>();
        emitterStartTime = Application.isPlaying ? Time.time : 0f;
        SetupBurstTracking();
        previousSystemTime = ps.time;
    }

    /// <summary>
    /// Prepares a boolean array to track bursts, based on the emission module's burst count.
    /// </summary>
    private void SetupBurstTracking()
    {
        ParticleSystem.EmissionModule em = ps.emission;
        int burstCount = em.burstCount;
        burstsTriggered = new bool[burstCount];
        for (int i = 0; i < burstCount; i++)
        {
            burstsTriggered[i] = false;
        }
    }

    private void Update()
    {
        if (!autoEmit || ps == null || !ps.isPlaying)
            return;

        // Check if the particle system has looped or restarted.
        if (ps.time < previousSystemTime)
        {
            emitterStartTime = Time.time;
            continuousAccumulator = 0f;
            SetupBurstTracking();
        }
        previousSystemTime = ps.time;

        ParticleSystem.EmissionModule em = ps.emission;
        if (burstsTriggered == null || burstsTriggered.Length != em.burstCount)
        {
            SetupBurstTracking();
        }

        // Determine delta time (using a fallback in editor mode).
        float delta = Application.isPlaying ? Time.deltaTime : 0.02f;

        // --- Continuous emission ---
        float rate = em.rateOverTime.constant; // Assumes a constant rate.
        continuousAccumulator += rate * delta;
        int continuousParticlesToEmit = Mathf.FloorToInt(continuousAccumulator);
        if (continuousParticlesToEmit > 0)
        {
            EmitRandomly(continuousParticlesToEmit);
            continuousAccumulator -= continuousParticlesToEmit;
        }

        // --- Burst emission ---
        for (int i = 0; i < em.burstCount; i++)
        {
            ParticleSystem.Burst burst = em.GetBurst(i);
            // Check if this burst hasn't been triggered yet and its scheduled time has passed.
            if (!burstsTriggered[i] && (Time.time - emitterStartTime) >= burst.time)
            {
                int countToEmit = (int)burst.count.constant;
                EmitRandomly(countToEmit);
                burstsTriggered[i] = true;
            }
        }
    }

    /// <summary>
    /// Chooses random vertex positions from the emitter mesh and emits the specified number of particles.
    /// </summary>
    /// <param name="numParticles">Total number of particles to emit this cycle.</param>
    public void EmitRandomly(int numParticles)
    {
        var shape = ps.shape;
        var emitterMesh = shape.mesh;

        if (emitterMesh == null)
            return;

        Vector3[] vertices = emitterMesh.vertices;
        int vCount = vertices.Length;
        if (vCount == 0)
            return;

        for (int i = 0; i < numParticles; i++)
        {
            int idx = Random.Range(0, vCount);
            // Respect the simulation space setting: if local, use raw vertices; otherwise, transform.
            Vector3 pos = ps.simulationSpace == ParticleSystemSimulationSpace.Local
                ? vertices[idx]
                : transform.TransformPoint(vertices[idx]);
            ParticleSystem.EmitParams ep = new ParticleSystem.EmitParams();
            ep.position = pos;
            ps.Emit(ep, 1);
        }
    }
}