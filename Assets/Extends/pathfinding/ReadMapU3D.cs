using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;

public class ReadMapU3D : MonoBehaviour {
	
	private string theCheckpointColor = "Map0010";
	public static int mapWidth; //Width="400" Height="400" minPointX="-100" minPointY="-
	public static int mapHeight;
	public static int mapMinPointX;
	public static int mapMinPointZ;
	public static string mapId = "Map001";
	
	public static string mapData;
	
	public static bool isShow = false;
	
	
	// Use this for initialization
	void Start () {
		TheMapRead();
		isShow = true;
		
	}
	
	// Update is called once per frame
	void Update () {
	
	}
	void TheMapRead()
	{
		TextAsset mapText = Resources.Load(theCheckpointColor.ToString(),typeof(TextAsset)) as TextAsset;
		XmlDocument xmlDoc=new XmlDocument();	
		xmlDoc.LoadXml(mapText.text);
		XmlNode xn=xmlDoc.SelectSingleNode("map");
		XmlNodeList xnl = xn.ChildNodes;
		XmlElement xe = (XmlElement)xnl[0];
		mapWidth = int.Parse(xe.GetAttribute("Width"));
		mapHeight = int.Parse(xe.GetAttribute("Height"));
		mapMinPointX = int.Parse(xe.GetAttribute("minPointX"));
		mapMinPointZ =int.Parse(xe.GetAttribute("minPointY"));
		mapData = xe.InnerText;
	}
}
