using UnityEngine;
using System.Collections;

public class SkillDescribeControl : MonoBehaviour
{
    Transform myTransform = null;
    static private SkillDescribeControl mInstance;
    static public SkillDescribeControl Instance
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
        myTransform = this.transform;
    }

    public void SetCurSkillLvAndDes(string skillName,string skillLevel,string skillDes)
    {
        myTransform.Find("SkillNameLabel").GetComponent<UILabel>().text = skillName + "(LV.[00FF00]" + skillLevel + "[-])";
        myTransform.Find("SkillEffMatterLabel").GetComponent<UILabel>().text = "[FFFFFF]" + Global.Text.GetText("SkillDes") + "[-]" + skillDes;
    }
}
