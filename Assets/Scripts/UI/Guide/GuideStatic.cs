using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GuideStatic{
    public const string GUIDE_COMPLETE = "1";
    public static string GuideNo = "";        //引导号
    private static int maxGuide = 10;

    /// <summary>
    /// 如果新手引导完成后，则不需要加载改UI
    /// </summary>
    public static void CheckGuide()
    {
        //if (GuideStatic.GuideNo == GuideStatic.GUIDE_COMPLETE)
        //    GUISceneConfig.RemoveUIPanel(UIConfig.GuidePanel);
    }
    /// <summary>
    /// 根据引导ID和场景ID进行判断该场景是否要进行新手引导
    /// </summary>
    /// <returns></returns>
    public static bool IsGuide()
    {
        if (RoleInfo.title > maxGuide)
        {
            return false;   
        }
        if (!GuideNo.Equals("") && GuideNo != GUIDE_COMPLETE)
        {
            string sceneName;
            List<GuideInfo> list = XMLManager.Guide.GetGuideInfo(GuideNo, out sceneName);
            if (list == null || sceneName.Equals("") || !MatchesScene(sceneName))
            {
                return false;
            }
            return true;
        }
        return false;
    }
    private static bool MatchesScene(string scenes)
    {
        if (string.IsNullOrEmpty(scenes)) return false;
        foreach (string scene in scenes.Split(':'))
            if (scene == Application.loadedLevelName) return true;
        return false;
    }
    /// <summary>
    /// 开始引导
    /// </summary>
    public static void StartGuide()
    {
        FightLevelModel levelModel = ModelManager.GetModel<FightLevelModel>();
        if (levelModel.CurrLocationLevel == 181002)
        {
            if (PVEProcessFacade.NowProgress >= 100)
            {
                XMLManager.AreaMap.GetAreaMapInfo(170001).Previous = 0;
            }  
        }
        
        if (GUIManager.Instance.GetUIView(UIConfig.GuidePanel) == null)   //是否能够找到新手引导面板
            return;
        if (!GuideNo.Equals("") && GuideNo != GUIDE_COMPLETE && RoleInfo.title <= maxGuide)    //如果满足新手引导的条件
        {
            string sceneName;

            //if (GuideNo == "100006")
            //{
            //    FightLevelModel levelModel = ModelManager.GetModel<FightLevelModel>();
            //    if (levelModel.CurrLocationLevel == 181002)
            //    {
            //        XMLManager.AreaMap.GetAreaMapInfo(170001).Previous = 0;
            //    }
            //    //Debug.Log(levelModel.CurrLocationLevel + "当前所在的关卡...");
            //}
            Debug.Log(GuideNo+"_+____________=++++++++++++++++++++++=___________+");
            List<GuideInfo> list = XMLManager.Guide.GetGuideInfo(GuideNo, out sceneName);      //根据引导号找到所有的引导信息。
            if (list == null || sceneName.Equals(""))   //如果找不到，则表示引导完成，并退出引导
            {
                GuideNo = GUIDE_COMPLETE;
                return;
            }
            // A new guide must not inherit another guide's in-memory substep.
            GUIManager.Instance.GetUIView(UIConfig.GuidePanel).GetComponent<GuideControl>().GuideIndex = 0;
            //读取本地保存的引导小进度
            if (PlayerPrefs.GetString("GuideNo" + RoleInfo.roleId).Equals(GuideNo) && PlayerPrefs.GetString("ServiceInfoip").Equals(ServiceInfo.ip))
            {
                int minStep = PlayerPrefs.GetInt("GuideMinStep" + RoleInfo.roleId);
                if (minStep >= 0 && minStep < list.Count)
                    //Debug.Log(minStep + "wowowowowo");
                    GUIManager.Instance.GetUIView(UIConfig.GuidePanel).GetComponent<GuideControl>().GuideIndex = minStep;

                Debug.Log("GuideNo " + PlayerPrefs.GetString("GuideNo" + RoleInfo.roleId));
            }
            //end
            //if (sceneName == GUISceneConfig.CURRENT_SCENE)
            if (MatchesScene(sceneName))
                GUIManager.Instance.GetUIView(UIConfig.GuidePanel).GetComponent<GuideControl>().SetGuideData(list, GuideNo);
        }
    }
}
