using System;
using UnityEngine;

public class MouseEventParam : EventManager.EventParamInterface
{
    public bool autoMove;
    public GameObject clickObj;
    public Vector3 clickPos = Vector3.zero;
    public float distance;
    public float[] pathArr;
}

