using UnityEngine;
using System.Collections;

public class CanvasLogic : ViewBase, EventManager.EventParamInterface
{
    public CreateRoleCanvas CanvasInstance;

    public CanvasLogic() : this(true)
    {
    }

    public CanvasLogic(bool isViewBase) : base(false, isViewBase)
    {
    }

    public override void PostInit()
    {
    }


}
