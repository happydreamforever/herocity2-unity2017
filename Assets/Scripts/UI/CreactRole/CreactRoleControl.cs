using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Resource;

public class CreactRoleControl : MonoBehaviour , EventManager.EventProcessInterface {
	// Use this for initialization
    enum RoleSexType
    { 
        female = 0,
        male = 1
    }
    enum PhyleChoiceType
    {
        renlei = 0,
        jingling = 1,
        wangling = 2,
        yeman = 3
    }

    private PhyleChoiceType phyleChoice;
    private RoleSexType roleSex;
    private GameObject phyleChoiceParent;
    //private GameObject nan;
    //private GameObject nv;
    private GameObject sex;//性别GO
    private GameObject attackNumItem;//数字ITEM
    private GameObject attackParent;
    private GameObject defenseParent;
    private GameObject commandParent;
    private GameObject armyLimitParent;
    private GameObject taletParent;

    private int sexNum = 1;
    private int raceNum = 0;
    private Dictionary<string, Texture> bodyImage;
	void Awake () {
        UIEventListener.Get(transform.Find("btns/nanBtn").gameObject).onClick += OnBtnsClick;
        UIEventListener.Get(transform.Find("btns/nvBtn").gameObject).onClick += OnBtnsClick;
        UIEventListener.Get(transform.Find("name/shaiziBtn").gameObject).onClick += OnBtnsClick;
        //UIEventListener.Get(transform.FindChild("right/phyleChoice/jingling").gameObject).onClick += OnBtnsClick;
        //UIEventListener.Get(transform.FindChild("right/phyleChoice/renlei").gameObject).onClick += OnBtnsClick;
        //UIEventListener.Get(transform.FindChild("right/phyleChoice/wangling").gameObject).onClick += OnBtnsClick;
        //UIEventListener.Get(transform.FindChild("right/phyleChoice/yeman").gameObject).onClick += OnBtnsClick;
        UIEventListener.Get(transform.Find("right/okBtn").gameObject).onClick += OnBtnsClick;
        phyleChoiceParent = transform.Find("castleStyle").gameObject;
        roleSex = RoleSexType.male;
        phyleChoice = PhyleChoiceType.renlei;
        transform.Find("name/Input/Label").gameObject.GetComponent<UILabel>().preserveUserText = true;
        transform.Find("name/Input/Label").gameObject.GetComponent<UILabel>().MarkAsChanged();
        transform.Find("name/Input/Label").gameObject.GetComponent<UILabel>().text = RandomRoleName();
        //nan = transform.FindChild("sex/nan").gameObject;
        //nv = transform.FindChild("sex/nv").gameObject;
        sex = transform.Find("sex/sex").gameObject;
        attackNumItem = transform.Find("item").gameObject;

        attackParent = transform.Find("attackNum/attackNum/num").gameObject;
        defenseParent = transform.Find("attackNum/defenseNum/num").gameObject;
        commandParent = transform.Find("attackNum/commandNum/num").gameObject;
        armyLimitParent = transform.Find("attackNum/armyNum/num").gameObject;
        taletParent = transform.Find("attackNum/taletNum/num").gameObject;
        LayoutAttributeColumns();

        //WWW加载资源并显示
        bodyImage = new Dictionary<string, Texture>();
        ShowStyleBG(transform.Find("stylebg/jinglingbeijing").GetComponent<UITexture>(), InitGame.Instance.GetCurrentSceneAssetPrefabObjectType("eidolonCityBG") as Texture);
        ShowStyleBG(transform.Find("stylebg/renleibeijing").GetComponent<UITexture>(), InitGame.Instance.GetCurrentSceneAssetPrefabObjectType("heroCityBG") as Texture);
        ShowStyleBG(transform.Find("stylebg/wanglingbeijing").GetComponent<UITexture>(), InitGame.Instance.GetCurrentSceneAssetPrefabObjectType("wanglingbeijing") as Texture);
        ShowStyleBG(transform.Find("stylebg/yemanbeijing").GetComponent<UITexture>(), InitGame.Instance.GetCurrentSceneAssetPrefabObjectType("yemanbeijing") as Texture);
        EventManager.RegisterEvent(ObjectEvent.CREATE_ROLE_VERIFY, this);
        //StartCoroutine(ShowBg(transform.FindChild("stylebg/jinglingbeijing").GetComponent<UITexture>(), "eidolonCityBG"));
        //StartCoroutine(ShowBg(transform.FindChild("stylebg/renleibeijing").GetComponent<UITexture>(), "heroCityBG"));
        //StartCoroutine(ShowBg(transform.FindChild("stylebg/wanglingbeijing").GetComponent<UITexture>(), "wanglingbeijing"));
        //StartCoroutine(ShowBg(transform.FindChild("stylebg/yemanbeijing").GetComponent<UITexture>(), "yemanbeijing"));
        AudioManagerControl.Instance.PlayAudio(AudioType.Login);
        AudioManagerControl.Instance.PlayAudio(AudioType.Peiyin_humannan);
	}
    private void LayoutAttributeColumns()
    {
        string[] rows = { "attackNum", "defenseNum", "commandNum", "armyNum" };
        foreach (string rowName in rows)
        {
            Transform row = transform.Find("attackNum/" + rowName);
            Transform caption = row.Find("bg");
            Vector3 position = caption.localPosition;
            position.x = 58f - row.localPosition.x;
            caption.localPosition = position;
            Vector3 scale = caption.localScale;
            scale.x = 112f;
            caption.localScale = scale;
            Transform number = row.Find("num");
            position = number.localPosition;
            position.x = 140f - row.localPosition.x;
            number.localPosition = position;
        }
    }

