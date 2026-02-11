using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class WaveUtility : MonoBehaviour
{
    [Serializable]
    public class WaveDefinition
    {
        [Serializable]
        public struct WaveRepeatDefinition
        {
            [Min(-1), Tooltip("The index of the wave to repeat from. -1 will have the wave repeat itself.")]
            public int repeatDestinationWaveIndex;
            [Min(-1), Tooltip("The number of times to repeat the wave. -1 will have the wave repeat indefinitely")]
            public int repeatCount;
        }

        [Header("Wave Settings")]
        public float waveDuration = 60f;

        public WaveRepeatDefinition[] waveRepeats;

        [Header("Wave Events")]

        public UnityEvent onWaveStart;
        public UnityEvent onWaveEnd;
    }

    struct WaveState
    {
        public float elapsedTime;
        public int currentRepeatIndex;
        public int currentRepeatCount;
    }

    public bool updateWaveStates = false;

    [SerializeField, Tooltip("If true, the waves will loop continuously. If false, the waves will end after the final wave finishes any repeats")]
    bool loopWaves = false;

    UnityEvent onAllWavesComplete;

    [SerializeField]
    WaveDefinition[] waves;

    WaveState currentWaveState;
    // Stack to hold previous wave states for nested repeats
    List<WaveState> waveStateStack = new();
    // Stack to hold return indices when a repeat jumps back
    List<int> waveReturnIndexStack = new();
    int currentWaveIndex = -1;

    void Start()
    {
        if (updateWaveStates)
        {
            StartWaves();
        }
    }

    void Update()
    {
        if (updateWaveStates)
        {
            UpdateWaveState(Time.deltaTime);
        }
    }

    void UpdateWaveState(float deltaTime)
    {
        if (currentWaveIndex < 0 || currentWaveIndex >= waves.Length)
            return;

        WaveDefinition currentWave = waves[currentWaveIndex];
        currentWaveState.elapsedTime += deltaTime;

        // If the current wave has repeats, they are evaluated when the wave ends
        if (currentWaveState.elapsedTime >= currentWave.waveDuration)
        {
            EndCurrentWave();

            // Try to apply a repeat rule for this wave. If applied, we jump and start the destination wave.
            if (TryHandleRepeat(currentWave))
            {
                Debug.Log($"Wave Utility - Repeating Wave {currentWaveIndex}");
                return;
            }

            // If no repeat applied, but we are inside a nested repeat, resume the caller's flow.
            if (waveReturnIndexStack.Count > 0 && waveStateStack.Count > 0)
            {
                var returnIndex = waveReturnIndexStack[waveReturnIndexStack.Count - 1];
                waveReturnIndexStack.RemoveAt(waveReturnIndexStack.Count - 1);

                // We discard the caller's stored state because we are starting a fresh wave at the return index.
                waveStateStack.RemoveAt(waveStateStack.Count - 1);

                // If not looping and the return index is past the last wave, stop.
                if (!loopWaves && returnIndex >= waves.Length)
                {
                    Debug.Log("Wave Utility - Completed final wave (no loop). Stopping.");
                    StopWaves();
                    onAllWavesComplete?.Invoke();
                    return;
                }

                currentWaveIndex = NormalizeWaveIndex(returnIndex);
                currentWaveState = new WaveState();
                Debug.Log($"Wave Utility - Returning to Wave {currentWaveIndex}");
                waves[currentWaveIndex].onWaveStart?.Invoke();
                return;
            }

            // Otherwise continue to the next wave in sequence.
            StartNextWave();
        }
    }

    // Attempts to apply a repeat rule for the given wave. Returns true if a repeat jump was made.
    bool TryHandleRepeat(WaveDefinition wave)
    {
        var repeats = wave.waveRepeats;
        if (repeats == null || repeats.Length == 0)
            return false;

        // Advance through repeat rules until one applies, or none do.
        while (currentWaveState.currentRepeatIndex >= 0 && currentWaveState.currentRepeatIndex < repeats.Length)
        {
            var rule = repeats[currentWaveState.currentRepeatIndex];

            // Destination: -1 means repeat the current wave.
            int destination = rule.repeatDestinationWaveIndex == -1
                ? currentWaveIndex
                : rule.repeatDestinationWaveIndex;

            // Only allow repeat to current or previous indices (clamp to current max).
            if (destination > currentWaveIndex)
            {
                destination = currentWaveIndex; // enforce "current or previous index" constraint
            }
            destination = NormalizeWaveIndex(destination);

            bool infinite = rule.repeatCount == -1;
            bool canRepeat = infinite || (currentWaveState.currentRepeatCount < rule.repeatCount);

            if (canRepeat)
            {
                // We are about to jump back. Push the caller context to stacks to allow nested repeats.
                // Return to the wave right after the current one when this repeat chain is done.
                int returnIndex = currentWaveIndex + 1;
                waveReturnIndexStack.Add(returnIndex);
                waveStateStack.Add(currentWaveState);

                // Consume one repeat (for finite counts). Infinite repeats keep currentRepeatCount growing, but it doesn't cap.
                if (!infinite)
                {
                    currentWaveState.currentRepeatCount++;
                }

                // Perform the jump.
                currentWaveIndex = destination;
                currentWaveState = new WaveState(); // reset timing and repeat tracking for the destination wave
                waves[currentWaveIndex].onWaveStart?.Invoke();
                return true;
            }
            else
            {
                // Move to next repeat rule for this wave; reset counter for the next rule.
                currentWaveState.currentRepeatIndex++;
                currentWaveState.currentRepeatCount = 0;
            }
        }

        // No repeat rule applied.
        return false;
    }

    int NormalizeWaveIndex(int index)
    {
        if (waves == null || waves.Length == 0) return 0;
        if (index < 0) index = 0;
        if (index >= waves.Length)
        {
            // If looping, wrap; if not looping, keep index as-is so caller can decide to stop.
            return loopWaves ? (index % waves.Length) : index;
        }
        return index;
    }

    void EndCurrentWave()
    {
        if (currentWaveIndex < 0 || currentWaveIndex >= waves.Length)
            return;

        Debug.Log($"Wave Utility - Ending Wave {currentWaveIndex}");

        waves[currentWaveIndex].onWaveEnd?.Invoke();
    }

    void StartNextWave()
    {
        if (waves == null || waves.Length == 0)
            return;

        int nextIndex = currentWaveIndex + 1;

        // If we are not looping and the next index exceeds the last wave, stop.
        if (!loopWaves && nextIndex >= waves.Length)
        {
            Debug.Log("Wave Utility - Completed final wave (no loop). Stopping.");
            StopWaves();
            return;
        }

        currentWaveIndex = NormalizeWaveIndex(nextIndex);
        currentWaveState = new WaveState();

        Debug.Log($"Wave Utility - Starting Wave {currentWaveIndex}");

        waves[currentWaveIndex].onWaveStart?.Invoke();
    }

    public void StartWaves()
    {
        StartWavesAt(0);
    }

    public void PauseWaves()
    {
        updateWaveStates = false;
    }

    public void UnpauseWaves()
    {
        updateWaveStates = true;
    }

    public void StopWaves()
    {
        updateWaveStates = false;
        // EndCurrentWave only if we were on a valid wave
        if (currentWaveIndex >= 0 && currentWaveIndex < waves.Length)
        {
            EndCurrentWave();
        }
        currentWaveIndex = -1;
        waveStateStack.Clear();
        waveReturnIndexStack.Clear();
    }

    public void StartWavesAt(int index)
    {
        if (waves == null || waves.Length == 0)
            return;

        // If not looping and index is out of range, clamp to last valid index.
        if (!loopWaves && index >= waves.Length)
        {
            index = waves.Length - 1;
        }

        currentWaveIndex = NormalizeWaveIndex(index);
        currentWaveState = new WaveState();
        waveStateStack.Clear();
        waveReturnIndexStack.Clear();
        waves[currentWaveIndex].onWaveStart?.Invoke();
        updateWaveStates = true;
    }
}
