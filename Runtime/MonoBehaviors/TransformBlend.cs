using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransformBlend : MonoBehaviour
{
    public enum UpdateType
    {
        Dynamic,
        Fixed,
        Late,
        Manual
    }

    public enum BlendType
    {
        Lerp,
        Slerp
    }

    public enum RotationPath
    {
        /// <summary>
        /// Uses Unity's built-in Quaternion.Lerp
        /// </summary>
        Default,
        /// <summary>
        /// Uses the shortest path between two rotations when Lerping. This may cause a sudden flip in rotation if the two rotations are not close to each other.
        /// </summary>
        ShortestPath,
        /// <summary>
        /// Uses the longest path between two rotations when Lerping. This may prevent sudden flips in rotation, but may cause other artifacts.
        /// </summary>
        LongestPath
    }

    [SerializeField]
    private UpdateType updateType = UpdateType.Dynamic;

    [Space(10)]

    [SerializeField, Range(0,1)]
    private float blendRatio = 0.5f;

    [SerializeField]
    private BlendType positionBlendType = BlendType.Lerp;

    [SerializeField]
    private BlendType rotationBlendType = BlendType.Slerp;

    [SerializeField]
    private BlendType scaleBlendType = BlendType.Lerp;

    [Space(10)]

    [SerializeField]
    private RotationPath rotationPath = RotationPath.Default;

    [Space(10)]

    [SerializeField]
    private Transform sourceTransform1;

    [SerializeField]
    private Transform sourceTransform2;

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



    private void Update()
    {
        if (updateType == UpdateType.Dynamic)
            Blend();
    }

    private void FixedUpdate()
    {
        if (updateType == UpdateType.Fixed)
            Blend();
    }

    private void LateUpdate()
    {
        if (updateType == UpdateType.Late)
            Blend();
    }

    public void Blend()
    {
        if (sourceTransform1 == null)
            return;

        if (copyPosition)
        {
            transform.position = Interpolate(sourceTransform1.position, sourceTransform2.position, positionBlendType);
            transform.position += offsetPosition;
        }

        if (copyRotation)
            transform.rotation = Interpolate(sourceTransform1.rotation, sourceTransform2.rotation, rotationBlendType, rotationPath);

        if (copyScale)
            transform.localScale = Interpolate(sourceTransform1.localScale, sourceTransform2.localScale, scaleBlendType);
    }

    Vector3 Interpolate(Vector3 source, Vector3 target, BlendType blendType)
    {
        switch (blendType)
        {
            case BlendType.Lerp:
                return Vector3.Lerp(source, target, blendRatio);
            case BlendType.Slerp:
                return Vector3.Slerp(source, target, blendRatio);
        }

        return source;
    }


    Quaternion Interpolate(Quaternion source, Quaternion target, BlendType blendType, RotationPath rotationPath)
    {
        switch (blendType)
        {
            case BlendType.Lerp:
                switch (rotationPath)
                {
                    case RotationPath.Default:
                        return Quaternion.Lerp(source, target, blendRatio);
                    case RotationPath.ShortestPath:
                        return source.Lerp(target, blendRatio, true);
                    case RotationPath.LongestPath:
                        return source.Lerp(target, blendRatio, false);    
                }
                break;
            case BlendType.Slerp:
                switch(rotationPath)
                {
                    case RotationPath.Default:
                        return Quaternion.Slerp(source, target, blendRatio);
                    case RotationPath.ShortestPath:
                        return source.Slerp(target, blendRatio, true);
                    case RotationPath.LongestPath:
                        return source.Slerp(target, blendRatio, false);    
                }
                break;
        }

        return source;
    }

    public void SetRotationPath(RotationPath path) => rotationPath = path;

    public void SetRotationPathToDefault() => rotationPath = RotationPath.Default;
    public void SetRotationPathToShortest() => rotationPath = RotationPath.ShortestPath;
    public void SetRotationPathToLongest() => rotationPath = RotationPath.LongestPath;
}
