using System.Collections;
using UnityEngine;

public class RoleMove : IMove {

    private bool _isJump;
    private int _last_move_type;
    private ActorModel _actorModel;
    private MotionController _moveCtrl;
    private IAutoPlayControl _autoPlayerControl;


    public RoleMove(ActorModel model)
    {
        this._actorModel = model;
        this._moveCtrl = new MotionController();
        this._moveCtrl.Aoi_id = model.Aoi_id;
        this._autoPlayerControl = ControlManager.GetControlByStr("AutoPlayControl") as IAutoPlayControl;
    }



    public void ChangeSpeed(object packet)
    {
        this._moveCtrl.ChangeSpeed(packet);
    }

    public void CheckOnTransport()
    {
        //检查传送门
    }

    public float CurrentX()
    {
        return this._moveCtrl.CurrentX;
    }

    public float CurrentY()
    {
        return this._moveCtrl.CurrentY;
    }

    public int GetDestPosition(out float x, out float y)
    {
        return this._moveCtrl.GetDestPosition(out x, out y);
    }

    public int GetFuturePosition(long time_offset, out float x, out float y)
    {
        return this._moveCtrl.GetFuturePosition(time_offset, out x, out y);
    }

    public void Interrupt()
    {
        this._moveCtrl.Terminate();
        this._isJump = false;
        this.IsSimulate = false;
        this.JumpEnd(false);
    }

    private void JumpEnd(bool play_end_animation)
    {
        //.....
    }

    public bool IsMoveEnd()
    {
        if (!this._moveCtrl.IsMoving && !this._isJump)
        {
            this._last_move_type = 0;
            return true;
        }
        return false;
    }

    public void ResumeMove(int pos_idx, object data)
    {
        this._moveCtrl.ResumeMove(this._actorModel.Position.x, this._actorModel.Position.z, pos_idx, data);
    }

    public void SetAoiID(int aoi_id)
    {
        throw new System.NotImplementedException();
    }

    public void SetChildRenderer(bool onVehicle)
    {
        throw new System.NotImplementedException();
    }

    public void SetCurrentScene(int scene_ins_id)
    {
        throw new System.NotImplementedException();
    }

    public void SetPosition(float x, float y)
    {
        throw new System.NotImplementedException();
    }

    public void SimulateJump(Vector3 t)
    {
        throw new System.NotImplementedException();
    }

    public void StartJumpByClient(float dst_x, float dst_y, int cmd_id)
    {
        throw new System.NotImplementedException();
    }

    public void StartJumpByService(object packet)
    {
        throw new System.NotImplementedException();
    }

    public void StartKeyMove(Vector3 vec, int cmd_id)
    {
        throw new System.NotImplementedException();
    }

    public void StartMove(float[] arr, int cmd_id, MOVE_TYPE move_type)
    {
        throw new System.NotImplementedException();
    }

    public void StartMoveByServer(object packet)
    {
        throw new System.NotImplementedException();
    }

    public void StopMove(int cmd_id)
    {
        throw new System.NotImplementedException();
    }

    public void StopMoveByServer(float x, float y)
    {
        throw new System.NotImplementedException();
    }

    public void UpdateMove()
    {
        throw new System.NotImplementedException();
    }

    public void UpdateSimulate()
    {
        throw new System.NotImplementedException();
    }

    public float BaseSpeed
    {
        get
        {
            throw new System.NotImplementedException();
        }
        set
        {
            throw new System.NotImplementedException();
        }
    }

    public bool IsJump
    {
        get { throw new System.NotImplementedException(); }
    }

    public bool IsSimulate
    {
        get
        {
            throw new System.NotImplementedException();
        }
        set
        {
            throw new System.NotImplementedException();
        }
    }
}
