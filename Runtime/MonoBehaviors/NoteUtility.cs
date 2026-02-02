using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Used to display notes on GameObjects in the inspector
/// </summary>
public class NoteUtility : MonoBehaviour
{
	[TextArea(1, 100)] public string note;
}