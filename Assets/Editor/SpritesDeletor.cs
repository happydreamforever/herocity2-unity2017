using UnityEngine;
using System.Collections;
using UnityEditor;
using System.Xml;
using System.Text;
using System.Collections.Generic;
using System.IO;
using System.Threading;

public class SpritesDeletor : EditorWindow
{
    bool canDelete = false;
    [MenuItem("Window/UselessSprites Deletor")]
    static void ShowWin()
    {
        SpritesDeletor window = (SpritesDeletor)EditorWindow.GetWindow(typeof(SpritesDeletor));

        window.minSize = new Vector2(600, 300);
        window.Show();
    }

    void OnGUI()
    {
        if (GUILayout.Button("Step1:Seclect sprites delete config file..."))
        {
            ReadXml();
            canDelete = true;
            this.ShowNotification(new GUIContent("解析xml成功，请在Project栏中选择atlas所在位置/文件夹，然后点击step2"));

        }
        GUILayout.Label("Before click step2 button please select the atlas file or folder, or there will be nothing happen");
        EditorGUI.BeginDisabledGroup(!canDelete);
        if (GUILayout.Button("Step2:Delete sprites Start..."))
        {
            this.ShowNotification(new GUIContent("此过程可能会比较耗时，请等待..."));
            SelectAtlasFolder();
            RemoveSprites();
            CompressTextures();
            this.ShowNotification(new GUIContent("恭喜您，操作完成！"));
        }
        GUILayout.Space(20f);
        if (GUILayout.Button("Compress Textures"))
        {
            CompressTextures();
        }
        EditorGUI.EndDisabledGroup();
    }

    Dictionary<string, List<string>> deleteSpriteNames = new Dictionary<string, List<string>>();
    /// <summary>
    /// 读取xml并统计要删除的sprite名字
    /// </summary>
    void ReadXml()
    {
        deleteSpriteNames.Clear();
        string path = EditorUtility.OpenFilePanel("Select a xml file...", "", "xml");
        if (string.IsNullOrEmpty(path)) return;
        XmlDocument xmlDoc = new XmlDocument();
        xmlDoc.Load(path);
        
        if (xmlDoc != null)
        {
            XmlNode root = xmlDoc.SelectSingleNode(CaptureNode(path));
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;
                string atlas = element.GetAttribute("Atlas");
                if (!deleteSpriteNames.ContainsKey(atlas))
                    deleteSpriteNames.Add(atlas, new List<string>());
                foreach (XmlElement subElement in element.ChildNodes)
                {
                    string spriteName = subElement.GetAttribute("Sprite");
                    if (!deleteSpriteNames[atlas].Contains(spriteName))
                        deleteSpriteNames[atlas].Add(spriteName);
                }
            }
        }

    }

    Dictionary<string, UIAtlas> allAtlas = new Dictionary<string, UIAtlas>();
    void SelectAtlasFolder()
    {
        allAtlas.Clear();
        foreach (Object o in Selection.GetFiltered(typeof(Object), SelectionMode.DeepAssets))
        {
            if (!(o is GameObject)) continue;
            GameObject go = o as GameObject;
            Debug.Log("-----" + go.name + "-----");
            UIAtlas atlas = go.GetComponent<UIAtlas>();
            if (atlas != null)
                allAtlas.Add(atlas.name, atlas);
        }
    }

    void CompressTextures()
    {
        foreach (Object o in Selection.GetFiltered(typeof(Object), SelectionMode.DeepAssets))
        {
            if (!(o is Texture2D)) continue;
            Texture2D texture = o as Texture2D;
            if (texture.height == texture.width)
            {
                string path = AssetDatabase.GetAssetPath(texture);
                TextureImporter textureImporter = AssetImporter.GetAtPath(path) as TextureImporter;
                textureImporter.textureFormat = TextureImporterFormat.Automatic;
                AssetDatabase.ImportAsset(path);
            }
        }
    }

    void RemoveSprites()
    {
        Debug.Log("RemoveSprites");
        foreach (KeyValuePair<string, List<string>> pair in deleteSpriteNames)
        {
            if (!allAtlas.ContainsKey(pair.Key))
                continue;
            NGUISettings.atlas = allAtlas[pair.Key];
            //Debug.Log("pair.Key " +  pair.Key+ NGUISettings.atlas.name);
            List<UIAtlasMaker.SpriteEntry> sprites = new List<UIAtlasMaker.SpriteEntry>();
            UIAtlasMaker.ExtractSprites(allAtlas[pair.Key], sprites);
            //Debug.Log(allAtlas[pair.Key].texture == null);
            for (int i = sprites.Count; i > 0; )
            {
                UIAtlasMaker.SpriteEntry ent = sprites[--i];
                if (pair.Value.Contains(ent.tex.name))
                {
                    sprites.RemoveAt(i);
                }
            }
            UIAtlasMaker.UpdateAtlas(allAtlas[pair.Key], sprites);
            Thread.Sleep(500);
        }
        deleteSpriteNames.Clear();
    }

    string CaptureNode(string path)
    {
        string node = path.Substring(path.LastIndexOf('/') + 1);
        node = node.Substring(0, node.LastIndexOf(".xml", System.StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrEmpty(node))
            return node.Substring(0, 1).ToUpper() + (node.Length > 1 ? node.Substring(1) : "");
        return null;
    }

}
