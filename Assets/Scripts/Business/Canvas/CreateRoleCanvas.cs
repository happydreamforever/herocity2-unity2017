using UnityEngine;
using System.Collections;

public class CreateRoleCanvas {

    public CreateRoleCanvas_Logic _logicHandler;

	public CreateRoleCanvas()
    {
        this.Init();
    }

    public void Init()
    {
        this._logicHandler = new CreateRoleCanvas_Logic();
        this._logicHandler.Init(this);
    }
}
