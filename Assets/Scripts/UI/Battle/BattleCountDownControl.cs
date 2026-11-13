using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BattleCountDownControl : MonoBehaviour
{
    //private int countDownNum = 10;
    //private UIAtlas uiAtlas;
    ////private Dictionary<string, string> NumDic;
    //private bool isShow = false;
    //private float mTime = 0f;

    ///// <summary>
    ///// countdownType
    /////         =0    无类型
    /////         =1    第一次倒计时(3s的)
    /////         =2    正常倒计时(10s的)
    ///// </summary>
    //private int countDownType = 0;
    //private GameObject parentGameObject;
    //// Use this for initialization
    //void Awake()
    //{
    //    countDownList = new List<GameObject>();
    //    parentGameObject = transform.FindChild("countDown").gameObject;
    //    uiAtlas = transform.FindChild("countDown/atlas").gameObject.GetComponent<UISprite>().atlas;
    //}

    //public void SetCountDownNum(int num)
    //{
    //    countDownNum = num;
    //    if (num == 3)
    //    {
    //        countDownType = 1;
    //    }
    //    else if (num == 10)
    //    {
    //        countDownType = 2;
    //    }
    //    else
    //    {
    //        countDownType = 0;
    //    }
    //}
    //public void StartCountDown()
    //{
    //    isShow = true;
    //}

    //private List<GameObject> countDownList;
    //private void showNum(int num)
    //{
    //    DestroyChild(parentGameObject);
    //    string strNum = num.ToString();
    //    int idx = 0;
    //    foreach (char str in strNum)
    //    {
    //        //GameObject child = NGUITools.AddSprite(gameObject, uiAtlas, str.ToString());
    //        GameObject child = new GameObject();
    //        child.transform.parent = parentGameObject.transform;
    //        countDownList.Add(child);
    //        child.transform.localScale = new Vector3(35f, 40f, 1f);
    //        child.AddComponent<UISprite>();
    //        child.GetComponent<UISprite>().atlas = uiAtlas;
    //        child.GetComponent<UISprite>().spriteName = str.ToString();
    //        child.transform.localPosition = new Vector3(idx * 35f, -35f, 0f);
    //        //child.GetComponent<UISprite>().MakePixelPerfect();
    //        idx++;
    //    }
    //}
    //private void DestroyChild(GameObject goFather)
    //{
    //    foreach (GameObject go in countDownList)
    //    {
    //        Destroy(go);
    //    }
    //    countDownList.Clear();
    //    //Debug.Log(goFather.name + "&&&&&&&&&&&&&&");
    //    // List<GameObject> childList = new List<GameObject>();
    //    // for (int temp = 0; temp < goFather.transform.childCount; temp++)
    //    // {
    //    //     //Destroy(gameObject.transform.GetChild(temp));
    //    //     childList.Add(gameObject.transform.GetChild(temp).gameObject);
    //    // }
    //    //foreach (GameObject go in childList)
    //    //{
    //    //    Destroy(go);
    //    //}
    //    //childList.Clear();
    //}
    //// Update is called once per frame
    //void Update()
    //{
    //    if (isShow)
    //    {
    //        mTime += Time.deltaTime;
    //        if (mTime > 1f)
    //        {
    //            mTime = 0f;
    //            if (countDownNum < 0)
    //            {
    //                DestroyChild(parentGameObject);
    //                if (countDownType == 2)
    //                {
    //                    //SendMessageOfFight.Instance.SendFightMessage(0.0f);
    //                }
    //                return;
    //            }
    //            showNum(countDownNum);
    //            countDownNum--;
    //        }
    //    }
    //}
}
