using FishNet;
using FishNet.Connection;
using FishNet.Managing.Scened;
using FishNet.Object;
using NaughtyAttributes;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "Load Scene_ New", menuName = "Behaviors/Scenes/Load Scene")]
public class LoadSceneBehavior : ScriptableObject
{
    public enum NetworkSceneType
    {
        Global,
        Connection
    }

    [Header("Settings")]
    public SceneReference sceneReference;
    public bool setAsActiveScene;

    [Header("Fade Transition Settings")]

    [Tooltip("If true, the the Transition Overlay will fade the viewport out before loading the scene")]
    public bool fadeOut;
    [EnableIf(nameof(fadeOut)), Tooltip("Duration of the fade-out transition in seconds.")]
    public float fadeOutDuration = 0.5f;

    [Tooltip("If true, the the Transition Overlay will fade the viewport in after loading the scene")]
    public bool fadeIn;
    [EnableIf(nameof(fadeIn)), Tooltip("Duration of the fade-in transition in seconds.")]
    public float fadeInDuration = 0.5f;
    [DisableIf(nameof(fadeIn)), Tooltip("If true, the Transition Overlay will be disabled after a fade out completes. This is ignored if [Fade In] is true")]
    public bool disableOverlayAfterFadeOut = true;

    [Header("Network Settings")]

    public ReplaceOption replaceOption;
    //public bool movePlayers = false;

    [Space(10)]

    public NetworkSceneType networkSceneType = NetworkSceneType.Global;

    [EnableIf(nameof(networkSceneType), NetworkSceneType.Connection), Tooltip("If true, when no connections are passed in, this scene will be loaded for all connections. If false, it will be \"Preloaded\" by the Server with no connections. This only applies when loading as a Connection scene.")]
    public bool loadConnectionScenesForAllConnectionsByDefault = false;

    [EnableIf(nameof(networkSceneType), NetworkSceneType.Connection), Tooltip("If true, the scene will be automatically unloaded when all connections no longer have visibility in it. This only applies when loading as a Connection scene.")]
    public bool automaticallyUnload = true;

    [Space(10)]

    [Tooltip("If set, this scene will be set as the active scene after loading. Overrides the 'Set As Active Scene' setting.")]
    public SceneReference preferredActiveSceneReference;

    [Header("Non-Network Settings")]
    public LoadSceneMode mode;
    public bool loadAsync = false;

    public event Action OnSceneLoaded;

    public void LoadScene()
    {
        if (fadeOut || fadeIn)
        {
            CoWorker.Work(DoFadeTransitionAndLoadScene());
        }
        else
        {
            CoWorker.Work(PerformSceneLoad());
        }
    }

    public void LoadNetworkScene()
    {
        if (!InstanceFinder.IsServerStarted)
            return;

        if (fadeOut || fadeIn)
        {
            CoWorker.Work(DoFadeTransitionAndLoadNetworkScene(null));
        }
        else
        {
            CoWorker.Work(PerformNetworkSceneLoad(null));
        }
    }

    public void LoadNetworkScene(NetworkConnection[] conns)
    {
        if (!InstanceFinder.IsServerStarted)
            return;

        if (fadeOut || fadeIn)
        {
            CoWorker.Work(DoFadeTransitionAndLoadNetworkScene(conns));
        }
        else
        {
            CoWorker.Work(PerformNetworkSceneLoad(conns));
        }
    }

    public void LoadNetworkScene(NetworkConnection conn)
    {
        LoadNetworkScene(new NetworkConnection[] { conn });
    }

    IEnumerator DoFadeTransitionAndLoadScene()
    {
        if (fadeOut)
        {
            yield return DoFadeOut(fadeOutDuration);
        }
        else if (fadeIn)
        {
            DoFadeOutImmediate();
            yield return null; // Wait a frame to ensure the overlay becomes active before proceeding
        }

        yield return PerformSceneLoad();

        if (fadeIn)
        {
            yield return DoFadeIn(fadeInDuration);
        }
        else if (fadeOut)
        {
            DoFadeInImmediate();
            yield return null; // Wait a frame to ensure the overlay becomes active before proceeding
        }
    }

    private IEnumerator DoFadeTransitionAndLoadNetworkScene(NetworkConnection[] conns)
    {
        if (fadeOut)
        {
            yield return DoFadeOut(fadeOutDuration);
        }
        else if (fadeIn)
        {
            DoFadeOutImmediate();
            yield return null; // Wait a frame to ensure the overlay becomes active before proceeding
        }

        yield return PerformNetworkSceneLoad(conns);

        if (fadeIn)
        {
            yield return DoFadeIn(fadeInDuration);
        }
        else if (fadeOut && disableOverlayAfterFadeOut)
        {
            DoFadeInImmediate();
            yield return null; // Wait a frame to ensure the overlay becomes active before proceeding
        }
    }

