using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

public class RoleControlManager : ControlBase, EventManager.EventProcessInterface, IRoleControlManager
{
    private ActorModelManager _actorModel;
    private ActorModelManager _actorModelManager;
    private RoleModelManager _model;
    private Dictionary<int, ActorControl> _roleDict;
    private List<ActorControl> _roleList;
    private ActorControl _mainRole;
    private bool _isAddMainRole;

    public RoleControlManager() : base()
    {
        this._roleDict = new Dictionary<int, ActorControl>();
        this._roleList = new List<ActorControl>();
    }


    public override void PostInit()
    {
        base.PostInit();
        this._model = ModelManager.GetModel<RoleModelManager>();

        EventManager.RegisterEvent(ObjectEvent.SCENE_LOAD_COMP, this);
     }

    public override void Update()
    {

    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    { 
        switch(evt)
        {
            case ObjectEvent.SCENE_LOAD_COMP :
                break;
        }
    }

    public ActorControl AddObj(MessageBody objData)
    {
        UserLoginResp resp = objData as UserLoginResp;
        int id = resp.getRoleId();
        RoleModel role = null;
        ActorControl control = null;

        role = (RoleModel)this._model.GetRole(id);
        if (role != null)
        {
            UnityEngine.Debug.Log("AddObj==4==");
            role.CreateAsset();
            control = new RoleControl(role);
            Debugging.Log(string.Concat(new object[] { "RoleControlManager::AddObj : Role ", role.RoleName, "(id:", role.Id +") alread exists,cannt create again" }));
            return control;
        }
        role = new RoleModel(resp, true, false)
        {
            //isRobort = objData.aoi_type == 0x200
        };

        this._model.AddMainRole(role);

        control = new RoleControl(role);
        this._model.AddRole(role);
        this._roleDict.Add(role.Id, control);
        this._roleList.Add(control);
        return control;
    }


    public void SetMainRoleData(MessageBody data)
    {
        Debugging.Log("##SetMainRoleData##");
        UserLoginResp resp = data as UserLoginResp;
        RoleModel roleModel = _model.MainRoleModel;
        if (roleModel != null)
        {
            roleModel.RoleId = resp.getRoleId();
            roleModel.RoleName = resp.getRoleName();
            roleModel.ChatStatus = resp.getChatStatus();
            roleModel.ChatTime = resp.getChatTime();
            Debugging.Log("#####" + roleModel.RoleName + "," + roleModel.RoleId);
        }
    }

    public bool IsAddMainRole
    {
        get
        {
            return this._isAddMainRole;
        }
        set
        {
            this._isAddMainRole = value;
        }
    }

    public void CreateRole(MessageBody objData)
    {
        //ShiftSeceneResp resp = objData as ShiftSeceneResp;
        //RoleModel roleInfo = this._model.MainRoleModel;
        //if (roleInfo != null)
        //{
        //    roleInfo.CurrX = resp.getX();
        //    roleInfo.CurrY = resp.getY();
        //    roleInfo.MoveSpeed = resp.getMoveSpeed();

        //    roleInfo.CreateAsset();
        //}
    }
}
