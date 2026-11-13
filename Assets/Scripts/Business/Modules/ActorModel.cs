using System.Collections;
using UnityEngine;

public class ActorModel : EventManager.EventParamInterface
{
    private int _aoi_id;
    private int _id;
    private float _x;
    private float _y;
    public ActorAsset asset;
    private bool _canMove;
    private Vector3 _position;
    protected bool _isAutoShowObject;
    private ActorCommand _actorCommand;
    private ActorAnimState _animState;


    public IFight fight;
    public IMove move;
    public IVehicle vehicle;

    public ActorModel()
    { 
    
    }

    public ActorModel(bool autoCreateObj)
    {
        this.CanMove = true;
        this._isAutoShowObject = autoCreateObj;
        this._actorCommand = new ActorCommand(this);
        this.move = new RoleMove(this);
        //this.fight = new RoleFight(this);
        //this.vehicle = new NoVehicle();
    }

    private void _SetPosition(Vector3 value)
    {
        this.x = value.x;
        this.y = value.z;
        if (!this.move.IsJump && !this.move.IsSimulate)
        {
            float height = Utility.GetHeight(-1, new Vector2(value.x, value.z));
            value.y = height;
        }
        this._position = value;
        this.move.SetPosition(value.x, value.z);
    }

    private void updateTransform()
    {
        
    }

    public virtual void Destroy()
    {
        if (this.asset != null)
        {
            this.asset.Destroy();
        }
    }

    public int Id
    {
        get { return _id; }
        set { _id = value; }
    }

    public int Aoi_id
    {
        get { return _aoi_id; }
        set { _aoi_id = value; }
    }

    public bool CanMove
    {
        get { return _canMove; }
        set { _canMove = value; }
    }

    public Vector3 Position
    {
        get
        {
            return this._position;
        }
        set
        {
            this._SetPosition(value);
            this.updateTransform();
        }
    }

    public float x
    {
        get
        {
            return this._x;
        }
        set
        {
            this._x = value;
        }
    }

    public float y
    {
        get
        {
            return this._y;
        }
        set
        {
            this._y = value;
        }
    }

    public ActorCommand ActCommand
    {
        get
        {
            return this._actorCommand;
        }
    }

    public ActorAnimState AnimState
    {
        get { return _animState; }
        set { _animState = value; }
    }
}