    IEnumerator DoFadeOut(float duration)
    {
        Debug.Log($"Load Scene Behavior: Fading out for {duration}s before loading scene {sceneReference.SceneName()}");

        if (Ref.TryGet<TransitionOverlay>(out var transitionOverlay))
        {
            transitionOverlay.SetDuration(duration);

            if (!transitionOverlay.active)
            {
                transitionOverlay.active = true;
                // Wait a frame to ensure the overlay becomes active before waiting for the duration
                yield return null;
            }

            while (transitionOverlay.isTransitioning)
                yield return null;
        }
    }

    IEnumerator DoFadeIn(float duration)
    {
        if (Ref.TryGet<TransitionOverlay>(out var transitionOverlay))
        {
            transitionOverlay.SetDuration(duration);

            if (transitionOverlay.active)
            {
                transitionOverlay.active = false;
                // Wait a frame to ensure the overlay becomes active before waiting for the duration
                yield return null;
            }

            while (transitionOverlay.isTransitioning)
                yield return null;
        }
    }

    void DoFadeOutImmediate()
    {
        if (Ref.TryGet<TransitionOverlay>(out var transitionOverlay))
        {
            transitionOverlay.SetDuration(0f);
            transitionOverlay.active = true;
        }
    }

    void DoFadeInImmediate()
    {
        if (Ref.TryGet<TransitionOverlay>(out var transitionOverlay))
        {
            transitionOverlay.SetDuration(0f);
            transitionOverlay.active = false;
        }
    }

    IEnumerator PerformSceneLoad()
    {
        return PerformSceneLoadInternal(() =>
        {
            Debug.Log($"Load Scene Behavior: Loading Scene - {sceneReference.SceneName()} ({mode}). Async: {loadAsync}");

            if (loadAsync)
            {
                UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneReference, mode);
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(sceneReference, mode);
            }
        });
    }

    IEnumerator PerformNetworkSceneLoad(NetworkConnection[] conns)
    {
        return PerformSceneLoadInternal(() =>
        {
            var sceneLoadData = new SceneLoadData(sceneReference.SceneName());

            //if (movePlayers)
            //{
            //    List<IPlayer> playersAndSpectators = Ref.Get<PlayerManager>().playersAndSpectators;
            //    NetworkObject[] playerNetworkObjects = playersAndSpectators.Where(pc => 
            //    {
            //        var nob = pc.NetworkObject;

            //        if (conns != null && conns.Length > 0 && !conns.Contains(nob.Owner))
            //        {
            //            return false; // Skip if the player is not in the specified connections
            //        }

            //        return nob;
            //    }).Select(obj => obj.NetworkObject).ToArray();

            //    sceneLoadData.MovedNetworkObjects = playerNetworkObjects;
            //}

            sceneLoadData.Options.AutomaticallyUnload = automaticallyUnload;

            if (preferredActiveSceneReference != null && !string.IsNullOrEmpty(preferredActiveSceneReference.ScenePath))
            {
                sceneLoadData.PreferredActiveScene = new(new(preferredActiveSceneReference.ScenePath));
            }
            else if (setAsActiveScene)
            {
                sceneLoadData.PreferredActiveScene = new(new(sceneReference.ScenePath));
            }

            sceneLoadData.ReplaceScenes = replaceOption;

            if (InstanceFinder.IsServerStarted)
            {
                //Debug.Log($"Load Scene Behavior: Loading Network Scene - {sceneReference.SceneName()} ({networkSceneType}). Moving Players: {(movePlayers ? sceneLoadData.MovedNetworkObjects.Length : 0)}, Replace Option: {replaceOption}.");
                Debug.Log($"Load Scene Behavior: Loading Network Scene - {sceneReference.SceneName()} ({networkSceneType}). Replace Option: {replaceOption}.");

                switch (networkSceneType)
                {
                    case NetworkSceneType.Global:
                        InstanceFinder.SceneManager.LoadGlobalScenes(sceneLoadData);
                        break;
                    case NetworkSceneType.Connection:
                        var connsToLoad = conns;
                        if (conns == null)
                            connsToLoad = loadConnectionScenesForAllConnectionsByDefault ? InstanceFinder.ServerManager.Clients.Values.ToArray() : new NetworkConnection[0];
                        InstanceFinder.SceneManager.LoadConnectionScenes(connsToLoad, sceneLoadData);
                        break;
                }
            }
        });
    }

    IEnumerator PerformSceneLoadInternal(Action loadSceneAction)
    {
        bool sceneLoaded = false;

        void SceneManager_sceneLoaded(Scene arg0, LoadSceneMode arg1)
        {
            if (arg0.name == sceneReference.SceneName())
            {
                if (setAsActiveScene)
                    UnityEngine.SceneManagement.SceneManager.SetActiveScene(arg0);

                OnSceneLoaded?.Invoke();
                sceneLoaded = true;
                UnityEngine.SceneManagement.SceneManager.sceneLoaded -= SceneManager_sceneLoaded;
            }
        }

        UnityEngine.SceneManagement.SceneManager.sceneLoaded += SceneManager_sceneLoaded;

        loadSceneAction.Invoke();

        while (!sceneLoaded)
            yield return null;
    }
}