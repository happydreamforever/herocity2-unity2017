using UnityEngine;
using System.Collections;
using UnityEditor;
using System.Collections.Generic;

/// <summary>
/// 用途：该工具将所有UIPrefab中sprite使用不同图集但实际图片相同的情况统计出来，并给用户一定的选择，合并冗余的sprite图片
/// 工作步骤：
/// step1：通过遍历所有UIPrefab找出里面所有同名sprite，并分别记录其依附的子游戏对象
/// step2：显示相关精灵使用的统计数值（图集对象和对应所在UIPrefab等），让用户选择要保留哪个图集
/// step3：根据用户选择，并将该失去关联的sprite的altas设为另一个并删除不需要的图集中的相应sprite
/// step4：强制要求不能出现“图集夹层”的情况
/// step5：根据原sprite对象的z轴和depth决定新的z轴和depth
/// </summary>
/// 

public class AtlasDetail
{
    public string atlasName;
    public string atlasPath;
    public HashSet<string> spriteList;
    public AtlasDetail()
    {

    }
}

public enum SpriteNodeType
{
    Sprite = 0,
    ImageButton = 1
}

public class SpriteDetail
{
    public AtlasDetail atlas;
    public string spriteName;
    public GameObject spriteNode;
    public int depth;
    public SpriteNodeType nodeType;
    public SpriteDetail()
    {
    }
}

public class MergeRedundantSprites : EditorWindow {
    //UIPrefab -> UIAtlas -> UISprite
    private Dictionary<Object, Dictionary<AtlasDetail, List<SpriteDetail>>> allUsedSprites = new Dictionary<Object, Dictionary<AtlasDetail, List<SpriteDetail>>>();
    //spriteName -> atlas list
    private Dictionary<string, List<AtlasDetail>> redundantSprite = new Dictionary<string, List<AtlasDetail>>();
    [MenuItem("Window/Merge Redundant Sprites")]
    static void ShowWin()
    {
        MergeRedundantSprites window = EditorWindow.GetWindow(typeof(MergeRedundantSprites)) as MergeRedundantSprites;
        window.minSize = new Vector2(200, 300);
        window.Show();
    }

    void OnGUI()
    {
        if (GUILayout.Button("CollectPrefabSprites"))
        {
            CollectPrefabSprites();
        }
    }
    //UIPrefab -> UIAtlas -> UISprite
    //Dictionary<Object, Dictionary<AtlasInfo, List<SpriteInfo>>
    //AtlasInfo - atlasName, atlasPath, spritesSet, Object
    //SpriteInfo - AtlasInfo,spriteName, GameObject, depth, type(sprite or imageButton)
    //反向，冗余精灵统计
    //Dictionary<spriteName, List<AtlasInfo>>
    //Dictionary<spriteName, Atlas.Sprite>
    void CollectPrefabSprites()
    {
        allUsedSprites.Clear();

        foreach (Object o in Selection.GetFiltered(typeof(Object), SelectionMode.DeepAssets))
        {
            if (!(o is GameObject)) continue;
            GameObject go = o as GameObject;
            UISprite[] sprites = go.GetComponentsInChildren<UISprite>(true);
            foreach (UISprite sprite in sprites)
            {
                if (sprite.atlas == null) continue;
                Debug.Log(AssetDatabase.GetAssetPath(sprite.atlas));
            }
        }
    }
}
