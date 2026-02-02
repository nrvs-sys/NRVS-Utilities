using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using System;
using UnityEngine.Localization;
using UnityEngine.ResourceManagement.AsyncOperations;

[CreateAssetMenu(fileName = "Display Utility_ New", menuName = "Utilities/Display Utility")]
public class DisplayUtility : ScriptableObject
{
    [Header("Settings")]
    public List<FullScreenModeName> fullScreenModeNames = new List<FullScreenModeName>();

    [Header("Events")]
    public UnityEvent onDisplayChanged;
    public UnityEvent onResolutionChanged;
    public UnityEvent onFullscreenModeChanged;

    readonly FullScreenMode[] fullScreenModes = new[]
    {
        FullScreenMode.Windowed,
        FullScreenMode.FullScreenWindow,
#if UNITY_STANDALONE_WIN
        FullScreenMode.ExclusiveFullScreen, // Exclusive full screen is only supported on Windows Standalone player
#endif
#if UNITY_STANDALONE_OSX
        FullScreenMode.MaximizedWindow, // Maximized window is only supported on macOS Standalone player
#endif
    };

    [Serializable]
    public class FullScreenModeName
	{
        public FullScreenMode fullScreenMode;
        public LocalizedString nameString;
	}

    // Cache for localized full screen mode names
    private List<string> fullScreenModeNameCache = new List<string>();

    List<DisplayInfo> displays = new List<DisplayInfo>();

    bool moveWindowInProgress = false;

    private void OnEnable()
    {
        // Initialize the cache
        InitializeDisplays();
        InitializeFullScreenModeNameCache();
    }

    public FullScreenMode[] GetFullScreenModes() => fullScreenModes;

    public List<string> GetFullScreenModeNames() => fullScreenModeNameCache;

    public Resolution[] GetResolutions() => Screen.resolutions;

    public List<DisplayInfo> GetDisplays() => displays;

    public int GetCurrentFullScreenModeIndex()
    {
        var currentFullScreenMode = Screen.fullScreenMode;
        var currentFullScreenModeIndex = 0;

        for (int i = 0; i < fullScreenModes.Length; i++)
        {
            if (fullScreenModes[i] == currentFullScreenMode)
            {
                currentFullScreenModeIndex = i;
                break;
            }
        }

        return currentFullScreenModeIndex;
    }

    public int GetCurrentResolutionIndex()
    {
        var currentResolution = Screen.currentResolution;
        var currentResolutionIndex = 0;
        var resolutions = Screen.resolutions;
        
        for (int i = 0;i < resolutions.Length; i++)
        {
            var resolution = resolutions[i];
            
            if (
                resolution.width == currentResolution.width && 
                resolution.height == currentResolution.height && 
                resolution.refreshRateRatio.Equals(currentResolution.refreshRateRatio)
                )
                currentResolutionIndex = i;
        }

        return currentResolutionIndex;
    }

    public int GetCurrentDisplayIndex()
    {
        var currentDisplay = Screen.mainWindowDisplayInfo;
        var currentDisplayIndex = 0;

        for (int i = 0; i < displays.Count; i++)
        {
            var display = displays[i];

            if (display.Equals(currentDisplay))
                currentDisplayIndex = i;
        }

        return currentDisplayIndex;
    }

    public void SetFullScreenMode(FullScreenMode mode)
    {
        Screen.fullScreenMode = mode;
        onFullscreenModeChanged?.Invoke();
    }

    public void SetFullScreenMode(int index) => SetFullScreenMode(fullScreenModes[index]);

    public void SetResolution(Resolution resolution)
    {
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreenMode, resolution.refreshRateRatio);
        onResolutionChanged?.Invoke();
    }

    public void SetResolution(int index) => SetResolution(Screen.resolutions[index]);

    public void SetDisplay(DisplayInfo display)
    {
        if (moveWindowInProgress) return;

        CoWorker.Work(MoveToDisplay(display));
    }

    public void SetDisplay(int index) => SetDisplay(displays[index]);

    private IEnumerator MoveToDisplay(DisplayInfo display)
    {
        moveWindowInProgress = true;

        try
        {
            Debug.Log($"Moving window to {display.name}");

            var targetCoordinates = new Vector2Int(0, 0);
            if (Screen.fullScreenMode != FullScreenMode.Windowed)
            {
                // Target the center of the display
                targetCoordinates.x += display.width / 2;
                targetCoordinates.y += display.height / 2;
            }

            var moveOperation = Screen.MoveMainWindowTo(display, targetCoordinates);
            yield return moveOperation;
        }
        finally
        {
            moveWindowInProgress = false;

            onDisplayChanged?.Invoke();
        }
    }

    private void InitializeDisplays()
    {
        displays.Clear();

        // `Screen.GetDisplayLayout` is *not* supported on Android platform
#if !UNITY_ANDROID
        // Add all available displays
        Screen.GetDisplayLayout(displays);

        // Ensure at least one display is available
        if (displays.Count == 0)
        {
            // Add a default display if none are found (this should not normally happen)
            displays.Add(new DisplayInfo { name = "Default Display", width = Screen.currentResolution.width, height = Screen.currentResolution.height, refreshRate = Screen.currentResolution.refreshRateRatio });
        }
#endif
    }

    public void InitializeFullScreenModeNameCache()
    {
        // Clear the cache in case of re-initialization
        fullScreenModeNameCache.Clear();

        foreach (var modeName in fullScreenModeNames)
        {
            // Fetch the localized string asynchronously
            modeName.nameString.StringChanged += (localizedString) =>
            {
                if (fullScreenModeNameCache.Contains(localizedString))
                    return; // Avoid duplicates

                fullScreenModeNameCache.Add(localizedString);
            };

            // Trigger the initial fetch
            modeName.nameString.GetLocalizedStringAsync().Completed += (handle) =>
            {
                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    if (fullScreenModeNameCache.Contains(handle.Result))
                        return; // Avoid duplicates

                    fullScreenModeNameCache.Add(handle.Result);
                }
                else
                {
                    Debug.LogError($"Failed to load localized string for FullScreenMode: {modeName.fullScreenMode}");

                    // Fallback to default names if localization fails
                    string modeNameText = null;

                    switch (modeName.fullScreenMode)
                    {
                        case FullScreenMode.ExclusiveFullScreen:
                            modeNameText = "FullScreen";
                            break;
                        case FullScreenMode.FullScreenWindow:
                            modeNameText = "Borderless FullScreen";
                            break;
                        case FullScreenMode.MaximizedWindow:
                            modeNameText = "Maximized";
                            break;
                        case FullScreenMode.Windowed:
                            modeNameText = "Windowed";
                            break;
                        default:
                            modeNameText = "Unknown FullScreen Mode";
                            break;
                    }

                    if (!modeNameText.IsNullOrEmpty() && !fullScreenModeNameCache.Contains(modeNameText))
                        fullScreenModeNameCache.Add(modeNameText);
                }
            };
        }
    }
}
