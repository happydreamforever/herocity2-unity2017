using System.Collections;

public class ActorControl
{
    private int _id;
    private ActorModel _model;

    public ActorControl()
    {
    }

    public ActorControl(ActorModel model)
    {
        this._model = model;
        this._id = this._model.Id;
    }

    public ActorModel GetModel()
    {
        return this._model;
    }

    public virtual void OnUpdate()
    {
        this._model.ActCommand.UpdateActorLogic();
    }

    public virtual void SetHeight()
    {
        //this._model.Position = new Vector3(this._model.x, 0f, this._model.y);
    }

    public void SetModel(ActorModel model)
    {
        this._model = model;
        this._id = this._model.Id;
    }

    public int id
    {
        get
        {
            return this._id;
        }
    }
}