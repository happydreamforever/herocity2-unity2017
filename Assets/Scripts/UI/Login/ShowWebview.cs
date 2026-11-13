using UnityEngine;
using System.Collections;

public class ShowWebview : MonoBehaviour
{

    WebViewCallback m_callback;
    Camera uiCamera;

    // Use this for initialization
    void Start()
    {
        //前提：platformLink的初始化要早于该ui的初始化，现在是如此
        switch (PlatformLink.PlatformType)
        {
                //PP
            case 2:
                UrlManager.ANNOUNCEWEBSITE = ServiceInfo.announceWebSitePP;
                break;
            case 3:
                UrlManager.ANNOUNCEWEBSITE = ServiceInfo.announceWebSiteUC;
                break;
            default:
                UrlManager.ANNOUNCEWEBSITE = ServiceInfo.announceWebSite;
                break;
        }
        if (string.IsNullOrEmpty(UrlManager.ANNOUNCEWEBSITE))
            return;
        StartCoroutine(WaitSeveralFrames(2, () =>
        {
            m_callback = new WebViewCallback();

            WebViewBehavior webview = GetComponent<WebViewBehavior>();
            if (webview != null)
            {
                if (uiCamera == null) uiCamera = NGUITools.FindCameraForLayer(gameObject.layer);
                Vector3 localPos = transform.localPosition;
                localPos.z = 0;
                Vector3 localScale = transform.localScale;
                transform.localScale = Vector3.one;
                Vector3 leftBottomPoint = uiCamera.WorldToScreenPoint(transform.TransformPoint(-localScale * 0.5f));
                Vector3 rightTopPoint = uiCamera.WorldToScreenPoint(transform.TransformPoint(localScale * 0.5f));
                transform.localScale = localScale;
                //Debug.Log(uiCamera.WorldToScreenPoint(transform.position));
                //Debug.Log(uiCamera.WorldToScreenPoint(transform.TransformPoint(transform.localPosition)));
                //Debug.Log(leftBottomPoint);
                //Debug.Log(rightTopPoint);
                //Debug.Log(Screen.width - (int)rightTopPoint.x);
                //webview.LoadURL(XMLManager.WebAdressLoad.GetURLByID("1"));
                webview.LoadURL(UrlManager.ANNOUNCEWEBSITE);
                webview.SetMargins((int)leftBottomPoint.x, Screen.height - (int)rightTopPoint.y, Screen.width - (int)rightTopPoint.x, (int)leftBottomPoint.y);
                webview.SetVisibility(true);
                webview.setCallback(m_callback);
            }
        }));
    }

    IEnumerator WaitSeveralFrames(int frames, System.Action action)
    {
        for (int i = 0; i < frames; i++)
            yield return new WaitForEndOfFrame();
        if (action != null)
            action();
    }

}

class WebViewCallback : Kogarasi.WebView.IWebViewCallback
{
    public void onLoadStart(string url)
    {
        Debug.Log("call onLoadStart : " + url);
    }
    public void onLoadFinish(string url)
    {
        Debug.Log("call onLoadFinish : " + url);
    }
    public void onLoadFail(string url)
    {
        Debug.Log("call onLoadFail : " + url);
    }
}
