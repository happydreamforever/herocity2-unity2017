using UnityEngine;
using System.Collections;

public class TestFoW : MonoBehaviour {

    float t = 6;
    FogOfWarBase fogOfWar = null;
    Material material = null;
    Color fogColor = Color.white;
    Color setColor = Color.white;
    private Rect windowRect = new Rect(20f, 20f, 250f, 150f);

    private void OnGUI()
    {
        this.windowRect = GUI.Window(1, this.windowRect, new GUI.WindowFunction(this.windowProc), "Fog");
    }
	// Use this for initialization
	void Awake () {
        fogOfWar = GetComponent<FogOfWarBase>();
        material = GameObject.Find("/Terrain/Fog").GetComponent<MeshRenderer>().material;
	}
	
	// Update is called once per frame
    //void Update () {
    //    if (Input.GetKeyUp(KeyCode.P))
    //    {
    //        GetComponent<FogOfWarBase>().PostCircle(new Vector2(t, t), 2);
    //        Debug.Log("Test PostCircle");
    //        t += 0.005f;
    //    }
    //    if (Input.GetKeyUp(KeyCode.Q))
    //    {
    //        GetComponent<FogOfWarBase>().PostCircle(new Vector2(0.1f, 0.1f), 20);
    //        Debug.Log("Test PostCircle");
    //    }
    //}

    void Update()
    {
        if (Time.frameCount % 10 == 0)
        {
            if (fogColor != setColor)
            {
                material.SetColor("_Color", setColor);
                fogColor = setColor;
            }
            PVEAnimationController player = GameObject.Find("/Player").GetComponent<PVEAnimationController>();
            if ((player != null) && (t != (int)player.fogRadius))
            {
                player.fogRadius = t;
            }
        }
    }
    private void windowProc(int id)
    {
        GUILayout.BeginHorizontal();
        GUILayout.Label("red", GUILayout.Width(50));
        setColor.r = GUILayout.HorizontalSlider(setColor.r, 0, 1, GUILayout.Width(150));
        GUILayout.Label(((int)(setColor.r * 255)).ToString(), GUILayout.Width(50));
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        GUILayout.Label("green", GUILayout.Width(50));
        setColor.g = GUILayout.HorizontalSlider(setColor.g, 0, 1, GUILayout.Width(150));
        GUILayout.Label(((int)(setColor.g * 255)).ToString(), GUILayout.Width(50));
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        GUILayout.Label("blue", GUILayout.Width(50));
        setColor.b = GUILayout.HorizontalSlider(setColor.b, 0, 1, GUILayout.Width(150));
        GUILayout.Label(((int)(setColor.b * 255)).ToString(), GUILayout.Width(50));
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        GUILayout.Label("alpha", GUILayout.Width(50));
        setColor.a = GUILayout.HorizontalSlider(setColor.a, 0, 1, GUILayout.Width(150));
        GUILayout.Label(((int)(setColor.a * 255)).ToString(), GUILayout.Width(50));
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        GUILayout.Label("radius", GUILayout.Width(50));
        t = GUILayout.HorizontalSlider(t, 1, 30, GUILayout.Width(150));
        GUILayout.Label(((int)t).ToString(), GUILayout.Width(50));
        GUILayout.EndHorizontal();
            
        GUI.DragWindow();
    }
}
