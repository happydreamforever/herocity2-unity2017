using System;
using System.Collections.Generic;
using UnityEngine;

public class ViewBase : EventManager.EventProcessInterface, EventManager.IEventUnregisterable
{
    private IViewController _displayBy;
    private bool _HasRegisterEvent;
    private bool _isGUI;
    private bool _isViewBase;
    protected bool _postInit2Done;
    protected bool _postInitDone;
    private static List<ViewBase> list_need_call_postInit2 = new List<ViewBase>();

    public ViewBase() : this(false, true)
    {
    }

    public ViewBase(bool isGUI) : this(isGUI, true)
    {
    }

    public ViewBase(bool isGUI, bool isViewBase)
    {
        this._isGUI = isGUI;
        this._isViewBase = isViewBase;
        if (isViewBase)
        {
            this.RegisterSelf();
        }
        if (list_need_call_postInit2 != null)
        {
            list_need_call_postInit2.Add(this);
        }
    }

    public object CallBack(string funcName, object[] param)
    {
        if ((this._displayBy == null) || string.IsNullOrEmpty(funcName))
        {
            return null;
        }
        try
        {
            return this._displayBy.GetType().GetMethod(funcName).Invoke(this._displayBy, param);
        }
        catch (Exception exception)
        {
            Debug.Log(exception);
            return null;
        }
    }

    public static void CallPostInit2()
    {
        foreach (ViewBase base2 in list_need_call_postInit2)
        {
            base2.CheckPostInit2();
        }
        list_need_call_postInit2.Clear();
        list_need_call_postInit2 = null;
    }

    public void CheckPostInit()
    {
        if (!this._postInitDone)
        {
            this.PostInit();
            this._postInitDone = true;
        }
    }

    public void CheckPostInit2()
    {
        if (!this._postInit2Done)
        {
            this.PostInit2();
            this._postInit2Done = true;
        }
    }

    ~ViewBase()
    {
        if (this._isViewBase)
        {
            this.UnRegisterSelf();
        }
    }

    public virtual void OnGUI()
    {
    }

    public virtual void OnResize(int oldx, int oldy)
    {
    }

    public virtual void PostInit()
    {
        this._postInitDone = true;
    }

    public virtual void PostInit2()
    {
        this._postInit2Done = true;
    }

    public virtual void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
    }

    private void RegisterSelf()
    {
        ViewManager.Register(base.GetType(), this);
    }

    private void UnRegisterSelf()
    {
        ViewManager.UnRegister(base.GetType(), this);
    }

    public virtual void Update()
    {
    }

    public IViewController DisplayBy
    {
        get
        {
            return this._displayBy;
        }
        set
        {
            this._displayBy = value;
        }
    }

    public bool HasRegisterEvent
    {
        get
        {
            return this._HasRegisterEvent;
        }
        set
        {
            this._HasRegisterEvent = value;
        }
    }

    public bool IsGUI
    {
        get
        {
            return this._isGUI;
        }
    }

    public bool IsViewBase
    {
        get
        {
            return this._isViewBase;
        }
    }
}

