using System.Collections;
using System.Collections.Generic;
using UnityEngine;


	public class DamageFlash : MonoBehaviour
	{
		[Header("Settings")]
		public AnimationCurve flashCurve = AnimationCurve.Linear(0, 1, 0.3f, 0);

		[Header("Components")]
		public List<Renderer> renderers;


		private Coroutine flashCoroutine;


		public void Flash()
		{
			if (flashCoroutine != null)
				StopCoroutine(flashCoroutine);

			flashCoroutine = StartCoroutine(DoFlash());
		}

		private IEnumerator DoFlash()
		{
			float position = 0f;
			float duration = flashCurve.keys[flashCurve.length - 1].time;

			while (position < duration)
			{
				float flashValue = flashCurve.Evaluate(position);

				SetOverlayColors(flashValue);

				position += Time.deltaTime;

				yield return null;
			}

			SetOverlayColors(0f);
		}

		private void SetOverlayColors(float value)
		{
			foreach (Renderer renderer in renderers)
			{
				renderer.material.SetColorAlpha("_Overlay_Color", value);
			}
		}
	}

