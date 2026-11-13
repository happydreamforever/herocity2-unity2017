using System;

public class FightShowData : EventManager.EventParamInterface
{
    public ActorModel _attacker;
    public ActorModel _target;
    public uint action;
    public BufferEntity add_buffer;
    public int add_hp;
    public int add_hp2;
    public int add_mp;
    public uint addition_status;
    public long addition_status_expire;
    public int del_buffer_id;
    public string effect_ids;
    public int exp;
    public float hight;
    public int hp;
    public bool isMainplayer;
    public bool isMainRoleInfo;
    public int mp;
    public bool showByAttack;
    public string skill_sort_id;
    public float speed;
    public uint status;
    public string status_expire;
}

