using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MonobehaviorEvents : MonoBehaviour
{
	[Header("Events")]
    public UnityEvent onAwake;
    public UnityEvent onEnable;
    public UnityEvent onDisable;
	public UnityEvent onStart;
	public UnityEvent onDestroy;

    private void Awake() => onAwake?.Invoke();
    private void OnEnable()  => onEnable?.Invoke();
    private void OnDisable() => onDisable?.Invoke();
	private void Start()     => onStart?.Invoke();
	private void OnDestroy() => onDestroy?.Invoke();
}