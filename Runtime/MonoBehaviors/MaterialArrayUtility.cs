using NaughtyAttributes;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Utility;
using NRVS.Settings;

[RequireComponent(typeof(Renderer))]
public class MaterialArrayUtility : MonoBehaviour
{
    /// <summary>
    /// Specifies the quality settings when using the Android target in-editor - either Quest2 or Quest3. This is ignored in builds, or if a Quest 2/3 override is set (this is preferred).
    /// </summary>
    const PlatformOverride androidEditorPlatform = PlatformOverride.Quest3;

    [Serializable]
    public class MaterialArray { public Material[] materials; }

    [Header("Settings")]
    public SettingsBehavior shaderQualitySettingsBehavior;

    [Tooltip("Use sharedMaterials (best for memory & batching). If false, assigns per-renderer materials array.")]
    [SerializeField] bool useSharedMaterials = true;

    [DisableIf(nameof(useSharedMaterials)), Tooltip("If true, create new Material() instances from the source assets (breaks batching). Ignored when using shared materials.")]
    [SerializeField] bool makeMaterialCopies = false;

    [SerializeField] public MaterialArray[] materialArrays;

    public enum PlatformOverride
    {
        Quest2,
        Quest3
    }

    [SerializeField] public SerializableDictionary<PlatformOverride, MaterialArray> platformOverrideArrays;

    [Header("Events")]
    public UnityEvent<List<Material>> onMaterialsSet;
    public UnityEvent<int> onMaterialsIndexSet;

    // Track what we last applied so we can no-op if unchanged
    int _lastIndex = -1;
    bool _lastWasOverride = false;

    // Set by the build processor to the index whose materials are already serialized on the Renderer
    [SerializeField, HideInInspector] int bakedAppliedIndex = -1;

    Renderer _renderer;

    // Reuse buffers to avoid GC
    readonly List<Material> _scratch = new List<Material>(8);
    readonly List<Material> _instantiated = new List<Material>(8); // track copies we created

#if !UNITY_SERVER
    void Awake()
    {
        _renderer = GetComponent<Renderer>();

        // Apply once as early as possible to avoid a frame of "wrong" materials.
        if (shaderQualitySettingsBehavior != null)
        {
            SetMaterial(shaderQualitySettingsBehavior.GetInt());
        }
    }

    void Start()
    {
        if (shaderQualitySettingsBehavior != null)
        {
            // Already applied in Awake; now listen for future changes.
            shaderQualitySettingsBehavior.onIntChanged.AddListener(SetMaterial);
        }
    }

    void OnDestroy()
    {
        if (shaderQualitySettingsBehavior != null)
            shaderQualitySettingsBehavior.onIntChanged.RemoveListener(SetMaterial);

        // Clean up any instances we created
        for (int i = 0; i < _instantiated.Count; i++)
            if (_instantiated[i]) Destroy(_instantiated[i]);
        _instantiated.Clear();
    }
#endif

    public void SetMaterial(int index)
    {
        if (materialArrays == null || materialArrays.Length == 0 || _renderer == null)
            return;

        // Clamp to available range
        index = Mathf.Clamp(index, 0, materialArrays.Length - 1);

        // ---- Editor-only Android-target override preview (prefer Quest3, else Quest2) ----
        bool usedOverride = false;
        Material[] src = null;

#if UNITY_EDITOR
        if (bakedAppliedIndex == -1 && UnityEditor.EditorUserBuildSettings.activeBuildTarget == UnityEditor.BuildTarget.Android)
        {
            index = 0;

            // Prefer Quest3 override if present
            if (androidEditorPlatform == PlatformOverride.Quest3 && platformOverrideArrays.TryGetValue(PlatformOverride.Quest3, out var q3) &&
                q3 != null && q3.materials != null && q3.materials.Length > 0)
            {
                src = q3.materials;
                usedOverride = true;
            }
            // Else Quest2
            else if (androidEditorPlatform == PlatformOverride.Quest2 && platformOverrideArrays.TryGetValue(PlatformOverride.Quest2, out var q2) &&
                     q2 != null && q2.materials != null && q2.materials.Length > 0)
            {
                src = q2.materials;
                usedOverride = true;
            }
        }
#endif

        // Fall back to base array if no override selected
        if (src == null)
            src = materialArrays[index]?.materials;

        if (src == null || src.Length == 0)
            return;

        // --- First-call fast path ---
        // If the build already serialized the correct shared materials, and this is the first time SetMaterial runs,
        // we can safely skip re-assigning. Only for shared materials; never skip when we need to create instances.
        if (useSharedMaterials && !makeMaterialCopies && _lastIndex < 0 && bakedAppliedIndex >= 0 && bakedAppliedIndex == index)
        {
            _lastIndex = index;
            _lastWasOverride = usedOverride;
            return;
        }

        // Skip if nothing changed (don’t skip if last time was an override and this time isn’t—or vice versa)
        if (!usedOverride && !_lastWasOverride && index == _lastIndex)
            return;

        // Ensure material count matches submesh count
        int subMeshCount = Mathf.Max(1, _renderer.sharedMaterials != null ? _renderer.sharedMaterials.Length : 1);

        _scratch.Clear();

        if (useSharedMaterials)
        {
            // Just reference the asset materials directly
            for (int i = 0; i < src.Length; i++)
                _scratch.Add(src[i]);

            PadOrTrimToSubmeshes(_scratch, subMeshCount);

            // Optional: no-op if already matches exactly
            if (SharedAlreadyMatches(_scratch, subMeshCount))
            {
                _lastIndex = index;
                _lastWasOverride = usedOverride;
                return;
            }

            _renderer.SetSharedMaterials(_scratch);

            onMaterialsSet?.Invoke(_scratch);
            onMaterialsIndexSet?.Invoke(index);

            _lastIndex = index;
            _lastWasOverride = usedOverride;
            return;
        }

        // Per-renderer assignment path (may break batching if instances are modified)
        // Destroy previous explicit instances we created
        for (int i = 0; i < _instantiated.Count; i++)
            if (_instantiated[i]) Destroy(_instantiated[i]);
        _instantiated.Clear();

        for (int i = 0; i < src.Length; i++)
        {
            var m = src[i];
            if (makeMaterialCopies && m != null)
            {
                var inst = new Material(m);
#if UNITY_EDITOR
                inst.name = $"{m.name} (Instanced)";
#endif
                _instantiated.Add(inst);
                _scratch.Add(inst);
            }
            else
            {
                _scratch.Add(m);
            }
        }

        PadOrTrimToSubmeshes(_scratch, subMeshCount);

        // Assign per-renderer materials array
        _renderer.SetMaterials(_scratch);

        onMaterialsSet?.Invoke(_scratch);

        _lastIndex = index;
        _lastWasOverride = usedOverride;
    }

    static void PadOrTrimToSubmeshes(List<Material> list, int subMeshCount)
    {
        if (list == null || list.Count == 0)
            return;

        // Pad by repeating the last
        while (list.Count < subMeshCount)
            list.Add(list[list.Count - 1]);

        // Trim extras
        if (list.Count > subMeshCount)
            list.RemoveRange(subMeshCount, list.Count - subMeshCount);
    }

    bool SharedAlreadyMatches(IList<Material> desired, int subMeshCount)
    {
        var current = _renderer != null ? _renderer.sharedMaterials : null;
        if (current == null) return false;
        if (current.Length != subMeshCount) return false;
        for (int i = 0; i < subMeshCount; i++)
            if (current[i] != desired[i]) return false; // reference compare is correct here
        return true;
    }
}
