using System;
using UnityEngine;

public class Fps : MonoBehaviour
{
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

