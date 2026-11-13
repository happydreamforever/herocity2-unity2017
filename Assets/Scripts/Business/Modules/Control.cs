using System;
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;

public class Control : ControlBase, EventManager.EventProcessInterface, IControl
{
    private Model _model;
    private ISysNoticeControl iSysNoticeControl;
    public int NumNetPack;

    public Control() : base()
    {

    }

    public void AskSystemTime()
    {
        this._model.GetSystemTime();
    }
     
    public void GetServerConfig(Hashtable data)
    {
        //ServiceInfo.GetServConfig(data);
    }

    public void GetServerTime(Hashtable data)
    {
        //ServiceInfo.getServerConfig(data);
    }

    private void HandleBinaryPacket(NetPack pack)
    {
        if (pack == null || pack.opcode <= 0)
            return;
        int opcode = pack.opcode;
        MessageBody messageBody = pack.messageBody;

        try
        {
            if (!OpcodeMap.DispatchMessage(opcode, messageBody))
            {
                Debug.LogError(string.Format("Control.HandleBinaryPacket, opcode:{0}, lost handler!", opcode));
            }
        }
        catch (Exception exception)
        {
            Debug.LogError(exception.ToString() + "," + opcode);
        }
        //NetPack.FreeByteBuffer(pack.bdata);
    }

    private void HandleJsonPacket(NetPack _msg)
    {
        //处理Json格式
    }

    public override void PostInit()
    {
        this._model = ModelManager.GetModel<Model>();
        this.iSysNoticeControl = ControlManager.GetControlByStr("SysNoticeControl") as ISysNoticeControl;
        //EventManager.RegisterEvent(0xc356, this);
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        
    }

    public void ProcessNetworkMsg()
    {
        if (this._model.IsNetConnected)
        {
            this.NumNetPack = 0;
            for (NetPack pack = this._model.GetNetworkMsg(); pack != null; pack = this._model.GetNetworkMsg())
            {
                this.NumNetPack++;
                if (pack.opcode > 0)
                {
                    HandleBinaryPacket(pack);
                }
            }
        }
    }

    public override void Update()
    {
        this.ProcessNetworkMsg();
        this._model.PingServer();
    }
}

