using UnityEngine;
using System.Collections;

public class ScreenEvent : MonoBehaviour {
    public delegate void ScreenChangeEvent(Vector2 screen);
    public static ScreenChangeEvent OnScreenChangEvent;
    private Vector2 afterVector;
	// Use this for initialization
	void Start () {
        afterVector = new Vector2(Screen.width, Screen.height);
	}
	
	// Update is called once per frame
	void Update () {
        if (afterVector.x != Screen.width || afterVector.y != Screen.height)
        {
            afterVector = new Vector2(Screen.width, Screen.height);
            if (OnScreenChangEvent != null)
            {
                OnScreenChangEvent(afterVector);
            }
        }
	}
}
