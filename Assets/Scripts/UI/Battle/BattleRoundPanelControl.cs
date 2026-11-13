using UnityEngine;
using System.Collections;

public class BattleRoundPanelControl : MonoBehaviour
{
    Transform myTransform;
    UISprite mTopMost;
    UISprite mIndividual;

    // Use this for initialization
    void Awake()
    {
        Initialization();
    }

    void Initialization()
    {
        transform.Find("BackGround").gameObject.GetComponent<UITexture>().shader = Shader.Find("Unlit/Transparent Colored");
        myTransform = this.transform;
        myTransform.localPosition = new Vector3(-1500, 0, 0);
        mTopMost = myTransform.Find("TopMost").GetComponent<UISprite>();
        mIndividual = myTransform.Find("Individual").GetComponent<UISprite>();
        myTransform.GetComponent<UIPanel>().alpha = 1;
    }

    /// <summary>
    /// 设置当前回合
    /// </summary>
    /// <param name="round"></param>
    public void SetCurRound(int round)
    {
        AudioManagerControl.Instance.PlayAudio(AudioType.yinyue_huihe);
        myTransform.GetComponent<UIPanel>().alpha = 1;
        int curRound = (int)(round * 0.1);
        if (curRound >= 1)
        {
            mIndividual.enabled = true;
            mTopMost.spriteName = "" + round;
            mTopMost.spriteName = "hero_zhandouhuihe_" + curRound + ".png";
            int curRoundInd = round % 10;
            mIndividual.spriteName = "hero_zhandouhuihe_" + curRoundInd + ".png";
        }
        else
        {
            mIndividual.enabled = false;
            mTopMost.spriteName = "hero_zhandouhuihe_" + round + ".png";
        }
        TweenPosition.Begin(this.gameObject, 0.2f, new Vector3(0, 20, -10f));
        UnityTimer.Start(this, 1f, delegate()
        {
            TweenPosition.Begin(this.gameObject, 0.2f, new Vector3(800, 0, 0));
            UnityTimer.Start(this, 0.4f, delegate()
            {
                myTransform.localPosition = new Vector3(-1500, 0, 0);
            });
           
        });
    }
}
