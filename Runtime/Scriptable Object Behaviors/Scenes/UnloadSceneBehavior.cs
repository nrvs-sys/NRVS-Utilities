using FishNet;
using FishNet.Connection;
using FishNet.Managing.Scened;
using FishNet.Object;
using NaughtyAttributes;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using static LoadSceneBehavior;

[CreateAssetMenu(fileName = "Unload Scene_ New", menuName = "Behaviors/Scenes/Unload Scene")]
public class UnloadSceneBehavior : ScriptableObject
{
    [Header("Settings")]

    public SceneReference sceneReference;

    //public SceneReference movePlayersSceneReference;

    [Header("Network Settings")]

    public LoadSceneBehavior.NetworkSceneType networkSceneType = LoadSceneBehavior.NetworkSceneType.Global;

    [ShowIf(nameof(networkSceneType), NetworkSceneType.Connection), Tooltip("If true, when no connections are passed in, this scene will be loaded for all connections. If false, it will be \"Preloaded\" by the Server with no connections. This only applies when loading as a Connection scene.")]
    public bool unloadConnectionScenesForAllConnectionsByDefault = false;

    [Header("Offline Settings")]

    public UnloadSceneOptions options;

    public void UnloadScene() => UnloadSceneAsync();

    async Task UnloadSceneAsync()
    {
        //await MovePlayersAsync();

        Debug.Log($"Unload Scene Behavior: Unloading Scene - {sceneReference.SceneName()}.");

        await UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(sceneReference, options);
    }

    public void UnloadNetworkScene() => UnloadNetworkScene(conns: null);

    public void UnloadNetworkScene(NetworkConnection conn) => UnloadNetworkScene(new[] { conn });

    public void UnloadNetworkScene(NetworkConnection[] conns) => UnloadNetworkSceneAsync(conns);

    async void UnloadNetworkSceneAsync(NetworkConnection[] conns)
    {
        //await MovePlayersAsync();

        var sceneUnloadData = new SceneUnloadData(sceneReference.ScenePath);

        var unloadedScene = sceneUnloadData.SceneLookupDatas[0].GetScene(out var foundByHandle);

        if (unloadedScene.isLoaded)
        {
            Debug.Log($"Unload Scene Behavior: Unloading Network Scene - {sceneReference.SceneName()} ({networkSceneType}).");

            switch (networkSceneType)
            {
                case LoadSceneBehavior.NetworkSceneType.Global:
                    InstanceFinder.SceneManager.UnloadGlobalScenes(sceneUnloadData);
                    break;
                case LoadSceneBehavior.NetworkSceneType.Connection:
                    var connsToLoad = conns;
                    if (conns == null)
                        connsToLoad = unloadConnectionScenesForAllConnectionsByDefault ? InstanceFinder.ServerManager.Clients.Values.ToArray() : new NetworkConnection[0];
                    InstanceFinder.SceneManager.UnloadConnectionScenes(connsToLoad, sceneUnloadData);
                    break;

            }
        }
        else
            Debug.LogWarning($"Unload Scene Behavior: Scene {sceneReference.SceneName()} is not loaded. Cannot unload scene.");
    }

    //async Task MovePlayersAsync()
    //{
    //    // Check if there is a scene to move players to
    //    if (movePlayersSceneReference.ScenePath == "")
    //        return;

    //    // Check if Players are in the scene to be unloaded
    //    var players = GetPlayersInScene(sceneReference.ScenePath);

    //    if (players.Count == 0)
    //        return;

    //    var sceneLoadData = new SceneLoadData(movePlayersSceneReference.SceneName());

    //    NetworkObject[] playerNetworkObjects = players.Select(pc => pc.NetworkObject).ToArray();

    //    Debug.Log($"Unload Scene Behavior: Moving {players.Count} players to scene {movePlayersSceneReference.SceneName()}");

    //    // Check if the scene to move players to is loaded
    //    var movePlayersScene = sceneLoadData.SceneLookupDatas[0].GetScene(out var foundByHandle);

    //    if (movePlayersScene.isLoaded)
    //    {
    //        foreach (var player in players)
    //        {
    //           UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(player.gameObject, movePlayersScene);
    //        }
    //    }
    //    else
    //    {
    //        sceneLoadData.MovedNetworkObjects = playerNetworkObjects;

    //        sceneLoadData.ReplaceScenes = ReplaceOption.None;

    //        if (InstanceFinder.IsServerStarted)
    //            InstanceFinder.SceneManager.LoadGlobalScenes(sceneLoadData);
    //    }

    //    // wait for the scene to load
    //    while (!UnityEngine.SceneManagement.SceneManager.GetSceneByPath(movePlayersSceneReference.ScenePath).isLoaded)
    //        await Task.Yield();
    //}

    //List<IPlayer> GetPlayersInScene(string scenePath)
    //{
    //    var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(scenePath);

    //    if (scene.isLoaded && Ref.TryGet<PlayerManager>(out var playerManager))
    //    {
    //        return playerManager.playersAndSpectators.FindAll(p => p.gameObject.scene == scene);
    //    }

    //    return new();
    //}
}