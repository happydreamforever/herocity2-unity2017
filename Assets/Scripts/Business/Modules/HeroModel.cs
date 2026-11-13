using UnityEngine;
using System.Collections;

public class HeroModel : ActorModel {

    private int heroId; //英雄ID
    private string heroName; //名称
    private byte color; //品质
    private byte level; //等级
    private int exp; //经验
    private byte roce; //种族
    private int attackValue; //攻击力
    private int defenseValue; //防御力
    private int commanderValue; //统御力
    private string property1; //预留属性1
    private string property2; //预留属性2
    private string property3; //预留属性3


    public HeroModel(object objData)
        : base(true)
    { 
        
    }

    public override void Destroy()
    {
        base.Destroy();
    }
}
