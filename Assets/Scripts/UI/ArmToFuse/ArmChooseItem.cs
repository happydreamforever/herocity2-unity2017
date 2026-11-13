using UnityEngine;
using System.Collections;

public class ArmChooseItem : MonoBehaviour
{
    GameObject mArmChooseObj = null;
    Transform mArmChooseTrans = null;

    static private ArmChooseItem mInstance;
    static public ArmChooseItem Instance
    {
        set
        {
            mInstance = value;
        }
        get
        {
            return mInstance;
        }
    }
    // Use this for initialization
    void Awake()
    {
        mInstance = this;
        mArmChooseObj = this.gameObject;
        mArmChooseTrans = this.transform;
    }

    /// <summary>
    /// 设置兵种名字
    /// </summary>
    /// <param name="aemName"></param>
    public void SetArmName(string armName)
    {
        mArmChooseTrans.Find("ArmyName").GetComponent<UILabel>().text = "[FFA800]" + armName + "[-]";
        mArmChooseTrans.Find("ArmyName").GetComponent<UILabel>().color = new Color(1f, 1f, 1f);
    }

    /// <summary>
    /// 设置兵种全身像
    /// </summary>
    /// <param name="spriteName"></param>
    public void SetArmPhoto(string spriteName,bool isLock)
    {
        UITools.ChangeSprite(mArmChooseTrans.Find("ArmyPhoto").GetComponent<UISprite>(), spriteName);
        if (isLock)
        {
            mArmChooseTrans.Find("ArmyPhoto").GetComponent<UISprite>().color = new Color(0.044f, 0.044f, 0.044f);
            BoolIsLock(true);
        }
        else
        {
            mArmChooseTrans.Find("ArmyPhoto").GetComponent<UISprite>().color = new Color(1, 1, 1);
            BoolIsLock(false);
        }
    }

    /// <summary>
    /// 显示融合条件的兵种图片
    /// </summary>
    /// <param name="spriteName"></param>
    public void SetArmPhoto(string spriteName, Vector3 pos)
    {
        Transform armyPhoto = mArmChooseTrans.Find("ArmyPhoto");
        armyPhoto.GetComponent<UISprite>().spriteName = spriteName;
        armyPhoto.GetComponent<UISprite>().MakePixelPerfect();
        armyPhoto.GetComponent<UISprite>().color = new Color(1, 1, 1);
        armyPhoto.localPosition = pos;
        armyPhoto.localScale = armyPhoto.localScale * 0.8f;
    }

    /// <summary>
    /// 是否为新兵
    /// </summary>
    /// <param name="isNew"></param>
    public void BoolIsNew(bool isNew)
    {
        if (isNew)
        {
            mArmChooseTrans.Find("BoolIsNew").GetComponent<UISprite>().enabled = true;
            mArmChooseTrans.Find("BoolIsNew").GetComponent<UISprite>().spriteName = "kapai_new";
        }
        else
        {
            mArmChooseTrans.Find("BoolIsNew").GetComponent<UISprite>().enabled = false;
        }
    }

    /// <summary>
    /// 判断是否解锁
    /// </summary>
    /// <param name="isLock"></param>
    public void BoolIsLock(bool isLock)
    {
        if (isLock)
        {
            if (mArmChooseTrans.Find("Lock") != null)
            {
                mArmChooseTrans.Find("Lock").GetComponent<UISprite>().enabled = false;
            }
        }
        else
        {
            if (mArmChooseTrans.Find("Lock") != null)
            {
                mArmChooseTrans.Find("Lock").GetComponent<UISprite>().enabled = true;
            }
        }
    }
    /// <summary>
    /// 设置兵种星级
    /// </summary>
    /// <param name="armStar"></param>
    public void SetStarLevel(int armStar)
    {
        int star = armStar;
        if (star == 0)
        {
            return;
        }
        if (mArmChooseTrans != null)
        {
            for (int i = 1; i <= star; i++)
            {
                mArmChooseTrans.Find("star" + i).GetComponent<UISprite>().spriteName = "hero_bingzhong_21";
            }
        }
    }

    /// <summary>
    /// 设置兵种阶级
    /// </summary>
    /// <param name="step"></param>
    public void SetArmyStep(string step)
    {
        UISprite armyStep = mArmChooseTrans.Find("ArmyLevel").GetComponent<UISprite>();
        armyStep.spriteName = step;
    }

}
