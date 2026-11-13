using UnityEngine;
using System.Collections;

public class ScreenAutoSize : MonoBehaviour {
    private float ScreenWidth = 1024f;
    private float ScreenHeight = 768f;

    public enum AutoType
    { 
        BGType,
        GrowthType,
    }
    public AutoType autotype = AutoType.BGType;
    private Transform mTransform;
    void Awake()
    {
        mTransform = transform;
        autoSize();
    }

    private void autoSize()
    {
        float widthLocalSize = (Screen.width  + 1f)/ ScreenWidth;
        float heightLocalSize = (Screen.height + 1f) / ScreenHeight;
        switch (autotype)
        { 
            case AutoType.BGType:
                mTransform.localScale = new Vector3(widthLocalSize, heightLocalSize, 0);
                break;
            case AutoType.GrowthType:
                float local = widthLocalSize > heightLocalSize ? widthLocalSize : heightLocalSize;
                mTransform.localScale = new Vector3(local, local, 0);
                break;
        }
    }

    void Update()
    {
        if (Application.isEditor)
        {
            autoSize();
        }
    }
}
