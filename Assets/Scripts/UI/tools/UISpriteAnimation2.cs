using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class UISpriteAnimation2 : MonoBehaviour
{
    public int fps = 30;
    public string mPrefix = "";
    public bool mLoop = true;

    List<string> mSpriteNames = new List<string>();
    UISprite mSprite;
    public int frames { get { return mSpriteNames.Count; } }
    public int FPS
    {
        get { return fps; }
        set { fps = value; }
    }
	// Use this for initialization
	void Start () {
        RebuildSpriteList();
	}
    void RebuildSpriteList()
    {
        if (mSprite == null) mSprite = GetComponent<UISprite>();
        mSpriteNames.Clear();

        if (mSprite != null && mSprite.atlas != null)
        {
            List<UIAtlas.Sprite> sprites = mSprite.atlas.spriteList;
            string[] mPrefixArray = mPrefix.Split(';');
            for (int idx = 0; idx < mPrefixArray.Length; idx++)
            {
                for (int i = 0, imax = sprites.Count; i < imax; ++i)
                {
                    UIAtlas.Sprite sprite = sprites[i];
                    if (!string.IsNullOrEmpty(mPrefixArray[idx]))
                    {
                        if (sprite.name.StartsWith(mPrefixArray[idx]))
                        {
                            mSpriteNames.Add(sprite.name);    
                        }
                    }
                }
            }
            mSpriteNames.Sort();
        }
    }
    bool mActive = true;
    public bool isPlaying { get { return mActive; } }

    float mDelta = 0f;
    int mIndex = 0;
    public bool loop { get { return mLoop; } set { mLoop = value; } }
    void Update()
    {
        if (mActive && mSpriteNames.Count > 1 && Application.isPlaying && fps > 0f)
        {
            mDelta += Time.deltaTime;
            float rate = 1f / fps;

            if (rate < mDelta)
            {

                mDelta = (rate > 0f) ? mDelta - rate : 0f;
                if (++mIndex >= mSpriteNames.Count)
                {
                    mIndex = 0;
                    mActive = loop;
                }

                if (mActive)
                {
                    mSprite.spriteName = mSpriteNames[mIndex];
                    mSprite.MakePixelPerfect();
                }
            }
        }
    }
}
