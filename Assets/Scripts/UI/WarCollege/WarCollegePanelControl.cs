using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class WarCollegePanelControl : MonoBehaviour {

    private static WarCollegePanelControl mInstance;
    public static WarCollegePanelControl GetInstance()
    {
        if (mInstance == null)
            mInstance = GameObject.FindObjectOfType(typeof(WarCollegePanelControl)) as WarCollegePanelControl;
        return mInstance;
    }
    private GameObject cellParent;
    private GameObject cellPrefab;
    private Dictionary<int, TechBuildingCell> cells = new Dictionary<int, TechBuildingCell>();

    void Awake()
    {
        mInstance = this;
        cellParent = transform.Find("SubPanel/CellParent").gameObject;
        cellPrefab = transform.Find("CellPrefab").gameObject;
        UIEventListener.Get(transform.Find("CloseButton").gameObject).onClick += OnClosePanel;
        Utility.SendNetPacket(MSGID_C2S.C2S_WARCOLLEGE_QUERY_REQ, null);
    }

    private void OnClosePanel(GameObject go)
    {
        GUIManager.Instance.RemoveUIView(UIConfig.WarCollegePanel);
    }

    void OnDestroy()
    {
        mInstance = null;
    }

    public void Init(string idsRaw)
    {
        string[] ids = idsRaw.Split(new char[] { ';' }, System.StringSplitOptions.RemoveEmptyEntries);
        foreach (string idStr in ids)
        {
            int no = 0;
            if (int.TryParse(idStr, out no))
            {
                if (cells.ContainsKey(no))
                    continue;
                TechBuildingCell cell = new TechBuildingCell(cellParent, cellPrefab);
                cell.SetInfo(XMLManager.TechBuildingInfos.GetInfoByNo(no));
                cells.Add(no, cell);
            }
        }
        cellParent.GetComponent<UIGrid>().Reposition();
    }

    public void EnhanceTo(int no)
    {
        int willEnchanceNo = 0;
        foreach (int oldNo in cells.Keys)
        {
            if (XMLManager.TechBuildingInfos.GetInfoByNo(oldNo).NextLevelNo == no)
            {
                willEnchanceNo = oldNo;
                break;
            }
        }
        if (willEnchanceNo != 0)
        {
            //RoleInfo.honour -= XMLManager.TechBuildingInfos.GetInfoByNo(willEnchanceNo).NeedHonor;
            //if (RoleInfo.honour < 0)
            //    RoleInfo.honour = 0;
            TechBuildingCell changeCell = cells[willEnchanceNo];
            changeCell.SetInfo(XMLManager.TechBuildingInfos.GetInfoByNo(no));
            cells.Add(no, changeCell);
            cells.Remove(willEnchanceNo);
            //播放升级特效
            changeCell.Effect.SetActive(false);
            changeCell.Effect.SetActive(true);
        }
        
    }


}

public class TechBuildingCell
{
    private GameObject gameObject;
    private Transform mTranform;
    private UISprite image;
    private UILabel titleLabel;
    private UILabel levelLabel;
    private UILabel attributeLabel;
    private UILabel needHonorLabel;
    private GameObject needSourcePrefab;
    private GameObject needSourceParent;
    private GameObject button;
    private GameObject effect;
    private GameObject tip;
    public GameObject Effect
    {
        get { return effect; }
    }
    //private UILabel buttonPrompt;
    public TechBuildingCell(GameObject parent, GameObject prefab)
    {
        gameObject = NGUITools.AddChild(parent, prefab);
        gameObject.SetActive(true);
        mTranform = gameObject.transform;
        image = mTranform.Find("Image").GetComponent<UISprite>();
        effect = mTranform.Find("Image/Effect").gameObject;
        titleLabel = mTranform.Find("Title").GetComponent<UILabel>();
        levelLabel = mTranform.Find("Level").GetComponent<UILabel>();
        attributeLabel = mTranform.Find("Attribute").GetComponent<UILabel>();
        needHonorLabel = mTranform.Find("NeedHonor").GetComponent<UILabel>();
        needSourceParent = mTranform.Find("SourceParent").gameObject;
        needSourcePrefab = mTranform.Find("SourcePrefab").gameObject;
        button = mTranform.Find("Button").gameObject;
        tip = mTranform.Find("Tip").gameObject;
        //buttonPrompt = mTranform.Find("ButtonPrompt").GetComponent<UILabel>();
    }

