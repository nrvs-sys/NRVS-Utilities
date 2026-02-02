using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MaintainStartRotation : MonoBehaviour
{
    private Quaternion startRotation;

    void Start()
    {
        startRotation = transform.rotation;    
    }

    void FixedUpdate()
    {
        transform.rotation = startRotation;
    }
}
