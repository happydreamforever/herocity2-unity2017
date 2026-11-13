using UnityEngine;
using System.Collections;

public class HeroInheritControl : MonoBehaviour {

    public enum HeroType
    {
        Inheritor = 0,
        Inheritee = 1,
        None = 2
    }

    public enum InheritType {
        Normal = 0,
        Perfect = 1
    }

    public struct InheritHero
    {
        public UISprite headImage;
        public UILabel heroName;
        public UILabel heroLevel;
        public int heroId;

        public void Clean()
        {
            if (headImage) headImage.alpha = 0;
            if (heroName) heroName.text = "";
            if (heroLevel) heroLevel.text = "";
            heroId = -1;
        }
    }
    //需要传承的英雄
    private InheritHero inheritor;
    //用于传承的英雄
    private InheritHero inheritee;
    private GameObject normalBtn;
    private GameObject perfectBtn;

    private UISlider expProgress;
    private float fullWidth;
    private UILabel expLabel;
    private UISprite preProgress;
    private UISprite lvUpArrow;

    private HeroType draggingHeroType = HeroType.None;
    // Use this for initialization
	void Start () {
        inheritor.headImage = transform.Find("Inheritor/Circle/Icon").GetComponent<UISprite>();
        inheritor.heroName = transform.Find("Inheritor/NameLabel").GetComponent<UILabel>();
        inheritor.heroLevel = transform.Find("Inheritor/LevelLabel").GetComponent<UILabel>();
        inheritee.headImage = transform.Find("Inheritee/Circle/Icon").GetComponent<UISprite>();
        inheritee.heroName = transform.Find("Inheritee/NameLabel").GetComponent<UILabel>();
        inheritee.heroLevel = transform.Find("Inheritee/LevelLabel").GetComponent<UILabel>();

        UIEventListener.Get(inheritor.headImage.gameObject).onDrop = (GameObject go, GameObject draggedObject) => DropDown(go, draggedObject, HeroType.Inheritor);
        UIEventListener.Get(inheritee.headImage.gameObject).onDrop = (GameObject go, GameObject draggedObject) => DropDown(go, draggedObject, HeroType.Inheritee);


        UIEventListener.Get(inheritor.headImage.gameObject).onPress = (GameObject go, bool state) => {
            if (inheritor.heroId > 0)
                CustomDragTrigger(go, state, HeroType.Inheritor);
        };
        UIEventListener.Get(inheritor.headImage.gameObject).onDrag = (GameObject go, Vector2 delta) =>
        {
            if (inheritor.heroId > 0)
                TrueDragEventAvoid(go, delta);
        };

        UIEventListener.Get(inheritee.headImage.gameObject).onPress = (GameObject go, bool state) =>
        {
            if (inheritee.heroId > 0)
                CustomDragTrigger(go, state, HeroType.Inheritee);
        };
        UIEventListener.Get(inheritee.headImage.gameObject).onDrag = (GameObject go, Vector2 delta) =>
        {
            if (inheritee.heroId > 0)
                TrueDragEventAvoid(go, delta);
        };

        normalBtn = transform.Find("Normal/Button").gameObject;
        perfectBtn = transform.Find("Perfect/Button").gameObject;
        UIEventListener.Get(normalBtn).onClick = (GameObject go) => InheritReq(InheritType.Normal);
        UIEventListener.Get(perfectBtn).onClick = (GameObject go) => InheritReq(InheritType.Perfect);
        normalBtn.GetComponent<UIImageButton>().isEnabled = false;
        perfectBtn.GetComponent<UIImageButton>().isEnabled = false;

        transform.Find("Normal/Comsume").GetComponent<UILabel>().text = XMLManager.baseInfo.GetBaseInfo().NormalInheritConsume.ToString();
        transform.Find("Perfect/Comsume").GetComponent<UILabel>().text = XMLManager.baseInfo.GetBaseInfo().PerfectInheritConsume.ToString();

        expProgress = transform.Find("ExpProgress").GetComponent<UISlider>();
        expLabel = transform.Find("ExpProgress/Label").GetComponent<UILabel>();
        preProgress = transform.Find("ExpProgress/PreProgress").GetComponent<UISprite>();
        preProgress.enabled = false;
        lvUpArrow = transform.Find("LvUpArrow").GetComponent<UISprite>();
        lvUpArrow.enabled = false;
        expProgress.sliderValue = 1;
        fullWidth = expProgress.foreground.localScale.x;
        expProgress.sliderValue = 0;

        inheritor.Clean();
        inheritee.Clean();
	}