    private void ShowStyleBG(UITexture ui, Texture texture)
    {
        if (ui == null || texture == null)
            return;
        ui.shader = Shader.Find("Unlit/Transparent Colored");
        ui.mainTexture = texture;
    }
    private IEnumerator ShowBg(UITexture ui, string url)
    {
        WWW www = new WWW(ResourceManager.GetParamFullPathAtMD5("Texture", url));
        yield return www;
        ui.shader = Shader.Find("Unlit/Transparent Colored");
        ui.mainTexture = www.assetBundle.MainAsset() as Texture;
        www.assetBundle.Unload(false);
        www.Dispose();
    }
    void Start()
    {
        for (int idx = 0; idx < phyleChoiceParent.transform.childCount; idx++)
        {
            GameObject child = phyleChoiceParent.transform.GetChild(idx).gameObject;
            UICheckbox box = child.GetComponent<UICheckbox>();
            if (box != null)
            {
                box.onStateChange += OnPhyleChange;
            }
        }
        updatePanel();
    }

    private void OnPhyleChange(bool isActive)
    {
        for (int idx = 0; idx < phyleChoiceParent.transform.childCount; idx++)
        {
            GameObject child = phyleChoiceParent.transform.GetChild(idx).gameObject;
            UICheckbox box = child.GetComponent<UICheckbox>();
            if (box != null && box.isChecked)
            {
                switch (child.name)
                {
                    case "jingling":
                        if (phyleChoice != PhyleChoiceType.jingling)
                        {
                            MovePhyleBg(phyleChoice, PhyleChoiceType.jingling, phyleChoice > PhyleChoiceType.jingling);
                            phyleChoice = PhyleChoiceType.jingling;
                            raceNum = 1;
                            updatePanel();
                            if (roleSex == RoleSexType.male)
                            {
                                AudioManagerControl.Instance.PlayAudio(AudioType.Peiyin_numannan);
                            }
                            else
                            {
                                AudioManagerControl.Instance.PlayAudio(AudioType.Peiyin_numannv);
                            }
                        }
                        break;
                    case "renlei":
                        if (phyleChoice != PhyleChoiceType.renlei)
                        {
                            MovePhyleBg(phyleChoice, PhyleChoiceType.renlei, phyleChoice > PhyleChoiceType.renlei);
                            phyleChoice = PhyleChoiceType.renlei;
                            raceNum = 0;
                            updatePanel();
                            if (roleSex == RoleSexType.male)
                            {
                                AudioManagerControl.Instance.PlayAudio(AudioType.Peiyin_humannan);
                            }
                            else
                            {
                                AudioManagerControl.Instance.PlayAudio(AudioType.Peiyin_humannv);
                            }
                        } 
                        break;
                    case "wangling":
                        if (phyleChoice != PhyleChoiceType.wangling)
                        {
                            MovePhyleBg(phyleChoice, PhyleChoiceType.wangling, phyleChoice > PhyleChoiceType.wangling);
                            phyleChoice = PhyleChoiceType.wangling;
                            raceNum = 3;
                            updatePanel();
                            if (roleSex == RoleSexType.male)
                            {
                                AudioManagerControl.Instance.PlayAudio(AudioType.Peiyin_undeadnan);
                            }
                            else
                            {
                                AudioManagerControl.Instance.PlayAudio(AudioType.Peiyin_undeadnv);
                            }
                        }
                        break;
                    case "yeman":
                        if (phyleChoice != PhyleChoiceType.yeman)
                        {
                            MovePhyleBg(phyleChoice, PhyleChoiceType.yeman, phyleChoice > PhyleChoiceType.yeman);
                            phyleChoice = PhyleChoiceType.yeman;
                            raceNum = 2;
                            updatePanel();
                            if (roleSex == RoleSexType.male)
                            {
                                AudioManagerControl.Instance.PlayAudio(AudioType.Peiyin_orcnan);
                            }
                            else
                            {
                                AudioManagerControl.Instance.PlayAudio(AudioType.Peiyin_orcnv);
                            }
                        }
                        break;
                    default:
                        break;
                }
                
            }
        }
    }

