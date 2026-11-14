using UnityEngine;
using System.Collections;

#if UNITY_ANDROID && !UNITY_EDITOR

namespace Kogarasi.WebView
{
	public class WebViewAndroid : IWebView
	{
        private const string SDK_JAVA_CLASS_REGISTER = "com.snailgame.publish.WebViewPlugin";
        AndroidJavaClass webView = null;
        //AndroidJavaObject	webView			= null;
        //string				inputString		= "";

		public void Init( string name )
		{
            //webView = new AndroidJavaObject( "com.kogarasi.unity.webview.WebViewPlugin" );
            //SafeCall( "Init", name );
            webView = new AndroidJavaClass(SDK_JAVA_CLASS_REGISTER);
            StaticCall("Init", name);
		}
		
		public void Term()
		{
            //SafeCall( "Destroy" );
            StaticCall("Destroy", new string[]{});
		}

		public void SetMargins( int left, int top, int right, int bottom )
		{
            //SafeCall( "SetMargins", left, top, right, bottom );
            StaticCall("SetMargins", left.ToString(), top.ToString(), right.ToString(), bottom.ToString());
		}

		public void SetVisibility( bool state )
		{
            //SafeCall( "SetVisibility", state );
            StaticCall("SetVisibility", state.ToString());
		}

		public void LoadURL( string url )
		{
            //SafeCall( "LoadURL", url );
            StaticCall("LoadURL", url);
		}

		public void EvaluateJS( string js )
		{
            //SafeCall( "LoadURL", "javascript:" + js );
		}

        //private void SafeCall( string method, params object[] args )
        //{
        //    if( webView != null )
        //    {
        //        webView.Call( method, args );
        //    }
        //    else
        //    {
        //        Debug.LogError( "webview is not created. you check is a call 'Init' method" );
        //    }
        //}

        private void StaticCall(string method, params string[] strs)
        {
            if (webView != null)
            {
                webView.CallStatic(method, strs);
            }
            else
            {
                Debug.LogError("webview is not created. you check is a call 'Init' method");
            }
        }
		
	}
}

#endif