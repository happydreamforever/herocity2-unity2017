using UnityEngine;
using System.Collections;

public class PveTalkInfo
{
    private int npc;

    public int Npc
    {
        get { return npc; }
        set { npc = value; }
    }

    private string talkText;

    public string TalkText
    {
        get { return talkText; }
        set { talkText = value; }
    }

}
