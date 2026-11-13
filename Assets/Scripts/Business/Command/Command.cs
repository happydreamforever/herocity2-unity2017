using System;
using System.Collections;

public class Command {

    public ActorModel _actorModel;
    protected bool _isEnd;
    public int command_count;
    public int end_time;
    public int start_time;
    public static int total_command_count;
    public CommandType type;
    //private static PerformanceAdjustControl _performance;

    public Command()
    {
        total_command_count++;
        this.command_count = total_command_count;
    }

    public virtual ActorState DoCommand()
    {
        return ActorState.invalid;
    }

    public virtual ActorState EndCommand(out Command next_cmd)
    {
        next_cmd = null;
        return ActorState.invalid;
    }

    public virtual ActorState Interrupt()
    {
        return ActorState.idle;
    }

    public virtual bool IsEnd()
    {
        return this._isEnd;
    }

    public virtual ActorState UpdateCommand()
    {
        return ActorState.invalid;
    }

    public static void PushClientMoveCommand(ActorModel model, float[] pos_arr)
    {
        MoveCommand cmd = new MoveCommand(model, pos_arr);
        model.ActCommand.PushCommand(cmd);
    }


}
