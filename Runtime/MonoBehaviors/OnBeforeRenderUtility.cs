using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class OnBeforeRenderUtility : MonoBehaviour
{
    public UnityEvent onBeforeRender;

    void OnEnable()
    {
        Application.onBeforeRender += Application_onBeforeRender;
    }

    void OnDisable()
    {
        Application.onBeforeRender -= Application_onBeforeRender;
    }


    private void Application_onBeforeRender()
	{
        onBeforeRender?.Invoke();
    }
}