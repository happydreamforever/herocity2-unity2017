using UnityEngine;
using System.Collections;
using System.Collections.Generic;
/// <summary>
/// 10.21自适应版本前提：在1280*800分辨率以下不做缩放，在retina ipad上放大一倍
/// </summary>
public class BoxSizeControl : MonoBehaviour {
    private BoxCollider box;
    private Vector3 boxSize = new Vector3(0f, 0.5f, 0f);
    private float size = 1f;

    private int meshHeight = 8;
    private int meshWidth = 19;

    //Mesh mesh;
	// Use this for initialization
	void Start () {
        box = transform.Find("City/CityBG").gameObject.GetComponent<BoxCollider>();
        //mesh = transform.FindChild("City/CityBG").GetComponent<MeshFilter>().mesh;
        
        SetBoxSize();
	}
    //void OnGUI()
    //{
    //    GUILayout.Label("width:" + Screen.width + "         height:" + Screen.height);
    //    GUILayout.Label("mesh.vertices:" + mesh.vertices[0] + ", " + mesh.vertices[1] + ", " + mesh.vertices[2] + ", " + mesh.vertices[3] + ", ");
    //    size = GUILayout.HorizontalSlider(size, 0f, 2f);
    //    GUILayout.Label("value:" + size);
    //    //box.size = new Vector3(0f, size, 0f);
    //}
    private void SetBoxSize()
    {
        //box.size = new Vector3(0f, 0.42f, 0f);

        //List<CityBoxColliderSizeInfo> list = XMLManager.CityBoxCollider.GetCitySizeInfo();
        //foreach (CityBoxColliderSizeInfo item in list)
        //{
        //    if (item.Width == Screen.width && item.Height == Screen.height)
        //    {
        //        box.size = new Vector3(0f, item.BoxSize, 0f);
        //    }
        //}

        ///3D相机以Size不变为前提：Camera.orthographicSize -- half of the vertical size
        ///那么不管屏幕尺寸和分辨率如何变化，垂直部分显示内容是不会变的，于是
        int screenWidthScaled = Screen.width * meshHeight;
        int meshWidthScaled = meshWidth * Screen.height;
        float yMoveRange = (meshWidthScaled - screenWidthScaled) / (float)meshWidthScaled; ;//screenWidthScaled;
        box.size = new Vector3(0f, yMoveRange, 0f);/// 2
    }
}
