using System;
using UnityEngine;

public interface IFight
{
    bool AskFight(GameObject obj, int cmd_id);
    void OnUpdate();
    void PlayFight(FightData data);
    void RoleDie(FightShowData data);
    void UpdateFight();

    bool IsAttack { get; }
}

