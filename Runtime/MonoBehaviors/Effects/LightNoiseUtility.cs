using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightNoiseUtility : MonoBehaviour
{
    public float amplitude = 1f;
    public float speed = 1f;

    private Light lightComponent;
    private float initialIntensity;
    private float elapsedTime;

    void Start()
    {
        lightComponent = GetComponent<Light>();
        if (lightComponent != null)
        {
            initialIntensity = lightComponent.intensity;
        }
        else
        {
            Debug.LogWarning("No Light component found. LightNoiseUtility will be disabled.");
            enabled = false;
        }
    }

    void Update()
    {
        elapsedTime += Time.deltaTime * speed;
        float noise = Mathf.PerlinNoise(elapsedTime, 0f) * amplitude;
        lightComponent.intensity = initialIntensity * (1f - noise);
    }
}