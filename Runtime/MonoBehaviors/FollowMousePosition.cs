using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class FollowMousePosition : MonoBehaviour
{
    [Header("Settings")]
    public LayerMask targetLayerMask;
    public LayerMask blockingLayerMask;

    [Space(10)]
    public Key followKey;

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current[followKey].isPressed)
        {
            Vector3? position = Utilities.GetWorldMousePosition(targetLayerMask, blockingLayerMask);

            if (position.HasValue)
                transform.position = position.Value;
        }
    }
}
