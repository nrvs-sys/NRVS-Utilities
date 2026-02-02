using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class CoWorker : Singleton<CoWorker>
{
    protected override void OnSingletonInitialized() { }

    public static Coroutine Work(IEnumerator task)
    {
        if (!Application.isPlaying)
        {
            Debug.LogError("Can not run coroutine outside of play mode.");
            return null;
        }

        var instance = Instance;

        if (!instance)
        {
            // Create a new worker instance if one hasnt been found
            instance = new GameObject("Coroutine Worker").AddComponent<CoWorker>();
            DontDestroyOnLoad(instance.gameObject);
        }

        Coroutine coroutine = instance.StartCoroutine(task);
        return coroutine;
    }

    public static void Stop(Coroutine coroutine)
    {
        if (!Application.isPlaying)
        {
            Debug.LogError("Can not stop coroutine outside of play mode.");
            return;
        }

        var instance = Instance;

        if (!instance)
        {
            // Create a new worker instance if one hasnt been found
            instance = new GameObject("Coroutine Worker").AddComponent<CoWorker>();
            DontDestroyOnLoad(instance.gameObject);
        }

        instance.StopCoroutine(coroutine);
    }

    /// <summary>
    /// A timer coroutine with callbacks for progress and completion
    /// </summary>
    /// <param name="duration">duration of the timer</param>
    /// <param name="onProgress">current progress, normalized</param>
    /// <param name="onComplete">called when the timer finishes</param>
    /// <returns></returns>
    public static IEnumerator DoOverTime(float duration, Action<float> onProgress, Action onComplete)
    {
        float startTime = Time.time;
        float elapsed;

        while ((elapsed = Time.time - startTime) < duration)
        {
            onProgress?.Invoke(Mathf.Clamp01(elapsed / duration));
            yield return null;
        }

        onComplete?.Invoke();
    }
}