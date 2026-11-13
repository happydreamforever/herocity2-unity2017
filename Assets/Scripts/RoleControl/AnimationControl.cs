using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AnimationControl : MonoBehaviour
{
    private static AnimationControl mInstance;
    public static AnimationControl Instance
    {
        get
        {
            return mInstance;
        }
        set
        {
            mInstance = value;
        }
    }
    private string mAnimationOfName;            //需要播放的动画名

    private GameObject mAchieveAniOfCurPlayer;
    public GameObject GetAnimationOfCurPlayer
    {
        set
        {
            mAchieveAniOfCurPlayer=value;
        }
        get
        {
            return mAchieveAniOfCurPlayer;
        }
    }
    // Use this for initialization
    void Start()
    {
        mInstance = this;
        mAchieveAniOfCurPlayer = this.gameObject;
        GetComponent<Animation>()["stand"].speed = 1.5f;
        PlayAnimation(AllAnimationState.stand);
    }

    // Update is called once per frame
    void Update()
    {
        if (GetAnimationOfCurPlayer != null)
        {
            if (!GetAnimationOfCurPlayer.GetComponent<Animation>().isPlaying)
            {
                PlayAnimation(AllAnimationState.stand);
            }
        }
    }
    /// <summary>
    /// 播放动画
    /// </summary>
    /// <param name="animationState"></param>
    public void PlayAnimation(AllAnimationState animationState)
    {
        float seconds = 0.1f;
        switch (animationState)
        {
            case AllAnimationState.stand:
                mAnimationOfName = "stand";
                PlayAnimation(mAnimationOfName, seconds);
                break;
            case AllAnimationState.move:
                mAnimationOfName = "move";
                PlayAnimation(mAnimationOfName, seconds);
                break;
            case AllAnimationState.attack:
                mAnimationOfName = "attack";
                PlayAnimation(mAnimationOfName, seconds);
                break;
            case AllAnimationState.attacked:
                mAnimationOfName = "attacked";
                PlayAnimation(mAnimationOfName, seconds);
                break;
            case AllAnimationState.die:
                mAnimationOfName = "die";
                PlayAnimation(mAnimationOfName, seconds);
                break;
        }
    }

    /// <summary>
    /// 播放动画
    /// </summary>
    /// <param name="neadPlayAniName"></param>
    /// <param name="seconds"></param>
    public void PlayAnimation(string neadPlayAniName, float seconds)
    {
        if (GetAnimationOfCurPlayer == null)
        {
            return;
        }
        if (neadPlayAniName == "move")
        {
            GetAnimationOfCurPlayer.GetComponent<Animation>()["move"].speed = 2.0f;
        }
        GetAnimationOfCurPlayer.GetComponent<Animation>().CrossFade(neadPlayAniName, seconds);
        if (neadPlayAniName == "die")
        {
            if (ReadyToFight.Instance.mStartFightResData.ContainsKey(int.Parse(GetAnimationOfCurPlayer.name.Substring(4))))
                ReadyToFight.Instance.mStartFightResData.Remove(int.Parse(GetAnimationOfCurPlayer.name.Substring(4)));
        }
    }

    /// <summary>
    /// 要播放动画的GameObject
    /// </summary>
    /// <param name="aniPlayer"></param>
    /// <param name="animationState"></param>
    public void PlayAnimation(List<GameObject> aniPlayer, AllAnimationState animationState)
    {
        string aniName;
        switch (animationState)
        {
            case AllAnimationState.stand:
                aniName = "stand";
                foreach (GameObject obj in aniPlayer)
                {
                    if (obj == null)
                    {
                        continue;
                    }
                    obj.GetComponent<Animation>().Play(aniName);
                }
                break;
            case AllAnimationState.attacked:
                aniName = "attacked";
                foreach (GameObject obj in aniPlayer)
                {
                    if (obj == null)
                    {
                        continue;
                    }
                    obj.GetComponent<Animation>().Play(aniName);
                }
                break;
            case AllAnimationState.die:
                aniName = "die";
                foreach (GameObject obj in aniPlayer)
                {
                    if (obj == null)
                    {
                        continue;
                    }
                    obj.GetComponent<Animation>().Play(aniName);
                    if (ReadyToFight.Instance.mStartFightResData.ContainsKey(int.Parse(obj.name.Substring(4))))
                        ReadyToFight.Instance.mStartFightResData.Remove(int.Parse(obj.name.Substring(4)));
                }
                break;
        }
    }

    /// <summary>
    /// 删除玩家
    /// </summary>
    /// <param name="deadPlayerList"></param>
    public void DestoryDeadPlayer(List<GameObject> deadPlayerList,float delTimes)
    {
        foreach (GameObject obj in deadPlayerList)
        {
            if (obj != null)
            {
                if (ReadyToFight.Instance.mStartFightResData.ContainsKey(int.Parse(obj.name.Substring(4))))
                    ReadyToFight.Instance.mStartFightResData.Remove(int.Parse(obj.name.Substring(4)));
                Destroy(obj, delTimes);
            }
        }
    }
}
public enum AllAnimationState
{
    stand,
    move,
    attack,
    attacked,
    die,
}
