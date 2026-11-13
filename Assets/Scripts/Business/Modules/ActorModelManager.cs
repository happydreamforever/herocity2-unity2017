using System;
using System.Collections.Generic;

public class ActorModelManager : ModelBase
{
    private Dictionary<int, ActorModel> _actorDict = new Dictionary<int, ActorModel>();

    public void AddActor(ActorModel actorModel)
    {
        this._actorDict[actorModel.Aoi_id] = actorModel;
    }

    public void Clear()
    {
        this._actorDict.Clear();
    }

    public void DelActor(int aoiId)
    {
        this._actorDict.Remove(aoiId);
    }

    public ActorModel GetActor(int aoiId)
    {
        if (this._actorDict.ContainsKey(aoiId))
        {
            return this._actorDict[aoiId];
        }
        return null;
    }
}