    public void DropOut()
    {
        switch (draggingHeroType)
        {
            case HeroType.Inheritor:
                this.inheritor.Clean();
                preProgress.enabled = false;
                lvUpArrow.enabled = false;
                SetButtons();
                draggingHeroType = HeroType.None;
                break;
            case HeroType.Inheritee:
                this.inheritee.Clean();
                expProgress.sliderValue = 0;
                expLabel.text = "";
                SetButtons();
                draggingHeroType = HeroType.None;
                break;
            default:
                break;
        }
    }

    public void SwitchInheritObject()
    {
        string tmpSpriteName = this.inheritee.headImage.spriteName;
        int tmpHeroId = this.inheritee.heroId;
        string tmpHeroLevel = this.inheritee.heroLevel.text;
        string tmpHeroName = this.inheritee.heroName.text;
        if (this.inheritor.heroId <= 0)
            inheritee.Clean();
        else
        {
            inheritee.heroId = inheritor.heroId;
            inheritee.headImage.alpha = 1;
            inheritee.headImage.spriteName = this.inheritor.headImage.spriteName;
            inheritee.heroLevel.text = this.inheritor.heroLevel.text;
            inheritee.heroName.text = this.inheritor.heroName.text;
            
        }
        
        if (tmpHeroId <= 0)
            inheritor.Clean();
        else
        {
            inheritor.heroId = tmpHeroId;
            inheritor.headImage.alpha = 1;//
            inheritor.headImage.spriteName = tmpSpriteName;
            inheritor.heroLevel.text = tmpHeroLevel;
            inheritor.heroName.text = tmpHeroName;
        }
        if (inheritee.heroId > 0 && inheritor.heroId > 0)
        {
            SetSlider(HeroListManager.GetHeroInfo(inheritor.heroId), HeroType.Inheritor);
            SetSlider(HeroListManager.GetHeroInfo(inheritee.heroId), HeroType.Inheritee);
        }
        else if (inheritor.heroId <= 0 && inheritee.heroId > 0)
        {
            expProgress.sliderValue = 0;
            expLabel.text = "";
        }
        else if (inheritee.heroId <= 0 && inheritor.heroId > 0)
        {
            SetSlider(HeroListManager.GetHeroInfo(inheritor.heroId), HeroType.Inheritor);
        }
        SetButtons();
    }

