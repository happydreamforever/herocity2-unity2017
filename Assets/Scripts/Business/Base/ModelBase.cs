using System;

public class ModelBase
{
    public ModelBase()
    {
        this.RegisterSelf();
    }

    ~ModelBase()
    {
        this.UnRegisterSelf();
    }

    public virtual void PostInit()
    {
    }

    private void RegisterSelf()
    {
        ModelManager.Register(this);
    }

    private void UnRegisterSelf()
    {
        ModelManager.UnRegister(this);
    }
}

