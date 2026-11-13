using UnityEngine;
using System.Collections;

public class MFPointFacade : MonoBehaviour {

    public FancyNumberText moveText;
    public FancyNumberText fightText;
    public SplitProgressor moveProgress;
    public SplitProgressor fightProgress;
    private bool isInit = false;
    // Use this for initialization
	void Awake () {
        Init();
	}

    void Init()
    {
        if (moveText == null || fightText == null || moveProgress == null || fightProgress == null || isInit == false)
        {
            moveText = transform.Find("Move/Value").GetComponent<FancyNumberText>();
            fightText = transform.Find("Fight/Value").GetComponent<FancyNumberText>();
            moveProgress = transform.Find("Move/Progress").GetComponent<SplitProgressor>();
            fightProgress = transform.Find("Fight/Progress").GetComponent<SplitProgressor>();
            UIEventListener.Get(transform.Find("Move/Button").gameObject).onClick = (GameObject go) => {
                //switch (RoleInfo.MoveFacadeState)
                //{
                //    case 0:
                //        break;
                //    case 1 :
                //        EnsureBuyMovePoint();
                //        break;
                //    case 2:

                //    default:
                //        break;
                //}
                if (RoleInfo.moveValue < XMLManager.baseInfo.GetBaseInfo().MaxMoveValue)
                    EnsureBuyMovePoint();
                else
                    GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(Global.Text.GetText("Prompt_MovePointFull"));
            };
            UIEventListener.Get(transform.Find("Fight/Button").gameObject).onClick = (GameObject go) => {
                switch (RoleInfo.FightFacadeState)
                {
                    case 0:
                        GUIManager.Instance.GetUIView(UIConfig.RegisterPanel).GetComponent<RegisterControl>().SetRegisterDate(Global.Text.GetText("Prompt_FightPointFull"));
                        break;
                    case 1:
                        EnsureBuyFightPoint();
                        break;
                    case 2:
                        EnsureGetFightPointAward();
                        break;
                    default:
                        break;
                }
            };
            isInit = true;
        }
    }

    private void EnsureBuyMovePoint()
    {
        UISocketControl.ShowBuyMFPointDialogBox(2);
    }

    private void EnsureBuyFightPoint()
    {
        UISocketControl.ShowBuyMFPointDialogBox(1);
    }

    private void EnsureGetFightPointAward()
    {
        UISocketControl.ShowMFPointAwardDialogBox();
    }

    public void SetMove(int nowValue, int total)
    {
        Init();
        moveText.text = nowValue + "/" + total;
        Debug.Log("moveText.text = " + moveText.text);
        moveProgress.SetProgress(nowValue, total);
    }

    public void SetFight(int nowValue, int total)
    {
        Init();
        fightText.text = nowValue + "/" + total;
        Debug.Log("fightText.text = " + fightText.text);
        fightProgress.SetProgress(nowValue, total);
    }

    /// <summary>
    /// 设置行动力外观显示是否闪烁
    /// </summary>
    /// <param name="twinkle"></param>
    public void MoveTwinkle(bool twinkle)
    {
        transform.Find("Move/Button").GetComponentInChildren<UISpriteAnimation2>().enabled = twinkle;
    }

    /// <summary>
    /// 设置战斗勋章外观显示是否闪烁
    /// </summary>
    /// <param name="twinkle"></param>
    public void FightTinkle(bool twinkle)
    {
        transform.Find("Fight/Button").GetComponentInChildren<UISpriteAnimation2>().enabled = twinkle;
    }
}
