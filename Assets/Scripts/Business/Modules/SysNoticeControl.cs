using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class SysNoticeControl : ControlBase, ISysNoticeControl
{
    private int _delay_sec;
    private static Dictionary<int, float> _deltaTime;
    private bool _isShow;
    private Dictionary<int, bool> _isTypeShowDic;
    private Dictionary<int, List<MsgShow>> _msgShowDic;
    private int _rsp_code_id;
    private int _show_type;

    static SysNoticeControl()
    {
        Dictionary<int, float> dictionary = new Dictionary<int, float>();
        dictionary.Add(1, 0f);
        dictionary.Add(2, 0f);
        dictionary.Add(3, 2f);
        dictionary.Add(4, 1f);
        dictionary.Add(5, 0f);
        dictionary.Add(6, 2f);
        dictionary.Add(7, 0f);
        dictionary.Add(8, 0f);
        dictionary.Add(9, 1.5f);
        dictionary.Add(10, 0f);
        _deltaTime = dictionary;
    }

    public SysNoticeControl() : base()
    {
    }

    public void DisplayErrorNotice(Hashtable arg)
    {
    }

    private void DisplayMsg(string msg, int showType)
    {
    }

    public void DisplayNotice(Hashtable arg)
    {
    }

    public void DisplayTipsNotice(Hashtable arg)
    {
    }

    public string GetErrorMsg(int tipsId, ArrayList paramList)
    {
        return "";
    }

    public void ManualDisplayNotice(string tipsStr, DisplayType displayType)
    {
    }

    public override void PostInit()
    {
        base.PostInit();
        this._isTypeShowDic = new Dictionary<int, bool>();
        this._msgShowDic = new Dictionary<int, List<MsgShow>>();
        for (int i = 0; i <= 10; i++)
        {
            this._isTypeShowDic.Add(i, false);
            this._msgShowDic.Add(i, new List<MsgShow>());
        }
    }

    public int delay_sec
    {
        get
        {
            return this._delay_sec;
        }
        set
        {
            this._delay_sec = value;
        }
    }

    public int rsp_code_id
    {
        get
        {
            return this._rsp_code_id;
        }
        set
        {
            this._rsp_code_id = value;
        }
    }

    public int show_type
    {
        get
        {
            return this._show_type;
        }
        set
        {
            this._show_type = value;
        }
    }

    public enum DisplayType
    {
        CHAT = 8,
        DEBUG = 7,
        FightRoom = 10,
        Max = 11,
        MissionCount = 9,
        NOTICE_ITEM = 3,
        SCENE_BC = 4,
        SCENE_COMPLEX_TEXT = 6,
        SYSMSG_FADE_INOUT = 2,
        SYSMSG_ITEM = 1,
        UI_MSG = 5
    }

    public class MsgShow
    {
        public float _delateTime;
        public string _msg;
        public int _showType;
    }
}

