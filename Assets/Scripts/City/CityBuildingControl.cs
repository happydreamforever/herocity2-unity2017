using UnityEngine;
using System.Collections;

public class CityBuildingControl : MonoBehaviour
{
    void Start()
    {
        for (int idx = 0; idx < gameObject.transform.childCount; idx++)
        {
            gameObject.transform.GetChild(idx).gameObject.AddComponent<CityBuilding>();
        }
        if (Global.BATTLESTATE==Global.BattleState.SportBattle)
        {
            UnityTimer.Start(this, 0.5f, delegate()
            {
                if (GUIManager.Instance.GetUIView(UIConfig.SportFieldPanel))
                {
                    GUIManager.Instance.RemoveUIView(UIConfig.SportFieldPanel);
                }
                else
                {
                    GUIManager.Instance.AddUIView(UIConfig.SportFieldPanel);
                }
            });
        }
    }

    public void OpenBuildInterface(string buildname)
    {
        if (GuideStatic.IsGuide())
        {
            GameObject guidePanel = GUIManager.Instance.GetUIView(UIConfig.GuidePanel);
            if (guidePanel != null && !NGUITools.GetActive(guidePanel.transform.Find("bg").gameObject))
            {
                return;
            }
        }
        AudioManagerControl.Instance.PlayAudio(AudioType.Yinyue_tongyong);
        switch (buildname)
        {
            case "_bingying":
                if (RoleInfo.title < XMLManager.baseInfo.GetBaseInfo().IntoSportOfCityLevel)
                    return;
                if (GUIManager.Instance.GetUIView(UIConfig.SportFieldPanel))
                {
                    GUIManager.Instance.RemoveUIView(UIConfig.SportFieldPanel);
                }
                else
                {
                    GUIManager.Instance.AddUIView(UIConfig.SportFieldPanel);
                }
                break;
            case "_dashiguan":
                break;
            case "_jiuguan":
                if (GUIManager.Instance.GetUIView(UIConfig.ScientificCenterPanel))
                {
                    GUIManager.Instance.RemoveUIView(UIConfig.ScientificCenterPanel);
                }
                else
                {
                    ReceiveMessageOfScientifiCenter.SendChipListReq();
                }
                break;
            case "_mofata":
                //Debug.Log("$$$$$$$$$$$");
                if (GUIManager.Instance.GetUIView(UIConfig.NewMagicTower) != null)
                {
                    GUIManager.Instance.RemoveUIView(UIConfig.NewMagicTower);
                }
                else
                {
                    //Debug.Log("send get all skill socket");
                    ReceiveMessageOfMagicTower.SendGetAllSkillInfo(true);
                   //GUIManager.Instance.AddUIView(UIConfig.NewMagicTower);
                }
                //if (GUIManager.Instance.GetUIView(UIConfig.MagicTowerPanelControl))
                //{
                //    GUIManager.Instance.RemoveUIView(UIConfig.MagicTowerPanelControl);
                //}
                //else
                //{
                //    GUIManager.Instance.AddUIView(UIConfig.MagicTowerPanelControl);
                //}
                break;
            case "_yingxiongta":
                //if (GUIManager.Instance.GetUIView(UIConfig.HeroTowerPanel))
                //{
                //    GUIManager.Instance.RemoveUIView(UIConfig.HeroTowerPanel);
                //}
                //else
                //{
                //    GUIManager.Instance.AddUIView(UIConfig.HeroTowerPanel);
                //}
                if (GUIManager.Instance.GetUIView(UIConfig.WarCollegePanel))
                    GUIManager.Instance.RemoveUIView(UIConfig.WarCollegePanel);
                GUIManager.Instance.AddUIView(UIConfig.WarCollegePanel);
                break;
            case "_yishiting":
                if (GUIManager.Instance.GetUIView(UIConfig.KnightPanel))
                    GUIManager.Instance.RemoveUIView(UIConfig.KnightPanel);
                GUIManager.Instance.AddUIView(UIConfig.KnightPanel);
                break;
            case "_shilianta":
                if (RoleInfo.title < XMLManager.baseInfo.GetBaseInfo().IntoTryTowerOfCityLevel)
                {
                    DialogBoxControl dbc = GUIManager.Instance.GetUIView(UIConfig.DialogBoxPanel).GetComponent<DialogBoxControl>();
                    dbc.ShowButton(true, 1);
                    dbc.SetDialogBoxContent(Global.Text.GetText("IntoTryTowerOfCityLevel") + "[ffa800]" + " " + XMLManager.baseInfo.GetBaseInfo().IntoTryTowerOfCityLevel + " " + "[-]" + Global.Text.GetText("IntoTryTowerOfCityLevel1"));
                }
                else
                {
                    if (GUIManager.Instance.GetUIView(UIConfig.TryOfTowerInfo))
                    {
                        GUIManager.Instance.RemoveUIView(UIConfig.TryOfTowerInfo);
                    }
                    else
                    {
                        GUIManager.Instance.AddUIView(UIConfig.TryOfTowerInfo);
                    }
                }
                break;
        }

    }

}
