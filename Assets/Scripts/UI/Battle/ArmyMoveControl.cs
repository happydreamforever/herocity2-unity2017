using UnityEngine;
using System.Collections;

public class ArmyMoveControl : MonoBehaviour
{
    Transform myTransform = null;
    GameObject mArmyIcon=null;
    GameObject mArmyBack = null;

    static private ArmyMoveControl mInstance;
    static public ArmyMoveControl Instance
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
        myTransform=this.transform;
        mArmyIcon = myTransform.Find("icon").gameObject;
        mArmyBack = myTransform.Find("bg").gameObject;
    }

    public void SetArmyIcon(string iconName,bool isBlueBg)
    {
        if (isBlueBg)
        {
            mArmyBack.transform.GetComponent<UISprite>().spriteName = "hero_zhandoujiemian_08";
        }
        else
        {
            mArmyBack.transform.GetComponent<UISprite>().spriteName = "hero_zhandoujiemian_21";
        }
        mArmyIcon.transform.GetComponent<UISprite>().spriteName = iconName;
        if (this.transform.name.StartsWith("ArmyMoveOfCur"))
        {
            mArmyBack.transform.GetComponent<UISprite>().spriteName = "hero_zhandoujiemian_09";
            UITools.NomalizeSpriteSize(mArmyIcon.GetComponent<UISprite>(), 94,0);
        }
        else
        {
            UITools.NomalizeSpriteSize(mArmyIcon.GetComponent<UISprite>(), 66,0);
        }

        if (this.transform.localPosition.x >= 210)
        {
            this.transform.localPosition = new Vector3(this.transform.localPosition.x, -450f, this.transform.localPosition.z);
        }
        else
        {
            this.transform.localPosition = new Vector3(this.transform.localPosition.x, -320f, this.transform.localPosition.z);
        }
    }

    public void SetArmyIconMove(int armyCount)
    {
        if (this.gameObject.transform.GetComponent<TweenPosition>() == null)
        {
            this.gameObject.AddComponent<TweenPosition>();
        }
        TweenPosition.Begin(this.gameObject, 0.2f, new Vector3(this.gameObject.transform.localPosition.x - 100, this.gameObject.transform.localPosition.y, this.gameObject.transform.localPosition.z));
        UnityTimer.Start(this, 0.23f, delegate()
        {
            if (this.transform.localPosition.x < 210)
            {
                this.transform.localPosition = new Vector3(this.transform.localPosition.x, -320f, this.transform.localPosition.z);
            }
            if (this.transform.localPosition.x <= -390)
            {
                float thisPosX = this.transform.localPosition.x + armyCount * 100;
                this.transform.localPosition = new Vector3(thisPosX, -320f, this.transform.localPosition.z);
            }
        });        
    }
}
