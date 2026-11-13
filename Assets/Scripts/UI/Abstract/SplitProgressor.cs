using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SplitProgressor : MonoBehaviour {

    //表象的显示几颗元素
    public int totalElement = 10;
    //实际的总量（内部数据）
    private int total;
    //实际的当前数值（内部数据）
    private int nowValue;
    private UISprite[] elements;
    public GameObject elementPrefab;
    private bool isInit = false;
	// Use this for initialization
	void Start () {
        if (elementPrefab == null)
        {
            elementPrefab = transform.Find("ElePrefab").gameObject;
        }
	}

    public void Init(int nowValue, int total)
    {
        this.total = total;
        this.nowValue = nowValue;
        elements = new UISprite[totalElement];
        float size = elementPrefab.GetComponent<UISprite>().GetAtlasSprite().outer.width;// +2;
        float nextElePos = 0;
        float edgeValue = (float)nowValue / total * totalElement;
        for (int i = 0; i < totalElement; ++i)
        {
            GameObject tmpGO = NGUITools.AddChild(this.gameObject, elementPrefab);
            tmpGO.transform.localPosition = new Vector3(nextElePos, 0, 0);
            elements[i] = tmpGO.GetComponent<UISprite>();
            elements[i].MakePixelPerfect();
            nextElePos += size;
            if (i < edgeValue)
                tmpGO.SetActive(true);
        }
    }

    public void ChangeTo(int nowValue)
    {
        float edgeValue = (float)nowValue / total * totalElement;
        for (int i = 0; i < totalElement; ++i)
        {
            if (i < edgeValue)
                elements[i].gameObject.SetActive(true);
            else
                elements[i].gameObject.SetActive(false);
        }
    }

    public void SetProgress(int nowValue, int total)
    {
        if (!isInit)
        {
            Init(nowValue, total);
            isInit = true;
        }
        else
        {
            ChangeTo(nowValue);
        }
    }
}
