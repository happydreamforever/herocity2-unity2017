using System;
using UnityEngine;

public class ActorBehaviourEvent : MonoBehaviour
{
    private object _view;
    public string ActorInfo = string.Empty;

    public void SetView(object view)
    {
        this._view = view;
    }

    public object actorView
    {
        get
        {
            return this._view;
        }
    }
}

