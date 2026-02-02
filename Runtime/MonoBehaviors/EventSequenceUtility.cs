using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class EventSequenceUtility : MonoBehaviour
{
	[System.Serializable]
	public class DelayedEvent
	{
		public float delay;
		public UnityEvent eventToFire;
	}

	public DelayedEvent[] events;
	public UnityEvent onComplete;

	private IEnumerator Start()
	{
		foreach (var delayedEvent in events)
		{
			yield return new WaitForSeconds(delayedEvent.delay);

			delayedEvent.eventToFire?.Invoke();
		}

		onComplete?.Invoke();
	}
}