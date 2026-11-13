using System.Collections;

public class RoleControl : ActorControl {

    private RoleModel _model;

    public RoleControl()
    {
    }

    public RoleControl(ActorModel model)
        : base(model)
    {
        this._model = (RoleModel)model;
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
    }

    public RoleModel Model
    {
        get
        {
            return this._model;
        }
    }
}
