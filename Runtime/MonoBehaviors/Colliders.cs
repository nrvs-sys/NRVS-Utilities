using NaughtyAttributes;
using System.Collections;
using System.Collections.Generic;
using UnityAtoms.BaseAtoms;
using UnityEngine;
using UnityEngine.Events;
using Utility;

/// <summary>
/// Manages a collection of colliders references through string IDs.
/// </summary>
public class Colliders : MonoBehaviour
{
    public struct CollisionEvent
    {
        public StringReference key;
        public Collider collider;
        public Collision collision;
    }

    public struct TriggerEvent
    {
        public StringReference key;
        public Collider collider;
        public Collider other;
    }

    [SerializeField]
    Utility.SerializableDictionary<StringReference, Collider> colliders = new();

    [Foldout("Events")]
    public UnityEvent<CollisionEvent> onCollisionEnter;
    [Foldout("Events")]
    public UnityEvent<CollisionEvent> onCollisionExit;
    [Foldout("Events")]
    public UnityEvent<CollisionEvent> onCollisionStay;

    [Foldout("Events")]
    public UnityEvent<TriggerEvent> onTriggerEnter;
    [Foldout("Events")]
    public UnityEvent<TriggerEvent> onTriggerExit;
    [Foldout("Events")]
    public UnityEvent<TriggerEvent> onTriggerStay;

    #region Contact Events

    private void OnCollisionEnter(Collision collision)
    {
        foreach (var keyValuePair in colliders) 
        { 
            var collider = keyValuePair.Value;
            if (collider == collision.collider)
                onCollisionEnter.Invoke(new CollisionEvent { key = keyValuePair.Key, collider = collider, collision = collision });
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        foreach (var keyValuePair in colliders)
        {
            var collider = keyValuePair.Value;
            if (collider == collision.collider)
                onCollisionExit.Invoke(new CollisionEvent { key = keyValuePair.Key, collider = collider, collision = collision });
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        foreach (var keyValuePair in colliders)
        {
            var collider = keyValuePair.Value;
            if (collider == collision.collider)
                onCollisionStay.Invoke(new CollisionEvent { key = keyValuePair.Key, collider = collider, collision = collision });
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        foreach (var keyValuePair in colliders)
        {
            var collider = keyValuePair.Value;
            if (collider == other)
                onTriggerEnter.Invoke(new TriggerEvent { key = keyValuePair.Key, collider = collider, other = other });
        }
    }

    private void OnTriggerExit(Collider other)
    {
        foreach (var keyValuePair in colliders)
        {
            var collider = keyValuePair.Value;
            if (collider == other)
                onTriggerExit.Invoke(new TriggerEvent { key = keyValuePair.Key, collider = collider, other = other });
        }
    }

    private void OnTriggerStay(Collider other)
    {
        foreach (var keyValuePair in colliders)
        {
            var collider = keyValuePair.Value;
            if (collider == other)
                onTriggerStay.Invoke(new TriggerEvent { key = keyValuePair.Key, collider = collider, other = other });
        }
    }

    #endregion

    public void Add(StringReference key, Collider value) => colliders.Add(key, value);
    public void Remove(StringReference key) => colliders.Remove(key);

    public Collider Get(StringReference key) => colliders[key];
    public Collider Get(string key) => colliders[new StringReference(key)];

    public bool TryGet(StringReference key, out Collider value) => colliders.TryGetValue(key, out value);
    public bool TryGet(string key, out Collider value) => colliders.TryGetValue(new StringReference(key), out value);
}
