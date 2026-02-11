using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This class allows the gameobject to get pushed around, like a spring joint, but without the need for a rigidbody.
/// The spring is updated every FixedUpdate, and is interpolated visually during the LateUpdate function (between the current step and the previous).
/// </summary>
public class SpringController : MonoBehaviour
{
    [SerializeField]
    private float positionStiffness = 0.1f; // Spring stiffness for position
    [SerializeField]
    private float positionDamping = 0.1f;   // Damping factor for position
    [SerializeField]
    private float rotationStiffness = 0.1f; // Spring stiffness for rotation
    [SerializeField]
    private float rotationDamping = 0.1f;   // Damping factor for rotation

    [Space(10)]

    [SerializeField]
    private float velocityScale = 1.0f;     // Scale factor for velocity
    [SerializeField]
    private bool useLocalSpace = true;      // Flag to determine if local space should be used

    [Space(10)]

    [SerializeField]
    private Vector3 maxPosition = new Vector3(10f, 10f, 10f); // Maximum position constraint
    [SerializeField]
    private float maxRotation = 360f; // Maximum rotation constraint (0-360 degrees)
    [SerializeField]
    private Vector3 maxPositionVelocity = new Vector3(10f, 10f, 10f); // Maximum position velocity constraint
    [SerializeField]
    private float maxAngularVelocity = 360f; // Maximum angular velocity constraint (degrees per second)

    public bool allowForces = true;

    private Vector3 targetPosition;
    private Quaternion targetRotation;
    private Vector3 positionVelocity;
    private Vector3 angularVelocity;
    private Vector3 previousPosition;
    private Vector3 currentPosition;
    private Quaternion previousRotation;
    private Quaternion currentRotation;

    private float fixedTimeSinceLastUpdate;

    Transform t;

    void Awake()
    {
        t = transform;
    }

    void Start()
    {
        if (useLocalSpace)
        {
            currentPosition = t.localPosition;
            currentRotation = t.localRotation;
        }
        else
        {
            currentPosition = t.position;
            currentRotation = t.rotation;
        }

        targetPosition = previousPosition = currentPosition;
        targetRotation = previousRotation = currentRotation;
    }

    void FixedUpdate()
    {
        var dt = Time.fixedDeltaTime;

        // Update position
        Vector3 positionDisplacement = targetPosition - currentPosition;
        Vector3 positionSpringForce = positionStiffness * positionDisplacement;
        Vector3 positionDampingForce = positionDamping * positionVelocity;
        positionVelocity += (positionSpringForce - positionDampingForce) * dt;

        // Clamp position velocity
        positionVelocity = Vector3.Min(positionVelocity, maxPositionVelocity);
        positionVelocity = Vector3.Max(positionVelocity, -maxPositionVelocity);

        previousPosition = currentPosition;
        currentPosition += positionVelocity * dt;

        // Apply position constraints
        currentPosition = Vector3.Min(currentPosition, maxPosition);
        currentPosition = Vector3.Max(currentPosition, -maxPosition);

        // Update rotation
        Quaternion rotationDisplacement = targetRotation * Quaternion.Inverse(currentRotation);
        rotationDisplacement.ToAngleAxis(out float angle, out Vector3 axis);
        if (angle > 180f) angle -= 360f; // Ensure the angle is within the range of -180 to 180 degrees
        Vector3 rotationSpringForce = rotationStiffness * angle * axis;
        Vector3 rotationDampingForce = rotationDamping * angularVelocity;
        angularVelocity += (rotationSpringForce - rotationDampingForce) * dt;

        // Clamp angular velocity
        float angularVelocityMagnitude = angularVelocity.magnitude;
        if (angularVelocityMagnitude > maxAngularVelocity)
        {
            angularVelocity = angularVelocity.normalized * maxAngularVelocity;
        }

        if (angularVelocity.sqrMagnitude > Mathf.Epsilon)
        {
            previousRotation = currentRotation;
            currentRotation = Quaternion.AngleAxis(angularVelocity.magnitude * dt, angularVelocity.normalized) * currentRotation;
        }

        // Apply rotation constraints
        currentRotation = ClampRotation(currentRotation, maxRotation);

        // Reset the accumulator so LateUpdate can compute the interpolation factor
        fixedTimeSinceLastUpdate = 0f;
    }

    void LateUpdate()
    {
        fixedTimeSinceLastUpdate += Time.deltaTime;
        float interpolationFactor = Mathf.Clamp01(fixedTimeSinceLastUpdate / Time.fixedDeltaTime);

        // Interpolate between the previous and current positions and rotations for smooth visual updates
        if (useLocalSpace)
        {
            transform.SetLocalPositionAndRotation(Vector3.Lerp(previousPosition, currentPosition, interpolationFactor), Quaternion.Slerp(previousRotation, currentRotation, interpolationFactor));
        }
        else
        {
            transform.SetPositionAndRotation(Vector3.Lerp(previousPosition, currentPosition, interpolationFactor), Quaternion.Slerp(previousRotation, currentRotation, interpolationFactor));
        }
    }

    public void SetTarget(Vector3 targetPosition, Quaternion targetRotation)
    {
        if (useLocalSpace)
        {
            this.targetPosition = t.InverseTransformPoint(targetPosition);
            this.targetRotation = Quaternion.Inverse(t.rotation) * targetRotation;
        }
        else
        {
            this.targetPosition = targetPosition;
            this.targetRotation = targetRotation;
        }
    }

    public void SetTarget(Vector3 targetPosition)
    {
        if (useLocalSpace)
        {
            this.targetPosition = t.InverseTransformPoint(targetPosition);
        }
        else
        {
            this.targetPosition = targetPosition;
        }
    }

    public void SetAllowForces(bool allowForces)
    {
        this.allowForces = allowForces;
    }

    public void AddForce(Vector3 force)
    {
        if (!allowForces)
            return;

        if (useLocalSpace)
        {
            // Transform force from world space to local space
            positionVelocity += t.InverseTransformDirection(force) * velocityScale;
        }
        else
        {
            positionVelocity += force * velocityScale;
        }
    }

    public void AddTorque(Vector3 torque)
    {
        if (!allowForces)
            return;

        if (useLocalSpace)
        {
            // Transform torque from world space to local space
            angularVelocity += t.InverseTransformDirection(torque) * velocityScale;
        }
        else
        {
            angularVelocity += torque * velocityScale;
        }
    }

    public void AddForceAtPosition(Vector3 force, Vector3 position)
    {
        Vector3 leverArm;

        if (useLocalSpace)
        {
            leverArm = t.InverseTransformPoint(position) - t.localPosition;
        }
        else
        {
            leverArm = position - t.position;
        }

        // Calculate the torque generated by the force
        Vector3 torque = Vector3.Cross(leverArm, force);

        // Apply the force and torque
        AddForce(force);
        AddTorque(torque);
    }

    public void AddForceAtPosition(ContactInfo contactInfo)
    {
        AddForceAtPosition(contactInfo.velocity, contactInfo.point);
    }

    Quaternion ClampRotation(Quaternion rotation, float maxAngle)
    {
        rotation.ToAngleAxis(out float angle, out Vector3 axis);
        
        if (angle > 180f) 
            angle -= 360f;
        
        angle = Mathf.Clamp(angle, -maxAngle, maxAngle);
        
        return Quaternion.AngleAxis(angle, axis);
    }
}
