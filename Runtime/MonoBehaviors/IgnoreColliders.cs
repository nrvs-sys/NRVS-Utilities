using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IgnoreColliders : MonoBehaviour
{
    [SerializeField]
    bool includeChildren;

    [SerializeField]
    Collider[] collidersToIgnore;

    void Start()
    {
        var colliders = includeChildren ? GetComponentsInChildren<Collider>() : GetComponents<Collider>();

        SetIgnored(colliders);
    }

    public void Set(Collider[] colliders, bool ignored)
    {
        foreach (var ignoredCollider in collidersToIgnore)
        {
            if (ignoredCollider == null)
                continue;

            foreach (var c in colliders)
            {
                if (c == null)
                    continue;

                Physics.IgnoreCollision(c, ignoredCollider, ignored);
            }
        }
    }

    public void SetIgnored(Collider[] colliders) => Set(colliders, true);
}
