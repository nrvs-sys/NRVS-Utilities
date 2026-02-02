using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AnimationEventUtility : MonoBehaviour
{
	[SerializeField]
	private List<UnityEvent> events = new List<UnityEvent>();

	public void TriggerEvent(int index)
	{
		if (index < 0 || index >= events.Count)
		{
			Debug.LogWarning("Event index out of range: " + index);
			return;
		}

		events[index].Invoke();
	}
}