using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class UnityEventUtility : MonoBehaviour
{
	[Header("Lifecycle Events")]

	public UnityEvent onAwake;
	public UnityEvent onEnable;
	public UnityEvent onDisable;
	public UnityEvent onStart;
    public UnityEvent onDestroy;

    [Header("Update Events")]

    public UnityEvent onUpdate;
	public UnityEvent onFixedUpdate;
	public UnityEvent onLateUpdate;

	[Header("Application Events")]

	public UnityEvent<bool> onApplicationFocus;
	public UnityEvent<bool> onApplicationPause;
	public UnityEvent onApplicationQuit;

    private void Awake() => onAwake?.Invoke();
	private void OnEnable() => onEnable?.Invoke();
	private void OnDisable() => onDisable?.Invoke();
	private void Start() => onStart?.Invoke();
    private void OnDestroy() => onDestroy?.Invoke();

    private void Update() => onUpdate?.Invoke();
	private void FixedUpdate() => onFixedUpdate?.Invoke();
	private void LateUpdate() => onLateUpdate?.Invoke();

	private void OnApplicationFocus(bool hasFocus) => onApplicationFocus?.Invoke(hasFocus);
	private void OnApplicationPause(bool pauseStatus) => onApplicationPause?.Invoke(pauseStatus);
	private void OnApplicationQuit() => onApplicationQuit?.Invoke();
}