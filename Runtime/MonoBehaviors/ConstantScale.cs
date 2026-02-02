using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConstantScale : MonoBehaviour
{
    [Header("Scale Settings")]
    public float scaleFactor = .005f;
    public float minScale = 0f;
    public float maxScale = float.MaxValue;

    [Header("Facing Settings")]
    public bool faceCamera = true;

    void Update()
    {
        var camera = Camera.main;

        if (camera == null)
            return;

        var distance = (camera.transform.position - transform.position).magnitude;
        var size = distance * scaleFactor * camera.fieldOfView;

        size = Mathf.Clamp(size, minScale, maxScale);

        transform.localScale = Vector3.one * size;

        if (faceCamera)
            transform.forward = transform.position - camera.transform.position;
    }
}