using UnityEngine;
using System.Collections;
using Resource;
using System.IO;

public class SpreadGiftPanel : MonoBehaviour {

    private GameObject getBtn;
    private int state = 0;
	// Use this for initialization
    void Start()
    {
        getBtn = transform.Find("GetButton").gameObject;
        UIEventListener.Get(getBtn).onClick = OnGetGiftBtnClick;
        UIEventListener.Get(transform.Find("WeChat").gameObject).onClick = OnShareBtnClick;
        UIEventListener.Get(transform.Find("FriendCircle").gameObject).onClick = OnShareBtnClick;
        UIEventListener.Get(transform.Find("Sina").gameObject).onClick = OnShareBtnClick;
        UIEventListener.Get(transform.Find("Tencent").gameObject).onClick = OnShareBtnClick;
        if (!File.Exists(Application.persistentDataPath + "/xx.png"))
            StartCoroutine(InitPicData());
        getBtn.GetComponent<UIImageButton>().isEnabled = false;
    }

    IEnumerator InitPicData()
    {
        WWW www = new WWW(ResourceManager.GetParamFullPathAtMD5("Texture", UrlManager.SHOW_PIC));
        yield return www;
        AssetBundleRequest abRequest = www.assetBundle.LoadAssetAsync(UrlManager.SHOW_PIC, typeof(Texture2D));
        yield return abRequest;
        Texture2D image = abRequest.asset as Texture2D;
        //if(!File.Exists(Application.persistentDataPath + "/xx.png"))
        File.WriteAllBytes(Application.persistentDataPath + "/xx.png", image.EncodeToPNG());
        www.assetBundle.Unload(false);
        Resources.UnloadUnusedAssets();
    }

    void OnShareBtnClick(GameObject go)
    {
        switch (go.name)
        {
            case "WeChat":
                PluginTools.changeShareScene(ShareSceneType.WX_SESSION);
                break;
            case "FriendCircle":
                PluginTools.changeShareScene(ShareSceneType.WX_TIMELINE);
                break;
            case "Sina":
                PluginTools.changeShareScene(ShareSceneType.XINLANGWEIBO);
                break;
            case "Tencent":
                PluginTools.changeShareScene(ShareSceneType.TENXUNWEIBO);
                break;
            default:
                break;
        }
        PluginTools.sendImageContent(Global.Text.GetText("SharePlatform_Title"), Global.Text.GetText("SharePlatform_Content"), Application.persistentDataPath + "/xx.png", (result) =>
        {
            if (result.IsSuccessful() &&(this.state == 0))
            {
                SpreadGiftSetFlagReq request = new SpreadGiftSetFlagReq();
                request.setSelfSpreadFlag(1);
                Debug.Log("Share successful, now will send a messsage to server to change the get-button's flag");
                Utility.SendNetPacket(MSGID_C2S.C2S_SPREAD_GIFT_SETFLAG_REQ, request);
            }
        });
    }

    private void OnGetGiftBtnClick(GameObject go)
    {
        //发送领取推广礼包请求
        Utility.SendNetPacket(MSGID_C2S.C2S_SPREAD_GIFT_GET_REQ, null);
    }

    /// <summary>
    /// 设置按钮状态
    /// </summary>
    /// <param name="state">//0-未满足领取条件，1-可领取，2-已领取</param>
    public void SetGetBtnState(int state)
    {
        Debug.Log("state = " + state);
        this.state = state;
        switch (state)
        {
            case 0:
                getBtn.GetComponent<UIImageButton>().isEnabled = false;
                break;
            case 1:
                getBtn.GetComponent<UIImageButton>().isEnabled = true;
                break;
            case 2:
                getBtn.GetComponent<UIImageButton>().isEnabled = false;
                getBtn.transform.Find("Label").GetComponent<UILabel>().LabelText="GiftGot";
                break;
            default:
                break;
        }
    }
}
