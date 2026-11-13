using UnityEngine;
using System.Collections;
public struct LoseBloodInfo
{
    private int loseArmyNum;
    public int LoseArmyNum
    {
        get
        {
            return loseArmyNum;
        }
        set
        {
            loseArmyNum = value;
        }
    }

    private int loseBloodNum;
    public int LoseBloodNum
    {
        get
        {
            return loseBloodNum;
        }
        set
        {
            loseBloodNum = value;
        }
    }

    private GameObject target;
    public GameObject Target
    {
        get
        {
            return target;
        }
        set
        {
            target = value;
        }
    }

    private float height;
    public float Height
    {
        get
        {
            return height;
        }
        set
        {
            height = value;
        }
    }
}
public class BattleLoseBloodControl : MonoBehaviour
{

    private Camera worldCamera;
    private Camera uiCamera;
    private GameObject target;

    public GameObject Target
    {
        set { target = value; }
    }
    private float mostHeight = 10f;
    private void Awake()
    {
        if (uiCamera == null) uiCamera = GameObject.Find("UI/UICamera").GetComponent<Camera>();
        if (worldCamera == null) worldCamera = GameObject.Find("Main Camera").GetComponent<Camera>();
        mostHeight = 6f;

    }
    private bool isAdjust;
    public bool IsAdjust { get { return isAdjust; } set { isAdjust = value; } }

    private float tempTimeY = 0;
    private bool isDown = false;
    public void SetLabel(float lostNum, int bloodNum)
    {
        string str = "";
        if (lostNum < 0)
        {
            str = "+" + Mathf.Abs(lostNum).ToString();       
        }
        else
        {
            str = "-" + Mathf.Abs(lostNum).ToString();          
        }
        string bloodNumOfStr = "";
        if (bloodNum < 0)
        {
            bloodNumOfStr = "+" + Mathf.Abs(bloodNum).ToString();
            this.transform.Find("blood").GetComponent<UILabel>().color = Color.green;
        }
        else
        {
            bloodNumOfStr = "-" + Mathf.Abs(bloodNum).ToString();
            this.transform.Find("blood").GetComponent<UILabel>().color = Color.red;
        }
        this.transform.Find("Label").GetComponent<UILabel>().text = "" + str;
        this.transform.Find("blood").GetComponent<UILabel>().text = bloodNumOfStr;
        isAdjust = true;
        isDown = false;
    }

    void Update()
    {
        if (isAdjust)
        {
            if (isDown)
            {
                UnityTimer.Start(this, 0.5f, delegate
                {
                    Destroy(gameObject);
                    //transform.localPosition = new Vector3(-1000f, 0f, 0f);
                    isDown = false;
                    isAdjust = false;
                });
            }
            else
            {
                if (worldCamera != null)
                {
                    FlowUPing();
                }
            }
        }
    }

    private float npcHeight;
    public void FlowUPing()
    {
        if (npcHeight == 0) npcHeight = 3f;
        mostHeight -= 0.5f;
        tempTimeY += Time.deltaTime * mostHeight;
        if (mostHeight < 0f || tempTimeY > 2f)
        {
            //UnityTimer.Start(this, 0.1f, delegate() { changeFlow(); });
            changeFlow();
            tempTimeY = 0f;
            mostHeight = 10f;
            return;
        }
        if (target == null)
        {
            isDown = true;
            return;
        }
        Vector3 pos = target.transform.position;
        pos.y = pos.y + tempTimeY + npcHeight;
        pos = worldCamera.WorldToViewportPoint(pos);
        pos = uiCamera.ViewportToWorldPoint(pos);

        if (pos.z < 0)
        {
            Destroy(gameObject);
            transform.position = new Vector3(-4000, -4000, 0);
            return;
        }

        pos.z = 0;
        transform.position = pos;
    }

    private void changeFlow()
    {
        isDown = true;
    }

    /// <summary>
    /// 设置字的起始高度
    /// </summary>
    /// <param name="height"></param>
    public void SetNPCHeight(float height)
    {
        npcHeight = height;
    }
}
