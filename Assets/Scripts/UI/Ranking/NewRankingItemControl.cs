using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class NewRankingItemControl : MonoBehaviour {
    public const int DESTORY_HEIGHT = 500;
    public UIDraggablePanel panel;
    public GameObject prefab;
    private UIDragPanelControl control;
    private int myRank;
    private List<RoleTitleInfo> list;
    private int myIndex = -1;
	// Use this for initialization
	void Awake () {
        control = gameObject.GetComponent<UIDragPanelControl>();
        panel = transform.parent.gameObject.GetComponent<UIDraggablePanel>();
        control.MaxItemPos = new Vector3(control.MinItemPos.x, control.MinItemPos.y - NewRankingControl.RANK_WIDTH, control.MinItemPos.z);
        control.MinEvent += MinEvent;
        control.MaxEvent += MaxEVent;
	}
    //下
    private void MaxEVent()
    {
        int idx = Mathf.Abs((int)(control.MaxItemPos.y / NewRankingControl.RANK_WIDTH));
        if (control.MaxItemPos.y > 0)
            idx = Mathf.Abs(idx - myIndex + 1);
        else
            idx = Mathf.Abs(idx + myIndex + 1);
        List<GameObject> _list = new List<GameObject>();
        for (int i = 0; i < transform.childCount; i++)
        {
            float height = transform.GetChild(i).localPosition.y;
            if (height > (control.MaxItemPos.y + DESTORY_HEIGHT))
            {
                _list.Add(transform.GetChild(i).gameObject);
                if (control.MinItemPos.y >= height)
                    control.MinItemPos = new Vector3(control.MinItemPos.x, height + NewRankingControl.RANK_WIDTH, control.MinItemPos.z);
            }
        }
        foreach (GameObject go in _list)
        {
            NGUITools.Destroy(go);
        }
        upDataView(SubRankingDataList(list, true, idx, NewRankingControl.RANK_SHOW_NUM - 1), true, myRank);
    }
    //上
    private void MinEvent()
    {
        int idx = Mathf.Abs((int)(control.MinItemPos.y / NewRankingControl.RANK_WIDTH));
        if (control.MinItemPos.y > 0)
            idx = Mathf.Abs(myIndex - idx) - 1;
        else
            idx = Mathf.Abs(myIndex + idx) - 1;
        List<GameObject> _list = new List<GameObject>();
        for (int i = 0; i < transform.childCount; i++)
        {
            float height = transform.GetChild(i).localPosition.y;
            if (height < (control.MaxItemPos.y - DESTORY_HEIGHT))
            {
                _list.Add(transform.GetChild(i).gameObject);
                if (control.MaxItemPos.y <= height)
                    control.MaxItemPos = new Vector3(control.MaxItemPos.x, height - NewRankingControl.RANK_WIDTH, control.MaxItemPos.z);
            }
        }
        foreach (GameObject go in _list)
        {
            NGUITools.Destroy(go);
        }
        upDataView(SubRankingDataList(list, false, idx, NewRankingControl.RANK_SHOW_NUM - 1), false, myRank);
    }
    /// <summary>
    /// 显示排行内容
    /// </summary>
    /// <param name="myRank">我的名次</param>
    /// <param name="list">排行数据</param>
    /// <param name="isMove">是否从我的位置开始排(true就是世界排行，false就是查看自己排行)</param>
    public void SetData(int _myRank, List<RoleTitleInfo> _list, bool isMove)
    {
        control.MinItemPos = Vector3.zero;
        control.MaxItemPos = new Vector3(control.MinItemPos.x, control.MinItemPos.y - NewRankingControl.RANK_WIDTH, control.MinItemPos.z);
        myRank = _myRank;
        list = _list;
        int _myIndex = CheckMyIndex(_list, _myRank);
        //if (_myIndex == -1)
        //    return;
        if (isMove)
        {
            myIndex = 0;
            upDataView(SubRankingDataList(_list, true, 0, NewRankingControl.RANK_SHOW_NUM - 1), true, _myRank);
        }
        else
        {
            myIndex = _myIndex;
            upDataView(SubRankingDataList(_list, false, myIndex - 1, (int)(NewRankingControl.RANK_SHOW_NUM / 2) - 1), false, _myRank);//从我的上一个开始截取
            upDataView(SubRankingDataList(_list, true, myIndex, (int)(NewRankingControl.RANK_SHOW_NUM / 2) - 1), true, _myRank);//从我的上一个开始截取
        }
    }
    public void DestoryChild()
    {
        while (transform.childCount > 0)
        {
            NGUITools.Destroy(transform.GetChild(0).gameObject);
        }
    }
    private int CheckMyIndex(List<RoleTitleInfo> _list, int _myRank)
    {
        int idx = -1;
        for (int i = 0; i < _list.Count; i++)
        {
            if (_myRank == _list[i].getIndex())
            {
                idx = i;
            }
        }
        return idx;
    }
    //移动到我的位置
    public void MoveMyRank()
    { 
        
    }
    /// <summary>
    /// 截取list
    /// </summary>
    /// <param name="list">要截取的list</param>
    /// <param name="upOrDown">向上还是向下截取 flase是往上 true是往下</param>
    /// <param name="startIndex">开始截取的ID</param>
    /// <param name="subLength">截取的长度</param>
    /// <returns>截取过后的list，用来显示排名</returns>
    public static List<RoleTitleInfo> SubRankingDataList(List<RoleTitleInfo> list, bool upOrDown, int startIndex, int subLength)
    {
        List<RoleTitleInfo> info = new List<RoleTitleInfo>();
        if (list != null && list.Count > 0 && startIndex >= 0 && subLength > 0 && ((list.Count) > startIndex))
        {
            int temp = 0;
            if (upOrDown)//向下截取
            {
                for (int idx = startIndex; idx < list.Count; idx++)
                {
                    if (temp > subLength)
                    {
                        break;
                    }
                    else
                    {
                        info.Add(list[idx]);
                        temp++;
                    }
                }
            }
            else//向上截取
            {
                for (int idx = startIndex; idx >= 0; idx--)
                {
                    if (temp > subLength)
                    {
                        break;
                    }
                    else
                    {
                        info.Add(list[idx]);
                        temp++;
                    }
                }
            }
        }
        return info;
    }

    /// <summary>
    /// 更新初始化排行信息
    /// </summary>
    /// <param name="list">已经截取过的LIST</param>
    /// <param name="upOrDown">是向上实例化还是向下实例化</param>
    /// <param name="parent">排名信息的父物体，必须绑定UIDragPanelControl脚本，以取到他的最大或者最小值</param>
    private void upDataView(List<RoleTitleInfo> list, bool upOrDown, int myRank)
    {
        if (list == null || list.Count <= 0)
            return;
        int tempY = 0;
        foreach (RoleTitleInfo title in list)
        {
            GameObject child = NGUITools.AddChild(gameObject, prefab);
            child.SetActive(true);
            child.GetComponent<UIDragPanelContents>().draggablePanel = panel;
            Transform childT = child.transform;
            //生成单个内容位置
            if (upOrDown)//向下生成
            {
                childT.localPosition = new Vector3(0, NewRankingControl.RANK_WIDTH + control.MaxItemPos.y, -0.1f);
            }
            else//向上生成
            {
                childT.localPosition = new Vector3(0, NewRankingControl.RANK_WIDTH * -1f + control.MinItemPos.y, -0.1f);
            }
            if (control.MaxItemPos.y > childT.localPosition.y)
                control.MaxItemPos = new Vector3(control.MaxItemPos.x, childT.localPosition.y, control.MaxItemPos.z);
            if (control.MinItemPos.y < childT.localPosition.y)
                control.MinItemPos = new Vector3(control.MinItemPos.x, childT.localPosition.y, control.MinItemPos.z);

            //设置单个内容信息
            SetSingleRanking(childT, title, (myRank == title.getIndex()));
            tempY++;
        }
    }

    /// <summary>
    /// 设置单个排名信息
    /// </summary>
    /// <param name="child">实例化出来的物体</param>
    /// <param name="title">物体信息</param>
    /// <param name="isMyRank">是否是自己的排名</param>
    private void SetSingleRanking(Transform child, RoleTitleInfo title, bool isMyRank)
    {
        float z = child.Find("icon/roleIcon").localPosition.z;
        UISprite roleIcon = child.Find("icon/roleIcon").GetComponent<UISprite>();
        //if (title.getSex() == 0)
        //    roleIcon.spriteName = "photo_player_female";
        //else
        //    roleIcon.spriteName = "photo_player_male";
        CreateHeroXMLInfo heroInfo = XMLManager.CreateHero.GetHeroInfo(title.getRace(), title.getSex());
        if (heroInfo != null)
        {
            roleIcon.gameObject.SetActive(true);
            roleIcon.spriteName = heroInfo.HeadImage;
        }
        else
        {
            roleIcon.gameObject.SetActive(false);
        }
        roleIcon.MakePixelPerfect();
        Vector3 position = child.Find("icon/roleIcon").localPosition;
        position.z = z;
        child.Find("icon/roleIcon").localPosition = position;
        child.Find("labels/roleCapacity").GetComponent<UILabel>().text = title.getFightValue().ToString();
        child.Find("labels/roleName").GetComponent<UILabel>().preserveUserText = true;
        child.Find("labels/roleName").GetComponent<UILabel>().MarkAsChanged();
        child.Find("labels/roleName").GetComponent<UILabel>().text = title.getName();
        if (XMLManager.Titles.GetTitleInfo(title.getTitle()) != null)
            child.Find("labels/roleTitle").GetComponent<UILabel>().text = XMLManager.Titles.GetTitleInfo(title.getTitle()).Name;
        if(title.getLeague() == null || title.getLeague().Equals(""))
            child.Find("labels/roleUnion").GetComponent<UILabel>().text = UITextConfig.Instance.GetUIText("HeroNull");
        else
            child.Find("labels/roleUnion").GetComponent<UILabel>().text = title.getLeague();

        UISprite us = child.Find("icon/up").GetComponent<UISprite>();
        if (title.getTendency() == 0)
        {
            us.spriteName = "hero_paihangbang_13";
        }
        else if (title.getTendency() == 1)
        {
            us.spriteName = "hero_paihangbang_08";
        }
        else
        {
            us.spriteName = "hero_paihangbang_10";
        }
        us.MakePixelPerfect();
        us.transform.localPosition = new Vector3(us.transform.localPosition.x, us.transform.localPosition.y, -0.6f);
        UISprite usBG = child.Find("bg/Sprite").GetComponent<UISprite>();
        UISprite usBG2 = child.Find("place/Sprite").GetComponent<UISprite>();
        switch (title.getIndex())
        {
            case 1:
                usBG.spriteName = "hero_paihangbang_07";
                usBG2.spriteName = "hero_paihangbang_06";
                break;
            case 2:
                usBG.spriteName = "hero_paihangbang_01";
                usBG2.spriteName = "hero_paihangbang_00";
                break;
            case 3:
                usBG.spriteName = "hero_paihangbang_03";
                usBG2.spriteName = "hero_paihangbang_02";
                break;
            default:
                usBG.spriteName = "hero_paihangbang_05";
                usBG2.spriteName = "hero_paihangbang_04";
                break;
        }
        if (isMyRank)
        {
            //如果是玩家自己，则修改字体颜色
            child.Find("labels/roleCapacity").GetComponent<UILabel>().color = Color.green;
            child.Find("labels/roleName").GetComponent<UILabel>().color = Color.green;
            child.Find("labels/roleTitle").GetComponent<UILabel>().color = Color.green;
            child.Find("labels/roleUnion").GetComponent<UILabel>().color = Color.green;
            child.Find("bg/lightbg").gameObject.SetActive(true);
        }

        if (title.getIndex() > 0)
        {
            GameObject numPrefab = child.Find("place/numItem").gameObject;
            numPrefab.SetActive(false);
            GameObject numParent = child.Find("place/num").gameObject;
            while (numParent.transform.childCount > 0)
            {
                NGUITools.Destroy(numParent.transform.GetChild(0));
            }
            string num = title.getIndex().ToString();
            for (int idx = 0; idx < num.Length; idx++)
            {
                char s = num[idx];
                GameObject numChild = NGUITools.AddChild(numParent, numPrefab);
                numChild.SetActive(true);
                numChild.transform.localScale = new Vector3(26f, 30f, 0f);
                numChild.transform.localPosition = new Vector3(13f * idx, 0f, 0f);
                numChild.GetComponent<UISprite>().spriteName = "hero_shuxingui_number" + s;
            }
            Transform t = numParent.transform;
            if (num.Length > 1)
            {
                t.localPosition = new Vector3(t.localPosition.x - 13 * ((num.Length - 1f) / 2f), t.localPosition.y, t.localPosition.z);
            }
        }
    }
}