    private void updatePanel()
    {
        CreateHeroXMLInfo heroInfo = XMLManager.CreateHero.GetHeroInfo(raceNum, sexNum);
        if (heroInfo != null)
        {
            while (attackParent.transform.childCount > 0)
                NGUITools.Destroy(attackParent.transform.GetChild(0).gameObject);
            while (defenseParent.transform.childCount > 0)
                NGUITools.Destroy(defenseParent.transform.GetChild(0).gameObject);
            while (commandParent.transform.childCount > 0)
                NGUITools.Destroy(commandParent.transform.GetChild(0).gameObject);
            while (armyLimitParent.transform.childCount > 0)
                NGUITools.Destroy(armyLimitParent.transform.GetChild(0).gameObject);
            AddNum(heroInfo.Attack, attackParent, XMLManager.CreateHero.GetNumColor(int.Parse(heroInfo.Attack), "attack"));
            AddNum(heroInfo.Defense, defenseParent, XMLManager.CreateHero.GetNumColor(int.Parse(heroInfo.Defense), "defense"));
            AddNum(heroInfo.Command, commandParent, XMLManager.CreateHero.GetNumColor(int.Parse(heroInfo.Command), "command"));
            AddNum(heroInfo.ArmyLimit, armyLimitParent, XMLManager.CreateHero.GetNumColor(int.Parse(heroInfo.ArmyLimit), "armyLimit"));
            taletParent.GetComponent<UISprite>().spriteName = heroInfo.Talet;
        }
        if (heroInfo == null || heroInfo.BodyImage.Equals(""))
            sex.SetActive(false);
        else
        {
            UITexture ui = sex.GetComponent<UITexture>();
            if (bodyImage.ContainsKey(heroInfo.BodyImage))
            {
                Texture t = bodyImage[heroInfo.BodyImage];
                sex.SetActive(true);
                ui.shader = Shader.Find("Unlit/Transparent Colored");
                ui.mainTexture = t;
                sex.transform.localScale = new Vector3(t.width, t.height, 0f);
            }
            else
            {
                sex.SetActive(false);
                StartCoroutine(LoadRoleImage(heroInfo.BodyImage, ui));
            }
            //Texture t = Resources.Load("UI/Texture/" + heroInfo.BodyImage) as Texture;
            //if (t != null)
            //{
            //    sex.SetActive(true);
            //    UITexture ui = sex.GetComponent<UITexture>();
            //    ui.shader = Shader.Find("Unlit/Transparent Colored");
            //    ui.mainTexture = t;
            //    sex.transform.localScale = new Vector3(t.width, t.height, 0f);
            //}
            //else
            //{
            //    sex.SetActive(false);
            //    return;
            //}
        }
    }
    private IEnumerator LoadRoleImage(string image, UITexture ui)
    {
        string url = ResourceManager.GetParamFullPathAtMD5("Texture", image);
        WWW www = new WWW(url);
        yield return www;
        ui.gameObject.SetActive(true);
        Texture t = www.assetBundle.MainAsset() as Texture;
        sex.SetActive(true);
        ui.shader = Shader.Find("Unlit/Transparent Colored");
        ui.mainTexture = t;
        sex.transform.localScale = new Vector3(t.width, t.height, 0f);
        if (!bodyImage.ContainsKey(image))
            bodyImage.Add(image, t);
        www.assetBundle.Unload(false);
        www.Dispose();
    }
    private void AddNum(string num, GameObject parent, Color _color)
    {
        if (num.Equals(""))
            return;
        float tempPosx = 0;
        for (int idx = 0; idx < num.Length; idx++)
        {
            GameObject child = NGUITools.AddChild(parent, attackNumItem);
            child.SetActive(true);
            UISprite ui = child.GetComponent<UISprite>();
            ui.MakePixelPerfect();
            child.transform.localPosition = new Vector3(tempPosx, 0, -0.5f);
            ui.spriteName = "hero_shuxing_0" + num[idx];
            ui.color = _color;
            tempPosx += ui.transform.localScale.x;
        }
    }

