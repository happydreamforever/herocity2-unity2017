using UnityEngine;
using System.Collections;
using System;

public class UIPageTurning : MonoBehaviour {

    public enum Direction
    {
        Previous = 0,
        Next = 1
    }
    public Direction direction = Direction.Next;

    public MonoBehaviour button;

    public Action<Direction> action;

    void Awake()
    {
        if (button == null)
        {
            button = GetComponent<UIButton>();

            if (button == null)
                button = GetComponent<UIImageButton>();

            if (button == null)
            {
                Debug.LogWarning(GetType() + " requires " + typeof(UIButton) + " or " + typeof(UIImageButton) + " on the same object in order to work", this);
                enabled = false;
                return;
            }
        }
    }

    public void IsEnabled(bool enable)
    {
        if (button == null)
            return;
        if (button is UIButton)
            (button as UIButton).isEnabled = enable;
        else if (button is UIImageButton)
            (button as UIImageButton).isEnabled = enable;
    }
}
