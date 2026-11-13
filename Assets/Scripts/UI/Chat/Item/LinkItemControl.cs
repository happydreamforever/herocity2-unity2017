using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class LinkItemControl : MonoBehaviour {
    /// <summary>
    /// 与该条超链接想关联的超链接。（换行）
    /// </summary>
    private List<GameObject> _linkList;
    /// <summary>
    /// 文字内容
    /// </summary>
    private string content;
    /// <summary>
    /// 文字显示的label
    /// </summary>
    private UILabel labelText;
    /// <summary>
    /// 下划线显示的label
    /// </summary>
    private UILabel labelXhx;
    /// <summary>
    /// 下划线的gameobject
    /// </summary>
    private GameObject xhxGo;
    /// <summary>
    /// 显示文字的gameobject
    /// </summary>
    private GameObject labelGo;
    /// <summary>
    /// 当前label排到的高度
    /// </summary>
    private float currentHegith;
	// Use this for initialization
	void Awake () {
        //显示文字的物体和组件初始化
        labelGo = transform.Find("Label").gameObject;
        labelText = labelGo.GetComponent<UILabel>();
        //显示下划线的物体和组件的初始化
        xhxGo = transform.Find("link").gameObject;
        labelXhx = xhxGo.GetComponent<UILabel>();
        currentHegith = 0;
	}
    /// <summary>
    /// 显示一条聊天数据
    /// </summary>
    /// <param name="info"></param>
    public void AppendChatInfo(ChatContentInfo info)
    {
    }
}
