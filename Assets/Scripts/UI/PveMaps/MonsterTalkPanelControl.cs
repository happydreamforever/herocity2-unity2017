using UnityEngine;
using System.Collections;

public class MonsterTalkPanelControl : MonoBehaviour {

    private GameObject talkPanel;
    private string talkPanelResName = "monsterTalkPanel";

    private GameObject backgroundObj = null;
    private GameObject textObj = null;

    private float talkPanelOffsetX = 40f;
    private float talkPanelOffsetY = 60f;

    void Awake()
    {
        if (talkPanel == null)
        {
            Object talkPanelObj = InitGame.Instance.GetCurrentSceneAssetPrefabObjectType(talkPanelResName);//Resources.Load(UrlManager.GAME_PVE_MAP_SINGLE_PATH + talkPanelResName);
            if (talkPanelObj != null)
            {
                talkPanel = Instantiate(talkPanelObj) as GameObject;
                talkPanel.name = talkPanelResName;
                GameObjectTools.SetParent(talkPanel, gameObject, true);
                talkPanel.transform.localPosition = new Vector3(talkPanelOffsetX, talkPanelOffsetY, -1.5f);//-0.1f);
                talkPanel.SetActive(false);
            }
        }

        talkPanel = transform.Find(talkPanelResName).gameObject;
        backgroundObj = talkPanel.transform.Find("Background").gameObject;
        textObj = talkPanel.transform.Find("Text").gameObject;
        textObj.GetComponent<UILabel>().font = GlobalUI.GetUIFont();
    }

    /// <summary>
    /// 向panel赋值
    /// </summary>
    /// <param name="content">内容</param>
    /// <param name="destoryTime">消失时间(几秒后消失)</param>
	public void SetData(string content, float destoryTime)
    {
        if (textObj == null)
            textObj = transform.Find("monsterTalkPanel/text").gameObject;
        UILabel uilabel = textObj.GetComponent<UILabel>();
        if (uilabel != null && content.Length > 0)
        {
            talkPanel.SetActive(true);
            uilabel.text = content;
            AutoAdaptBg(uilabel);

            UnityTimer.Start(this, destoryTime, delegate()
            {
                talkPanel.SetActive(false);
            });
        }
    }

    void AutoAdaptBg(UILabel uilabel)
    {
        float bgX = uilabel.relativeSize.x * uilabel.transform.localScale.x;
        float bgY = uilabel.relativeSize.y * uilabel.transform.localScale.y;
        //Debug.Log(string.Format("==AutoAdaptBg==relativeSizeX:{0},relativeSizeY:{1}==uilableScaleX:{2},uilableScaleY:{3}", uilabel.relativeSize.x, uilabel.relativeSize.y, uilabel.transform.localScale.x, uilabel.transform.localScale.y));
        backgroundObj.transform.localScale = new Vector3(bgX+20, bgY+40, 0);
    }

}
