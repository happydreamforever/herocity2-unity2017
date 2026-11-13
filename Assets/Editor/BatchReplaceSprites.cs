using UnityEngine;
using System.Collections;
using UnityEditor;
using System.Collections.Generic;
using System.Threading;
/// <summary>
/// 用于批量替换图集中的某些精灵（可适用于多个Atlas中同名Sprite的同时替换，只需在第二步时选中希望进行替换操作的多个Atlas即可）
/// </summary>
public class BatchReplaceSprites : EditorWindow {
    List<Texture> selectedTex = null;
    bool canUpdate = false;
    [MenuItem("Assets/BatchReplaceSprites")]
    static void ShowWin()
    {
        BatchReplaceSprites window = EditorWindow.GetWindow(typeof(BatchReplaceSprites)) as BatchReplaceSprites;

        window.minSize = new Vector2(200, 300);
        window.Show();
    }

    void OnGUI()
    {
        if (GUILayout.Button("Step1:Select textures..."))
        {
            selectedTex = GetSelectedTextures();
            canUpdate = true;
        }
        GUILayout.Label("Before click step2 button please select the textures file or folder, or there will be nothing happen");
        EditorGUI.BeginDisabledGroup(!canUpdate);
        if (GUILayout.Button("Step2:Select Atlas , and will start process..."))
        {
            this.ShowNotification(new GUIContent("此过程可能会比较耗时，请等待..."));
            BatchUpdateAtlas();
            this.ShowNotification(new GUIContent("恭喜您，操作完成！"));
        }
        EditorGUI.EndDisabledGroup();
    }

    /// <summary>
    /// 批处理 图集 精灵更新 主入口
    /// </summary>
    void BatchUpdateAtlas()
    {
        foreach (Object o in Selection.GetFiltered(typeof(Object), SelectionMode.DeepAssets))
        {
            if (!(o is GameObject)) continue;
            GameObject go = o as GameObject;
            UIAtlas atlas = go.GetComponent<UIAtlas>();
            if (atlas != null)
            {
                UpdateAtlas(atlas, NeedUpdateTexture(atlas, selectedTex), true);
                Thread.Sleep(500);
            }
        }
    }

    /// <summary>
    /// 收集选中文件夹或文件中的贴图们
    /// </summary>
    /// <returns></returns>
    List<Texture> GetSelectedTextures()
    {
        List<Texture> textures = new List<Texture>();

        if (Selection.objects != null && Selection.objects.Length > 0)
        {
            //有点不能认同： 可以不收集相关项
            Object[] objects = EditorUtility.CollectDependencies(Selection.objects);

            foreach (Object o in objects)
            {
                Texture tex = o as Texture;
                if (tex != null && (NGUISettings.atlas == null || NGUISettings.atlas.texture != tex)) textures.Add(tex);
            }
        }
        return textures;
    }

    /// <summary>
    /// 筛选指定atlas图集中存在的选中贴图们的其中几个（即为了只更新不追加）
    /// </summary>
    /// <param name="atlas"></param>
    /// <param name="selectedTextures"></param>
    /// <returns></returns>
    List<Texture> NeedUpdateTexture(UIAtlas atlas, List<Texture> selectedTextures)
    {
        List<Texture> mTex = null;
        if(NGUISettings.atlas != atlas)
            NGUISettings.atlas = atlas;
        if (selectedTextures.Count > 0)
        {
            BetterList<string> spriteNames = NGUISettings.atlas.GetListOfSprites();
            foreach (Texture tex in selectedTextures)
            {
                if(spriteNames.Contains(tex.name))
                {
                    if(mTex == null)
                        mTex = new List<Texture>();
                    mTex.Add(tex);
                }
            }
        }
        return mTex;
    }

    /// <summary>
    /// 更新图集中的sprite
    /// </summary>
    /// <param name="atlas"></param>
    /// <param name="textures">仅传入该图集中有的精灵贴图，因为只需要更新而不是追加</param>
    /// <param name="keepSprites">固定用true</param>
    void UpdateAtlas(UIAtlas atlas, List<Texture> textures, bool keepSprites)
    {
        if (textures == null)
            return;
        // Create a list of sprites using the collected textures
        List<UIAtlasMaker.SpriteEntry> sprites = UIAtlasMaker.CreateSprites(textures);

        if(NGUISettings.atlas != atlas)
            NGUISettings.atlas = atlas;

        if (sprites.Count > 0)
        {
            // Extract sprites from the atlas, filling in the missing pieces
            if (keepSprites) UIAtlasMaker.ExtractSprites(NGUISettings.atlas, sprites);

            UIAtlasMaker.UpdateAtlas(NGUISettings.atlas, sprites);
        }
        else if (!keepSprites)
        {
            UIAtlasMaker.UpdateAtlas(NGUISettings.atlas, sprites);
        }
    }
}
