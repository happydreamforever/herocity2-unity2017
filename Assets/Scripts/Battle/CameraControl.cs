using UnityEngine;
using System.Collections;

public class CameraControl : MonoBehaviour
{
    static private CameraControl mInstance;
    static public CameraControl Instance
    {
        set
        {
            mInstance = value;
        }
        get
        {
            return mInstance;
        }
    }

    public GameObject mainCamera;
    public GameObject mLeftCamera;
    public GameObject mRightCamera;

    public GameObject mLeftHero;
    public GameObject mRightHero;

    // Use this for initialization
    void Start()
    {
        mInstance = this;
        mainCamera = GameObject.Find("Main Camera");
        mLeftCamera = GameObject.Find("CameraLeft");
        mRightCamera = GameObject.Find("CameraRight");
        mLeftHero = GameObject.Find("LeftHero");
        mRightHero = GameObject.Find("RightHero");
        ShowMainCamera();
    }

    /// <summary>
    /// 显示主相机
    /// </summary>
    public void ShowMainCamera()
    {
        //mLeftCamera.SetActive(false);
        mainCamera.SetActive(true);
       // mRightCamera.SetActive(false);
        //mIsLeft = false;
    }

    /// <summary>
    /// 显示左边相机
    /// </summary>
    public void ShowLeftCamera()
    {
        //mLeftCamera.SetActive(true);
        ////mainCamera.SetActive(false);
        //mRightCamera.SetActive(false);
        //AnimationControl.Instance.GetAnimationOfCurPlayer = mLeftHero;
        //AnimationControl.Instance.PlayAnimation(AllAnimationState.attack);
    }

    /// <summary>
    /// 显示右边相机
    /// </summary>
    public void ShowRightCamera()
    {
        //mLeftCamera.SetActive(false);
        ////mainCamera.SetActive(false);
        //mRightCamera.SetActive(true);
        //AnimationControl.Instance.GetAnimationOfCurPlayer = mRightHero;
        //AnimationControl.Instance.PlayAnimation(AllAnimationState.attack);
    }
}