    public void SetInfo(TechBuildingInfo infoData)
    {
        titleLabel.text = infoData.Name;

        if (infoData.TechnologyType == 1)
            image.spriteName = "hero_chengqiang_00";
        else if (infoData.TechnologyType == 2)
            image.spriteName = "hero_jianta_01";
        else if (infoData.TechnologyType == 3)
            image.spriteName = "hero_toushi_02";

        levelLabel.text = UITextConfig.Instance.GetUIText("HeroLevel2") + " " + infoData.Level;
        attributeLabel.text = UITextConfig.Instance.GetUIText("Atrribute")  + " " + infoData.Desc;
        needHonorLabel.text = UITextConfig.Instance.GetUIText("NeedHonor") + " " + (RoleInfo.honour >= infoData.NeedHonor ?"[00FF00]" : "[FF0000]") + infoData.NeedHonor;
        EnglishUILayout.FitSingleLine(titleLabel, 204f, 18f);
        EnglishUILayout.FitSingleLine(levelLabel, 188f, 16f);
        EnglishUILayout.FitBox(attributeLabel, 188f, 38f, 16f);
        EnglishUILayout.FitSingleLine(needHonorLabel, 188f, 16f);
        EnglishUILayout.FitSingleLine(tip.GetComponent<UILabel>(), 204f, 14f);
        EnglishUILayout.FitSingleLine(button.transform.Find("Label").GetComponent<UILabel>(), 128f, 18f);
        for (int i = needSourceParent.transform.childCount - 1; i >= 0; i--)
        {
            UnityEngine.Object.Destroy(needSourceParent.transform.GetChild(i).gameObject);
        }
        bool sourceEnough = true;
        int j = 0;
        if (infoData.NextLevelNo != 0)
        {
            foreach (KeyValuePair<TechBuildingInfo.Cost, int> pair in infoData.CostSources)
            {
                GameObject sourceDesc = NGUITools.AddChild(needSourceParent, needSourcePrefab);
                sourceDesc.SetActive(true);
                sourceDesc.transform.Find("Image").GetComponent<UISprite>().spriteName = "icon_" + pair.Key.ToString().ToLower();
                string colorCode = null;
                switch (pair.Key)
                {
                    case TechBuildingInfo.Cost.Gold:
                        if (RoleInfo.goldCost < pair.Value)
                        {
                            colorCode = "[FF0000]";
                            sourceEnough = false;
                        }
                        break;
                    case TechBuildingInfo.Cost.Wood:
                        if (RoleInfo.woodCost < pair.Value)
                        {
                            colorCode = "[FF0000]";
                            sourceEnough = false;
                        }
                        break;
                    case TechBuildingInfo.Cost.Rock:
                        if (RoleInfo.rockCost < pair.Value)
                        {
                            colorCode = "[FF0000]";
                            sourceEnough = false;
                        }
                        break;
                    case TechBuildingInfo.Cost.Crystal:
                        if (RoleInfo.crystalCost < pair.Value)
                        {
                            colorCode = "[FF0000]";
                            sourceEnough = false;
                        }
                        break;
                    default:
                        break;
                }
                if (colorCode == null)
                    colorCode = "[00FF00]";
                sourceDesc.transform.Find("Value").GetComponent<UILabel>().text = colorCode + pair.Value;
                sourceDesc.transform.localPosition += Vector3.down * j * 35;
                j++;
            }
        }
        //int no = infoData.No;
        //UIEventListener.Get(button).onClick = (go) =>
        //{
        //    EnhanceTownReq request = new EnhanceTownReq();
        //    request.setNo(no);
        //    Debug.Log("request.getNo() = " + request.getNo());
        //    Utility.SendNetPacket(MSGID_C2S.C2S_WARCOLLEGE_ENHANCE_REQ, request);
        //};
        ButtonState(infoData, sourceEnough);
    }

    private void ButtonState(TechBuildingInfo infoData, bool sourceEnough)
    {
        if (infoData.NextLevelNo == 0)
        {
            button.SetActive(false);
        }
        button.GetComponent<UIImageButton>().isEnabled = sourceEnough && RoleInfo.honour >= infoData.NeedHonor && RoleInfo.title > infoData.Level;
        tip.SetActive(RoleInfo.title <= infoData.Level);
        //buttonPrompt.enabled = RoleInfo.honour < infoData.NeedHonor;
        if (!(sourceEnough && RoleInfo.honour >= infoData.NeedHonor))
            return;
        int no = infoData.No;
        UIEventListener.Get(button).onClick = (go) =>
        {
            if(infoData.NextLevelInfo != null)
                ShowDialog(StrUtil.FormatStringByIndex(Global.Text.GetText("EnsureEnhance"), infoData.NextLevelInfo.Desc), (gox) => SendEnhanceReq(no));
        };
    }

    private void SendEnhanceReq(int no)
    {
        EnhanceTownReq request = new EnhanceTownReq();
        request.setNo(no);
        Debug.Log("request.getNo() = " + request.getNo());
        Utility.SendNetPacket(MSGID_C2S.C2S_WARCOLLEGE_ENHANCE_REQ, request);
    }

    private void ShowDialog(string content, UIEventListener.VoidDelegate ensureEvent)
    {
        DialogBoxControl dialogBox = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
        dialogBox.SetDialogBoxContent(content);
        dialogBox.ShowButton(true);
        if (ensureEvent != null)
        {
            dialogBox.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, ensureEvent);
        }
        else
        {
            dialogBox.SetDialogBoxType(DialogBoxControl.Type.Prompt);
        }
    }
}
