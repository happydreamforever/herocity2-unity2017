using UnityEngine;
using System.Collections;
using System;

public class ReceiveMessageOfHeroTower : ControlBase, EventManager.EventProcessInterface {

    public ReceiveMessageOfHeroTower()
        : base()
    {
        
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        
    }

    public void HeroTrainInfoResp(MessageBody messageBody)
    {
        HeroTrainingResp response = messageBody as HeroTrainingResp;
        HeroTowerPanelControl heroTowerControl = HeroTowerPanelControl.GetInstance();
        if (response != null && heroTowerControl != null && heroTowerControl.TrainControl.SelectedHero.ID == response.getHeroId())
        {
            HeroTrainControl.AltarType trainnigAltar;
            if(response.getAltar() > 0 && response.getAltar() < 4)
                trainnigAltar = (HeroTrainControl.AltarType)(response.getAltar() - 1);
            else
                trainnigAltar = HeroTrainControl.AltarType.None;

            heroTowerControl.TrainControl.SetAltarCells(trainnigAltar, (int)(response.getStartTime() * 0.001));
            heroTowerControl.TrainControl.SetStatusAndSeat(trainnigAltar == HeroTrainControl.AltarType.None ? false : true, response.getTrainSize());
        }
    }

    public void HeroStartTrainResp(MessageBody messageBody)
    {
        StartTrainResp response = messageBody as StartTrainResp;
        HeroTowerPanelControl heroTowerControl = HeroTowerPanelControl.GetInstance();
        if (response != null && heroTowerControl != null && heroTowerControl.TrainControl.SelectedHero.ID == response.getHeroId())
        {
            HeroTrainControl.AltarType trainnigAltar;
            if (response.getAltar() > 0 && response.getAltar() < 4)
                trainnigAltar = (HeroTrainControl.AltarType)(response.getAltar() - 1);
            else
                trainnigAltar = HeroTrainControl.AltarType.None;

            heroTowerControl.TrainControl.SetAltarCells(trainnigAltar, (int)(response.getStartTime() * 0.001));
            heroTowerControl.TrainControl.SetStatusAndSeat(trainnigAltar == HeroTrainControl.AltarType.None ? false : true, response.getTrainSize());
        }
    }

    public void AddTrainNumResp(MessageBody messageBody)
    {
        IncreaseTrainNumResp response = messageBody as IncreaseTrainNumResp;
        HeroTowerPanelControl heroTowerControl = HeroTowerPanelControl.GetInstance();
        if (response != null)
        {
            //改变全局变量训练位
            RoleInfo.trainNum = response.getMaxNum();
            if (heroTowerControl != null)
                heroTowerControl.TrainControl.UpdateSeat();
        }
    }

    public void ImmediateFinishTrainResp(MessageBody messageBody)
    {
        ImmediatelyTrainFinishResp response = messageBody as ImmediatelyTrainFinishResp;
        HeroTowerPanelControl heroTowerControl = HeroTowerPanelControl.GetInstance();
        if (response != null && heroTowerControl != null)
        {
            heroTowerControl.TrainControl.SetAltarCells(HeroTrainControl.AltarType.None, 0);
            heroTowerControl.TrainControl.SetHeroInfo(heroTowerControl.TrainControl.SelectedHero);
            heroTowerControl.TrainControl.SetStatusAndSeat(false, response.getTrainSize());
        }
    }

    public void InterruptTrainResp(MessageBody messageBody)
    {
        InterruptTrainingResp response = messageBody as InterruptTrainingResp;
        HeroTowerPanelControl heroTowerControl = HeroTowerPanelControl.GetInstance();
        if (response != null && heroTowerControl != null)
        {
            heroTowerControl.TrainControl.SetAltarCells(HeroTrainControl.AltarType.None, 0);
            heroTowerControl.TrainControl.SetHeroInfo(heroTowerControl.TrainControl.SelectedHero);
            heroTowerControl.TrainControl.SetStatusAndSeat(false, response.getTrainSize());
        }
    }

    public void HeroInheritResp(MessageBody messageBody)
    {
        InheritHeroResp response = messageBody as InheritHeroResp;
        HeroTowerPanelControl heroTowerControl = HeroTowerPanelControl.GetInstance();
        if (response != null)
        {
            HeroCurInfo hero = HeroListManager.GetHeroInfo(response.getHeroId());
            if (hero != null)
            {
                bool needSort = response.getLevel() > 0 && hero.Level != response.getLevel() ? true : false;
                hero.RefreshInfo(response.getLevel(), response.getExp(), response.getAttack(), response.getDefense(), hero.Command, hero.Status);
                if (needSort) HeroListManager.mHeroList.Sort(HeroCurInfo.SimpleSort);
                if (heroTowerControl != null)
                    heroTowerControl.InheritControl.InheritSuccess();
            }
        }
    }
}
