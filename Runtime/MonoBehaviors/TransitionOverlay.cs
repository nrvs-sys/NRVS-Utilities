using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TransitionOverlay : MonoBehaviour
{
	[Header("Events")]
	public UnityEvent<bool> onActiveChanged;

	[SerializeField]
	AnimationCurve defaultTransitionCurve = AnimationCurve.Linear(0, 0, 1, 1);

	Material transitionMaterial;
	Renderer transitionRenderer;

	int colorHash = Shader.PropertyToID("_Color");

	bool _active = true;
	public bool active
	{
		get => _active;
		set
		{
			if (_active == value)
				return;

			_active = value;

			if (transitionCoroutine != null)
				StopCoroutine(transitionCoroutine);

			transitionCoroutine = StartCoroutine(DoTransition(_active));

			onActiveChanged?.Invoke(_active);

			Debug.Log($"Transition Overlay: Set Active - {_active}");
		}
	}

	// Check if the animator is currently in a state tagged as "Transitioning"
	public bool isTransitioning { get; private set; } = false;

	Coroutine transitionCoroutine;

	Coroutine sequenceCoroutine;

	float duration = 1f;

	void Awake()
	{
		transitionRenderer = GetComponent<Renderer>();
		if (transitionRenderer != null)
		{
			transitionMaterial = transitionRenderer.material;
		}
		else
		{
			Debug.LogError("TransitionOverlay: No Renderer component found.");
		}
	}

	void Start()
	{
		Ref.Register<TransitionOverlay>(this);

		active = false;
	}

	void OnDestroy()
	{
		Ref.Unregister<TransitionOverlay>(this);
	}

	/// <summary>
	/// Plays a sequence that sets the overlay active, waits 1 second, then sets it inactive
	/// </summary>
	public Coroutine PlayTeleportSequence() => PlaySequence(1f);

	public Coroutine PlaySequence(float duration)
	{
		if (sequenceCoroutine != null)
			return sequenceCoroutine;
		return sequenceCoroutine = StartCoroutine(DoPlaySequence(duration));
	}

	IEnumerator DoPlaySequence(float duration)
	{
		SetDuration(duration);

		active = true;

		yield return new WaitForSeconds(duration);

		active = false;

		sequenceCoroutine = null;
	}

	public void SetActive(bool active) => this.active = active;

	public void SetDuration(float duration) => this.duration = duration;

	public void SetColor(Color color)
	{
		// Get a version of the color with the same alpha as the current color
		var currentColor = transitionMaterial.GetColor(colorHash);
		color.a = currentColor.a;

		transitionMaterial.SetColor(colorHash, color);
	}

	// Converting from animator approach to Coroutine approach
	// Animates alpha based on transitioning in or out
	IEnumerator DoTransition(bool active)
	{
		isTransitioning = true;

		var t = 0f;

		if (duration <= 0f)
		{
			FinishTransition(active);
			yield break;
		}

		transitionRenderer.enabled = true;

		var startColor = transitionMaterial.GetColor(colorHash);
		startColor.a = active ? 0f : 1f;
		transitionMaterial.SetColor(colorHash, startColor);

		var lastDuration = duration;

		while (t < duration)
		{
			yield return null;

			// In case duration was changed mid-transition, scale t to be the same proportion of the new duration
			if (!Mathf.Approximately(lastDuration, duration))
			{
				var nt = Mathf.Clamp01(t / lastDuration);
				t = nt * duration;
				lastDuration = duration;
			}

			t += Time.deltaTime;
			var normalizedTime = Mathf.Clamp01(t / duration);
			var curveValue = defaultTransitionCurve.Evaluate(normalizedTime);
			var alpha = active ? curveValue : 1f - curveValue;
			var currentColor = transitionMaterial.GetColor(colorHash);
			currentColor.a = alpha;

			transitionMaterial.SetColor(colorHash, currentColor);
		}

		FinishTransition(active);
	}

	void FinishTransition(bool active)
	{
		var finalColor = transitionMaterial.GetColor(colorHash);
		finalColor.a = active ? 1f : 0f;
		transitionMaterial.SetColor(colorHash, finalColor);
		transitionRenderer.enabled = active;

		isTransitioning = false;
	}
}