    void OnDestroy()
    {
        EventManager.UnRegisterEvent(ObjectEvent.CREATE_ROLE_VERIFY, this);
    }

    private string RandomRoleName()
    {
        Dictionary<string, string> familyNames = null;
        Dictionary<string, string> firstNames = null;
        if (XMLManager.RandomPlayerName != null)
        {
            familyNames = XMLManager.RandomPlayerName.GetFamilyName();
            firstNames = roleSex == RoleSexType.female
                ? XMLManager.RandomPlayerName.GetFemalFirstName()
                : XMLManager.RandomPlayerName.GetMalFirstName();
        }
        string familyName = RandomNamePart(familyNames);
        string firstName = RandomNamePart(firstNames);
        return FitGeneratedRoleName(firstName + familyName);
    }

    private static string RandomNamePart(Dictionary<string, string> names)
    {
        if (names == null || names.Count == 0) return "";
        int index = Random.Range(0, names.Count);
        foreach (string name in names.Values)
        {
            if (index-- == 0) return name ?? "";
        }
        return "";
    }

    private static string FitGeneratedRoleName(string name)
    {
        // Match the server's seven UTF-16-unit limit for generated suggestions only.
        // The name field and user-entered creation request remain unchanged.
        string result = "";
        if (name != null)
        {
            foreach (char value in name)
            {
                if ((value >= '0' && value <= '9') ||
                    (value >= 'a' && value <= 'z') ||
                    (value >= 'A' && value <= 'Z') ||
                    (value >= '\u4e00' && value <= '\u9fa5'))
                {
                    result += value;
                    if (result.Length == 7) break;
                }
            }
        }
        return result.Length > 0 ? result : "Hero" + Random.Range(100, 1000).ToString();
    }
    private void changeRoleSex()
    {
        updatePanel();
        transform.Find("name/Input/Label").gameObject.GetComponent<UILabel>().preserveUserText = true;
        transform.Find("name/Input/Label").gameObject.GetComponent<UILabel>().MarkAsChanged();
        transform.Find("name/Input/Label").gameObject.GetComponent<UILabel>().text = RandomRoleName();
    }
    private bool CanCreateRole = true;
    private void OnBtnsClick(GameObject go)
    {
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        Debug.Log(go.name);
        switch (go.name)
        {
            case "nanBtn"://男
                if (roleSex != RoleSexType.male)
                {
                    roleSex = RoleSexType.male;
                    sexNum = 1;
                    changeRoleSex();
                    switch(phyleChoice)
                    {
                        case PhyleChoiceType.renlei:
                            AudioManagerControl.Instance.PlayAudio(AudioType.Peiyin_humannan);
                            break;
                        case PhyleChoiceType.jingling:
                            AudioManagerControl.Instance.PlayAudio(AudioType.Peiyin_numannan);
                            break;
                        case PhyleChoiceType.wangling:
                            AudioManagerControl.Instance.PlayAudio(AudioType.Peiyin_undeadnan);
                            break;
                        case PhyleChoiceType.yeman:
                            AudioManagerControl.Instance.PlayAudio(AudioType.Peiyin_orcnan);
                            break;
                    }
                }
                break;
            case "nvBtn"://女
                if (roleSex != RoleSexType.female)
                {
                    roleSex = RoleSexType.female;
                    sexNum = 0;
                    changeRoleSex();
                    switch (phyleChoice)
                    {
                        case PhyleChoiceType.renlei:
                            AudioManagerControl.Instance.PlayAudio(AudioType.Peiyin_humannv);
                            break;
                        case PhyleChoiceType.jingling:
                            AudioManagerControl.Instance.PlayAudio(AudioType.Peiyin_numannv);
                            break;
                        case PhyleChoiceType.wangling:
                            AudioManagerControl.Instance.PlayAudio(AudioType.Peiyin_undeadnv);
                            break;
                        case PhyleChoiceType.yeman:
                            AudioManagerControl.Instance.PlayAudio(AudioType.Peiyin_orcnv);
                            break;
                    }
                }
                break;
            case "shaiziBtn"://筛子
                transform.Find("name/Input/Label").gameObject.GetComponent<UILabel>().preserveUserText = true;
                transform.Find("name/Input/Label").gameObject.GetComponent<UILabel>().MarkAsChanged();
                transform.Find("name/Input/Label").gameObject.GetComponent<UILabel>().text = RandomRoleName();
                break;
            case "okBtn"://发送创建人物信息
                UnityTimer.Start(this, Global.LoginProtectTime, delegate { CanCreateRole = true; });
                if (CanCreateRole)
                {
                    CanCreateRole = false;
//#if UNITY_IPHONE && !UNITY_EDITOR &&PLATFORM_PP
                    //                    PPHelperBehaviour.Instance.verifyType = PPHelperBehaviour.VerifyType.CreateRole;
//                    PlatformLink.ShowLoginView();
//#else
                    SendMessage();
//#endif
                    
                }
                else
                {
                    //GUIManager.Instance.ShowView(UIConfig.RegisterPanel);
                    GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText("LoginErrorTips1"));
                }
                break;
            default:
                break;
        }
    }
    private float MoveSpeed = .5f;
    private void MovePhyleBg(PhyleChoiceType refterType, PhyleChoiceType type, bool up)
    {
        Vector3 vec = new Vector3();
        if (up)
            vec = new Vector3(0f, 800f, 0f);
        else
            vec = new Vector3(0f, -800f, 0f);
        Transform temp = transform;
        switch (type)
        { 
            case PhyleChoiceType.jingling:
                temp = transform.Find("stylebg/jinglingbeijing");
                temp.localPosition = vec;
                break;
            case PhyleChoiceType.renlei:
                temp = transform.Find("stylebg/renleibeijing");
                temp.localPosition = vec;
                break;
            case PhyleChoiceType.wangling:
                temp = transform.Find("stylebg/wanglingbeijing");
                temp.localPosition = vec;
                break;
            case PhyleChoiceType.yeman:
                temp = transform.Find("stylebg/yemanbeijing");
                temp.localPosition = vec;
                break;
            default:
                break;
        }
        Vector3 refterMove = new Vector3();
        if (up)
            refterMove = new Vector3(0f, -800f, 0f);
        else
            refterMove = new Vector3(0f, 800f, 0f);
        switch (refterType)
        {
            case PhyleChoiceType.jingling:
                TweenPosition.Begin(transform.Find("stylebg/jinglingbeijing").gameObject, MoveSpeed, refterMove);
                break;
            case PhyleChoiceType.renlei:
                TweenPosition.Begin(transform.Find("stylebg/renleibeijing").gameObject, MoveSpeed, refterMove);
                break;
            case PhyleChoiceType.wangling:
                TweenPosition.Begin(transform.Find("stylebg/wanglingbeijing").gameObject, MoveSpeed, refterMove);
                break;
            case PhyleChoiceType.yeman:
                TweenPosition.Begin(transform.Find("stylebg/yemanbeijing").gameObject, MoveSpeed, refterMove);
                break;
            default:
                break;
        }
        TweenPosition.Begin(temp.gameObject, MoveSpeed, new Vector3());
    }

    private void SendMessage()
    {
        CreateRoleReq req = new CreateRoleReq();
        //req.setIP(int.Parse(ServiceInfo.ip));
        req.setIP(0);
        req.setAccount(ServiceInfo.account);//玩家账号
        req.setMD5Pass(ServiceInfo.MD5Pass);//密码
        req.setCilentType(ServiceInfo.clientType);
        req.setVersion(Global.Game_Version);
        req.setValidate(ServiceInfo.validate);
        string roleName = transform.Find("name/Input/Label").gameObject.GetComponent<UILabel>().text;
        if (roleName.Equals(""))
        {
            if (GUIManager.Instance.GetUIView(UIConfig.RegisterPanel) == null)
                GUIManager.Instance.AddUIView(UIConfig.RegisterPanel);
            GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(UITextConfig.Instance.GetUIText("CreateRoleNameError"));
            return;
        }
        req.setRoleName(roleName);
        //判断性别
        if (roleSex == RoleSexType.female)
            req.setSex(0);
        else
            req.setSex(1);
        //判断种族
        switch (phyleChoice)
        { 
            case PhyleChoiceType.renlei:
                req.setCastleStyle(0);
                break;
            case PhyleChoiceType.jingling:
                req.setCastleStyle(1);
                break;
            case PhyleChoiceType.wangling:
                req.setCastleStyle(3);
                break;
            case PhyleChoiceType.yeman:
                req.setCastleStyle(2);
                break;
            default:
                req.setCastleStyle(0);
                break;
        }
        req.setVerifyType(ServiceInfo.clientType);
        req.setExtendPass("");
        req.setValidate(ServiceInfo.validate);
        req.setLoginFlag("");
        req.setToken(ServiceInfo.deviceToken);
        req.setPlatformType(PlatformLink.PlatformType);
        //ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_ROLE_CREAGE_REQ, req);//发送请求事件
        Utility.SendNetPacket(MSGID_C2S.C2S_ROLE_CREAGE_REQ, req);

        //开始采集_创建角色
        DataCollectionManager.Instance.StartCollect(DataCollectType.CREATE_ROLE);
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.CREATE_ROLE_VERIFY:
                SendMessage();
                break;
            default:
                break;
        }
    }

}
