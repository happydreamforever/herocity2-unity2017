using UnityEngine;
using System.Collections;

public class UIMoveingItem : MonoBehaviour {

    private static UIMoveingItem mInstance;

    public Camera uiCamera;

    Transform mTrans;
    UISprite mSprite;
    UIAtlas mAtlas;
    string mSpriteName;

    void Awake()
    {
        mInstance = this;
    }

    void OnDestroy()
    {
        mInstance = null;
    }
    // Use this for initialization
	void Start () {
        mTrans = transform;
        mSprite = GetComponentInChildren<UISprite>();
        mSpriteName = mSprite.spriteName;
        mAtlas = mSprite.atlas;
        mSprite.depth = 50;
        if (uiCamera == null)
            uiCamera = NGUITools.FindCameraForLayer(gameObject.layer);
	}
	
	// Update is called once per frame
	void Update () {

        if (mSprite.atlas != null)
        {

            Vector3 pos = Input.mousePosition;

            if (uiCamera != null)
            {
                pos.x = Mathf.Clamp01(pos.x / Screen.width);
                pos.y = Mathf.Clamp01(pos.y / Screen.height);

                mTrans.position = uiCamera.ViewportToWorldPoint(pos);

                if (uiCamera.orthographic)
                {
                    mTrans.localPosition = NGUIMath.ApplyHalfPixelOffset(mTrans.localPosition, mTrans.localScale);
                    mTrans.localPosition = new Vector3(mTrans.localPosition.x, mTrans.localPosition.y, -1);
                }
            }
            else
            {
                pos.x -= Screen.width * 0.5f;
                pos.y -= Screen.height * 0.5f;
                mTrans.localPosition = NGUIMath.ApplyHalfPixelOffset(pos, mTrans.localScale);
            }
        }
	}


    static public void Set(UIAtlas atlas, string sprite)
    {
        if (mInstance != null)
        {
            mInstance.mSprite.atlas = atlas;
            mInstance.mSprite.spriteName = sprite;
            mInstance.mSprite.MakePixelPerfect();
            mInstance.Update();
        }
    }

    static public void Clear()
    {
        if (mInstance != null)
        {
            mInstance.mSprite.atlas = mInstance.mAtlas;
            mInstance.mSprite.spriteName = mInstance.mSpriteName;
            mInstance.mSprite.MakePixelPerfect();
            mInstance.Update();
        }  
    }

}
