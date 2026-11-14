using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Resource;
using System;
public class PVETalkControl : MonoBehaviour {
    private static PVETalkControl mInstance;
    public static PVETalkControl GetInstance()
    {
        if (mInstance == null)
        {
            mInstance = UnityEngine.Object.FindObjectOfType(typeof(PVETalkControl)) as PVETalkControl;
            Debug.Log("Dialogue panel already exists.");
        }
        if (mInstance == null)
        {
           GUIManager.Instance.AddUIView(UIConfig.PVETalkPanel);
           mInstance = GUIManager.Instance.GetUIView(UIConfig.PVETalkPanel).GetComponent<PVETalkControl>();
           Debug.Log("Recreating dialogue panel. ");
        }
        return mInstance;
    }
    private static int delayTalkNo;
    public static int DelayTalkNo
    {
        set
        {
            //if (Application.loadedLevelName.Equals(""))
                delayTalkNo = value;
        }
        get
        {
            return delayTalkNo;
        }
    }

    private Queue<PveTalkInfo> talkQueue;
    bool isInit = false;
    GameObject my;
    GameObject enemy;
    UILabel content;
    UITexture heroImage;
    UILabel heroName;
    UISprite enemyImage;
    UILabel enemyName;
    public  Action completeDel;

    void Awake()
    {
        mInstance = this;
    }
    void OnDestroy()
    {
        if (completeDel != null)
        {
            completeDel();
            completeDel = null;
        }
        heroImage = null;
        mInstance = null;
    }

    public void StartTalk()
    {
        if (delayTalkNo != -1 && delayTalkNo != 0)
        {
            StartTalk(delayTalkNo);
            delayTalkNo = -1;
        }
    }

    public void StartTalk(int talkNo)
    {
        Init();
        Debug.Log("talkNo = " + talkNo);
        talkQueue = new Queue<PveTalkInfo>(XMLManager.PVETalk.GetNPCTalkListByNo(talkNo));
        StartCoroutine(LoadAndSetHeroImage(HeroListManager.mHeroList[0].HalfImage));
        heroName.preserveUserText = true;
        heroName.MarkAsChanged();
        heroName.text = RoleInfo.roleName;
        ShowTalk();
    }

    private void ShowTalk()
    {
        PveTalkInfo nowTalk = talkQueue.Dequeue();
        if (nowTalk.Npc == 1 || nowTalk.Npc < 220000)
        {
            my.SetActive(true);
            enemy.SetActive(false);
        }
        else
        {
            ArmyInfo ai = XMLManager.ArmyInfo.GetArmyById(nowTalk.Npc);
            enemyImage.spriteName = ai.getFullImage();
            UITools.NomalizeSpriteSize(enemyImage, 1f);
            enemyName.text = ai.getName();
            my.SetActive(false);
            enemy.SetActive(true);
        }
        content.text = nowTalk.TalkText;
    }

    private void Next()
    {
        if (talkQueue.Count > 0)
        {
            ShowTalk();
        }
        else
        {
            Skip();
        }
    }

    private void Skip()
    {
        talkQueue.Clear();
        GUIManager.Instance.RemoveUIView(UIConfig.PVETalkPanel);
        if (completeDel != null)
        {
            completeDel();
            completeDel = null;
        }
    }

    private void Init()
    {
        if (!isInit)
        {
            heroImage = transform.Find("Root/MyRole/Image").GetComponent<UITexture>();//GetComponent<UISprite>();
            heroImage.shader = Shader.Find("Unlit/Transparent Colored");
            heroName = transform.Find("Root/MyRole/NameLabel").GetComponent<UILabel>();
            enemyImage = transform.Find("Root/EnemyRole/Image").GetComponent<UISprite>();
            enemyName = transform.Find("Root/EnemyRole/NameLabel").GetComponent<UILabel>();
            my = transform.Find("Root/MyRole").gameObject;
            enemy = transform.Find("Root/EnemyRole").gameObject;
            content = transform.Find("Root/ContentLabel").GetComponent<UILabel>();
            UIEventListener.Get(transform.Find("NextTrigger").gameObject).onClick += (GameObject go) => Next();
            UIEventListener.Get(transform.Find("TopLeft/SkipButton").gameObject).onClick += (GameObject go) => Skip();
            isInit = true;
        }
    }
	// Use this for initialization
	void Start () {
        Init();
	}

    private IEnumerator LoadAndSetHeroImage(string imageName)
    {
        WWW www = new WWW(ResourceManager.GetParamFullPathAtMD5("Texture", imageName));
        yield return www;
        AssetBundleRequest abRequest = www.assetBundle.LoadAssetAsync(imageName, typeof(Texture2D));
        yield return abRequest;
        Texture2D image = abRequest.asset as Texture2D;
        heroImage.mainTexture = image;
        //heroImage.transform.localScale = new Vector3(image.width, image.height);
        www.assetBundle.Unload(false);
        Resources.UnloadUnusedAssets();
    }
}
