using UnityEngine;
using System.Collections;
using System;

public class LoopTimerAttach : MonoBehaviour {

    bool didInit = false;
    public event Action<MonoBehaviour> enableHandler;
    public event Action<MonoBehaviour> destroyHander;


    void OnEnable()
    {
        if (!didInit)
        {
            didInit = true;
            return;
        }
        if (enableHandler != null)
            enableHandler(this);
    }

    void OnDestroy()
    {
        if (destroyHander != null)
            destroyHander(this);
    }
}
