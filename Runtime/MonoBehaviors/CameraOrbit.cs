//Adapted from: https://wiki.unity3d.com/index.php/MouseOrbitImproved
//License: Attribution-ShareAlike 3.0 Unported (CC BY-SA 3.0)
//https://creativecommons.org/licenses/by-sa/3.0/
//Link to demo: https://youtu.be/I_7PyyzziTY

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraOrbit : MonoBehaviour
{
    [Header("Components")]
    public Transform target;

    [Header("Settings")]

    public bool mouseInput = true;
    public bool preventOcclusion = false;

    [Space(10)]

    public float autoSpinSpeed = 0f;
    public float targetDistance = 5.0f;

    [Space(10)]

    public float mouseXSpeed = 120.0f;
    public float mouseYSpeed = 120.0f;
    public float ScrollSensitivity = 4f;

    [Space(10)]

    public float yMinLimit = -20f;
    public float yMaxLimit = 80f;
    
    [Space(10)]

    public float distanceMin = .5f;
    public float distanceMax = 15f;    

    float x = 0.0f;
    float y = 0.0f;

    //For smoothness
    float targetx = 0.0f;
    float targety = 0.0f;
    float distance = 5f;

    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        x = angles.y;
        y = angles.x;

        var rigidbody = GetComponent<Rigidbody>();

        // Make the rigid body not change rotation
        if (rigidbody != null)
        {
            rigidbody.freezeRotation = true;
        }
    }

    void LateUpdate()
    {
        if (target)
        {
            if (mouseInput && Mouse.current != null && Mouse.current.leftButton.isPressed)
            {
                Vector2 mouseDelta = Mouse.current.delta.ReadValue();
                targetx += mouseDelta.x * mouseXSpeed * distance * 0.02f * (5f / (distance + 2));
                targety -= mouseDelta.y * mouseYSpeed * 0.02f;
            }

            targetx += autoSpinSpeed * Time.deltaTime;

            targety = ClampAngle(targety, yMinLimit, yMaxLimit);

            x = Mathf.LerpAngle(x, targetx, 0.1f);
            y = Mathf.LerpAngle(y, targety, 1f);

            Quaternion rotation = Quaternion.Euler(y, x, 0);

            if (mouseInput && Mouse.current != null)
            {
                float scrollValue = Mouse.current.scroll.ReadValue().y;
                targetDistance = Mathf.Clamp(targetDistance - (scrollValue * ScrollSensitivity), distanceMin, distanceMax);
            }

            distance = Mathf.Lerp(distance, targetDistance, 0.1f); //Smooth

            RaycastHit hit;
            if (preventOcclusion && Physics.Linecast(target.position, transform.position, out hit))
            {
                targetDistance -= hit.distance;
            }

            Vector3 negDistance = new Vector3(0.0f, 0.0f, -distance);
            Vector3 position = rotation * negDistance + target.position;

            transform.SetPositionAndRotation(position, rotation);
        }
    }

    public static float ClampAngle(float angle, float min, float max)
    {
        if (angle < -360F)
            angle += 360F;
        if (angle > 360F)
            angle -= 360F;
        return Mathf.Clamp(angle, min, max);
    }
}