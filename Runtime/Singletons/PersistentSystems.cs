// jlink, 5-31-2019

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


	public class PersistentSystems : Singleton<PersistentSystems>
	{
		protected override void OnSingletonInitialized()
		{
			DontDestroyOnLoad(gameObject);
		}
	}
