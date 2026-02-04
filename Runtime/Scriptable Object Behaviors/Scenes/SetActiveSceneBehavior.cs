using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName="Set Active Scene_ New", menuName = "Behaviors/Scenes/Set Active Scene")]
public class SetActiveSceneBehavior : ScriptableObject
{
    public void SetActiveScene(Scene scene)
    {
        Debug.Log($"{name}: Setting Active Scene to {scene.name}");
        SceneManager.SetActiveScene(scene);
    }

    public void SetActiveScene(string sceneName)
    {
        Scene scene = SceneManager.GetSceneByName(sceneName);
        SetActiveScene(scene);
    }

    public void SetActiveScene(int sceneBuildIndex)
    {
        Scene scene = SceneManager.GetSceneByBuildIndex(sceneBuildIndex);
        SetActiveScene(scene);
    }

    public void SetActiveScene(GameObject gameObject)
    {
        Scene scene = gameObject.scene;
        SetActiveScene(scene);
    }
}
