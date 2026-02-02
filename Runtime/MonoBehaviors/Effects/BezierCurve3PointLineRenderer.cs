using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer)), ExecuteInEditMode]
public class BezierCurve3PointLineRenderer : MonoBehaviour
{
    [Header("Settings")]
    public int vertexCount = 12;

    [Header("Components")]
    public Transform point1;
    public Transform point2;
    public Transform point3;


    private LineRenderer lineRenderer;

    private bool arePointsUnassigned => point1 == null || point2 == null || point3 == null;


    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }

    void Update()
    {
        if (arePointsUnassigned)
            return;

        UpdatePoints();
    }

    private void OnDrawGizmosSelected()
    {
        if (arePointsUnassigned)
            return;


        Gizmos.color = Color.green;
        Gizmos.DrawLine(point1.position, point2.position);

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(point2.position, point3.position);

        Gizmos.color = Color.red;
        for (float ratio = 0.5f / vertexCount; ratio < 1; ratio += 1.0f / vertexCount)
        {
            Gizmos.DrawLine(Vector3.Lerp(point1.position, point2.position, ratio), Vector3.Lerp(point2.position, point3.position, ratio));
        }
    }

	private void OnDisable()
	{
        point1.transform.position = point2.transform.position = point3.transform.position = transform.position;

        UpdatePoints();
    }


    private void UpdatePoints()
	{
        var pointList = new List<Vector3>();
        for (float ratio = 0; ratio < 1 || Mathf.Approximately(ratio, 1); ratio += 1.0f / vertexCount)
        {
            var tangentLineVertex1 = Vector3.Lerp(point1.position, point2.position, ratio);
            var tangentLineVertex2 = Vector3.Lerp(point2.position, point3.position, ratio);
            var bezierpoint = Vector3.Lerp(tangentLineVertex1, tangentLineVertex2, ratio);
            pointList.Add(bezierpoint);
        }
        lineRenderer.positionCount = pointList.Count;
        lineRenderer.SetPositions(pointList.ToArray());
    }
}