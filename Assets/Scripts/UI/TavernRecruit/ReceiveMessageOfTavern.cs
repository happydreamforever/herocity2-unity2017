using UnityEngine;
using System.Collections;
using System.Collections.Generic;



public class ReceiveMessageOfTavern : ControlBase, EventManager.EventProcessInterface {

    public ReceiveMessageOfTavern() : base()
    {
        
    }

    public void ProcessEvent(string evt, EventManager.EventParamInterface param)
    {
        
    }

    public void OnRefreshResp(MessageBody messageBody)
    {
        TavernRefreshResp response = messageBody as TavernRefreshResp;
        TavernPanelControl mTavern = TavernPanelControl.GetInstance();
        if (response != null )//&& mTavern != null)
        {
            string rawString = response.getHerosId();
            string[] herosRaw = rawString.Split(';');
            List<int> heroId = new List<int>();
            List<string> hero = new List<string>();
            List<string> heroType = new List<string>();
            //int[] heroId = new int[herosRaw.Length];
            //string[] hero = new string[herosRaw.Length];
            //string[] heroType = new string[herosRaw.Length];
            foreach (string heroRaw in herosRaw)
            {
                string[] tmp = heroRaw.Split('_');
                //Debug.Log("tmp.Length = "  + tmp.Length);
                hero.Add(tmp[0]);
                heroType.Add(tmp[1]);
            }
            for (int i = 0; i < heroType.Count; i++)
            {
                if (heroType[i] == "0")
                {
                    int id = 0;
                    int.TryParse(hero[i], out id);
                    if (id != 0)
                        heroId.Add(id);
                }
            }
            for (int i = 0; i < heroType.Count; i++)
            {
                if (heroType[i] == "1")
                {
                    int id = 0;
                    int.TryParse(hero[i], out id);
                    if (id != 0)
                        heroId.Add(id);
                }
            }
            int[] resultId = heroId.ToArray();

            //通过返回英雄的数量确定是何种刷新并扣除对应消耗的钻石数
            if (resultId.Length == 2)
            {
                //RoleInfo.goldCost -= XMLManager.baseInfo.GetBaseInfo().NormalHeroConsume;//RoleInfo.diamondNum
                EventManager.PostEvent(ObjectEvent.ROLE_RES_CHANGE, null);
            }
            else if (resultId.Length == 1)
            {
                //RoleInfo.goldCost -= XMLManager.baseInfo.GetBaseInfo().HighHeroConsume;//RoleInfo.diamondNum
                EventManager.PostEvent(ObjectEvent.ROLE_RES_CHANGE, null);
            }
            //foreach(int id in resultId)
            //    Debug.Log("=======" + id);
            //Debug.Log("=======" + (int)response.getTime0());
            //Debug.Log("=======" + (int)response.getTime1());
            if (mTavern != null)
            {
                switch (resultId.Length)
                {
                    case 1:
                        mTavern.RefreshPanel(resultId, new int[] { (int)(response.getTime1() * 0.001f) });
                        break;
                    case 2:
                        mTavern.RefreshPanel(resultId, new int[] { (int)(response.getTime0() * 0.001f) });
                        break;
                    case 3:
                        mTavern.RefreshPanel(resultId, new int[] { (int)(response.getTime0() * 0.001f), (int)(response.getTime1() * 0.001f) });
                        break;
                    default:
                        break;
                }
            }
        }
    }

    public void OnRecruitResp(MessageBody messageBody)
    {
        TavernPanelControl mTavern = TavernPanelControl.GetInstance();
        if (mTavern != null)
        {
            HeroCurInfo hci = new HeroCurInfo(mTavern.SelectedHeroId);
            HeroListManager.mHeroList.Add(hci);
            HeroListManager.mHeroList.Sort(HeroCurInfo.SimpleSort);
            mTavern.DidRecruit();
            if (GUIManager.Instance.GetUIView(UIConfig.HeroPanel) != null)
            {
                HeroListManager.GetInstance().RefreshShow();
            }
            EventManager.PostEvent(ObjectEvent.TAVERN_HERO_COMP, null);
        }
    }
}
