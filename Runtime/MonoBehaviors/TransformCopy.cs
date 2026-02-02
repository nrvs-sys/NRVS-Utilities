using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransformCopy : MonoBehaviour
{
    public enum UpdateType
    {
        Dynamic,
        Fixed,
        Manual
    }

    [SerializeField]
    private UpdateType updateType = UpdateType.Dynamic;

    [SerializeField]
    private Transform sourceTransform;

    [Space(10)]

    [SerializeField]
    private bool copyPosition = true;

    [SerializeField] 
    private bool copyRotation = true;

    [SerializeField]
    private bool copyScale = true;

    [Space(10)]

    [SerializeField]
    private Vector3 offsetPosition = Vector3.zero;

    Transform t;

    private void Awake()
    {
        t = transform;
    }

    private void Update()
    {
        if (updateType == UpdateType.Dynamic)
            Copy();
    }

    private void FixedUpdate()
    {
        if (updateType == UpdateType.Fixed)
            Copy();
    }

    public void Copy(Transform source, bool local)
    {
        if (source == null)
            return;

        if (copyPosition && copyRotation)
        {
            if (local)
                t.SetLocalPositionAndRotation(source.localPosition + offsetPosition, source.localRotation);
            else
                t.SetPositionAndRotation(source.position + offsetPosition, source.rotation);
        }
        else
        {
            if (copyPosition)
            {
                if (local)
                {
                    t.localPosition = source.localPosition;
                    t.localPosition += offsetPosition;
                }
                else
                {
                    t.position = source.position;
                    t.position += offsetPosition;
                }
            }

            if (copyRotation)
            {
                if (local)
                    t.localRotation = source.localRotation;
                else
                    t.rotation = source.rotation;
            }
        }

        if (copyScale)
            t.localScale = source.localScale;
    }

    public void Copy() => Copy(sourceTransform);
    public void Copy(Transform source) => Copy(source, true);

    public void CopyWorld() => Copy(sourceTransform, false);
    public void CopyWorld(Transform source) => Copy(source, false);

    public void SetSource(Transform source)
    {
        sourceTransform = source;
    }
}
