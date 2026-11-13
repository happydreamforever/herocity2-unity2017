using UnityEngine;
using System.Collections;
using System.Text;
public class PVEProcessFacade : MonoBehaviour {

    private static PVEProcessFacade mInstance;

    public UILabel mLabel;
    private UISprite background;
    private static string descPrefix;

    private int now = 0;
    private int total = 0;

    public  static PVEProcessFacade GetInstance()
    {
        if (mInstance == null)
        {
            mInstance = Object.FindObjectOfType(typeof(PVEProcessFacade)) as PVEProcessFacade;
        }
        return mInstance;
    }

    public static void SetProgress(int now, int total)
    {
        PVEProcessFacade mp = GetInstance();
        if (mp != null)
        {
            mp.Init();
            mp.background.alpha = 1;
            mp.now = now;
            mp.total = total;
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("{0}{1}{2}/{3}{4}", now == total ? "[00FF00]" : "", descPrefix, now, total, now == total ? "[-]" : "");
            mp.mLabel.text = sb.ToString();
        }
    }

    public static void ImproveProgress(int value = 1)
    {
        PVEProcessFacade mp = GetInstance();
        if (mp != null)
        {
            if (mp.total <= mp.now)
                return;
            mp.Init();
            mp.now++;
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("{0}{1}{2}/{3}{4}", mp.now == mp.total ? "[00FF00]" : "", descPrefix, mp.now, mp.total, mp.now == mp.total ? "[-]" : "");
            mp.mLabel.text = sb.ToString();
        }
    }

    /// <summary>
    /// 返回当前探索进度，值为0~100
    /// </summary>
    public static int NowProgress
    {
        get
        {
                PVEProcessFacade mp = GetInstance();
                if (mp != null)
                {
                    Debug.Log("~~~~~~~~~~~~~~~~~~NowProgress = " + Mathf.FloorToInt(mp.now / (float)mp.total * 100));
                    return Mathf.FloorToInt(mp.now / (float)mp.total * 100);
                }
                else
                    return 0;
        }
    }

    private void Init()
    {
        if (mLabel == null)
        {
            mLabel = transform.Find("Label").GetComponent<UILabel>();
        }
        if (background == null)
        {
            background = transform.Find("Sprite").GetComponent<UISprite>();
        }
        InitDescPrefix();
    }
    protected  void InitDescPrefix()
    {
        descPrefix = UITextConfig.Instance.GetUIText("PVEProgress");
    }
	// Use this for initialization
	void Start () {
        Init();
	}
}
