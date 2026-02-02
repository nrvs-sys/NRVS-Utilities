using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.SceneManagement;

public static class MaterialArrayUtilityBuildProcessor
{
    private const int STEAM_QUALITY_INDEX = 0; // start low; users can scale up at runtime
    private const bool QUEST3_DEFAULT_TO_MED = false; // if true, Quest3 defaults to medium quality (index 1) if available, else low (index 0)

    #region Menu Item Methods

    [MenuItem("Tools/Bake Material Array Utilities/Bake for Steam")]
    static void RunForSteamButton() => ProcessForButton(BuildTarget.StandaloneWindows64);

    [MenuItem("Tools/Bake Material Array Utilities/Bake for Oculus")]
    static void RunForOculusButton() => ProcessForButton(BuildTarget.Android);

    [MenuItem("Tools/Bake Material Array Utilities/Bake for Edgegap Server")]
    static void RunForEdgegapServerButton() => ProcessForButton(BuildTarget.StandaloneLinux64, isServer: true);

    static void ProcessForButton(BuildTarget target, bool isServer = false)
    {
        if (!EditorUtility.DisplayDialog("Alert", "This tool makes permanent, destructive changes. Are you sure you want to continue?", "Continue", "Cancel"))
            return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            Debug.LogWarning($"[{nameof(MaterialArrayUtilityBuildProcessor)}] User canceled the operation.");
            return;
        }
        var setup = EditorSceneManager.GetSceneManagerSetup();
        ProcessMaterialArrayUtilities(target, isServer);
        EditorSceneManager.RestoreSceneManagerSetup(setup);
    }

    #endregion

    public static void ProcessMaterialArrayUtilities(BuildTarget buildTarget, bool isServer = false)
    {
        Debug.Log($"[{nameof(MaterialArrayUtilityBuildProcessor)}] Starting manual modification of prefabs for {buildTarget}.");
        ModifyPrefabs(buildTarget, isServer);
        Debug.Log($"[{nameof(MaterialArrayUtilityBuildProcessor)}] Finished manual modification of prefabs.");

        Debug.Log($"[{nameof(MaterialArrayUtilityBuildProcessor)}] Starting manual modification of scenes for {buildTarget}.");
        var scenesToModify = EditorBuildSettings.scenes
            .Where(s => s.enabled && !string.IsNullOrEmpty(s.path))
            .Select(s => s.path)
            .ToArray();

        foreach (var scenePath in scenesToModify)
        {
            Debug.Log($"[{nameof(MaterialArrayUtilityBuildProcessor)}] Modifying scene: {scenePath}");
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            ModifySceneObjects(scene, buildTarget, isServer);
            EditorSceneManager.SaveScene(scene);
        }

        Debug.Log($"[{nameof(MaterialArrayUtilityBuildProcessor)}] Finished manual modification of {scenesToModify.Length} scenes.");
    }

    // ------------------------------------------------------------
    // Build-time modification
    // ------------------------------------------------------------
    private static bool ApplyModification(MaterialArrayUtility component, BuildTarget buildTarget, bool isServer)
    {
        if (component == null) return false;

        var rend = component.GetComponent<Renderer>();
        if (rend == null) return false;

        var arrays = component.materialArrays;
        if (arrays == null || arrays.Length == 0) return false;

        bool modified = false;

        // Helpers
        void PadOrTrimToSubmeshes(List<Material> list, int subMeshCount)
        {
            if (list == null || list.Count == 0) return;
            while (list.Count < subMeshCount) list.Add(list[list.Count - 1]);
            if (list.Count > subMeshCount) list.RemoveRange(subMeshCount, list.Count - subMeshCount);
        }

        bool SharedEquals(Renderer r, IList<Material> desired)
        {
            var cur = r.sharedMaterials;
            if (cur == null || desired == null) return false;
            if (cur.Length != desired.Count) return false;
            for (int i = 0; i < desired.Count; i++)
                if (cur[i] != desired[i]) return false;
            return true;
        }

        bool TryGetOverride(MaterialArrayUtility.PlatformOverride key, out Material[] mats)
        {
            mats = null;
            if (component.platformOverrideArrays != null &&
                component.platformOverrideArrays.TryGetValue(key, out var arr) &&
                arr != null && arr.materials != null && arr.materials.Length > 0)
            {
                mats = arr.materials;
            }
            return mats != null && mats.Length > 0;
        }

        Material[] base0 = arrays[0]?.materials;
        Material[] base1 = arrays.Length > 1 ? arrays[1]?.materials : null;

        Material[] q2Mats = null;
        Material[] q3Mats = null;

        bool hasQ2 = TryGetOverride(MaterialArrayUtility.PlatformOverride.Quest2, out q2Mats);
        bool hasQ3 = TryGetOverride(MaterialArrayUtility.PlatformOverride.Quest3, out q3Mats);

        // Low/Quest2 default falls back to base index 0 if no explicit Q2 override
        var lowMats = hasQ2 ? q2Mats : base0;

        // Candidate for index 1 on Android (Quest3 override preferred, else base[1] if default-to-med)
        Material[] nextMats = null;
        if (hasQ3 && q3Mats != null && q3Mats.Length > 0)
            nextMats = q3Mats;
        else if (QUEST3_DEFAULT_TO_MED && base1 != null && base1.Length > 0)
            nextMats = base1;

        // Submesh count: prefer current renderer, else guess from lowMats
        int subMeshCount = Mathf.Max(1,
            rend.sharedMaterials != null && rend.sharedMaterials.Length > 0
                ? rend.sharedMaterials.Length
                : (lowMats != null && lowMats.Length > 0 ? lowMats.Length : 1));

        void StripPlatformOverrides(MaterialArrayUtility.PlatformOverride platformOverride)
        {
            if (component.platformOverrideArrays != null &&
                component.platformOverrideArrays.ContainsKey(platformOverride))
            {
                component.platformOverrideArrays.Remove(platformOverride);
                modified = true;
            }
        }

        if (isServer)
        {
            // Always use base index 0 for servers (ignore platform overrides)
            if (base0 != null && base0.Length > 0)
            {
                var buf = new List<Material>(base0);
                PadOrTrimToSubmeshes(buf, subMeshCount);

                if (!SharedEquals(rend, buf))
                {
                    rend.sharedMaterials = buf.ToArray();
                    modified = true;
                }
            }

            // Only keep [0]
            component.materialArrays = new MaterialArrayUtility.MaterialArray[1]
            {
                new MaterialArrayUtility.MaterialArray { materials = base0 }
            };
            modified = true;

            // Strip overrides entirely
            StripPlatformOverrides(MaterialArrayUtility.PlatformOverride.Quest2);
            StripPlatformOverrides(MaterialArrayUtility.PlatformOverride.Quest3);

            // Mark baked to 0
            if (component_bakedIndex(component) != 0)
            {
                set_component_bakedIndex(component, 0);
                modified = true;
            }
        }
        else if (buildTarget == BuildTarget.Android)
        {
            if (lowMats != null && lowMats.Length > 0)
            {
                var buf = new List<Material>(lowMats);
                PadOrTrimToSubmeshes(buf, subMeshCount);

                if (!SharedEquals(rend, buf))
                {
                    rend.sharedMaterials = buf.ToArray();
                    modified = true;
                }

                if (component_bakedIndex(component) != 0)
                {
                    set_component_bakedIndex(component, 0);
                    modified = true;
                }
            }

            // Rebuild material arrays to only include lowMats and nextMats (if present)
            if (nextMats != null && nextMats.Length > 0)
            {
                component.materialArrays = new MaterialArrayUtility.MaterialArray[2]
                {
                    new MaterialArrayUtility.MaterialArray { materials = lowMats },
                    new MaterialArrayUtility.MaterialArray { materials = nextMats },
                };
                modified = true;
            }
            else
            {
                component.materialArrays = new MaterialArrayUtility.MaterialArray[1]
                {
                    new MaterialArrayUtility.MaterialArray { materials = lowMats },
                };
                modified = true;
            }
        }
        else if (buildTarget == BuildTarget.StandaloneWindows || buildTarget == BuildTarget.StandaloneWindows64)
        {
            if (base0 != null && base0.Length > 0)
            {
                var buf = new List<Material>(base0);
                PadOrTrimToSubmeshes(buf, subMeshCount);

                if (!SharedEquals(rend, buf))
                {
                    rend.sharedMaterials = buf.ToArray();
                    modified = true;
                }
            }

            if (component_bakedIndex(component) != 0)
            {
                set_component_bakedIndex(component, 0);
                modified = true;
            }

            // Strip unneeded overrides for PC builds
            StripPlatformOverrides(MaterialArrayUtility.PlatformOverride.Quest2);
            StripPlatformOverrides(MaterialArrayUtility.PlatformOverride.Quest3);
        }
        else
        {
            if (base0 != null && base0.Length > 0)
            {
                var buf = new List<Material>(base0);
                PadOrTrimToSubmeshes(buf, subMeshCount);
                if (!SharedEquals(rend, buf))
                {
                    rend.sharedMaterials = buf.ToArray();
                    modified = true;
                }
                if (component_bakedIndex(component) != 0)
                {
                    set_component_bakedIndex(component, 0);
                    modified = true;
                }
            }
        }

        if (modified)
            EditorUtility.SetDirty(component);

        return modified;

        // local helpers to set/read hidden serialized field in a prefab-safe way
        static int component_bakedIndex(MaterialArrayUtility c)
        {
            var so = new SerializedObject(c);
            var p = so.FindProperty("bakedAppliedIndex");
            return p != null ? p.intValue : -1;
        }
        static void set_component_bakedIndex(MaterialArrayUtility c, int value)
        {
            var so = new SerializedObject(c);
            var p = so.FindProperty("bakedAppliedIndex");
            if (p != null)
            {
                p.intValue = value;
                so.ApplyModifiedProperties();
            }
        }
    }

    // ------------------------------------------------------------
    // Iterate over components — server builds process ALL; otherwise gate by baked index
    // ------------------------------------------------------------
    private static void ProcessComponents(IEnumerable<MaterialArrayUtility> components, BuildTarget buildTarget, bool isServer, ref int modifiedCount, bool inSceneContext)
    {
        foreach (var comp in components)
        {
            //if (!ShouldBake(comp)) // only bake if not baked yet
            //    continue;

            if (ApplyModification(comp, buildTarget, isServer))
                modifiedCount++;
        }
    }

    // Only bake components that have NOT been baked yet: bakedAppliedIndex < 0
    private static bool ShouldBake(MaterialArrayUtility comp)
    {
        if (comp == null) return false;
        var so = new SerializedObject(comp);
        var p = so.FindProperty("bakedAppliedIndex");
        var bakedIndex = p != null ? p.intValue : -1;
        return bakedIndex < 0;
    }

    // ------------------------------------------------------------
    // Prefabs — process all prefab assets (base + variants)
    // ------------------------------------------------------------
    private static void ModifyPrefabs(BuildTarget buildTarget, bool isServer)
    {
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab");
        int totalModifiedComponents = 0;

        var prefabs = prefabGuids
            .Select(g => AssetDatabase.GUIDToAssetPath(g))
            .Select(p => (path: p, go: AssetDatabase.LoadAssetAtPath<GameObject>(p)))
            .Where(t => t.go != null)
            .OrderBy(t => PrefabUtility.GetPrefabAssetType(t.go) == PrefabAssetType.Regular ? 0 : 1)
            .ToArray();

        foreach (var (path, prefab) in prefabs)
        {
            int before = totalModifiedComponents;

            var comps = prefab.GetComponentsInChildren<MaterialArrayUtility>(true);
            ProcessComponents(comps, buildTarget, isServer, ref totalModifiedComponents, inSceneContext: false);

            if (totalModifiedComponents > before)
                EditorUtility.SetDirty(prefab);
        }

        if (totalModifiedComponents > 0)
        {
            Debug.Log($"[{nameof(MaterialArrayUtilityBuildProcessor)}] Modified {totalModifiedComponents} MaterialArrayUtility components on prefab assets.");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }

    // ------------------------------------------------------------
    // Scenes — process components per the same rules
    // ------------------------------------------------------------
    private static void ModifySceneObjects(Scene scene, BuildTarget buildTarget, bool isServer)
    {
        int modified = 0, skipped = 0;

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            var comps = root.GetComponentsInChildren<MaterialArrayUtility>(true);

            foreach (var comp in comps)
            {
                //if (!ShouldBake(comp))
                //{
                //    skipped++;
                //    continue;
                //}

                if (ApplyModification(comp, buildTarget, isServer))
                    modified++;
            }
        }

        if (modified > 0)
            EditorSceneManager.MarkSceneDirty(scene);

        Debug.Log($"[{nameof(MaterialArrayUtilityBuildProcessor)}] Scene '{scene.path}': modified {modified}, skipped {skipped}.");
    }
}
