using UnityEngine;
using System.Collections;

public class ShowSkillName : MonoBehaviour
{
    private Transform myTransform;
    private Camera mWorldCamera;
    private Camera mUICamera;
    private UILabel mSkillName;
    private string targetName = "";

    // Use this for initialization
    void Awake()
    {
        if (mUICamera == null)
            mUICamera = GameObject.Find("UI/UICamera").GetComponent<Camera>();
        if (mWorldCamera == null)
            mWorldCamera = GameObject.Find("Main Camera").GetComponent<Camera>();
        myTransform = this.transform;
        mSkillName = myTransform.Find("Label").GetComponent<UILabel>();
        myTransform.localPosition = new Vector3(-6000, 0, 0);
    }

    /// <summary>
    /// 显示技能名
    /// </summary>
    /// <param name="target"></param>
    /// <param name="skillName"></param>
    public void SetSkillName(GameObject target, string skillName)
    {
        if (target != null)
        {
            targetName = target.name;
            Vector3 pos = target.transform.position;
            pos.y = pos.y + 2.5f;
            pos = mWorldCamera.WorldToViewportPoint(pos);
            pos = mUICamera.ViewportToWorldPoint(pos);
            myTransform.position = pos;
            mSkillName.text = skillName;
            UnityTimer.Start(this, 1f, delegate()
            {
                if (target != null)
                {
                    if (target.name == targetName)
                    {
                        myTransform.localPosition = new Vector3(-6000, 0, 0);
                    }
                }
            });
        }
    }
}
