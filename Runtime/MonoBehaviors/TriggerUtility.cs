using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerUtility : MonoBehaviour
{
    [Header("References")]

    [SerializeField]
    Collider trigger;

    [Header("Settings")]
    public LayerMask layerMask;

    [Tooltip("When set, the colliding gameobject (attached rigidbody OR collider object) must have this tag")]
    public string requiredTag = string.Empty;

    [Tooltip("If true, the InteractionInfo will use the rigidbody's GameObject instead of the trigger's GameObject for the Interacting Object (self)")]
    public bool useRigidbodyForInteractingGameobject = false;

    [Tooltip("If true, only one set of trigger events will be sent per rigidbody (ex: multiple colliders on the same rigidbody won't retrigger until fully exited). If false, trigger events are sent per-collider.")]
    public bool trackPerRigidbody = false;

    [Header("Events")]
    public InteractionEvent onTriggerEnter = new();
    public InteractionEvent onTriggerExit = new();

    [Space(10)]
    public TriggerEvent onTriggerEnterColliders = new();
    public TriggerEvent onTriggerExitColliders = new();

    GameObject interactingGameObject => useRigidbodyForInteractingGameobject ? (trigger.attachedRigidbody != null ? trigger.attachedRigidbody.gameObject : trigger.gameObject) : trigger.gameObject;

    // When tracking-by-rigidbody:
    //  - For rigidbodies, we count how many of their colliders are inside.
    //  - For objects without a rigidbody, we count per GameObject.
    readonly Dictionary<Rigidbody, int> _rbInsideCounts = new(8);
    readonly Dictionary<GameObject, int> _goInsideCounts = new(8);

    void Awake()
    {
        if (trigger == null)
            trigger = GetComponent<Collider>();

        if (trigger == null)
            Debug.LogError($"Trigger Utility on {name} requires a Collider on the same GameObject, or with an override set in the inspector.", this);

        if (!trigger.isTrigger)
            Debug.LogWarning($"Trigger Utility on {name} requires a Collider with 'Is Trigger' enabled.", this);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!layerMask.Contains(other) || other.isTrigger)
            return;

        var selfGameObject = interactingGameObject;
        var rb = other.attachedRigidbody;
        var otherGameObject = rb != null ? rb.gameObject : other.gameObject;

        if (!string.IsNullOrEmpty(requiredTag) && !otherGameObject.CompareTag(requiredTag))
            return;

        // Always fire per-collider events
        onTriggerEnterColliders?.Invoke(other, trigger);

        if (!trackPerRigidbody)
        {
            // Per-collider mode: fire a high-level InteractionEvent for every collider enter
            onTriggerEnter?.Invoke(new InteractionInfo(selfGameObject, otherGameObject));
            return;
        }

        if (rb != null)
        {
            if (!_rbInsideCounts.TryGetValue(rb, out int count) || count == 0)
            {
                // First collider of this rigidbody entering
                onTriggerEnter?.Invoke(new InteractionInfo(selfGameObject, otherGameObject));
                _rbInsideCounts[rb] = 1;
            }
            else
            {
                _rbInsideCounts[rb] = count + 1;
            }
        }
        else
        {
            // No rigidbody: treat the collider's GameObject as the unit we dedup against
            if (!_goInsideCounts.TryGetValue(otherGameObject, out int count) || count == 0)
            {
                onTriggerEnter?.Invoke(new InteractionInfo(selfGameObject, otherGameObject));
                _goInsideCounts[otherGameObject] = 1;
            }
            else
            {
                _goInsideCounts[otherGameObject] = count + 1;
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!layerMask.Contains(other) || other.isTrigger)
            return;

        var selfGameObject = interactingGameObject;
        var rb = other.attachedRigidbody;
        var otherGameObject = rb != null ? rb.gameObject : other.gameObject;

        if (!string.IsNullOrEmpty(requiredTag) && !otherGameObject.CompareTag(requiredTag))
            return;

        // Always fire per-collider events
        onTriggerExitColliders?.Invoke(other, trigger);

        if (!trackPerRigidbody)
        {
            // Per-collider mode: fire a high-level InteractionEvent for every collider exit
            onTriggerExit?.Invoke(new InteractionInfo(selfGameObject, otherGameObject));
            return;
        }

        if (rb != null)
        {
            if (_rbInsideCounts.TryGetValue(rb, out int count) && count > 0)
            {
                count--;
                if (count <= 0)
                {
                    _rbInsideCounts.Remove(rb);
                    onTriggerExit?.Invoke(new InteractionInfo(selfGameObject, otherGameObject));
                }
                else
                {
                    _rbInsideCounts[rb] = count;
                }
            }
            // else: we didn't count this (e.g., tag changed mid-flight); ignore
        }
        else
        {
            if (_goInsideCounts.TryGetValue(otherGameObject, out int count) && count > 0)
            {
                count--;
                if (count <= 0)
                {
                    _goInsideCounts.Remove(otherGameObject);
                    onTriggerExit?.Invoke(new InteractionInfo(selfGameObject, otherGameObject));
                }
                else
                {
                    _goInsideCounts[otherGameObject] = count;
                }
            }
        }
    }
}
