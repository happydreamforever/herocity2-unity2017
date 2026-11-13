using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System;

public class BaseInfoLoader : XMLBaseProcessor
{

    private static BaseInfo baseInfo;

    public override void Open()
    {
        XmlDocument xmlDoc = XMLManager.GetXMLContent("Base");
        if (xmlDoc != null)
        {
            baseInfo = new BaseInfo();
            BaseInfo.AltarInfo la = new BaseInfo.AltarInfo();
            BaseInfo.AltarInfo ma = new BaseInfo.AltarInfo();
            BaseInfo.AltarInfo ha = new BaseInfo.AltarInfo();
            XmlNode root = xmlDoc.SelectSingleNode("Base");
            XmlNodeList list = root.ChildNodes;
            foreach (XmlNode node in list)
            {
                XmlElement element = node as XmlElement;

                string no = element.GetAttribute("No");
                string value = element.GetAttribute("Amount");//Convert.ToInt32(
                switch (no)
                {
                    case "1":
                        baseInfo.OriginGridNum = Convert.ToInt32(value);
                        break;
                    case "2":
                        baseInfo.MaxGridNum = Convert.ToInt32(value);
                        break;
                    case "3":
                        baseInfo.PerGridNum = Convert.ToInt32(value);
                        break;
                    case "4":
                        baseInfo.Consume1st = Convert.ToInt32(value);
                        break;
                    case "5":
                        baseInfo.ComsumeGrowRatio = Convert.ToInt32(value);
                        break;
                    case "6":
                        baseInfo.MaxConsume = Convert.ToInt32(value);
                        break;
                    case "21":
                        baseInfo.NormalHeroConsume = Convert.ToInt32(value);
                        break;
                    case "22":
                        baseInfo.HighHeroConsume = Convert.ToInt32(value);
                        break;
                    //case "38":
                    //    baseInfo.MaxMoveValue = Convert.ToInt32(value);
                    //    break;
                    case "39":
                        baseInfo.MaxAction = Convert.ToInt32(value);
                        break;
                    case "41":
                        baseInfo.ActionUse = Convert.ToInt32(value);
                        break;
                    case "43":
                        la.trainConsume = Convert.ToInt32(value);
                        break;
                    case "44":
                        ma.trainConsume = Convert.ToInt32(value);
                        break;
                    case "45":
                        ha.trainConsume = Convert.ToInt32(value);
                        break;
                    case "46":
                        la.quickConsume = Convert.ToInt32(value);
                        break;
                    case "47":
                        ma.quickConsume = Convert.ToInt32(value);
                        break;
                    case "48":
                        ha.quickConsume = Convert.ToInt32(value);
                        break;
                    case "49":
                        la.trainTime = Convert.ToInt32(value);
                        break;
                    case "50":
                        ma.trainTime = Convert.ToInt32(value);
                        break;
                    case "51":
                        ha.trainTime = Convert.ToInt32(value);
                        break;
                    case "52":
                        baseInfo.NormalInheritConsume = Convert.ToInt32(value);
                        break;
                    case "53":
                        baseInfo.PerfectInheritConsume = Convert.ToInt32(value);
                        break;
                    case "54":
                        baseInfo.AddSeatConsume = Convert.ToInt32(value);
                        break;
                    case "61":
                        baseInfo.SpecialRFTime0 = Convert.ToInt32(value);
                        break;
                    case "62":
                        baseInfo.SpecialRFTime1 = Convert.ToInt32(value);
                        break;
                    case "63":
                        baseInfo.BuyAction = Convert.ToInt32(value);
                        break;
                    case "64":
                        baseInfo.GetAction = Convert.ToInt32(value);
                        break;
                    case "65":
                        baseInfo.CanBuyFightCount = Convert.ToInt32(value);
                        baseInfo.CanBuyMoveCount = Convert.ToInt32(value);
                        baseInfo.ActionTime = Convert.ToInt32(value);
                        break;
                    case "58":
                        baseInfo.MineMaxHoldTime = Convert.ToInt32(value);
                        break;
                    case "67":
                        baseInfo.MineProtectTime = Convert.ToInt32(value);
                        break;
                    case "68":
                        baseInfo.MineMaxChance = Convert.ToInt32(value);
                        break;
                    case "69":
                        baseInfo.MineGiveupTime = Convert.ToInt32(value);
                        break;
                    case "70":
                        baseInfo.MineBugChancePrice = Convert.ToInt32(value);
                        break;
                    case "71":
                        baseInfo.mineLvLimit[0] = Convert.ToInt32(value);
                        baseInfo.MineLvLimit0 = Convert.ToInt32(value);
                        break;
                    case "72":
                        baseInfo.mineLvLimit[1] = Convert.ToInt32(value);
                        baseInfo.MineLvLimit1 = Convert.ToInt32(value);
                        break;
                    case "73":
                        baseInfo.mineLvLimit[2] = Convert.ToInt32(value);
                        baseInfo.MineLvLimit2 = Convert.ToInt32(value);
                        break;
                    case "74":
                        baseInfo.mineLvLimit[3] = Convert.ToInt32(value);
                        baseInfo.MineLvLimit3 = Convert.ToInt32(value);
                        break;
                    case "75":
                        baseInfo.mineLvLimit[4] = Convert.ToInt32(value);
                        baseInfo.MineLvLimit4 = Convert.ToInt32(value);
                        break;
                    case "82":
                        baseInfo.IntoTryTowerOfCityLevel = Convert.ToInt32(value);
                        break;
                    case "83":
                        baseInfo.IntoSportOfCityLevel = Convert.ToInt32(value);
                        break;
                    case "88":
                        baseInfo.ChallengeNum = Convert.ToInt32(value);
                        break;
                    case "90":
                        //体力值即将废弃
                        baseInfo.MoveComsumeAction = Convert.ToInt32(value);
                        baseInfo.ConsumeMove = Convert.ToInt32(value);
                        break;
                    case "91":
                        baseInfo.OnLineRewardIntervalTime = Convert.ToInt32(value);
                        break;
                    case "92":
                        baseInfo.OnlineRewardActionNum = Convert.ToInt32(value);
                        break;
                    case "93":
                        baseInfo.OnLineRewardTotalTime = Convert.ToInt32(value);
                        break;
                    case "96": //每点体力值消耗所需步长
                        baseInfo.MapPath_DotStride = Convert.ToInt32(value);
                        break;
                    case "97": //PVE英雄半径
                        baseInfo.MapPath_HeroRadius = Convert.ToInt32(value);
                        break;
                    case "98": //目标点半径
                        baseInfo.MapPath_TargetRadius = Convert.ToInt32(value);
                        break;
                    case "99": //PVE路径点半径
                        baseInfo.MapPath_DotRadius = Convert.ToInt32(value);
                        break;
                    case "100":
                        baseInfo.OnAngerValue = Convert.ToInt32(value);
                        break;
                    case "102":
                        baseInfo.OnAddArmNum = Convert.ToInt32(value);
                        break;
                    case "104":
                        baseInfo.ArmySetUpFlagIconName = value;
                        break;
                    case "109":
                        baseInfo.SportChallengeNum = Convert.ToInt32(value);
                        break;
                    case "111":
                        baseInfo.ConsumeFight = Convert.ToInt32(value);
                        break;
                    case "112":
                        baseInfo.MaxFightValue = Convert.ToInt32(value);
                        break;
                    case "113":
                        baseInfo.ResumeFight = Convert.ToInt32(value);
                        break;
                    case "114":
                        baseInfo.SpecialResumeFight = Convert.ToInt32(value);
                        break;
                    case "115":
                        baseInfo.BuyFightCostDiamond = Convert.ToInt32(value);
                        break;
                    case "116":
                        baseInfo.BuyFightGetNum = Convert.ToInt32(value);
                        break;
                    case "117":
                        baseInfo.ResumeMove = Convert.ToInt32(value);
                        break;
                    case "118":
                        baseInfo.BuyMoveCostDiamond = Convert.ToInt32(value);
                        break;
                    case "119":
                        baseInfo.BuyMoveGetNum = Convert.ToInt32(value);
                        break;
                    case "120":
                        baseInfo.MaxMoveValue = Convert.ToInt32(value);
                        Debug.Log("baseInfo.MaxMoveValue = " + baseInfo.MaxMoveValue + " -- " + value);
                        break;
                    case "121":
                        baseInfo.CityLevelOfGameOver = Convert.ToInt32(value);
                        break;
                    case "125":
                        baseInfo.BuyCostHarvest = Convert.ToInt32(value);
                        break;
                    case "127":
                        baseInfo.LowBattleMedalResume = Convert.ToInt32(value);
                        break;  
                    case "128":
                        baseInfo.MidBattleMedalResume = Convert.ToInt32(value);
                        break;
                    case "129":
                        baseInfo.HighBattleMedalResume = Convert.ToInt32(value);
                        break;
                    case "130":
                        baseInfo.OpenMagicTowerLevel = Convert.ToInt32(value);
                        break;
                    case "131":
                        string[] studyNumsAry = value.Split(';');
                        if(studyNumsAry != null && studyNumsAry.Length >= 5)
                        {
                            baseInfo.StudyMagicPropNum = Convert.ToInt32(studyNumsAry[0]);
                            baseInfo.StudyMagicGoldNum = Convert.ToInt32(studyNumsAry[1]);
                            baseInfo.StudyMagicRockNum = Convert.ToInt32(studyNumsAry[2]);
                            baseInfo.StudyMagicCrystalNum = Convert.ToInt32(studyNumsAry[3]);
                            baseInfo.StudyMagicWoodNum = Convert.ToInt32(studyNumsAry[4]);
                        }
                        break;
                    case "143":
                        baseInfo.ClearMonsterTime = Convert.ToInt32(value);
                        break;
                    case "137":
                        baseInfo.WinHonorNum = Convert.ToInt32(value);
                        break;
                    case "138":
                        baseInfo.FailHonorNum = Convert.ToInt32(value);
                        break;
                    case "145":
                        baseInfo.SiginNum = Convert.ToInt32(value);
                        break;
                    case "146":
                        baseInfo.FailSiginNum = Convert.ToInt32(value);
                        break;
                    case "148":
                        baseInfo.DaySiginTime = Convert.ToInt32(value);
                        break;
                    //case "132":
                    //    baseInfo.OpenPlayerLevel = Convert.ToInt32(value);
                    //    break;
                    default:
                        break;
                }

            }
            baseInfo.LowAltar = la;
            baseInfo.MidAltar = ma;
            baseInfo.HighAltar = ha;
        }
    }

    public override void Close()
    {
        if (baseInfo != null)
        {
            baseInfo = null;
        }
    }

    public BaseInfo GetBaseInfo()
    {
        if (baseInfo != null)
        {
            return baseInfo;
        }
        else
        {
            Debug.LogWarning("The object BaseInfo is not found");
            return null;
        }
    }
}
