using UnityEngine;
using System.Collections;

public class CreateRoleCanvas_Logic : CanvasLogic
{
    private CreateRoleCanvas _canvas;

    public void Init(CreateRoleCanvas canvas)
    {
        this._canvas = canvas;
        base.CanvasInstance = canvas;
    }

    public override void PostInit()
    {
        EventManager.RegisterEvent(ObjectEvent.CHARACTER_CREATE_NEW_CHARACTER, this);
    }

    public override void Update()
    {
        
    }

    public override void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        if (evt == ObjectEvent.CHARACTER_CREATE_NEW_CHARACTER)
        {
            Debug.Log("==CreateRoleCanvas_Logic_ProcessEvent==evt=" + evt + "," + param);
        }
    }
}
