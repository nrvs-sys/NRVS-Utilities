using NaughtyAttributes;
using UnityEditor;
using UnityEngine;

[ExecuteInEditMode]
public class Spline : MonoBehaviour
{
    [Header("Settings")]

    public bool closedLoop = false;

    [Space(10)]

    public Transform[] controlPoints;

#if UNITY_EDITOR
    [Button]
    void AddControlPoint()
    {
        GameObject newPoint = new GameObject("Control Point " + controlPoints.Length);
        newPoint.transform.SetParent(transform);
        newPoint.transform.position = transform.position;

        ArrayUtility.Add(ref controlPoints, newPoint.transform);

        // Select the new point in the hierarchy
        Selection.activeGameObject = newPoint;
    }

    [Button]
    void RemoveControlPoint()
    {
        if (controlPoints.Length == 0)
            return;

        Transform pointToRemove = controlPoints[controlPoints.Length - 1];
        ArrayUtility.RemoveAt(ref controlPoints, controlPoints.Length - 1);

        if (pointToRemove != null)
        {
            DestroyImmediate(pointToRemove.gameObject);
        }
    }
#endif
    private void OnDrawGizmos()
    {
        if (controlPoints == null || controlPoints.Length < 2)
            return;

        Gizmos.color = Color.green;
        for (float t = 0; t <= 1; t += 0.01f)
        {
            Vector3 point = GetPoint(t);
            Gizmos.DrawSphere(point, 0.1f);
        }

        Gizmos.color = Color.red;
        for (int i = 0; i < controlPoints.Length - 1; i++)
        {
            Gizmos.DrawLine(controlPoints[i].position, controlPoints[i + 1].position);
        }

        if (closedLoop)
        {
            Gizmos.DrawLine(controlPoints[controlPoints.Length - 1].position, controlPoints[0].position);
        }
    }

    public Vector3 GetPoint(float t)
    {
        if (controlPoints == null || controlPoints.Length < 2)
            return Vector3.zero;

        int numSections = closedLoop ? controlPoints.Length : controlPoints.Length - 1;
        int currPoint = Mathf.Min(Mathf.FloorToInt(t * numSections), numSections - 1);
        float u = t * numSections - currPoint;

        Vector3 a = controlPoints[currPoint % controlPoints.Length].position;
        Vector3 b = controlPoints[(currPoint + 1) % controlPoints.Length].position;
        Vector3 c = controlPoints[(currPoint + 2) % controlPoints.Length].position;
        Vector3 d = controlPoints[(currPoint + 3) % controlPoints.Length].position;

        return 0.5f * (
            (-a + 3f * b - 3f * c + d) * (u * u * u) +
            (2f * a - 5f * b + 4f * c - d) * (u * u) +
            (-a + c) * u +
            2f * b
        );
    }
}
