using UnityEngine;
using System.Collections;

public class CameraTools{
    public const string CameraPath = "UI/UICamera";
    public static Camera MyGUICamera = null;
    //获得UI摄像机
    public static Camera GetGUICamera()
    {
        if (MyGUICamera == null)
        {
            Camera camera = GameObject.Find(CameraPath).GetComponent<Camera>();
            if (camera != null)
            {
                return camera;
            }
            else
            {
                UnityEngine.Debug.LogError("GUI camera is not find!");
            }
        }
        else
        {
            return MyGUICamera;
        }
        return null;
    }
    //鼠标输入坐标转换为世界坐标
    public static Vector3 InputPosToWorldPos()
    {
        Vector3 vec = new Vector3();
        if (MyGUICamera != null)
        {
            Vector3 input = Input.mousePosition;

            input.x = Mathf.Clamp01(input.x / Screen.width);
            input.y = Mathf.Clamp01(input.y / Screen.height);

            vec = MyGUICamera.ViewportToWorldPoint(input);
        }
        else
        {
            GetGUICamera();
            //InputPosToWorldPos();
        }
        return vec;
    }
    //使物体跟随鼠标移动
    public static void GameObjectFollowMouse(Transform trans)
    {
        if (trans == null)
        {
            return; 
        }
        trans.position = InputPosToWorldPos();
        if (MyGUICamera == null)
        {
            GetGUICamera();
        }
        //if (MyGUICamera.isOrthoGraphic)
        //{
        //    trans.localPosition = NGUIMath.ApplyHalfPixelOffset(trans.localPosition, trans.localScale);
        //}
        //把物体移动到最高层
        trans.localPosition = new Vector3(trans.localPosition.x, trans.localPosition.y, GUIManager.Instance.MCurrentLay);
    }
}
