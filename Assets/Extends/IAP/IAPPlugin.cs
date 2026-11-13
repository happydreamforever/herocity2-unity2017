using UnityEngine;
using System.Collections;
using System.Runtime.InteropServices;

public class IAPPlugin
{
	[DllImport("__Internal")]
	public static extern void _initIAP();
	[DllImport("__Internal")]
	public static extern void _setUnityObejctName(string objectName);
	[DllImport("__Internal")]
	public static extern void _getProductsInfo(string pids);
	[DllImport("__Internal")]
	public static extern void _payForProduct(string pid, int num);
}
