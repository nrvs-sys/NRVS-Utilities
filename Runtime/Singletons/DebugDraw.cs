using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class DebugDraw : Singleton<DebugDraw>
{
    public static void Circle(Vector3 pos, Vector3 forward, Vector3 up, float radius, int segments, Color color, float duration = 0)
    {
        float angle = 0f;
        Quaternion rot = Quaternion.LookRotation(forward, up);
        Vector3 previousPoint = Vector3.zero;
        Vector3 currentPoint = Vector3.zero;

        for (int i = 0; i < segments + 1; i++)
        {
            currentPoint.x = Mathf.Sin(Mathf.Deg2Rad * angle) * radius;
            currentPoint.y = Mathf.Cos(Mathf.Deg2Rad * angle) * radius;

            if (i > 0)
            {
                Debug.DrawLine(rot * previousPoint + pos, rot * currentPoint + pos, color, duration);
            }

            previousPoint = currentPoint;
            angle += 360f / segments;
        }
    }

    public static void Ellipse(Vector3 pos, Vector3 forward, Vector3 up, float radiusX, float radiusY, int segments, Color color, float duration = 0)
    {
        float angle = 0f;
        Quaternion rot = Quaternion.LookRotation(forward, up);
        Vector3 previousPoint = Vector3.zero;
        Vector3 currentPoint = Vector3.zero;

        for (int i = 0; i < segments + 1; i++)
        {
            currentPoint.x = Mathf.Sin(Mathf.Deg2Rad * angle) * radiusX;
            currentPoint.y = Mathf.Cos(Mathf.Deg2Rad * angle) * radiusY;

            if (i > 0)
            {
                Debug.DrawLine(rot * previousPoint + pos, rot * currentPoint + pos, color, duration);
            }

            previousPoint = currentPoint;
            angle += 360f / segments;
        }
    }

    public static void Text(string message, Vector3 position, Color color, float duration = 0)
    {
        var instance = Instance;

        if (instance == null)
        {
            Debug.LogError("GameObject with DebugDraw Component assigned not found in any Scene. This is required for Text elements to be rendered", null);
            return;
        }

        instance.debugLabels.Add(new DebugLabel()
        {
            label = message,
            position = position,
            color = color,
            duration = duration
        });
    }

    public static GameObject GameObject(string name, Vector3 position, Quaternion rotation, float duration = 0, Transform parent = null, bool worldPositionStays = true)
    {
        GameObject go = new(name);
        go.transform.SetPositionAndRotation(position, rotation);

        if (parent != null)
            go.transform.SetParent(parent, worldPositionStays);

        Object.Destroy(go, duration);

        return go;
    }

    struct DebugLabel
    {
        public string label;
        public Vector3 position;
        public Color color;
        public float duration;
    }

    List<DebugLabel> debugLabels = new List<DebugLabel>();

    protected override void OnSingletonInitialized() { }

    private void Update()
    {
        for (int i = debugLabels.Count - 1; i >= 0; i--)
        {
            var label = debugLabels[i];
            label.duration -= Time.deltaTime;
            if (label.duration <= 0)
                debugLabels.RemoveAt(i);
            else
                debugLabels[i] = label;
        }
    }

    private void OnDrawGizmos()
    {
        foreach (var label in debugLabels)
        {
#if UNITY_EDITOR
            UnityEditor.Handles.Label(label.position, label.label, new GUIStyle() { normal = new GUIStyleState() { textColor = label.color } });
#endif
        }
    }
}

