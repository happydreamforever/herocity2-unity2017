using System;
using UnityEngine;

public class AutoPlayModel : ModelBase
{
    private bool _isAutoPlay;
    private bool _isAutoReliver;
    private bool _isBigBlue;
    private bool _isBigRed;
    private bool _isDoubleExp;
    private int _moveRange = 80;
    private Vector3 _oldPosition;
    private int _recover_hp_percent = 80;
    private int _recover_mp_percent = 80;

    public bool IsAutoPlay
    {
        get
        {
            return this._isAutoPlay;
        }
        set
        {
            this._isAutoPlay = value;
        }
    }

    public bool IsAutoReliver
    {
        get
        {
            return this._isAutoReliver;
        }
        set
        {
            this._isAutoReliver = value;
        }
    }

    public bool IsBigBlue
    {
        get
        {
            return this._isBigBlue;
        }
        set
        {
            this._isBigBlue = value;
        }
    }

    public bool IsBigRed
    {
        get
        {
            return this._isBigRed;
        }
        set
        {
            this._isBigRed = value;
        }
    }

    public bool IsDoubleExp
    {
        get
        {
            return this._isDoubleExp;
        }
        set
        {
            this._isDoubleExp = value;
        }
    }

    public int MoveRange
    {
        get
        {
            return this._moveRange;
        }
        set
        {
            this._moveRange = value;
        }
    }

    public Vector3 OldPosition
    {
        get
        {
            return this._oldPosition;
        }
        set
        {
            this._oldPosition = value;
        }
    }

    public int recover_hp_percent
    {
        get
        {
            return this._recover_hp_percent;
        }
        set
        {
            this._recover_hp_percent = value;
        }
    }

    public int recover_mp_percent
    {
        get
        {
            return this._recover_mp_percent;
        }
        set
        {
            this._recover_mp_percent = value;
        }
    }
}

