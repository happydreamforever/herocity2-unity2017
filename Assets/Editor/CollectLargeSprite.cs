using UnityEngine;
using System.Collections;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using System.Threading;

public class BigSpriteDetails
{
    public Object atlasObject;
    public UIAtlas atlas; 
    public string spriteName;
    public Vector2 size;
    public List<Object> foundInPrefabs = new List<Object>();
    public BigSpriteDetails()
    {

    }
}

public class CollectLargeSprite : EditorWindow {
    //step1:先遍历所有atlas，找出其中大尺寸的sprite，并记录存入数据结构
    //       altasName-spriteName -> spriteDetail
    Dictionary<string, BigSpriteDetails> bigSprites = new Dictionary<string, BigSpriteDetails>();
    //step2:然后遍历所有uiprefab的sprite，通过字典的contains检查该sprite是否是大尺寸sprite，把该prefab对应的object存入数据结构字段

    const string texturePath = "Assets/Resources/UI/Texture";
    const string newUIPrefabPath = "Assets/Resources/UI/NewPrefab";

    Vector2 scrollPos = new Vector2(0, 0);
    float ThumbnailWidth = 40;
    float ThumbnailHeight = 40;

    [MenuItem("Assets/CollectBigSprite")]
    static void Execute()
    {
        Resources.UnloadUnusedAssets();
        CollectLargeSprite window = (CollectLargeSprite)EditorWindow.GetWindow(typeof(CollectLargeSprite));

        window.minSize = new Vector2(200, 300);
        window.Show();
    }

    /// <summary>
    /// 指定目录后，将分别遍历其中的gameobject找出所有uiatlas和带uisprite的对象，并将结果存入bigSprites字典中
    /// </summary>
    void CollectBigSprite()
    {
        bigSprites.Clear();
        foreach (Object o in Selection.GetFiltered(typeof(Object), SelectionMode.DeepAssets))
        {
            if (!(o is GameObject)) continue;
            GameObject go = o as GameObject;
            UIAtlas atlas = go.GetComponent<UIAtlas>();
            if (atlas == null) continue;
            foreach (UIAtlas.Sprite sprite in atlas.spriteList)
            {
                if (sprite.outer.width * sprite.outer.height > 300000)
                {
                    BigSpriteDetails bigSprite = new BigSpriteDetails();
                    bigSprite.atlasObject = o;
                    bigSprite.atlas = atlas;
                    bigSprite.spriteName = sprite.name;
                    bigSprite.size = new Vector2(sprite.outer.width, sprite.outer.height);
                    bigSprites.Add(atlas.name + "-" + sprite.name, bigSprite);
                    Debug.Log(AssetDatabase.GetAssetPath(go));
                }
            }
        }

        foreach (Object o in Selection.GetFiltered(typeof(Object), SelectionMode.DeepAssets))
        {
            if (!(o is GameObject)) continue;
            GameObject go = o as GameObject;
            UISprite[] sprites = go.GetComponentsInChildren<UISprite>(true);
            foreach (UISprite sprite in sprites)
            {
                if (sprite == null || sprite.atlas == null)
                    continue;
                string key = sprite.atlas.name + "-" + sprite.spriteName;
                if (bigSprites.ContainsKey(key))
                {
                    if (!bigSprites[key].foundInPrefabs.Contains(o))
                        bigSprites[key].foundInPrefabs.Add(o);
                }
            }
            UIImageButton[] imageButtons = go.GetComponentsInChildren<UIImageButton>(true);
            foreach (UIImageButton ib in imageButtons)
            {
                List<string> keys = new List<string>();
                keys.Add(ib.target.atlas.name + "-" + ib.normalSprite);
                keys.Add(ib.target.atlas.name + "-" + ib.hoverSprite);
                keys.Add(ib.target.atlas.name + "-" + ib.pressedSprite);
                if (!string.IsNullOrEmpty(ib.disabledSprite))
                    keys.Add(ib.target.atlas.name + "-" + ib.disabledSprite);
                foreach (string key in keys)
                {
                    if (bigSprites.ContainsKey(key))
                    {
                        if (!bigSprites[key].foundInPrefabs.Contains(o))
                            bigSprites[key].foundInPrefabs.Add(o);
                    }
                }
            }
        }
    }

