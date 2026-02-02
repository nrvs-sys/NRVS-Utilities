using UnityEngine;
using UnityEditor;

/// <summary>
/// TODO:
///  - Properly integrate with Undo
///  - set order of menu item to immediately after "GameObject/ClearParent"
/// </summary>
public class ResetParentScale : EditorWindow
{
    [MenuItem("GameObject/Reset Parent Scale")]
    static void ResetScale()
    {
        Transform[] selectedTransforms = Selection.GetTransforms(SelectionMode.TopLevel | SelectionMode.Editable);

        foreach (Transform selectedTransform in selectedTransforms)
        {
            Undo.RecordObject(selectedTransform, "Reset Parent Scale");

            Vector3 parentScale = selectedTransform.localScale;

            foreach (Transform child in selectedTransform.GetComponentsInChildren<Transform>())
            {
                if (child != selectedTransform)
                {
                    Vector3 localPosition = child.localPosition;
                    Vector3 scaledPosition = new Vector3(localPosition.x * parentScale.x, localPosition.y * parentScale.y, localPosition.z * parentScale.z);
                    child.localPosition = scaledPosition;
                }
            }

            selectedTransform.localScale = Vector3.one;
        }
    }
}