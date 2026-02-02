using UnityEngine;

[ExecuteAlways]
public class VisualSizeUtility : MonoBehaviour
{
    [Tooltip("Offset applied to the calculated bounds.")]
    public Bounds bounds;
    public float magnitude => bounds.extents.magnitude;


    public void CalculateBounds()
    {
        Bounds combinedBounds = new Bounds(transform.position, Vector3.zero);
        bool hasBounds = false;

        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            if (r.enabled)
            {
                if (!hasBounds)
                {
                    combinedBounds = r.bounds;
                    hasBounds = true;
                }
                else
                {
                    combinedBounds.Encapsulate(r.bounds);
                }
            }
        }

        bounds = combinedBounds;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;

        // Save the current matrix.
        Matrix4x4 oldMatrix = Gizmos.matrix;

        // Set the Gizmos matrix so drawing is done in the object's local space.
        Gizmos.matrix = transform.localToWorldMatrix;

        // Convert world space bounds center to local space.
        Vector3 worldCenter = bounds.center + transform.position;
        Vector3 localCenter = transform.InverseTransformPoint(worldCenter);
        // Convert world space size to local size (accounting for non-uniform scale).
        Vector3 localSize = new Vector3(
            bounds.size.x / transform.lossyScale.x,
            bounds.size.y / transform.lossyScale.y,
            bounds.size.z / transform.lossyScale.z);

        Gizmos.DrawWireCube(localCenter, localSize);

        // Restore the original matrix.
        Gizmos.matrix = oldMatrix;
    }
}