    private void DropDown(GameObject go, GameObject draggedObject, HeroType type)
    {
        if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) != null && draggedObject != null && HeroTowerPanelControl.customDragging)
        {
            HeroItem hi = draggedObject.GetComponent<HeroItem>();
            if (hi)
            {

                HeroCurInfo heroInfo = HeroListManager.GetHeroInfo(hi.heroId);
                if (heroInfo == null)
                    return;
                if (type == HeroType.Inheritor)
                {
                    if (inheritee.heroId == hi.heroId)
                        return;
                    inheritor.headImage.spriteName = heroInfo.HeadImage;
                    inheritor.headImage.alpha = 1;
                    inheritor.heroName.text = heroInfo.ColoredName;
                    inheritor.heroLevel.text = "[FFFFFF]Lv[-]  " + heroInfo.Level.ToString();
                    inheritor.heroId = heroInfo.ID;
                }
                else
                {
                    if (inheritor.heroId == hi.heroId)
                        return;
                    inheritee.headImage.spriteName = heroInfo.HeadImage;
                    inheritee.headImage.alpha = 1;
                    inheritee.heroName.text = heroInfo.ColoredName;
                    inheritee.heroLevel.text = "[FFFFFF]Lv[-]  " + heroInfo.Level.ToString();
                    inheritee.heroId = heroInfo.ID;
                }
                SetSlider(heroInfo, type);
                SetButtons();
            }
            else
            {
                if (draggedObject.name.Equals("Icon"))
                {
                    SwitchInheritObject();
                }
            }
        }
    }

    private void SetButtons()
    {
        if (inheritee.heroId > 0 && inheritor.heroId > 0)
        {
            normalBtn.GetComponent<UIImageButton>().isEnabled = true;
            perfectBtn.GetComponent<UIImageButton>().isEnabled = true;
        }
        else
        {
            normalBtn.GetComponent<UIImageButton>().isEnabled = false;
            perfectBtn.GetComponent<UIImageButton>().isEnabled = false;
        }
    }

    private void SetSlider(HeroCurInfo hero, HeroType heroType)
    {
        if (heroType == HeroType.Inheritor)
        {
            expProgress.sliderValue = hero.ExpPercent;
            expLabel.text = ((int)(hero.ExpPercent * 10000) * 0.01).ToString() + "%";
            SetPreSlider(hero, HeroListManager.GetHeroInfo(inheritee.heroId));
        }
        else
        {
            SetPreSlider(HeroListManager.GetHeroInfo(inheritor.heroId), hero);
        }
    }

    private void SetPreSlider(HeroCurInfo heroInheritor, HeroCurInfo heroInheritee)
    {
        if (heroInheritee == null || heroInheritor == null)
            return;
        Vector3 tmpV3 = preProgress.transform.localScale;
        if ((XMLManager.Exp.GetTotalExpAtLevel(heroInheritee.Level - 1) + heroInheritee.CurrExp) * 0.7f > heroInheritor.LvUpNeedExp)
        {
            tmpV3.x = fullWidth;
            preProgress.enabled = true;
            lvUpArrow.enabled = true;
        }
        else
        {
            tmpV3.x = (float)(heroInheritor.CurrExp + (XMLManager.Exp.GetTotalExpAtLevel(heroInheritee.Level - 1) + heroInheritee.CurrExp)) * 0.7f / XMLManager.Exp.GetExpByLevel(heroInheritor.Level) * fullWidth;
            if(tmpV3.x > 0)
                preProgress.enabled = true;
            lvUpArrow.enabled = false;
        }
        preProgress.transform.localScale = tmpV3;
    }
                              
    private void InheritReq(InheritType inheritType)
    {
        if (inheritee.heroId > 0 && inheritor.heroId > 0)
        {

            HeroCurInfo hci1 = HeroListManager.GetHeroInfo(inheritee.heroId), 
                hci0 = HeroListManager.GetHeroInfo(inheritor.heroId);
            if (hci0 == null || hci1 == null)
                return;
            if (hci1.Level == 1 && hci1.CurrExp == 0)
            {
                ShowDialog(Global.Text.GetText("Prompt_HeroNoExp"), null);
                return;
            }
            if (hci1.Status != 0)//hci0.Status != 0 || 
            {
                ShowDialog(Global.Text.GetText("Prompt_HeroBusy"), null);
                return;
            }
            if (hci1.EquipmentsInfo != null && hci1.EquipmentsInfo.Count != 0)
            {
                ShowDialog(Global.Text.GetText("Prompt_HeroInheritHasEquip"), null);
                return;
            }
            //包装消息体并发送
            InheritHeroReq requset = new InheritHeroReq();
            requset.setSuperHeroId(inheritee.heroId);
            requset.setSubHeroId(inheritor.heroId);
            requset.setFlag((int)inheritType);
            Utility.SendNetPacket(MSGID_C2S.C2S_HERO_INHERIT_REQ, requset);
        }
    }

    private void ShowDialog(string content, UIEventListener.VoidDelegate ensureFunc)
    {
        GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
        DialogBoxControl dbc = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
        dbc.SetDialogBoxContent(content);
        dbc.ShowButton(true);
        if (ensureFunc != null)
            dbc.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, ensureFunc);
    }

    public void InheritSuccess()
    {
        HeroListManager.mHeroList.Remove(HeroListManager.GetHeroInfo(inheritee.heroId));
        inheritee.Clean();
        HeroTowerPanelControl.GetInstance().HeroListControl.SetActionAndShow(HeroListManager.mHeroList, HeroTowerCategory.TowerCategory.Inherit);
        HeroCurInfo heroInfo = HeroListManager.GetHeroInfo(inheritor.heroId);
        if (heroInfo != null)
        {
            inheritor.heroLevel.text = heroInfo.Level.ToString();
            SliderAnime(heroInfo.ExpPercent);
            //TweenSlider.Begin(expProgress.gameObject, 1f, heroInfo.ExpPercent);
            preProgress.enabled = false;
            lvUpArrow.enabled = false;
            expLabel.text = ((int)(heroInfo.ExpPercent * 10000) * 0.01).ToString() + "%";

            GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(Global.Text.GetText("Prompt_HeroInheritSuccess"));
        }
    }

    private void SliderAnime(float targetProgress)
    {
        if (expProgress.sliderValue < targetProgress)
            TweenSlider.Begin(expProgress.gameObject, 1f, targetProgress);
        else
        {
            float total = 1 - expProgress.sliderValue + targetProgress;
            TweenSlider ts = TweenSlider.Begin(expProgress.gameObject, (1 - expProgress.sliderValue) / total, 1);
            ts.onFinished = (UITweener tween) =>
            {
                expProgress.sliderValue = 0;
                TweenSlider.Begin(expProgress.gameObject, targetProgress / total, targetProgress);
            };
        }
    }


    #region 传承池拖动图标相关函数
    //这个变量 记录 当前 是否处于 drag事件
    bool isDragMove = false;
    //这个变量 记录 当前 press 的状态，之所以记录是因为在延迟执行时需判断当前的press值 而不是计时开始时的press值
    bool isPressing = false;

    void CustomDragTrigger(GameObject go, bool isDown, HeroType heroType)
    {
        isPressing = isDown;
        if (isDown)
        {
            HeroTowerPanelControl.customDragging = false;
            isDragMove = false;
            UnityTimer.Start(this, HeroTowerPanelControl.DragWaitTime, () =>
            {
                if ((!isDragMove) && isPressing)
                {
                    //GameObject showObject = new GameObject { name = "showObject" };
                    //GameObject iconObject = NGUITools.AddChild(showObject, go);
                    //iconObject.GetComponent<UISprite>().MakePixelPerfect();
                    //Vector3 tmpV3 = iconObject.transform.localScale;
                    //tmpV3 = new Vector3(tmpV3.x * .65f, tmpV3.y * .65f, 1);
                    //iconObject.transform.localScale = tmpV3;
                    //GameObject iconBgObject = NGUITools.AddChild(showObject, go.transform.parent.FindChild("IconBg").gameObject);
                    //iconBgObject.GetComponent<UISprite>().MakePixelPerfect();
                    //tmpV3 = iconBgObject.transform.localScale;
                    //tmpV3 = new Vector3(tmpV3.x * .65f, tmpV3.y * .65f, 1);
                    //iconBgObject.transform.localScale = tmpV3;
                    draggingHeroType = heroType;
                    GameObject clone = Instantiate(go.transform.parent.gameObject) as GameObject;
                    clone.GetComponentInChildren<BoxCollider>().enabled = false;
                    CustomDragBegin(clone);
                    StartCoroutine(WaitForSecondDo(() => Object.Destroy(clone)));
                    //Object.Destroy(clone);
                }
            });
        }
        else if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) != null)
        {
            //SetDragPanelEnable(true);
            //HeroTowerPanelControl.customDragging = false;
            GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).SetActive(false);
        }
    }

    IEnumerator WaitForSecondDo(System.Action action)
    {
        yield return new WaitForSeconds(0.5f);
        if (action != null)
            action();
    }

    void CustomDragBegin(GameObject go)
    {
        ShowCursor(go);
        //SetDragPanelEnable(false);
        HeroTowerPanelControl.customDragging = true;
        //HeroTowerPanelControl.GetInstance().InheritControl.comingHeroId = heroId;
    }

    void ShowCursor(GameObject go)
    {
        if (GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel) == null)
            GUIManager.Instance.AddUIView(UIConfig.CurosrIconPanel);
        else
            GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).SetActive(true);

        CurosrIconControl icon = GUIManager.Instance.GetUIView(UIConfig.CurosrIconPanel).GetComponent<CurosrIconControl>();
        icon.SetGameObject(go);
    }

    //void SetDragPanelEnable(bool enabled)
    //{
    //    UIDraggablePanel dp = transform.parent.GetComponent<UIDraggablePanel>();
    //    if (dp)
    //        dp.enabled = enabled;
    //}

    void TrueDragEventAvoid(GameObject go, Vector2 delta)
    {
        if (!isDragMove)
            isDragMove = true;
    }
    #endregion
}
