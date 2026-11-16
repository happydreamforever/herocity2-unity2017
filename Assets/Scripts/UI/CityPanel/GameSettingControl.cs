using UnityEngine;
using System.Collections;

public class GameSettingControl : MonoBehaviour
{
    Transform myTransform = null;

    UILabel mTitleLabel = null;
    Transform mClosePanel = null;

    Transform mGameMusicButton = null;
    UILabel mGameMusic = null;

    UILabel mMusicEffect = null;
    Transform mMusicEffectButton = null;

    Transform mChangeUser = null;
    Transform mFlexibleNotice = null;
    Transform mGameHelp = null;
    Transform mVersionLog = null;

    public string mGameMusicOnOrOff = "GameMusicOnOrOff";
    public string mMusicEffectOnOrOff = "MusicEffectOnOrOff";

    // Use this for initialization
    void Awake()
    {
        if (Utility.GetPlayerPrefs(mGameMusicOnOrOff) == "")
            Utility.SetPlayerPrefs(mGameMusicOnOrOff, "On");
        if (Utility.GetPlayerPrefs(mMusicEffectOnOrOff) == "")
            Utility.SetPlayerPrefs(mMusicEffectOnOrOff, "On");
        Initialization();
        SetGameMusicType();
        SetMusicEffectType();
    }

    /// <summary>
    /// 初始化
    /// </summary>
    void Initialization()
    {
        myTransform = this.transform;

        mTitleLabel = myTransform.Find("TitleLabel").GetComponent<UILabel>();
        mTitleLabel.text = Global.Text.GetText("GameSetLabel");
        mClosePanel = myTransform.Find("CloseButton");
        UIEventListener.Get(mClosePanel.gameObject).onClick += OnClick;

        mGameMusic = myTransform.Find("GameMusic").GetComponent<UILabel>();
        mGameMusic.text = Global.Text.GetText("GameSetMusic");
        mGameMusicButton = myTransform.Find("GameMusicButton");
        UIEventListener.Get(mGameMusicButton.gameObject).onClick += OnClick;

        mMusicEffect = myTransform.Find("MusicEffect").GetComponent<UILabel>();
        mMusicEffect.text = Global.Text.GetText("MusicEffect");
        mMusicEffectButton = myTransform.Find("MusicEffectButton");
        UIEventListener.Get(mMusicEffectButton.gameObject).onClick += OnClick;

        mChangeUser = myTransform.Find("ChangeUser");
        mChangeUser.Find("Label").GetComponent<UILabel>().text = Global.Text.GetText("ChangeUser");
        UIEventListener.Get(mChangeUser.gameObject).onClick += OnClick;

        mFlexibleNotice = myTransform.Find("FlexibleNotice");
        mFlexibleNotice.Find("Label").GetComponent<UILabel>().text = Global.Text.GetText("FlexibleNotice");
        UIEventListener.Get(mFlexibleNotice.gameObject).onClick += OnClick;

        mGameHelp = myTransform.Find("GameHelp");
        mGameHelp.Find("Label").GetComponent<UILabel>().text = Global.Text.GetText("GameHelp");
        UIEventListener.Get(mGameHelp.gameObject).onClick += OnClick;

        mVersionLog = myTransform.Find("VersionLog");
        mVersionLog.Find("Label").GetComponent<UILabel>().text = Global.Text.GetText("VersionLog");
        UIEventListener.Get(mVersionLog.gameObject).onClick += OnClick;

        // Leave the button's arrow ornaments clear while retaining each full caption.
        Transform[] buttons = { mChangeUser, mFlexibleNotice, mGameHelp, mVersionLog };
        foreach (Transform button in buttons)
            EnglishUILayout.FitSingleLine(button.Find("Label").GetComponent<UILabel>(), 128f, 18f);
    }

