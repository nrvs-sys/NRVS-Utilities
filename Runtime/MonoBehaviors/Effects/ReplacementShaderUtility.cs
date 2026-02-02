using UnityEngine;

[RequireComponent(typeof(Camera))]
public class ReplacementShaderUtility : MonoBehaviour
{
    public Material[] materials;


    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
    }

    public void SetReplacementShader(int index)
    {
        if (cam == null || materials == null || index >= materials.Length)
        {
            return;
        }

        if (index < 0)
        {
            RemoveReplacementShader();

            return;
        }
        
        Shader replacementShader = materials[index].shader;
        if (cam.actualRenderingPath == RenderingPath.DeferredShading)
        {
            Debug.LogWarning("Replacement shader will not work with deferred rendering paths.");
        }

        cam.SetReplacementShader(replacementShader, "");
    }

    public void RemoveReplacementShader()
    {
        if (cam == null)
        {
            return;
        }
        Debug.LogError($"Resetting replacement shader");
        cam.ResetReplacementShader();
    }
}