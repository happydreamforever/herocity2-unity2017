using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
/// <summary>
/// 每一个聊天内容上都会有一个脚本
/// </summary>
public class ChatSystemControl : MonoBehaviour
{
    public static int LineSpace = 10;
    /// <summary>
    /// 一行有多长
    /// </summary>
    public static int LineWidth = 45;
    /// <summary>
    /// label的大小
    /// </summary>
    public static int LabelSize = 16;
    private Vector2 currentPos = new Vector2(0f, 0f);//当前的位置
    private Vector2 initVec = new Vector2(0f, 0f);//初始化的位置
    public float maxCharWidth = 650f;//每行最大限制
    public GameObject NormalLabel;//label prefab
    public GameObject LinkLabel;//超链接prefab
    public int MaxLineNum = 100;//最大保存多少个聊天信息
    private float initGameObjectPosY = 0;
    private Vector3 initTransformPos;
	// Use this for initialization
	void Awake () {
        initGameObjectPosY = transform.localPosition.y;
        initTransformPos = transform.localPosition;
        //NormalLabel = transform.FindChild("Items/NormalLabel").gameObject;
        //LinkLabel = transform.FindChild("Items/LinkLabel").gameObject;
        //for (int idx = 0; idx < 1; idx++)
        //{
        //    //AppendChatInfo(idx + "我我我pupurgrf2146purgrf2146purgrf2146purgrf2146purgrf2146p2146purgrf2146rgrf2146");
        //    //找出最后几个数，有没有[ff0000][-]与他们想类似的，如果有对text特殊处理
        //    //link          <Link>[ff0000]xxx[-]</Link>
        //}
	}
    public void RemoveChatInfo()
    {
        Transform grid = transform.Find("Grid");
        while (grid.childCount > 0)
        {
            NGUITools.Destroy(grid.GetChild(0).gameObject);
        }
        currentPos = Vector2.zero;
        //initVec = Vector2.zero;
        //SpringPanel.Begin(gameObject, initTransformPos, 13f);
    }

