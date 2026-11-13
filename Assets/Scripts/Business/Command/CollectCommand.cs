using UnityEngine;
using System.Collections;

public class CollectCommand : Command, IViewController
{
    
    private GameObject _collect;
    private bool _isDisplay;

    public CollectCommand(ActorModel model, GameObject collect)
    {
        base._actorModel = model;
        this._collect = collect;
        base.type = CommandType.ask_collect;
    }

    /// <summary>
    ///开始执行命令
    /// </summary>
    /// <returns>当前状态</returns>
    public override ActorState DoCommand()
    {
        base._isEnd = false;
        //1.采集中...
        //2.根据名称判断采集物..
        char[] separator = new char[] { '_' };
        string[] strArray = this._collect.name.Split(separator);

        //3.返回采集状态
        return ActorState.collect;
    }

    /// <summary>
    /// 命令执行结束
    /// </summary>
    /// <param name="next_cmd">下一个命令</param>
    /// <returns>当前状态</returns>
    public override ActorState EndCommand(out Command next_cmd)
    {
        next_cmd = null;
        MouseEventParam param = new MouseEventParam
        {
            clickObj = this._collect
        };

        //EventManager.SendEvent("test", param);
        
        return ActorState.idle;
    }

    /// <summary>
    /// 中断命令
    /// </summary>
    /// <returns></returns>
    public override ActorState Interrupt()
    {
        //1.停止进度条
        //2.设置动画状态
        base._actorModel.AnimState = ActorAnimState.idle;
        //3.返回状态
        return ActorState.idle;
    }

    /// <summary>
    /// 每帧都调用
    /// </summary>
    /// <returns></returns>
    public override ActorState UpdateCommand()
    {
        if (!base._isEnd)
        {
            //this._progress._logicHandler.Update();
            if (base._actorModel.AnimState != ActorAnimState.collection)
            {
                base._actorModel.AnimState = ActorAnimState.collection;
            }
        }
        return ActorState.invalid;
    }

    public bool IsDisplay
    {
        set
        {
            this._isDisplay = value;
        }
    }
}
