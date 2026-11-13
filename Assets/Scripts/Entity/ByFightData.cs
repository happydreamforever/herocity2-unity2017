using System;
using System.Collections;

public class ByFightData : EventManager.EventParamInterface
{
    public ActorModel _attacker;
    public ActorModel _target;
    public string effect_ids;
    public ArrayList effectors;
    public bool isMainplayer;
    public string skill_sort_id;
}

