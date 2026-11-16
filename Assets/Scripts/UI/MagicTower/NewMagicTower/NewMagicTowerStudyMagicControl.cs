using UnityEngine;
using System.Collections;

public class NewMagicTowerStudyMagicControl : MonoBehaviour, EventManager.EventProcessInterface
{
    private static Color notEnoughColor = Color.red;
    private static Color enoughcolor = Color.green; 
    private GameObject studyMagicBtn = null;
    private UILabel firstLabel = null;
    private UILabel secondLabel = null;
    private UILabel thirdLabel = null;
    private UILabel fourLabel = null;
    private UILabel fiveLabel = null;

    private const int MaxNum = 32;

    private bool CanClick = true;
    public bool isEnoughStudyMagic = true;//是否够学习技能
    public bool isEnoughStudyMagic2 = true;
    private GameObject StudyMagicBackage = null;

    private Vector3 currentBoxCollider = Vector3.zero;
    private BoxCollider modalCollider;
    private float nextStudyAllowedTime;
	// Use this for initialization

    void Awake()
    {
        studyMagicBtn = transform.Find("pos/study").gameObject;
        firstLabel = transform.Find("pos/studyLabels/first/Label").GetComponent<UILabel>();
        secondLabel = transform.Find("pos/studyLabels/second/Label").GetComponent<UILabel>();
        thirdLabel = transform.Find("pos/studyLabels/third/Label").GetComponent<UILabel>();
        fourLabel = transform.Find("pos/studyLabels/four/Label").GetComponent<UILabel>();
        fiveLabel = transform.Find("pos/studyLabels/five/Label").GetComponent<UILabel>();
        StudyMagicBackage = transform.Find("pos/study/guangquan").gameObject;
	}
    void Start()
    {
        UIEventListener.Get(studyMagicBtn).onClick += OnButtonClick;
        BaseInfo baseInfo = XMLManager.baseInfo.GetBaseInfo();

        firstLabel.text = baseInfo.StudyMagicGoldNum.ToString();
        secondLabel.text = baseInfo.StudyMagicWoodNum.ToString();
        thirdLabel.text = baseInfo.StudyMagicRockNum.ToString();
        fourLabel.text = baseInfo.StudyMagicCrystalNum.ToString();
        fiveLabel.text = baseInfo.StudyMagicPropNum.ToString() ;

        modalCollider = transform.parent.GetComponent<BoxCollider>();
        if (modalCollider != null) currentBoxCollider = modalCollider.center;
        
        RefreshControl();
        EventManager.RegisterEvent(ObjectEvent.ROLE_RES_CHANGE, this);
    }
    void OnDisable()
    {
        StopAllCoroutines();
        RestoreStudyInteraction();
    }

    void OnDestroy()
    {
        RestoreStudyInteraction();
        EventManager.UnRegisterEvent(ObjectEvent.ROLE_RES_CHANGE, this);
    }

    private void RestoreStudyInteraction()
    {
        if (modalCollider != null) modalCollider.center = currentBoxCollider;
        isEnoughStudyMagic2 = true;
    }
    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        switch (evt)
        {
            case ObjectEvent.ROLE_RES_CHANGE:
                RefreshControl();
                break;
            default:
                break;
        }
    }
    /// <summary>
    /// 刷新研究界面
    /// </summary>
    public void RefreshControl()
    {
        if(!transform.gameObject.activeSelf) return;
        if (firstLabel == null || secondLabel == null || thirdLabel == null || fourLabel == null || fiveLabel == null)
            return;
        CanClick = true;
        BaseInfo baseInfo = XMLManager.baseInfo.GetBaseInfo();
        if (RoleInfo.goldCost >= baseInfo.StudyMagicGoldNum)
            firstLabel.color = enoughcolor;
        else
            firstLabel.color = notEnoughColor;
        
          
        if (RoleInfo.woodCost >= baseInfo.StudyMagicWoodNum)
            secondLabel.color = enoughcolor;
        else
            secondLabel.color = notEnoughColor;
 

        if (RoleInfo.rockCost >= baseInfo.StudyMagicRockNum)
            thirdLabel.color = enoughcolor;
        else
            thirdLabel.color = notEnoughColor;
    

        if (RoleInfo.crystalCost >= baseInfo.StudyMagicCrystalNum)
            fourLabel.color = enoughcolor;
        else
            fourLabel.color = notEnoughColor;


        if (NewMagicTowerModel.Instance.skillStudyPatchNum >= baseInfo.StudyMagicPropNum)
            fiveLabel.color = enoughcolor;
        else
            fiveLabel.color = notEnoughColor;

        if (RoleInfo.goldCost >= baseInfo.StudyMagicGoldNum && RoleInfo.woodCost >= baseInfo.StudyMagicWoodNum && RoleInfo.rockCost >= baseInfo.StudyMagicRockNum
          && RoleInfo.crystalCost >= baseInfo.StudyMagicCrystalNum && NewMagicTowerModel.Instance.skillStudyPatchNum >= baseInfo.StudyMagicPropNum)
        {

            NGUITools.SetActive(StudyMagicBackage, true);
        }
        else
        {
            try
            {
                //NGUITools.SetActive(StudyMagicBackage,false);
                StartCoroutine(Blend(StudyMagicBackage.GetComponent<TweenAlpha>().to));
            }
            catch 
            {
            
            }
        }

      /*  if (RoleInfo.goldCost >= baseInfo.StudyMagicGoldNum && RoleInfo.woodCost >= baseInfo.StudyMagicWoodNum &&
             RoleInfo.rockCost >= baseInfo.StudyMagicRockNum && RoleInfo.crystalCost >= baseInfo.StudyMagicCrystalNum &&
             NewMagicTowerModel.Instance.skillComplexPatchNum >= baseInfo.StudyMagicPropNum)
        {
          
            isEnoughStudyMagic = true;
            StudyMagicBackage.SetActive(true);
        }
           /*
        else
        {
            isEnoughStudyMagic = false;
            StudyMagicBackage.SetActive(false);
        }*/
    }

    private IEnumerator Blend(float a) 
    {
        if (a > 0)
        {
            a -= 0.1F;

            yield return new WaitForSeconds(0.05F);

            StartCoroutine(Blend(a));
        }
        else 
        {
            a = 0;
        }

        StudyMagicBackage.GetComponent<TweenAlpha>().to = a;
    }

    private void OnButtonClick(GameObject go)
    {
        switch (go.name)
        { 
            case "study":
                if (!isEnoughStudyMagic2 || Time.realtimeSinceStartup < nextStudyAllowedTime) return;
                if (!isEnoughStudyMagic) return;
                if (NewMagicTowerModel.Instance.MagicPool.Count == MaxNum)
                {
                    string str = StrUtil.FormatStringByIndex(UITextConfig.Instance.GetUIText("AmountTop"));
                    GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(str);
                    return;
                }
                nextStudyAllowedTime = Time.realtimeSinceStartup + 1.5f;
                StartCoroutine(ChangBool());
                break;
        }
    }

    IEnumerator ChangBool()
    {
        isEnoughStudyMagic2 = false;
        try
        {
            // Throttle this action without putting the root modal ahead of tabs.
            ReceiveMessageOfMagicTower.SendStudySkill();
            yield return new WaitForSeconds(1.5f);
        }
        finally
        {
            RestoreStudyInteraction();
        }
    }
}
