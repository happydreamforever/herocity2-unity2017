using UnityEngine;
using System.Collections;

public class StarUpAfterPanel : MonoBehaviour
{
    Transform myTransform = null;
    Transform mBackGround = null;
    Transform mArmChooseItem = null;        //兵种信息
    GameObject mMatter = null;              //升级后的提升信息
    Transform mSure = null;                 //关闭按钮

    UILabel mArmyName = null;
    UISprite mArmyPhoto = null;

    UILabel mUnLockSkillTip = null;
    UILabel mSureLabel = null;

    // Use this for initialization
    void Start()
    {
        Initialization();
        SetArmyInfo(StarOfArmPanel.Instance.mStarUpInfoOfArmy);
        StarUpOfAfterProperty(StarOfArmPanel.Instance.mStarUpInfoOfArmy);
    }

    /// <summary>
    /// 初始化
    /// </summary>
    private void Initialization()
    {
        myTransform = this.transform;

        mArmChooseItem = myTransform.Find("ArmChooseItem");
        mBackGround = myTransform.Find("BackGround");
        mArmyName = mArmChooseItem.Find("ArmyName").GetComponent<UILabel>();
        mArmyPhoto = mArmChooseItem.Find("ArmyPhoto").GetComponent<UISprite>();

        mMatter = myTransform.Find("Matter").gameObject;
        mUnLockSkillTip = myTransform.Find("UnLockSkillTip").GetComponent<UILabel>();
        mSureLabel = myTransform.Find("SureLabel").GetComponent<UILabel>();
        mSureLabel.text = UITextConfig.Instance.GetUIText("ClickScreenAndClose");
        UIEventListener.Get(mBackGround.gameObject).onClick += OnClick;
    }

    /// <summary>
    /// 响应点击确定按钮的事件
    /// </summary>
    /// <param name="go"></param>
    void OnClick(GameObject go)
    {
        GUIManager.Instance.RemoveUIView(UIConfig.StarOfArmAfter);
    }

    /// <summary>
    /// 升星后的信息
    /// </summary>
    /// <param name="armyStarUpInfo"></param>
    private void SetArmyInfo(ArmyStarUpInfo armyStarUpInfo)
    {
        ArmyInfo armyInfo = XMLManager.ArmyInfo.GetArmyById(armyStarUpInfo.getArmyId());
        mArmyName.text = armyInfo.getName();
        UITools.ChangeSprite(mArmyPhoto, armyInfo.getFullImage());
        int curStar = armyStarUpInfo.getStar();
        for (int i = 1; i <= StarOfArmPanel.Instance.mBefore; i++)
        {
            mArmChooseItem.Find("star" + i).GetComponent<UISprite>().MakePixelPerfect();
            mArmChooseItem.Find("star" + i).GetComponent<UISprite>().spriteName = "hero_bingzhong_21";
        }
        int starLevel = StarOfArmPanel.Instance.mBefore + 1;
        for (int i = starLevel; i <= curStar; i++)
        {
            UnityTimer.Start(this, 0.6f * (i - StarOfArmPanel.Instance.mBefore), delegate()
            {
                AudioManagerControl.Instance.PlayAudio("Yinyue_shengxing", 0);
                mArmChooseItem.Find("star" + starLevel).GetComponent<UISprite>().MakePixelPerfect();
                mArmChooseItem.Find("star" + starLevel).localPosition = new Vector3(mArmChooseItem.Find("star" + starLevel).localPosition.x, -58, mArmChooseItem.Find("star" + starLevel).localPosition.z);
                mArmChooseItem.Find("star" + starLevel).GetComponent<UISpriteAnimation>().enabled = true;
                starLevel++;
            });
        }
    }

    /// <summary>
    /// 升星后的属性
    /// </summary>
    private void StarUpOfAfterProperty(ArmyStarUpInfo armyStarUpInfo)
    {
        int curStar = armyStarUpInfo.getStar();
        if (curStar >= 7)
        {
            mUnLockSkillTip.enabled = true;
        }
        else
        {
            mUnLockSkillTip.enabled = false;
        }
        ArmyInfo armyInfo = XMLManager.ArmyInfo.GetArmyById(armyStarUpInfo.getArmyId());
        for (int i = 0; i < 5;i++ )
        {
            GameObject go = NGUITools.AddChild(this.gameObject,mMatter);
            switch (i)
            {
                case 0:
                    go.transform.localPosition = new Vector3(0,0-i*30,0);
                    go.transform.Find("One").GetComponent<UILabel>().text = Global.Text.GetText("StarLevel");  
                    go.transform.Find("Two").GetComponent<UILabel>().text=StarOfArmPanel.Instance.mBefore.ToString();
                    go.transform.Find("Three").GetComponent<UILabel>().text = "[00ff00]"+curStar.ToString()+"[-]";
                    break;
                case 1:
                    go.transform.localPosition = new Vector3(0, 0 - i * 30, 0);
                    go.transform.Find("One").GetComponent<UILabel>().text = Global.Text.GetText("StarHP");
                    go.transform.Find("Two").GetComponent<UILabel>().text = ((int)(armyInfo.Hp+armyInfo.Hp * StarOfArmPanel.Instance.mBefore*0.1f)).ToString();
                    go.transform.Find("Three").GetComponent<UILabel>().text = "[00ff00]"+((int)(armyInfo.Hp+armyInfo.Hp * curStar*0.1f)).ToString()+"[-]";
                    break;
                case 2:
                    go.transform.localPosition = new Vector3(0, 0 - i * 30, 0);
                    go.transform.Find("One").GetComponent<UILabel>().text = Global.Text.GetText("StarAttack");
                    go.transform.Find("Two").GetComponent<UILabel>().text = ((int)(armyInfo.getAttack() + armyInfo.getAttack() * StarOfArmPanel.Instance.mBefore * 0.1f)).ToString();
                    go.transform.Find("Three").GetComponent<UILabel>().text = "[00ff00]"+((int)(armyInfo.getAttack() + armyInfo.getAttack() * curStar * 0.1f)).ToString()+"[-]";
                    break;
                case 3:
                    go.transform.localPosition = new Vector3(0, 0 - i * 30, 0);
                    go.transform.Find("One").GetComponent<UILabel>().text = Global.Text.GetText("StarDefense");
                    go.transform.Find("Two").GetComponent<UILabel>().text = ((int)(armyInfo.getDefense()+armyInfo.getDefense() * StarOfArmPanel.Instance.mBefore * 0.1f)).ToString();
                    go.transform.Find("Three").GetComponent<UILabel>().text = "[00ff00]"+((int)(armyInfo.getDefense() + armyInfo.getDefense() * curStar * 0.1f)).ToString()+"[-]";
                    break;
                case 4:
                    go.transform.localPosition = new Vector3(0, 0 - i * 30, 0);
                    go.transform.Find("One").GetComponent<UILabel>().text = Global.Text.GetText("StarCarry");
                    go.transform.Find("Two").GetComponent<UILabel>().text = StarOfArmPanel.Instance.mArmyLimit.ToString();
                    go.transform.Find("Three").GetComponent<UILabel>().text = "[00ff00]"+armyStarUpInfo.getArmyLimit().ToString()+"[-]";
                    break;
            }        
        }
        StarOfArmPanel.Instance.mBefore = StarOfArmPanel.Instance.mStarUpInfoOfArmy.getStar();
        StarOfArmPanel.Instance.mArmyLimit = StarOfArmPanel.Instance.mStarUpInfoOfArmy.getArmyLimit();  
    }
}
