using UnityEngine;
using System.Collections;

public class UITools{

    public static void DestroyGameObjectChild(GameObject go, string except = "")
    { 
        Transform gameobjectTransfrom = go.transform;
        for (int idx = 0; idx < gameobjectTransfrom.childCount; idx++)
        {
            if (except.Equals(""))
                NGUITools.Destroy(gameobjectTransfrom.GetChild(idx));
            else
            { 
                GameObject child = gameobjectTransfrom.GetChild(idx).gameObject;
                if (except != child.name)
                    NGUITools.Destroy(child);
            }
        }
    }

    public static void MoveGameObjectZ(GameObject go, float z)
    {
        Transform t = go.transform;
        t.localPosition = new Vector3(t.localPosition.x, t.localPosition.y, z);
    }

    /// <summary>
    /// 规范化精灵大小到指定直径或边长的圆或正方形中
    /// </summary>
    /// <param name="sprite">要处理的精灵</param>
    /// <param name="borderSize">圆的直径或正方形边缘</param>
    /// <param name="shape">0 - 圆； 1 - 正方形</param>
    public static void NomalizeSpriteSize(UISprite sprite, float borderSize, int shape)
    {
        Vector3 tmpPos = sprite.transform.localPosition;
        sprite.MakePixelPerfect();
        Vector3 scale = sprite.transform.localScale;
        float longerSide;
        if (shape == 1)
            longerSide = scale.x > scale.y ? scale.x : scale.y;
        else if (shape == 0)
            longerSide = Mathf.Sqrt(scale.x * scale.x + scale.y * scale.y);
        else
            longerSide = borderSize;
        float ratio = borderSize / longerSide;
        float tmpZ = sprite.transform.localScale.z;
        scale *= ratio;
        scale.z = tmpZ;
        sprite.transform.localScale = scale;
        sprite.transform.localPosition = tmpPos;
    }

    /// <summary>
    /// 缩放精灵大小
    /// </summary>
    /// <param name="sprite">要处理的精灵</param>
    /// <param name="ratio">缩放比例</param>
    public static void NomalizeSpriteSize(UISprite sprite, float ratio)
    {
        Vector3 tmpPos = sprite.transform.localPosition;
        Quaternion tmpQua = sprite.transform.localRotation;
        sprite.MakePixelPerfect();
        Vector3 scale = sprite.transform.localScale;
        float tmpZ = scale.z;
        scale *= ratio;
        scale.z = tmpZ;
        sprite.transform.localScale = scale;
        sprite.transform.localPosition = tmpPos;
        sprite.transform.localRotation = tmpQua;
    }

    /// <summary>
    /// 改变图集后适应
    /// </summary>
    /// <param name="sprite"></param>
    /// <param name="spriteName"></param>
    public static void ChangeSprite(UISprite sprite, string spriteName)
    {
        float tmpPosZ = sprite.transform.localPosition.z;
        sprite.spriteName = spriteName;
        sprite.MakePixelPerfect();
        Vector3 tmpPos = sprite.transform.localPosition;
        tmpPos.z = tmpPosZ;
        sprite.transform.localPosition = tmpPos;
    }
}
