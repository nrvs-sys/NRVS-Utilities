using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScaleAtDistance : MonoBehaviour
{
    [SerializeField]
    AnimationCurve scaleAtDistanceCurve = new AnimationCurve();

    [SerializeField]
    Transform target;

    Vector3 initialScale;

    void Start()
    {
        initialScale = transform.localScale;
    }

    void Update()
    {
        if (target == null)
            return;

        var sqrDistance = transform.position.GetSqrDistance(target.position);
        var range = scaleAtDistanceCurve.GetDuration();
        if (sqrDistance <= range * range)
        {
            var distance = Mathf.Sqrt(sqrDistance);
            transform.localScale = initialScale * scaleAtDistanceCurve.Evaluate(distance);
        }
    }

    public void SetTarget(Transform target) => this.target = target;

    public void SetTarget(GameObject gameObject) => this.target = gameObject.transform;
}
