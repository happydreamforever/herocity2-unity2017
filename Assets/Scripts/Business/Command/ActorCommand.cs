using System.Collections;
using System.Collections.Generic;

public class ActorCommand 
{
    private ActorModel _actorModel;
    private Dictionary<string, List<string>> _command_log_maps;
    private List<Command> _commandList = new List<Command>();
    private Command _currentCommand;
    private static List<string> _error_logs;
    private string _last_key = string.Empty;
    private int _lastDealPacketId;
    private int _main_character_id;
    private Dictionary<int, long> _move_time_dic;
    private ActorState _state = ActorState.idle;

    public ActorCommand(ActorModel model)
    {
        this._actorModel = model;
    }

    public void ClearCommands()
    {
        if (this._currentCommand != null)
        {
            this._currentCommand.Interrupt();
        }
        this._currentCommand = null;
        this._commandList.Clear();
    }

    public void PushCommand(Command cmd)
    {
        if (this._main_character_id == 0)
        {
            this._main_character_id = Utility.GetCharacterId();
        }
        if (this._actorModel.Id != this._main_character_id)
        {
            //this.PushOtherCommand(cmd);
        }
    }

    /// <summary>
    /// 每帧都调用
    /// </summary>
    public void UpdateActorLogic()
    {
        this.CurrentState = this._currentCommand.UpdateCommand();
    }

    public ActorState CurrentState
    {
        get
        {
            return this._state;
        }
        set
        {
            if (value != ActorState.invalid)
            {
                this._state = value;
                switch (this._state)
                {
                    case ActorState.idle:
                        this._actorModel.AnimState = ActorAnimState.idle;
                        break;

                    case ActorState.move:
                        this._actorModel.AnimState = ActorAnimState.run;
                        break;

                    case ActorState.prepare_for_fight:
                        this._actorModel.AnimState = ActorAnimState.combatidle;
                        break;

                    case ActorState.collect:
                        this._actorModel.AnimState = ActorAnimState.collection;
                        break;
                }
            }
        }
    }
}
