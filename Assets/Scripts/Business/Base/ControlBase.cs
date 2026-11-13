using System;

public class ControlBase
{
    public ControlBase()
    {
        ControlManager.Register(this);
    }

    ~ControlBase()
    {
        this.UnRegisterSelf();
    }

    public virtual void InitBehavior()
    {
    }

    public virtual void PostInit()
    {
    }

    private void UnRegisterSelf()
    {
        ControlManager.UnRegister(this);
    }

    public virtual void Update()
    {
    }
}

