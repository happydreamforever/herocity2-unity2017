using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using System.Xml;
using System.IO;


public class GenAtlasInfoToXML : EditorWindow
{
	/*
    [MenuItem("Assets/Output Selected Atlases Info To XML")]
    public static void SelectedAtlasInfoToXML()
    {
        Debug.Log("SelectSceneUsesOfAsset");
        Object[] selection = Selection.GetFiltered(typeof(GameObject), SelectionMode.DeepAssets);

        Debug.Log("selection's count is " + selection.Length);

        if( null != selection || selection.Length <= 0 )
            return;

        XmlDocument document = new XmlDocument();
        document.CreateXmlDeclaration("1.0", "uft-8", "yes");
        XmlElement rootNode = document.CreateElement("AtlasList");

        document.AppendChild(rootNode);

        //foreach (GameObject obj in selection)
        for (int j = 0; j != selection.Length; ++j )
        {
            UIAtlas atlas = ((GameObject)selection[j]).GetComponent<UIAtlas>();

            EditorUtility.DisplayProgressBar(
                    "Simple Progress Bar",
                    "Shows a progress bar for the given seconds",
                    (float)j / selection.Length);


            if (atlas)
            {
                XmlElement node = document.CreateElement("Atlas");

                XmlAttribute attribute = document.CreateAttribute("Name");
                attribute.InnerText = atlas.name;
                node.Attributes.Append(attribute);

                rootNode.AppendChild(node);

                List<UIAtlas.Sprite> spriteList = atlas.spriteList;
                for (int i = 0; i != spriteList.Count; ++i)
                {
                    XmlElement childNode = document.CreateElement("Sprite");
                    XmlAttribute childAttribute = document.CreateAttribute("Name");
                    childAttribute.InnerText = spriteList[i].name;
                    childNode.Attributes.Append(childAttribute);

                    node.AppendChild(childNode);
                    Debug.Log(spriteList[i].name);
                }
            }
        }

        EditorUtility.ClearProgressBar();

        string s_savaPath = Application.dataPath + "/SelectedAtlasesInfo.xml";
        document.Save(s_savaPath);
    }
*/

    [MenuItem("Assets/Output All Atlases Info To XML")]
    public static void AllAtlasInfoToXML()
    {
        Debug.Log("SelectSceneUsesOfAsset");
        Object[] selection = GetAssetsOfType(typeof(GameObject), "prefab");

        Debug.Log("selection's count is " + selection.Length);

        if (selection.Length <= 0)
            return;

        XmlDocument document = new XmlDocument();
        document.CreateXmlDeclaration("1.0", "uft-8", "yes");
        XmlElement rootNode = document.CreateElement("AtlasList");

        document.AppendChild(rootNode);

		for (int j = 0; j != selection.Length; ++j )
		{
			UIAtlas atlas = ((GameObject)selection[j]).GetComponent<UIAtlas>();
			
			EditorUtility.DisplayProgressBar(
				"Output Atlases Info",
				//j + "/" + selection.Length,
				"",
				(float)j / selection.Length);
			
			if (atlas)
			{
				XmlElement node = document.CreateElement("Atlas");

                XmlAttribute attribute = document.CreateAttribute("Name");
                attribute.InnerText = atlas.name;
                node.Attributes.Append(attribute);

                rootNode.AppendChild(node);

                List<UIAtlas.Sprite> spriteList = atlas.spriteList;
                for (int i = 0; i != spriteList.Count; ++i)
                {
                    XmlElement childNode = document.CreateElement("Sprite");
                    XmlAttribute childAttribute = document.CreateAttribute("Name");
                    childAttribute.InnerText = spriteList[i].name;
                    childNode.Attributes.Append(childAttribute);

                    node.AppendChild(childNode);
                    Debug.Log(spriteList[i].name);
                }
            }
        }

        string s_savaPath = Application.dataPath + "/AllAtlasesInfo.xml";
        document.Save(s_savaPath);

		EditorUtility.ClearProgressBar();
		AssetDatabase.Refresh();
    }

    public static Object[] GetAssetsOfType(System.Type type, string fileExtension)
    {
        List<Object> tempObjects = new List<Object>();
        DirectoryInfo directory = new DirectoryInfo(Application.dataPath);
        FileInfo[] goFileInfo = directory.GetFiles("*" + fileExtension, SearchOption.AllDirectories);

        int i = 0; int goFileInfoLength = goFileInfo.Length;
        FileInfo tempGoFileInfo; string tempFilePath;
        Object tempGO;
        for (; i < goFileInfoLength; i++)
        {
            tempGoFileInfo = goFileInfo[i];
            if (tempGoFileInfo == null)
                continue;

            tempFilePath = tempGoFileInfo.FullName;
            tempFilePath = tempFilePath.Replace(@"\", "/").Replace(Application.dataPath, "Assets");

            Debug.Log(tempFilePath + "\n" + Application.dataPath);

            tempGO = AssetDatabase.LoadAssetAtPath(tempFilePath, typeof(Object)) as Object;
            if (tempGO == null)
            {
                Debug.LogWarning("Skipping Null");
                continue;
            }
            else if (tempGO.GetType() != type)
            {
                Debug.LogWarning("Skipping " + tempGO.GetType().ToString());
                continue;
            }

            tempObjects.Add(tempGO);
        }

        return tempObjects.ToArray();
    }
}
