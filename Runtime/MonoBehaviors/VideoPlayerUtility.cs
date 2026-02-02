using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class VideoPlayerUtility : MonoBehaviour
{
	[Header("Settings")]
	public float startTime;


	private VideoPlayer videoPlayer;


	private void Awake()
	{
		videoPlayer = GetComponent<VideoPlayer>();
	}

	private void Start()
	{
		videoPlayer.time = startTime;
	}


	public void SetTime(float time) => videoPlayer.time = time;
}