    public void AppendChatInfo(string chat)
    {
        int gapChar = 1;//每次减去多少个字符
        float tmpChatHeight = currentPos.y;
        List<ChatItemInfo> list = ChatTools.ParseText(chat);//解析字符串
        GameObject grid = transform.Find("Grid").gameObject;
        if((list != null) && (list.Count > 0))
        {
            foreach (ChatItemInfo item in list)
            {
                string content = item.Content;
                if (content == null || content.Equals(""))
                    break;
                //List<ColorMark> colorMark = ChatTools.ParseStringColor(ref content);
                //需要记录所有[ff0000][-]的位置,然后赋值过后找到插入进去
                switch (item.Type)
                {
                    case "label":
                        bool isDone = true;
                        string c = content;
                        //int currentLabelLength = 0;//新加变量，给字段赋值
                        string color = "";
                        while (isDone)
                        {
                            if (c.Equals("")) 
                                break;
                            GameObject childLabel = NGUITools.AddChild(grid, NormalLabel);
                            childLabel.SetActive(true);
                            UILabel ui = childLabel.transform.Find("Label").GetComponent<UILabel>();
                            ui.preserveUserText = true;
                            ui.text = c;
                            while ((currentPos.x + ui.relativeSize.x * LabelSize) > maxCharWidth)//通过给label赋值来控制label的长度，可以通过改变gapChar减少遍历次数
                            {
                                if (!ui.text.Equals(""))
                                {
                                    ui.text = ui.text.Substring(0, ui.text.Length - gapChar);
                                }
                                else
                                    break;
                            }
                            if (ui.text.Length >= c.Length)
                            {
                                isDone = false;//下次执行跳出循环
                            }
                            if (c.Length >= ui.text.Length)//截掉已经使用的字符串
                                c = c.Substring(ui.text.Length, c.Length - ui.text.Length);
                            if (!color.Equals(""))//给截断的label重新赋值颜色
                                ui.text = color + ui.text;

                            string tmpS = ui.text;//查找颜色是否被截掉
                            MatchCollection matches = Regex.Matches(tmpS, Global.RegExp_LabelColorMarkHead);
                            foreach (Match mat in matches)
                            {
                                string subS = tmpS.Substring(mat.Index);
                                MatchCollection subMatch = Regex.Matches(subS, Global.RegExp_LabelColorMarkEnd);
                                if (subMatch.Count <= 0)
                                    color = mat.ToString();
                            }
                            //赋值位置以及碰撞
                            childLabel.transform.localPosition = new Vector3(currentPos.x, currentPos.y, childLabel.transform.localPosition.z);
                            currentPos.x += ui.relativeSize.x * LabelSize;
                            UIDragPanelContents drag = childLabel.GetComponent<UIDragPanelContents>();
                            if (drag)
                            {
                                drag.draggablePanel = gameObject.GetComponent<UIDraggablePanel>();
                            }
                            BoxCollider box = NGUITools.AddWidgetCollider(childLabel);//添加碰撞
                            box.size = new Vector3(box.size.x, box.size.y + 10f, box.size.z);
                            if ((currentPos.x + 30f) >= maxCharWidth && c.Length > 0)//30是结尾的误差
                            {
                                currentPos.x = initVec.x;
                                currentPos.y -= LabelSize + LineSpace;
                            }
                        }
                        break;
                    case "link":
                        bool isDoneLink = true;
                        string cLink = content;
                        while (isDoneLink)
                        {
                            if (cLink.Equals(""))
                                break;
                            GameObject childLink = NGUITools.AddChild(grid, LinkLabel);
                            childLink.SetActive(true);
                            UILabel uiLinkContent = childLink.transform.Find("Label").GetComponent<UILabel>();
                            uiLinkContent.preserveUserText = true;
                            uiLinkContent.text = cLink;
                            while ((currentPos.x + uiLinkContent.relativeSize.x * LabelSize) > maxCharWidth)
                            {
                                if (!uiLinkContent.text.Equals(""))
                                    uiLinkContent.text = uiLinkContent.text.Substring(0, gapChar);
                                else
                                    break;
                            }
                            if (uiLinkContent.text.Length >= cLink.Length)
                                isDone = false;
                            childLink.transform.localPosition = new Vector3(currentPos.x, currentPos.y, childLink.transform.localPosition.z);
                            currentPos.x += uiLinkContent.relativeSize.x * LabelSize;
                            UIDragPanelContents dragLink = childLink.GetComponent<UIDragPanelContents>();
                            if (dragLink)
                                dragLink.draggablePanel = gameObject.GetComponent<UIDraggablePanel>();
                            NGUITools.AddWidgetCollider(childLink);//添加碰撞
                            if(cLink.Length > uiLinkContent.text.Length)
                                cLink = cLink.Substring(uiLinkContent.text.Length, cLink.Length - uiLinkContent.text.Length);
                            //处理下划线，以及事件
                            if ((currentPos.x + 20f) > maxCharWidth)//20是结尾的误差
                            {
                                currentPos.x = initVec.x;
                                currentPos.y -= LabelSize + LineSpace;
                            }
                        }
                        break;
                    case "pic":
                        break;
                    default:
                        break;
                }
            }
        }
        if (currentPos.y * -1 > gameObject.GetComponent<UIPanel>().clipRange.w)
            SpringPanel.Begin(gameObject, new Vector3(transform.localPosition.x, currentPos.y * -1 - initGameObjectPosY, 0), 13f);
        //if (currentPos.y * -1 > gameObject.GetComponent<UIPanel>().clipRange.w)
        //    gameObject.GetComponent<UIDraggablePanel>().MoveRelative(new Vector3(0, Mathf.Abs(currentPos.y) - Mathf.Abs(tmpChatHeight), 0));
        currentPos.x = initVec.x;
        currentPos.y -= LabelSize + LineSpace;
        //while (grid.transform.childCount > MaxLineNum)
        //    NGUITools.Destroy(grid.transform.GetChild(0));
        if (grid.transform.childCount > MaxLineNum)
        {
            List<GameObject> destroyGo = new List<GameObject>();
            for (int idx = 0; idx < grid.transform.childCount - MaxLineNum; idx++)
            {
                destroyGo.Add(grid.transform.GetChild(idx).gameObject);
                //NGUITools.Destroy(grid.transform.GetChild(0));
            }
            foreach (GameObject go in destroyGo)
            {
                NGUITools.Destroy(go);
            }
            destroyGo.Clear();
        }
            //gameObject.GetComponent<UIDraggablePanel>().MoveRelative(new Vector3(0, LabelSize + LineSpace, 0));
    }


}
