using UnityEngine;
using System.Collections;

public class PveLevelPanelControl : MonoBehaviour
{

    private static PveLevelPanelControl mInstance;
    public static PveLevelPanelControl GetInstance()  {   return mInstance; }

    private int currLevelNo; //当前关卡ID

    private UILabel levelNameLable;
    private UILabel crystalLable;
    private UILabel goldLable;
    private UILabel rockLable;
    private UILabel woodLable;
    private UILabel progressLable;
    private UIImageButton wipeBtn;

    void Awake()
    {
        mInstance = this;
        levelNameLable = transform.Find("Title/Value").GetComponent<UILabel>();
        crystalLable = transform.Find("ResList/Crystal/Value").GetComponent<UILabel>();
        goldLable = transform.Find("ResList/Gold/Value").GetComponent<UILabel>();
        rockLable = transform.Find("ResList/Rock/Value").GetComponent<UILabel>();
        woodLable = transform.Find("ResList/Wood/Value").GetComponent<UILabel>();
        progressLable = transform.Find("Tips2/Value").GetComponent<UILabel>();
        wipeBtn = transform.Find("Buttons/Wipe/Button").gameObject.GetComponent<UIImageButton>() ;

    }
    void OnDestroy() { mInstance = null; }

    void Start()
    {
        UIEventListener.Get(transform.Find("Buttons/Close/Button").gameObject).onClick += OnClosePanel;
        UIEventListener.Get(transform.Find("Buttons/Fight/Button").gameObject).onClick += OnFightPanel;
        UIEventListener.Get(transform.Find("Buttons/Wipe/Button").gameObject).onClick += OnWipePanel;
        UIEventListener.Get(transform.Find("Background").gameObject).onClick += OnSwapPanel;
    }

    private void OnSwapPanel(GameObject go)
    {
        GUIManager.Instance.SwapView(UIConfig.PveLevelPanel);
    }

    private void OnClosePanel(GameObject go)
    {
        GUIManager.Instance.RemoveUIView(UIConfig.PveLevelPanel);
    }

    private void OnFightPanel(GameObject go)
    {
        GUIManager.Instance.RemoveUIView(UIConfig.PveLevelPanel);
        EventManager.PostEvent(ObjectEvent.PVE_INTO_COPY_SCENE, new NextLevelBean() { nextLevelNo = currLevelNo }); //发送进入副本消息
    }

    private void OnWipePanel(GameObject go)
    {
        GUIManager.Instance.AddAndGetUIView(UIConfig.PveWipePanel).GetComponent<PveWipePanelControl>().SetPlanelData(currLevelNo);
        CityControl cc = FindObjectOfType(typeof(CityControl)) as CityControl;
    }

    /// <summary>
    /// 面板设值
    /// </summary>
    /// <param name="levelNo">当前MissionNo</param>
    public void SetPlanelData(int levelNo)
    {
        MissionMapXMLInfo missionXmlInfo = XMLManager.MissionMap.GetMissionMapInfo(levelNo);
        if (missionXmlInfo != null)
        {
            levelNameLable.text = missionXmlInfo.Name;
            foreach (DropItemEntity entity in missionXmlInfo.FixedList)
            {
                string dropItemNum = entity.DropItemNum.ToString();

                switch (entity.DropItemNo)
                {
                    case 101://金币
                        goldLable.text = dropItemNum;
                        break;

                    case 102://木材
                        woodLable.text = dropItemNum;
                        break;

                    case 103://矿石
                        rockLable.text = dropItemNum;
                        break;

                    case 104://结晶
                        crystalLable.text = dropItemNum;
                        break;

                    default:
                        break;
                }
            }

            FightLevelModel model = ModelManager.GetModel<FightLevelModel>();
            int progress = model.GetMissionBean(levelNo).Progress;
            progressLable.text = "" + progress + " %";

            if (progress != 100)
            {
                this.wipeBtn.isEnabled = false;
            }
        }
        this.currLevelNo = levelNo;
        Global.PVE_LEVEL_NO = levelNo;
    }
}
