using System;
using System.Collections;
using UnityEngine;

public class MoveCommand : Command {

    public ActorModel _fight_target;
    private bool _is_main_role;
    public bool _isKeyMove;
    public bool _isPreAct;
    public bool _isStopAction;
    private float _jump_x;
    private float _jump_y;
    public MoveDirection _key_move_dir;
    public Vector3 _key_move_target;
    private MOVE_INTPUT_TYPE _move_input_type;
    public MOVE_TYPE _move_type;
    public Command _next_command;
    public Vector3 _ori_pos;
    private float[] _path;
    private int _pos_idx;
    private object _resume_table;
    private object _ret_package;
    private Vector3 _stop_move_target;
    public GameObject _targetObject;

    public MoveCommand(ActorModel model)
    {
        this._stop_move_target = Vector3.zero;
        this._key_move_dir = MoveDirection.No;
        this._move_type = MOVE_TYPE.run;
        this._ori_pos = Vector3.zero;
        base._actorModel = model;
        this._isPreAct = true;
        this._isStopAction = true;
        base.type = CommandType.move;
    }

    public MoveCommand(ActorModel model, float[] pos_arr)
    {
        this._stop_move_target = Vector3.zero;
        this._key_move_dir = MoveDirection.No;
        this._move_type = MOVE_TYPE.run;
        this._ori_pos = Vector3.zero;
        base._actorModel = model;
        this._path = pos_arr;
        this._isPreAct = true;
        base.type = CommandType.move;
    }

    public override ActorState DoCommand()
    {
        //执行相关操作
        return ActorState.move;
    }

    public override ActorState EndCommand(out Command next_cmd)
    {
        next_cmd = null;

        //执行相关操作
        return ActorState.idle;
    }

    public override ActorState Interrupt()
    {
        //执行相关操作
        return ActorState.idle;
    }

    public override ActorState UpdateCommand()
    {
        //执行相关操作
        return ActorState.invalid;
    }
}
