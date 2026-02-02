using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Controls;
using UnityEngine.Events;
using System.Collections.Generic;
using System;
using UnityEngine.InputSystem.Utilities;

/// <summary>
/// Tracks button presses for a password sequence and fires an event when it's complete
/// </summary>
public class PasswordUtility : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("The sequence of button names (e.g. \"A\", \"B\", \"X\", \"Y\", etc.) that comprise the password")]
    [SerializeField] private List<string> passwordSequence = new List<string>();

    [SerializeField] private bool debugButtonPresses;

    [Header("Events")]
    [Tooltip("Fired when the password sequence has been completed")]
    [SerializeField] private UnityEvent onPasswordCompleted;

    // Tracks the current progress in the sequence.
    private int currentIndex = 0;

    private IDisposable m_EventListener;

    private void OnEnable()
    {
        m_EventListener = InputSystem.onEvent.SelectMany(GetPressedControls).Call(ProcessButtonPress);
    }

    private void OnDisable()
    {
        m_EventListener.Dispose();
    }

    private void ProcessButtonPress(InputControl button)
    {
        string pressedButton = button.displayName;

        if (debugButtonPresses)
            Debug.Log($"Password Utility: Button pressed - {pressedButton}. magnitude: {button.magnitude}, isPressed: {button.IsPressed()}");

        // Check if the pressed button matches the next expected value in the sequence.
        if (currentIndex < passwordSequence.Count &&
            string.Equals(pressedButton, passwordSequence[currentIndex], System.StringComparison.OrdinalIgnoreCase))
        {
            currentIndex++;

            // If the full sequence has been entered...
            if (currentIndex >= passwordSequence.Count)
            {
                Debug.Log("Password sequence completed");
                onPasswordCompleted?.Invoke();
                currentIndex = 0; // Reset sequence for future attempts.
            }
        }
        else
        {
            // Reset the sequence if the wrong button was pressed.
            currentIndex = 0;

            // Optionally, if the current button is the first in the sequence, start the sequence over.
            if (passwordSequence.Count > 0 &&
                string.Equals(pressedButton, passwordSequence[0], System.StringComparison.OrdinalIgnoreCase))
            {
                currentIndex = 1;
            }
        }
    }

    private IEnumerable<InputControl> GetPressedControls(InputEventPtr eventPtr)
    {
        if (eventPtr.type != StateEvent.Type && eventPtr.type != DeltaStateEvent.Type)
            yield break;

        foreach (var control in eventPtr.EnumerateControls(InputControlExtensions.Enumerate.IgnoreControlsInCurrentState))
        {
            // Only track button controls
            bool isButton = control is ButtonControl;

            // Only track button presses not actively pressed
            bool isPressed = control.IsPressed();

            // Ignore touch related controls (Quest controllers for example have tracking for simply touching a button or stick)
            bool isTouchControl = control.name.ToLower().Contains("touch");

            if (!isButton || isPressed || isTouchControl)
                continue;
            
            yield return control;
        }
    }
}