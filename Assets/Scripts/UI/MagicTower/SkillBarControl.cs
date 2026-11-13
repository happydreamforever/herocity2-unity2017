using UnityEngine;
using System.Collections;

public class SkillBarControl : MonoBehaviour
{
    Transform myTransForm = null;

    static private SkillBarControl mInstance;
    static public SkillBarControl Instance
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
        myTransForm = this.transform;
    }

    void Start()
    {
        
    }

    /// <summary>
    /// 设置技能栏的信息
    /// </summary>
    /// <param name="iconName"></param>
    /// <param name="level"></param>
    public void SetSkillBarInfo(string iconName,string level)
    {
        myTransForm.Find("Icon").transform.GetComponent<UISprite>().spriteName = iconName;
        myTransForm.Find("Level").transform.GetComponent<UILabel>().text = level;
    }
}
