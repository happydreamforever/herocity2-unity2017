using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MailBoxControl : MonoBehaviour {
    public static int MailItemHeight = 71;
    public static Color NotReadColor = new Color(0f, 1f, 0f, 1f);
    public static Color ReadColor = new Color(1f, 1f, 1f, 1f);


    private GameObject mailItemPrefab;
    private GameObject mailParent;
    private GameObject closeBtn;
    private GameObject sendBtn;
    private GameObject deleBtn;
    private GameObject assBtn;
    private UIImageButton assImage;

    private UILabel mailContentLabel;
    private UILabel MailNumLabel;
    private Dictionary<int, MailBoxInfo> mailDic;

    private Dictionary<int, GameObject> accessorDic;

    private MailBoxInfo currentInfo;

    private GameObject bg;
	// Use this for initialization
	void Awake () 
    {
        getGameObject();
	}
    private void getGameObject()
    {

        mailItemPrefab = transform.Find("left/item").gameObject;
        mailParent = transform.Find("left/panel/mail").gameObject;
        mailContentLabel = transform.Find("right/ContentDragParent/content").GetComponent<UILabel>();
        MailNumLabel = transform.Find("MailNumLabel").GetComponent<UILabel>();
        closeBtn = transform.Find("closeBtn").gameObject;
        accessorDic = new Dictionary<int, GameObject>();
        accessorDic.Add(1, transform.Find("right/accessories/item1").gameObject);
        accessorDic.Add(2, transform.Find("right/accessories/item2").gameObject);
        accessorDic.Add(3, transform.Find("right/accessories/item3").gameObject);
        accessorDic.Add(4, transform.Find("right/accessories/item4").gameObject);
        accessorDic.Add(5, transform.Find("right/accessories/item5").gameObject);

        foreach (GameObject go in accessorDic.Values)
        {
            UIEventListener.Get(go).onClick += OnAccessorClick;
        }


        UIEventListener.Get(closeBtn).onClick += OnGameObjectClick;
        

        sendBtn = transform.Find("sendMail").gameObject;
        UIEventListener.Get(sendBtn).onClick += OnGameObjectClick;
        deleBtn = transform.Find("deleMail").gameObject;
        UIEventListener.Get(deleBtn).onClick += OnGameObjectClick;
        assBtn = transform.Find("assMail").gameObject;
        UIEventListener.Get(assBtn).onClick += OnGameObjectClick;
        //assBtn.SetActive(false);
        //bg = transform.FindChild("bg").gameObject;
        //UIEventListener.Get(bg).onClick += OnGameObjectClick;
        assImage = assBtn.GetComponent<UIImageButton>();
        assImage.isEnabled = false;
        mailContentLabel.text = "";
    }

    private void OnAccessorClick(GameObject go)
    {
        if (go.transform.Find("Sprite").gameObject.activeSelf)
        {
            BaseItem bi = XMLManager.Item.GetItemBySpriteName(go.transform.Find("Sprite").GetComponent<UISprite>().spriteName);
            if (GUIManager.Instance.GetUIView(UIConfig.TipPanel) == null)
                GUIManager.Instance.AddUIView(UIConfig.TipPanel);
            //GUIManager.Instance.SwapView(UIConfig.TipPanel);
            //UIItemTip.GetFunctionButton(0);
            if (bi.Sort != BaseItem.Category.Equipment)
                UIItemTip.ShowText(bi.GetFullDesc());
            else
            {
                Equipment equip = (Equipment)bi;
                //exchange old suit to skill version,2014.1 one line 
                //EquipSuitInfo esi = XMLManager.EquipSuit.GetSuitById(equip.SetNo);
                EquipSuitInfoSkillVer esi = XMLManager.EquipSuit.GetSuitById(equip.SetNo);
                //end change
                if (esi != null)
                    UIItemTip.ShowTexts(new string[] { bi.GetFullDesc(), esi.GetFullDesc(null), equip.DescThird() });//esi.GetFullDesc(0)
                else
                    UIItemTip.ShowTexts(new string[] { bi.GetFullDesc(), equip.DescThird() });
            }
        }
    }
    /// <summary>
    /// 设置邮件是否被读取
    /// </summary>
    /// <param name="flag"></param>
    public void SetMailFlag(int flag)
    {
        if (currentInfo != null && mailDic != null)
        {
            if (mailDic.ContainsKey(currentInfo.SeqId))
            {
                if (mailDic[currentInfo.SeqId].MailFlag == 3)
                    return;
                mailDic[currentInfo.SeqId].MailFlag = flag;
                for (int idx = 0; idx < mailParent.transform.childCount; idx++)
                {
                    if (currentInfo.SeqId == int.Parse(mailParent.transform.GetChild(idx).name))
                    {
                        if (currentInfo.MailAtt.Equals("") || currentInfo.MailFlag == 3)
                            mailParent.transform.GetChild(idx).Find("fujian").gameObject.SetActive(false);
                    }
                }
            }
        }
    }

    public void SetAssBtnActive(bool active)
    {
        assImage.isEnabled = active;
        if (!active)
        {
            foreach (GameObject child in accessorDic.Values)
            {
                child.transform.Find("Sprite").gameObject.SetActive(false);
                child.transform.Find("Label").gameObject.SetActive(false);
                child.transform.Find("iconBg").gameObject.SetActive(false);
            }
        }
    }

    private void OnGameObjectClick(GameObject go)
    {
        if (go.name != "closeBtn")
        {
            AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        }
        switch (go.name)
        {
            case "closeBtn":
                GUIManager.Instance.RemoveUIView(UIConfig.MailBoxPanel);
                break;
            case "sendMail"://写邮件
                //GUIManager.Instance.RemoveUIView(UIConfig.MailBoxPanel);
                if (GUIManager.Instance.GetUIView(UIConfig.WriteMailPanel) != null)
                    GUIManager.Instance.RemoveUIView(UIConfig.WriteMailPanel);
                GUIManager.Instance.AddUIView(UIConfig.WriteMailPanel);
                break;
            case "deleMail":
                string error = "";
                string mailId = "";
                for (int idx = 0; idx < mailParent.transform.childCount; idx++)
                {
                    if (mailParent.transform.GetChild(idx).Find("Sprite").gameObject.active)
                    {
                        mailId = mailParent.transform.GetChild(idx).name + ";";
                        if (mailDic.ContainsKey(int.Parse(mailParent.transform.GetChild(idx).name)))
                        {
                            if (mailDic[int.Parse(mailParent.transform.GetChild(idx).name)].MailFlag == 1)//判断是否存在未读取的邮件
                            {
                                error = UITextConfig.Instance.GetUIText("MailBoxWriteDeleteNotice");
                            }
                            else if (mailDic[int.Parse(mailParent.transform.GetChild(idx).name)].MailFlag == 4 && !mailDic[int.Parse(mailParent.transform.GetChild(idx).name)].MailAtt.Equals(""))//判断是否有未领取附件的邮件
                            {
                                string str = mailDic[int.Parse(mailParent.transform.GetChild(idx).name)].MailAtt;
                                string[] s = str.Split(';');
                                for (int idx1 = 0; idx1 < s.Length; idx1++)
                                {
                                    if (!s[idx1].Equals("") && s[idx1] != null && s[idx1].Split(':')[0] != "0")
                                        error = UITextConfig.Instance.GetUIText("MailBoxWriteAssDeleteNotice");
                                }
                            }
                        }
                    }
                }
                if (error.Equals(""))//如果没有警告，证明删除的邮件没有未读取或者未领取附件的邮件，直接发送删除邮件消息
                {
                    if (mailId.Equals(""))
                        return;
                    mailId = mailId.Substring(0, mailId.Length - 1);
                    MailDeleteReq req = new MailDeleteReq();
                    req.setSeqId(mailId);
                    ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_MAIL_DELETE_REQ, req);//发送请求事件
                }
                else//如果有邮件未读取或者未领取附件的邮件，提示并且读取
                {
                    if(GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel) == null)
                        GUIManager.Instance.AddUIView(UIConfig.DialogBoxPanel);
                    DialogBoxControl control = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
                    control.ShowButton(true);
                    control.SetButtonEventDelegate(DialogBoxControl.ButtonFunc.Ensure, delegate
                    {
                        if (mailId.Equals(""))
                            return;
                        mailId = mailId.Substring(0, mailId.Length - 1);
                        MailDeleteReq req = new MailDeleteReq();
                        req.setSeqId(mailId);
                        ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_MAIL_DELETE_REQ, req);//发送请求事件
                    });
                    control.SetDialogBoxContent(error);
                }
                break;
            case "assMail":
                if (currentInfo != null)
                { 
                    //发送接受附件消息
                    if(currentInfo.MailFlag != 3 && currentInfo.MailAtt.Length > 0)
                    {
                        MailAttachmentGetReq req2 = new MailAttachmentGetReq();
                        req2.setSeqId(currentInfo.SeqId);
                        ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_MAIL_ATTACHMENT_REQ, req2);//发送请求事件
                    }
                }
                break;
            case "bg":
                GUIManager.Instance.SwapView(UIConfig.MailBoxPanel);
                break;
            default:
                break;
        }
    }
    /// <summary>
    /// 新增邮件
    /// </summary>
    /// <param name="info"></param>
    public void AddMailData(MailTransferInfo info)
    {
        if (mailDic == null)
        {
            mailDic = new Dictionary<int, MailBoxInfo>();
        }
        if (info == null || !mailDic.ContainsKey(info.getSeqId()))
            return;
        MailBoxInfo infoBox = new MailBoxInfo();
        infoBox.SeqId = info.getSeqId();
        infoBox.MailType = info.getMailType();
        infoBox.SendRoleName = info.getSendRoleName();
        infoBox.MailContext = info.getMailContext();
        infoBox.MailFlag = info.getMailFlag();
        infoBox.MailAtt = info.getMailAtt();
        infoBox.MailReserve = info.getMailReserve();
        infoBox.MailTime = info.getMailTime();

        mailDic.Add(infoBox.SeqId, infoBox);

        InitMailData(int.Parse(MailNumLabel.text) + 1, mailDic);
    }
    /// <summary>
    /// 删除邮件，并且选中下一个邮件
    /// </summary>
    /// <param name="mailId"></param>
    public void DeleteMailData(int mailId)
    {
        if (mailDic == null || mailDic.Count < 0)
            return;
        if (mailDic.ContainsKey(mailId))
        {
            List<int> list = new List<int>();
            foreach (int id in mailDic.Keys)
            {
                list.Add(id);//记录邮件所有ID
            }
            int temp = -1;
            for (int idx = 0; idx < list.Count; idx++)//查找当前ID的index
            {
                if (list[idx] == mailId)
                {
                    temp = idx;
                    break;
                }
            }
            mailDic.Remove(mailId);
            InitMailData(mailDic.Count, mailDic);
            if (temp + 1 < list.Count)//根据当前删除的index查找显示的邮件
            {
                SelectMail(list[temp + 1]);
            }
            else if(temp >= 1)
            { 
                SelectMail(list[temp - 1]);
            }
        }
    }
    /// <summary>
    /// 选中邮件
    /// </summary>
    /// <param name="mailId"></param>
    public void SelectMail(int mailId)
    {
        for (int idx = 0; idx < mailParent.transform.childCount; idx++)
        {
            if (mailParent.transform.GetChild(idx).gameObject.name == mailId.ToString())
            {
                OnMailItemClick(mailParent.transform.GetChild(idx).gameObject);//触发邮件的点击事件
                Transform t = mailParent.transform.parent;
                if(mailDic.Count > 5)//判断邮件位置，并且移动  
                    SpringPanel.Begin(t.gameObject, new Vector3(t.localPosition.x, mailParent.transform.GetChild(idx).localPosition.y * -1 - 2 * MailItemHeight, t.localPosition.z), 10f);
                else
                    SpringPanel.Begin(t.gameObject, new Vector3(t.localPosition.x, 135f, t.localPosition.z), 10f);
                break;
            }
        }
    }
    public void InitMailData(int count, Dictionary<int, MailBoxInfo> mailList)
    {
        MailNumLabel.text = count.ToString() + "/500";
        while (mailParent.transform.childCount > 0)
        {
            NGUITools.Destroy(mailParent.transform.GetChild(0).gameObject);
        }
        if (mailList != null && mailList.Count > 0)
        {
            currentInfo = null;
            mailDic = mailList;
            int temp = 0;
            foreach (GameObject child in accessorDic.Values)
            {
                child.transform.Find("Sprite").gameObject.SetActive(false);
                child.transform.Find("Label").gameObject.SetActive(false);
                child.transform.Find("iconBg").gameObject.SetActive(false);
            }
            foreach (MailBoxInfo info in mailDic.Values)
            {
                GameObject child = NGUITools.AddChild(mailParent, mailItemPrefab);
                child.SetActive(true);
                UILabel sendName = child.transform.Find("sendName").GetComponent<UILabel>();
                UILabel mailDate = child.transform.Find("mailDate").GetComponent<UILabel>();
                if (info.MailFlag == 1)
                {
                    sendName.color = NotReadColor;
                    mailDate.color = NotReadColor;
                }
                else
                {
                    mailDate.color = ReadColor;
                    sendName.color = ReadColor;
                }
                if (info.MailAtt.Equals("") || info.MailFlag == 3)
                    child.transform.Find("fujian").gameObject.SetActive(false);
                child.name = info.SeqId.ToString();
                child.transform.localPosition = new Vector3(0f, temp * MailItemHeight * -1, 0f);
                sendName.preserveUserText = true;
                sendName.MarkAsChanged();
                sendName.text = info.SendRoleName;
                mailDate.text = info.MailTime;
                //child.transform.FindChild("Checkbox").GetComponent<UICheckbox>().isChecked = false;
                temp++;
                UIEventListener.Get(child).onClick += OnMailItemClick;
            }
        }
        mailContentLabel.text = "";
        SetAssBtnActive(false);
        MailListBGActive(false);
    }
    private void MailListBGActive(bool active)
    {
        for (int idx = 0; idx < mailParent.transform.childCount; idx++)
        {
            mailParent.transform.GetChild(idx).Find("Sprite").gameObject.SetActive(active);
        }
    }

    private void OnMailItemClick(GameObject go)
    {
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        MailListBGActive(false);
        go.transform.Find("Sprite").gameObject.SetActive(true);
        int id = int.Parse(go.name);
        mailContentLabel.text = "";
        if (mailDic.ContainsKey(id))
        {
            currentInfo = mailDic[id];
            //添加邮件内容并且添加附件
            if (mailDic[id].MailFlag == 1)
            {
                MailReadReq req = new MailReadReq();
                req.setSeqId(id);
                ModelManager.GetModel<Model>().SendNetPacket((int)MSGID_C2S.C2S_MAIL_READ_REQ, req);//发送请求事件   
                UILabel sendName = go.transform.Find("sendName").GetComponent<UILabel>();
                UILabel mailDate = go.transform.Find("mailDate").GetComponent<UILabel>();
                mailDate.color = ReadColor;
                sendName.color = ReadColor;
            }
            foreach (GameObject child in accessorDic.Values)
            {
                child.transform.Find("Sprite").gameObject.SetActive(false);
                child.transform.Find("Label").gameObject.SetActive(false);
                child.transform.Find("iconBg").gameObject.SetActive(false);
            }
            //assBtn.SetActive(false);
            assImage.isEnabled = false;
            if (mailDic[id].MailFlag != 3)
            {
                if (mailDic[id].MailAtt != null && mailDic[id].MailAtt.Length > 0)
                {
                    string itemStr = mailDic[id].MailAtt;
                    string[] itemArr = itemStr.Split(';');
                    if (itemArr != null && itemArr.Length > 0)
                    {
                        //assBtn.SetActive(true);
                        assImage.isEnabled = true;
                        int temp = 1;
                        for (int idx = 0; idx < itemArr.Length; idx++)
                        {
                            string tempStr = itemArr[idx];
                            string[] rewardItem = tempStr.Split(':');
                            if (rewardItem != null && rewardItem.Length > 0)
                            {
                                //accessorDic
                                if (temp > 5 || rewardItem[0].Equals(""))
                                    continue;
                                BaseItem item = XMLManager.Item.GetItemById(int.Parse(rewardItem[0]));
                                if (item == null)
                                    continue;
                                accessorDic[temp].transform.Find("Sprite").gameObject.SetActive(true);
                                accessorDic[temp].transform.Find("Label").gameObject.SetActive(true);
                                accessorDic[temp].transform.Find("iconBg").gameObject.SetActive(true);

                                accessorDic[temp].transform.Find("Sprite").gameObject.GetComponent<UISprite>().spriteName = XMLManager.Item.GetItemById(int.Parse(rewardItem[0])).IconID;
                                accessorDic[temp].transform.Find("Label").gameObject.GetComponent<UILabel>().text = rewardItem[1];
                                accessorDic[temp].transform.Find("iconBg").GetComponent<UISprite>().spriteName = item.QualityColor;
                                temp++;
                            }
                        }
                    }
                }
            }
            mailContentLabel.preserveUserText = mailDic[id].MailType != 2;
            mailContentLabel.MarkAsChanged();
            mailContentLabel.text = mailDic[id].MailContext;
            NGUITools.AddWidgetCollider(mailContentLabel.gameObject);
            SpringPanel.Begin(mailContentLabel.transform.parent.gameObject, Vector3.zero, 13f);
        }
    }
}