    void OnClick(GameObject go)
    {
        if (go.name != "CloseButton")
        {
            AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        }
        switch (go.name)
        {
            case "CloseButton":
                GUIManager.Instance.RemoveUIView(UIConfig.GameSetting);
                break;
            case "GameMusicButton":
                SetGameMusic();
                break;
            case "MusicEffectButton":
                SetMusicEffect();
                break;
            case "ChangeUser":
                DialogBoxControl dbc = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
                dbc.ShowButton(true);
                dbc.SetDialogBoxContent(Global.Text.GetText("BackToLogin"));
                dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, EnsureFunc);
                break;
            case "FlexibleNotice":
                //GUIManager.Instance.ShowDialogBox(Global.Text.GetText("Prompt_ThisFunctionNotOpen"));
                GUIManager.Instance.AddUIView(UIConfig.GiftPanel);
                break;
            case "GameHelp":
                GUIManager.Instance.ShowDialogBox(Global.Text.GetText("Prompt_ThisFunctionNotOpen"));
                break;
            case "VersionLog":
                GUIManager.Instance.RemoveUIView(UIConfig.GameSetting);
                GUIManager.Instance.GetUIView(UIConfig.GMCCPanel).GetComponent<GMCCControl>().ShowSelectPanel(true);
                break;
        }
    }

    void EnsureFunc(GameObject go)
    {
#if PLATFORM_CJG && UNITY_ANDROID && !UNITY_EDITOR && COH_LEGACY_ANDROID_SDK
        ServerOption.Is_Open_CJG_SHOP = true;
        PluginTools.OpenCJGShop("CJGCallBack");
#endif
        ChangerSceneParam sceneParam = new ChangerSceneParam();
        sceneParam.ChangerScene = UIConfig.GameStartScenes;
        sceneParam.AssetList = null;
        sceneParam.LoadSceneName = UIConfig.GameLoginScenes;
        Client.network.ReConnect(); //关闭Socket
        EventManager.PostEvent(ObjectEvent.CHARACHER_SCENE, sceneParam);
        GameSystemControl control = ControlManager.GetControl<GameSystemControl>();
        if (control != null)
        {
            control.ColseTryConnect();
        }
        PlatformLink.Logout();
    }

    /// <summary>
    /// 设置游戏音乐的当前状态
    /// </summary>
    private void SetGameMusicType()
    {
        if (Utility.GetPlayerPrefs(mGameMusicOnOrOff) == "Off")
        {
            Transform mSprite = mGameMusicButton.Find("Sprite");
            mGameMusicButton.Find("Background").GetComponent<UISprite>().spriteName = "hero_shezhi_di_01";
            Vector3 posTo = new Vector3(-37, mSprite.localPosition.y, mSprite.localPosition.z);
            TweenPosition.Begin(mSprite.gameObject, 0.1f, posTo);
        }
        else
        {
            Transform mSprite = mGameMusicButton.Find("Sprite");
            mGameMusicButton.Find("Background").GetComponent<UISprite>().spriteName = "hero_shezhi_di_00";
            Vector3 posTo = new Vector3(37, mSprite.localPosition.y, mSprite.localPosition.z);
            TweenPosition.Begin(mSprite.gameObject, 0.1f, posTo);
        }
    }

    /// <summary>
    /// 设置游戏音效状态
    /// </summary>
    private void SetMusicEffectType()
    {
        if (Utility.GetPlayerPrefs(mMusicEffectOnOrOff) == "Off")
        {
            Transform mSprite = mMusicEffectButton.Find("Sprite");
            mMusicEffectButton.Find("Background").GetComponent<UISprite>().spriteName = "hero_shezhi_di_01";
            Vector3 posTo = new Vector3(-37, mSprite.localPosition.y, mSprite.localPosition.z);
            TweenPosition.Begin(mSprite.gameObject, 0.1f, posTo);
        }
        else
        {
            Transform mSprite = mMusicEffectButton.Find("Sprite");
            mMusicEffectButton.Find("Background").GetComponent<UISprite>().spriteName = "hero_shezhi_di_00";
            Vector3 posTo = new Vector3(37, mSprite.localPosition.y, mSprite.localPosition.z);
            TweenPosition.Begin(mSprite.gameObject, 0.1f, posTo);
        }
    }

    /// <summary>
    /// 设置游戏音乐
    /// </summary>
    void SetGameMusic()
    {
        if (Utility.GetPlayerPrefs(mGameMusicOnOrOff) == "On")
        {
            Transform mSprite = mGameMusicButton.Find("Sprite");
            mGameMusicButton.Find("Background").GetComponent<UISprite>().spriteName = "hero_shezhi_di_01";
            Vector3 posTo = new Vector3(-37, mSprite.localPosition.y, mSprite.localPosition.z);
            TweenPosition.Begin(mSprite.gameObject, 0.1f, posTo);//
            Utility.SetPlayerPrefs(mGameMusicOnOrOff, "Off");
            Camera cam = Camera.main;
            if (cam == null)
                cam = GameObject.FindObjectOfType(typeof(Camera)) as Camera;
            cam.transform.GetComponent<AudioSource>().enabled = false;
        }
        else
        {
            Transform mSprite = mGameMusicButton.Find("Sprite");
            mGameMusicButton.Find("Background").GetComponent<UISprite>().spriteName = "hero_shezhi_di_00";
            Vector3 posTo = new Vector3(37, mSprite.localPosition.y, mSprite.localPosition.z);
            TweenPosition.Begin(mSprite.gameObject, 0.1f, posTo);//
            Utility.SetPlayerPrefs(mGameMusicOnOrOff, "On");
            bool bIsCity = true;
            Camera cam = Camera.main;
            if (cam.transform.name == "Main Camera")
                bIsCity = false;
            if (cam == null)
                cam = GameObject.FindObjectOfType(typeof(Camera)) as Camera;
            if (cam.transform.GetComponent<AudioSource>() != null)
            {
                cam.transform.GetComponent<AudioSource>().enabled = true;
            }
            else
            {
                PlayMusic(bIsCity);
            }
        }
    }

    /// <summary>
    /// 设置游戏音效
    /// </summary>
    void SetMusicEffect()
    {
        if (Utility.GetPlayerPrefs(mMusicEffectOnOrOff) == "On")
        {
            Transform mSprite = mMusicEffectButton.Find("Sprite");
            mMusicEffectButton.Find("Background").GetComponent<UISprite>().spriteName = "hero_shezhi_di_01";
            Vector3 posTo = new Vector3(-37, mSprite.localPosition.y, mSprite.localPosition.z);
            TweenPosition.Begin(mSprite.gameObject, 0.1f, posTo);
            Utility.SetPlayerPrefs(mMusicEffectOnOrOff, "Off");
        }
        else
        {
            Transform mSprite = mMusicEffectButton.Find("Sprite");
            mMusicEffectButton.Find("Background").GetComponent<UISprite>().spriteName = "hero_shezhi_di_00";
            Vector3 posTo = new Vector3(37, mSprite.localPosition.y, mSprite.localPosition.z);
            TweenPosition.Begin(mSprite.gameObject, 0.1f, posTo);
            Utility.SetPlayerPrefs(mMusicEffectOnOrOff, "On");
        }
    }

    /// <summary>
    /// 播放音乐
    /// </summary>
    /// <param name="isCity"></param>
    void PlayMusic(bool isCity)
    {
        //GameObject go = Resources.Load("Music/AudioManager") as GameObject;
        if (isCity)
        {     
            //NGUITools.AddChild(this.gameObject, go);
            if (RoleInfo.castleStyle == 0)
            {
                //go.transform.GetComponent<AudioManagerControl>().PlayAudio(AudioType.CityOfHuman);
                AudioManagerControl.Instance.PlayAudio(AudioType.CityOfHuman);
            }
            else if (RoleInfo.castleStyle == 1)
            {
                //go.transform.GetComponent<AudioManagerControl>().PlayAudio(AudioType.CityOfSpirit);
                AudioManagerControl.Instance.PlayAudio(AudioType.CityOfSpirit);
            }
            else if (RoleInfo.castleStyle == 2)
            {
                //go.transform.GetComponent<AudioManagerControl>().PlayAudio(AudioType.CityOfSavage);
                AudioManagerControl.Instance.PlayAudio(AudioType.CityOfSavage);
            }
            else if (RoleInfo.castleStyle == 3)
            {
                //go.transform.GetComponent<AudioManagerControl>().PlayAudio(AudioType.CityOfGhost);
                AudioManagerControl.Instance.PlayAudio(AudioType.CityOfGhost);
            }
        }
        else
        {      
            //NGUITools.AddChild(this.gameObject, go);
            //go.transform.GetComponent<AudioManagerControl>().PlayAudio(AudioType.Field);
            AudioManagerControl.Instance.PlayAudio(AudioType.Field);
        }
    }
}
