using UnityEngine;
using System.Collections;
using System;
using System.Collections.Generic;

public class RoleModelManager : ModelBase
{
    private int _mainRoleId;
    private ActorModel _mainRoleModel;
    private Dictionary<int, ActorModel> _roleDict = new Dictionary<int, ActorModel>();
    private List<ActorModel> _roleList = new List<ActorModel>();
    public DateTime _lastIdleTime;
    public bool displayVehicleParticle = true;

    public void AddMainRole(ActorModel mainRole)
    {
        this._mainRoleModel = mainRole;
        this._lastIdleTime = DateTime.Now;
    }

    public void AddRole(ActorModel roleModel)
    {
        int num = 0;
        while (num < this._roleList.Count)
        {
            if (this._roleList[num].Id == roleModel.Id)
            {
                break;
            }
            num++;
        }
        if (num < this._roleList.Count)
        {
            this._roleList[num] = roleModel;
        }
        else
        {
            this._roleList.Add(roleModel);
        }
        this._roleDict[roleModel.Id] = roleModel;
    }

    public ActorModel GetRole(int roleId)
    {
        if (this._roleDict.ContainsKey(roleId))
        {
            return this._roleDict[roleId];
        }
        if (this._mainRoleId == roleId)
        {
            return this._mainRoleModel;
        }
        return null;
    }

    public void Clear()
    {
        this._roleList.Clear();
        this._roleDict.Clear();
    }

    public void DelRole(int roleId)
    {
        if (this._roleDict.ContainsKey(roleId))
        {
            this._roleList.Remove(this._roleDict[roleId]);
            this._roleDict[roleId].Destroy();
            this._roleDict.Remove(roleId);
        }
    }

    public void DisplayVehicleParticle(bool display)
    {
        this.displayVehicleParticle = display;
        foreach (ActorModel model in this._roleList)
        {
            if ((model.asset != null) && (null != model.asset.gameObject))
            {
                model.asset.SetTransformSpecialVisible(this.displayVehicleParticle);
                model.asset.UpdateApper();
            }
        }
    }

    public int MainRoleId
    {
        get { return _mainRoleId; }
        set { _mainRoleId = value; }
    }

    public RoleModel MainRoleModel
    {
        get
        {
            return (RoleModel)this._mainRoleModel;
        }
    }
}
