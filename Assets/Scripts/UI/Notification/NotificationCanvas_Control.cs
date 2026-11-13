using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class NotificationCanvas_Control : MonoBehaviour
{
    private TweenPosition comp;
    private GameObject m_notification;
    private UILabel m_Message;
    private GameObject uiAnchor;

    private List<string> waitChatList = new List<string>();
    private List<string> currChatList = new List<string>();

    void Awake()
    {
        if (m_notification == null)
            m_notification = transform.Find("UIAnchor/Notification").gameObject;

        if (m_Message == null)
            m_Message = transform.Find("UIAnchor/Notification/lblContent").gameObject.GetComponent<UILabel>();
        if (uiAnchor == null)
            uiAnchor = transform.Find("UIAnchor").gameObject;
        uiAnchor.GetComponent<UIAnchor>().uiCamera = GameObject.Find("UITips/UICamera").GetComponent<Camera>();

        this.comp = UITweener.Begin<TweenPosition>(m_Message.gameObject, 10f);
        this.comp.method = UITweener.Method.Linear;
        this.comp.style = UITweener.Style.Once;
        this.comp.enabled = false;
        this.comp.onFinished += OnExecuteFinished;
    }

    private void Update()
    {
        if (this.comp.enabled)
            return;

        foreach (string waitMsg in waitChatList)
        {
            currChatList.Add(waitMsg);
        }
        waitChatList.Clear();

        if (this.currChatList.Count > 0)
        {   //设定至最上层
            //float z = GUIManager.Instance.MCurrentLay - GUIManager.UIPanelDepth;
            //uiAnchor.transform.localPosition = new Vector3(uiAnchor.transform.localPosition.x, uiAnchor.transform.localPosition.y, z); 

            m_Message.text = this.currChatList[0]; 
            this.currChatList.RemoveAt(0);
            float num = this.m_Message.relativeSize.x * this.m_Message.transform.localScale.x;
            this.comp.from = new Vector3((this.m_Message.transform.localRotation.x + num / 2) + 360, 1f, -0.001f);
            this.comp.to = new Vector3(this.comp.from.x * -1, 1f, -0.001f);
            this.comp.duration = Mathf.Abs((float)(this.comp.from.x - this.comp.to.x)) / 100f;
            this.comp.Reset();
            this.comp.enabled = true;
        }
    }

    public void OnExecuteFinished(UITweener tween)
    {
        this.comp.enabled = false;
        if (waitChatList.Count + currChatList.Count == 0)
            this.disable();
    }

    public void setGMMsg(string msgContent)
    {
        if (msgContent != null && msgContent.Length > 0)
        {
            waitChatList.Add(msgContent);
            this.enable();            
        }
    }

    void disable()
    {
        if (enabled)
            enabled = false;
        if (m_notification.activeSelf)
            m_notification.SetActive(false);
    }

    void enable()
    {
        if (!m_notification.activeSelf)
            m_notification.SetActive(true);
        if (!enabled)
            enabled = true;
    }
}