    void OnGUI()
    {
        if (GUILayout.Button("Collect Big Sprites"))
        {
            CollectBigSprite();
            CollectFileList();
            CopyNeedTexture();
        }
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);
        foreach (KeyValuePair<string, BigSpriteDetails> pair in bigSprites)
        {

            GUILayout.BeginHorizontal();
            GUILayout.Label(pair.Key, GUILayout.Width(200));
            if (GUILayout.Button(pair.Value.atlas.name, GUILayout.Width(150)))
            {
                Selection.activeObject = pair.Value.atlasObject;
            }
            string sizeString = pair.Value.size.x + "x" + pair.Value.size.y;
            GUILayout.Label(sizeString, GUILayout.Width(120));
            foreach (Object o in pair.Value.foundInPrefabs)
            {
                if (GUILayout.Button(o.name, GUILayout.Width(150)))
                {
                    Selection.activeObject = o;
                }
            }
            GUILayout.EndHorizontal();
        }
        EditorGUILayout.EndScrollView();
        if (GUILayout.Button("Modify the UIPrefab"))
        {
            EditUIPrefab();
            //Thread thread = new Thread(new ThreadStart(DeleteNeedlessSprites));
            //thread.Start();
            DeleteNeedlessSprites();
        }
        if (GUILayout.Button("Debug"))
        {
            DeleteNeedlessSprites();
        }
    }

    private Dictionary<string, string> resourcePath = new Dictionary<string, string>();
    /// <summary>
    /// 调用该函数选择文件夹统计其中原始的sprite的资源（即png图片）,并将其名和路径存入字典缓存
    /// </summary>
    void CollectFileList()
    {
        if (resourcePath == null)
            resourcePath = new Dictionary<string, string>();
        resourcePath.Clear();
        string path = EditorUtility.OpenFolderPanel("Collect Resource Name", "", "");
        string[] files = Directory.GetFiles(path, "*.png", SearchOption.AllDirectories);
        foreach (string fileName in files)
        {
            Debug.Log(fileName);
            string name = fileName.Substring(fileName.LastIndexOf('\\') + 1);

            name = name.Substring(0, name.LastIndexOf(".png", System.StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrEmpty(name) && !resourcePath.ContainsKey(name))
                resourcePath.Add(name, fileName);
        }

        //就因为某些图片是jpg...先这样
        string[] files2 = Directory.GetFiles(path, "*.jpg", SearchOption.AllDirectories);
        foreach (string fileName in files2)
        {
            Debug.Log(fileName);
            string name = fileName.Substring(fileName.LastIndexOf('\\') + 1);

            name = name.Substring(0, name.LastIndexOf(".jpg", System.StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrEmpty(name) && !resourcePath.ContainsKey(name))
                resourcePath.Add(name, fileName);
        }
        //
    }

    /// <summary>
    /// 把大尺寸图片的原始图片copy到工程指定文件夹下，并设置其texture 属性（GUI-truecolor）
    /// </summary>
    void CopyNeedTexture()
    {
        List<string> destNames = new List<string>();
        if (!Directory.Exists(texturePath))
            Directory.CreateDirectory(texturePath);
        foreach (KeyValuePair<string, BigSpriteDetails> pair in bigSprites)
        {
            //如果UIPrefab中都没使用，则不拷贝该图片（改：需考虑代码中修改sprite的情况，故保险起见还是将所有大尺寸sprite的原始图片都拷贝过来）
            //if (pair.Value.foundInPrefabs.Count == 0)
            //    continue;
            if (resourcePath.ContainsKey(pair.Value.spriteName))
            {

                string destName = texturePath + System.IO.Path.DirectorySeparatorChar + resourcePath[pair.Value.spriteName].Substring(resourcePath[pair.Value.spriteName].LastIndexOf('\\') + 1);//System.IO.Path.DirectorySeparatorChar + pair.Value.spriteName + ".png";
                destNames.Add(destName);
                File.Copy(resourcePath[pair.Value.spriteName], destName, true);
            }
        }
        AssetDatabase.Refresh();
        foreach (string destName in destNames)
        {
            TextureImporter textureImporter = AssetImporter.GetAtPath(destName) as TextureImporter;
            textureImporter.textureType = TextureImporterType.GUI;
            textureImporter.maxTextureSize = 2048;
            textureImporter.textureFormat = TextureImporterFormat.Automatic;
            AssetDatabase.ImportAsset(destName);
        }
        Resources.UnloadUnusedAssets();
    }

    /// <summary>
    /// 修改使用了大精灵的UIPrefab，使其中使用大尺寸精灵的 UISprite 替换为 UITexture
    /// </summary>
    void EditUIPrefab()
    {
        Dictionary<Object, GameObject> modifyObjects = new Dictionary<Object, GameObject>();
        if (!Directory.Exists(newUIPrefabPath))
            Directory.CreateDirectory(newUIPrefabPath);
        foreach (BigSpriteDetails spriteDetail in bigSprites.Values)
        {
            foreach (Object prevPrefab in spriteDetail.foundInPrefabs)
            {
                if (!modifyObjects.ContainsKey(prevPrefab))
                    modifyObjects.Add(prevPrefab, (GameObject)Object.Instantiate(prevPrefab));
                GameObject newPrefab = modifyObjects[prevPrefab];
                UISprite[] sprites = newPrefab.GetComponentsInChildren<UISprite>(true);
                List<float> allZ = FindProperZ(sprites);
                Dictionary<UIAtlas, float> correctZ = CorrectZ(sprites);
                for (int i = sprites.Length - 1; i >= 0; --i)
                {
                    if (sprites[i].atlas == spriteDetail.atlas && sprites[i].spriteName == spriteDetail.spriteName)
                    {
                        GameObject spriteObeject = sprites[i].gameObject;
                        //
                        Vector3 tmpV3 = spriteObeject.transform.localPosition;
                        tmpV3.z = DecideZ(allZ, correctZ[sprites[i].atlas]);
                        //
                        Object.DestroyImmediate(sprites[i]);
                        UITexture textureCom = spriteObeject.AddComponent<UITexture>();
                        Texture texture = AssetDatabase.LoadAssetAtPath(texturePath + System.IO.Path.DirectorySeparatorChar + spriteDetail.spriteName + ".png", typeof(Texture)) as Texture;
                        if(texture == null)
                            texture = AssetDatabase.LoadAssetAtPath(texturePath + System.IO.Path.DirectorySeparatorChar + spriteDetail.spriteName + ".jpg", typeof(Texture)) as Texture;
                        textureCom.mainTexture = texture;
                        textureCom.shader = Shader.Find("Unlit/Transparent Colored");
                        textureCom.MakePixelPerfect();
                        //重新设置texture的z轴
                        //tmpV3.z = DecideZ(allZ, tmpV3.z);
                        spriteObeject.transform.localPosition = tmpV3;
                        //
                    }
                }
                //GetPrefab(newPrefab, prevPrefab.name);
            }
        }
        foreach (KeyValuePair<Object, GameObject> pair in modifyObjects)
            GetPrefab(pair.Value, pair.Key.name);
    }

    /// <summary>
    /// 当将texture拷贝进工程并且重新映射UIPrefab中的资源引用后则原来的大尺寸精灵已不需要，故删去
    /// </summary>
    void  DeleteNeedlessSprites()
    {
        Dictionary<UIAtlas, List<string>> needlessSprites = new Dictionary<UIAtlas, List<string>>();
        foreach (BigSpriteDetails spriteDetail in bigSprites.Values)
        {
            if (!needlessSprites.ContainsKey(spriteDetail.atlas))
                needlessSprites.Add(spriteDetail.atlas, new List<string>());
            if (!needlessSprites[spriteDetail.atlas].Contains(spriteDetail.spriteName))
                needlessSprites[spriteDetail.atlas].Add(spriteDetail.spriteName);
        }
        /////Debug
        //foreach (KeyValuePair<UIAtlas, List<string>> pair in needlessSprites)
        //{
        //    Debug.Log("Atlas = " + pair.Key.name);
        //    foreach (string sprite in pair.Value)
        //        Debug.Log(sprite);
        //    Debug.Log("--------------------------");
        //}
        /////end
        foreach (KeyValuePair<UIAtlas, List<string>> pair in needlessSprites)
        {
            NGUISettings.atlas = pair.Key;
            NGUISettings.unityPacking = false;
            List<UIAtlasMaker.SpriteEntry> sprites = new List<UIAtlasMaker.SpriteEntry>();
            UIAtlasMaker.ExtractSprites(pair.Key, sprites);
            bool nullException = false;

            //判断是否存在贴图加载异常导致spriteEntry的tex为null的情况
            foreach (UIAtlasMaker.SpriteEntry se in sprites)
            {
                if (se.tex == null)
                {
                    nullException = true;
                    Debug.Log(pair.Key.name + se.temporaryTexture + se.ToString());
                    break;
                }
            }
            if (nullException)
                continue;

            for (int i = sprites.Count; i > 0; )
            {
                UIAtlasMaker.SpriteEntry ent = sprites[--i];
                if (pair.Value.Contains(ent.tex.name))
                {
                    sprites.RemoveAt(i);
                }
            }
            UIAtlasMaker.UpdateAtlas(pair.Key, sprites);
            Thread.Sleep(1000);
            sprites = null;
            Resources.UnloadUnusedAssets();
            Thread.Sleep(1000);
        }
        //清空容器内容即同时也刷新了界面显示
        bigSprites.Clear();
    }

    /// <summary>
    /// 统计UIPrefab中所有精灵对象z轴坐标
    /// 注：depth统计无效，因为即使统计了并且得出诸如“需要替换成texture的sprite在同atlas的另两个sprite的depth之间”，也不能通过调整其z来解决，因为“图集夹层”是不允许的
    /// 这时需要人为地决定如何重新分布sprite的所在图集
    /// </summary>
    /// <param name="sprites"></param>
    List<float> FindProperZ(UISprite[] sprites)
    {
        List<float> zs = new List<float>();
        
        foreach (UISprite sprite in sprites)
        {
            float z = sprite.transform.localScale.z;
            if (!zs.Contains(z))
                zs.Add(z);
        }
        zs.Sort();
        return zs;
    }

    /// <summary>
    /// 由于前期的不规范，可能出现同一个atlas的不同sprite对象的z轴不统一，那么统一以最小的那个为准（即最靠近摄像机的）
    /// </summary>
    /// <param name="sprites"></param>
    /// <returns></returns>
    Dictionary<UIAtlas, float> CorrectZ(UISprite[] sprites)
    {
        Dictionary<UIAtlas, float> correctZ = new Dictionary<UIAtlas, float>();
        foreach (UISprite sprite in sprites)
        {
            float z = sprite.transform.localPosition.z;
            if (!correctZ.ContainsKey(sprite.atlas))
                correctZ.Add(sprite.atlas, z);
            else if (correctZ[sprite.atlas] > z)
                correctZ[sprite.atlas] = z;
        }
        return correctZ;
    }

    /// <summary>
    ///  -0.3 -0.2 -0.1 0 0.1
    /// </summary>
    /// <param name="list"></param>
    /// <param name="judgeZ"></param>
    /// <returns></returns>
    float DecideZ(List<float> list, float judgeZ)
    {
        if (list.Contains(judgeZ))
        {
            int index = list.IndexOf(judgeZ);
            if (index == list.Count - 1)
                return judgeZ + 0.1f;
            else
                return (list[index] + list[index + 1]) * 0.5f;
        }
        else
            return 0.05f;
    }

    static Object GetPrefab(GameObject go, string name)
    {
        if(File.Exists(newUIPrefabPath + System.IO.Path.DirectorySeparatorChar + name + ".prefab"))
            File.Delete(newUIPrefabPath + System.IO.Path.DirectorySeparatorChar + name + ".prefab");
        Object tempPrefab = PrefabUtility.CreateEmptyPrefab(newUIPrefabPath + "/" + name + ".prefab");
        tempPrefab = PrefabUtility.ReplacePrefab(go, tempPrefab);
        Object.DestroyImmediate(go);
        return tempPrefab;
    }
}
