using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class MultiAimContstraintUtility : MonoBehaviour
{
    [SerializeField]
    float targetPositionLerpSpeed = 5f; // Speed at which the target position is followed

    MultiAimConstraint multiAimConstraint;
    Transform target;
    List<Transform> sourceObjects = new List<Transform>();

    void Awake()
    {
        multiAimConstraint = GetComponent<MultiAimConstraint>();
        
        if (multiAimConstraint == null)
        {
            Debug.LogError("MultiAimConstraint component is not found on this GameObject.");
            enabled = false; // Disable this script if MultiAimConstraint is not found
            return;
        }

        // Get a list of source objects from the MultiAimConstraint
        var sourceObjects = multiAimConstraint.data.sourceObjects;
        for (int i = 0; i < sourceObjects.Count; i++)
        {
            if (sourceObjects[i].transform != null)
                this.sourceObjects.Add(sourceObjects[i].transform);
        }
    }

    private void Update()
    {
        FollowTarget();
    }

    public void SetTarget(Transform newTarget)
    {
        this.target = newTarget;
        FollowTarget();
    }

    public void SetTarget(GameObject gameObject)
    {
        SetTarget(gameObject.transform);
    }

    void FollowTarget()
    {
        if (target != null && multiAimConstraint != null)
        {
            // Move the MultiAimConstraint's first source object to the target's position
            if (sourceObjects.Count > 0 && sourceObjects[0] != null)
            {
                if (targetPositionLerpSpeed > 0f)
                {
                    // Smoothly interpolate the position of the first source object towards the target's position
                    Vector3 newPosition = Vector3.Lerp(sourceObjects[0].position, target.position, Time.deltaTime * targetPositionLerpSpeed);
                    sourceObjects[0].position = newPosition;
                }
                else
                {
                    // Directly set the position if lerp speed is not positive
                    sourceObjects[0].position = target.position;
                }
            }
        }
    }
}
