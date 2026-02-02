using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Emits the current velocity of the attached Rigidbody every FixedUpdate.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class VelocityUtility : MonoBehaviour
{
    // serializable UnityEvent<Vector3> so you can hook it up in the Inspector
    [System.Serializable]
    public class Vector3Event : UnityEvent<Vector3> { }

    [Tooltip("Invoked each FixedUpdate with the Rigidbody's velocity (m/s).")]
    public Vector3Event onVelocityUpdated = new Vector3Event();

    private Rigidbody _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (_rb)
            onVelocityUpdated?.Invoke(_rb.linearVelocity);
    }
}