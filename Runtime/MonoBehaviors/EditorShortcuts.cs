using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class EditorShortcuts : MonoBehaviour
{
    [Serializable]
    public class EditorShortcutsData
    {
        public Key keyCode;

        [Space(10)]
        public bool requireControl;
        public bool requireShift;
        public bool requireAlt;

        [Space(10)]
        public UnityEvent onShortcutPressed;
    }

    [SerializeField]
    List<EditorShortcutsData> editorShortcuts = new();

#if UNITY_EDITOR

    void Update()
    {
        if (Keyboard.current == null)
            return;

        var controlPressed = Keyboard.current.leftCtrlKey.isPressed || Keyboard.current.rightCtrlKey.isPressed;
        var shiftPressed = Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed;
        var altPressed = Keyboard.current.leftAltKey.isPressed || Keyboard.current.rightAltKey.isPressed;

        foreach (var shortcut in editorShortcuts)
        {
            var newKey = shortcut.keyCode;
            if (newKey == default)
                continue;

            if (Keyboard.current[newKey].wasPressedThisFrame &&
                (shortcut.requireControl == controlPressed) &&
                (shortcut.requireShift == shiftPressed) &&
                (shortcut.requireAlt == altPressed))
            {
                shortcut.onShortcutPressed.Invoke();
            }
        }
    }

    private UnityEngine.InputSystem.Key ConvertKey(KeyCode legacyKey)
    {
        if (Enum.TryParse(legacyKey.ToString(), out UnityEngine.InputSystem.Key newKey))
        {
            return newKey;
        }
        return default;
    }
#endif
}
