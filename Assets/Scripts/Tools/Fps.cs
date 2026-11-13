using System;
using UnityEngine;

[DefaultExecutionOrder(-1000)]
public class Fps : MonoBehaviour
{
    private static Fps current;
    private bool capturesPointer;

    public static bool CapturesPointer
    {
        get { return current != null && current.isActiveAndEnabled && current.capturesPointer; }
    }

    private void Awake()
    {
        current = this;
    }

    private void OnDisable()
    {
        capturesPointer = false;
    }

    public string ex_string;
    private int frame_count;
    private int frame_rate;
    private long time_start;
    private Rect windowRect = new Rect((float) (Screen.width - 140), 20f, 120f, 200f);

    private void OnGUI()
    {
        this.windowRect = GUI.Window(0, this.windowRect, new GUI.WindowFunction(this.windowProc), "MESSAGE");
    }

    private void Start()
    {
    }

    private void Update()
    {
        // Unity 2017 also exposes IMGUI window drags to the legacy gesture
        // poller. Keep the initial hit until release, even outside the window.
        if (Input.GetMouseButtonDown(0))
            capturesPointer = windowRect.Contains(new Vector2(Input.mousePosition.x,
                Screen.height - Input.mousePosition.y));
        if (!Input.GetMouseButton(0)) capturesPointer = false;
        this.frame_count++;
        if ((DateTime.Now.Ticks - this.time_start) > 10000000.0)
        {
            this.frame_rate = this.frame_count;
            this.frame_count = 0;
            this.time_start = DateTime.Now.Ticks;
        }
    }

    private void windowProc(int id)
    {
        GUILayout.Label(string.Concat(new object[] { "FPS=", this.frame_rate, " ", this.ex_string }));
        GUILayout.Label("IP=" + ServiceInfo.ip);
        GUILayout.Label("Version=" + Global.Game_Version);
        GUILayout.Label("CallBackMes=" + PluginTools.curInfoMes);
        GUI.DragWindow();
    }
}

