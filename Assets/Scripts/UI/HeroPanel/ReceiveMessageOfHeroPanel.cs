using UnityEngine;
using System.Collections;
using System.Threading;
using System.Collections.Generic;

public class ReceiveMessageOfHeroPanel : ControlBase, EventManager.EventProcessInterface
{
    public ReceiveMessageOfHeroPanel()
        : base()
    {

    }

    #region override method
    public override void PostInit()
    {
        base.PostInit();
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {

    }

    public override void Update()
    {

    }
    #endregion

    public void OnRefreshHeroInfo(MessageBody messageBody)
    {
        RefreshHeroInfoResp resp = (RefreshHeroInfoResp)messageBody;
        if (resp != null)
        {
            HeroCurInfo hero = null;
            foreach (HeroCurInfo hci in HeroListManager.mHeroList)
            {
                if (resp.getId() == hci.ID)
                {
                    hero = hci;
                    break;
                }
            }
            if (hero != null)
            {
                bool levelUp = hero.Level != resp.getLevel();
                bool needSort = (resp.getLevel() > 0 && hero.Level != resp.getLevel()) || (resp.getStatus() >= 0 && hero.Status != resp.getStatus()) ? true : false;
                hero.RefreshInfo(resp.getLevel(), resp.getCurrExp(), resp.getAttack(), resp.getDefense(), resp.getCommander(), resp.getStatus());
                if(needSort) HeroListManager.mHeroList.Sort(HeroCurInfo.SimpleSort);
                HeroListManager mHeroListManager = HeroListManager.GetInstance();
                if (mHeroListManager != null)
                {
                    mHeroListManager.RefreshShow();
                    HeroBackpackPanelControl hpc = HeroBackpackPanelControl.GetInstance();
                    if (hpc != null)
                        hpc.RefreshAttribute(HeroBackpackPanelControl.GetCurrentHeroIndex());
                }
                //刷新时也需刷新英雄塔里英雄信息
                HeroTowerPanelControl heroTowerControl = HeroTowerPanelControl.GetInstance();
                if (heroTowerControl != null && resp.getId() == heroTowerControl.TrainControl.SelectedHero.ID)
                {
                    heroTowerControl.TrainControl.SetHeroInfo(heroTowerControl.TrainControl.SelectedHero);
                }

                //11.19 英雄升级特效
                if (levelUp)
                {
                    DelayTimeTipsData.DelayTimeTipsType = DelayTimeTipsData.DelayTimeType.HeroLevelUp;
                    GameObject viewObject = GUIManager.Instance.GetUIView(UIConfig.DelayTimeTipsPanel);
                    if (viewObject)
                    {
                        viewObject.GetComponent<DelayTimeTipsControl>().SetPanel();
                    }
                    EventManager.PostEvent(ObjectEvent.HERO_LEVELUP, null);
                }
            }
            
        }
    }


    public void OnGetHeroListResponse(MessageBody messageBody)
    {
        GetHeroListResp resp = (GetHeroListResp)messageBody;
        HeroListManager mHeroListManager = HeroListManager.GetInstance();
        if (mHeroListManager != null && resp != null)
        {
            List<HeroCurInfo> list = new List<HeroCurInfo>();

            foreach (HeroInfoMsg item in resp.getList())
            {

                HeroCurInfo hci = new HeroCurInfo(item.getId(), item.getLevel(), item.getCurrExp(), item.getAttack(), item.getDefense(), item.getCommander(), item.getStatus(), item.getEquipmemts());
                //Debug.Log("-----" + item.getEquipmemts() + "-----item.getStatus() = " + item.getStatus());
                hci.ColoredName = item.getName();
                list.Add(hci);
            }
            list.Sort(HeroCurInfo.SimpleSort);
            //HeroListManager.mHeroList = new List<HeroCurInfo>(list);
            mHeroListManager.RefreshShow(list);
        }
        else if (resp != null)
        {
            List<HeroCurInfo> list = new List<HeroCurInfo>();

            foreach (HeroInfoMsg item in resp.getList())
            {
                HeroCurInfo hci = new HeroCurInfo(item.getId(), item.getLevel(), item.getCurrExp(), item.getAttack(), item.getDefense(), item.getCommander(), item.getStatus(), item.getEquipmemts());
                //Debug.Log("-----" + item.getEquipmemts() + "-----item.getStatus() = " + item.getStatus());
                hci.ColoredName = item.getName();
                list.Add(hci);
            }
            list.Sort(HeroCurInfo.SimpleSort);
            HeroListManager.mHeroList = new List<HeroCurInfo>(list);
        }

    }

    public void OnFireSuccess(MessageBody messageBody)
    {
        HeroListManager.mHeroList.RemoveAt(HeroBackpackPanelControl.GetCurrentHeroIndex());
        HeroListManager mHeroListManager = HeroListManager.GetInstance();
        if(mHeroListManager != null )
            mHeroListManager.RefreshShow();
        HeroBackpackPanelControl hpc = HeroBackpackPanelControl.GetInstance();
        if (hpc != null)
        {
            hpc.RefreshAttribute(HeroBackpackPanelControl.GetCurrentHeroIndex());
            UIEquipment.GetInstance().BatchEquip(HeroListManager.mHeroList[HeroBackpackPanelControl.GetCurrentHeroIndex()].EquipmentsInfo);
        }
    }

    /// <summary>
    /// 设为出战英雄响应
    /// </summary>
    /// <param name="messageBody"></param>
    public void OnSetToFightResp(MessageBody messageBody)
    {
        HeroSetToFightResp response = messageBody as HeroSetToFightResp;
        if (response != null && response.getResult() == 1)
        {
            Debug.Log("SetToFightSuccess");
            //因为现在只有一个英雄处于出战状态，故要更改新的出战英雄只需将原来出战英雄状态改为0空闲，再将新英雄状态设为1出战
            foreach (HeroCurInfo hci in HeroListManager.mHeroList)
            {
                if (hci.Status == 1)
                {
                    hci.RefreshInfo(hci.Level, hci.CurrExp, hci.Attack, hci.Defense, hci.Command, 0);
                    break;
                }
            }
            HeroCurInfo fightHero = HeroListManager.mHeroList[HeroBackpackPanelControl.GetCurrentHeroIndex()];
            fightHero.RefreshInfo(fightHero.Level, fightHero.CurrExp, fightHero.Attack, fightHero.Defense, fightHero.Command, 1);

            //刷新英雄列表的显示
            if (HeroListManager.GetInstance() != null)
                HeroListManager.GetInstance().RefreshShow();
            HeroBackpackPanelControl hpc = HeroBackpackPanelControl.GetInstance();
            if (hpc != null)
            {
                hpc.RefreshAttribute(HeroBackpackPanelControl.GetCurrentHeroIndex());
                //HeroListManager.GetInstance().transform.FindChild("Item000").GetComponent<UICheckbox>().isChecked = true;
                //HeroBackpackPanelControl.SetCurrentHeroIndex(0);
                // .GetComponent<UICheckbox>().isChecked = true;
                //HeroBackpackPanelControl.SetCurrentHeroIndex(mHeroList.Count - 1);
            }
        }

    }
}
