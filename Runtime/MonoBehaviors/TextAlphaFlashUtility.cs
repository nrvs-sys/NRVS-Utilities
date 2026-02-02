using UnityEngine;
using TMPro;

[RequireComponent(typeof(TMP_Text))]
public class TextAlphaFlashUtility : MonoBehaviour
{
	[Header("Settings")]
	[SerializeField]
	private AnimationCurve flashCurve = new AnimationCurve(
		new Keyframe(0f, 1f),
		new Keyframe(1f, 0f)
	)
	{
		preWrapMode = WrapMode.Loop,
		postWrapMode = WrapMode.Loop
	};

	[SerializeField, Tooltip("A multiplier for speed for evaluating the flash curve")]
	private float flashSpeed = 1f;

	[SerializeField]
	private bool playOnStart = true;

	private float elapsedTime;
	private bool isFlashing;


	private TMP_Text tmpText;


	private void Awake()
	{
		tmpText = GetComponent<TMP_Text>();
	}

	private void Start()
	{
		if (playOnStart)
			StartFlash();
	}


	private void Update()
	{
		if (!isFlashing) return;

		// Advance our timer
		elapsedTime += Time.deltaTime;

		// Evaluate the alpha from the curve
		float alpha = flashCurve.Evaluate(elapsedTime * flashSpeed);

		SetTextAlpha(alpha);
	}

	/// <summary>
	/// Start the flash effect from the beginning
	/// </summary>
	public void StartFlash(float flashSpeed = -1f)
	{
		if (flashSpeed >= 0f)
			this.flashSpeed = flashSpeed;

		elapsedTime = 0f;
		isFlashing = true;
	}

	/// <summary>
	/// Stop the flash effect and reset the text alpha
	/// </summary>
	public void StopFlash()
	{
		isFlashing = false;
		SetTextAlpha(0f);
	}


	/// <summary>
	/// Apply alpha to current text color
	/// </summary>
	/// <param name="alpha"></param>
	private void SetTextAlpha(float alpha)
	{
		Color currentColor = tmpText.color;
		currentColor.a = alpha;
		tmpText.color = currentColor;
	}
}