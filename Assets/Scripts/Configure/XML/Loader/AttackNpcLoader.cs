using UnityEngine;
using System.Collections;
using System.Xml;
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Xml.XPath;

public class AttackNpcLoader : XMLBaseProcessor
{
    private static Dictionary<string, AttackNpcInfo> m_data;

    public override void Open()
    {
        m_data = new Dictionary<string, AttackNpcInfo>();
        XmlDocument xmlDoc = XMLManager.GetXMLContent("attack_npc");
        if (xmlDoc != null)
        {
            ReadXML(xmlDoc);
        }
    }

    public override void Close()
    {
        if (m_data != null && m_data.Count > 0)
        {
            m_data.Clear();
        }
        m_data = null;
    }

    private void ReadXML(XmlDocument xmlDoc)
    {
        XmlNode root = xmlDoc.SelectSingleNode("Object");
        XmlNodeList children = root.ChildNodes;
        foreach (XmlNode child in children)
        {
            XmlElement element = (XmlElement)child;

            string iD = element.GetAttribute("ID");
            string name = element.GetAttribute("Name");
            string level = element.GetAttribute("Level");
            string camp = element.GetAttribute("Camp");
            string force = element.GetAttribute("Force");
            string resource = element.GetAttribute("Resource");
            string walkSpeed = element.GetAttribute("WalkSpeed");
            string runSpeed = element.GetAttribute("RunSpeed");
            string patrolMode = element.GetAttribute("PatrolMode");
            string patrolRange = element.GetAttribute("PatrolRange");
            string chaseType = element.GetAttribute("ChaseType");
            string chaseProbability = element.GetAttribute("ChaseProbability");
            string aITemplate = element.GetAttribute("AITemplate");
            string script = element.GetAttribute("script");
            string pickChangeTime = element.GetAttribute("PickChangeTime");
            string destroyTime1 = element.GetAttribute("DestroyTime1");
            string destroyTime2 = element.GetAttribute("DestroyTime2");
            string chaseRange = element.GetAttribute("ChaseRange");
            string warnType = element.GetAttribute("WarnType");
            string warnTime = element.GetAttribute("WarnTime");
            string sphereRadius = element.GetAttribute("SphereRadius");
            string cylinderRadius = element.GetAttribute("CylinderRadius");
            string cylinderLowerHeight = element.GetAttribute("CylinderLowerHeight");
            string cylinderUpperHeight = element.GetAttribute("CylinderUpperHeight");
            string sectorHalfAngle = element.GetAttribute("SectorHalfAngle");
            string springRange = element.GetAttribute("SpringRange");
            string skillPackID = element.GetAttribute("SkillPackID");
            string fightID = element.GetAttribute("FightID");
            string cantBeAttack = element.GetAttribute("CantBeAttack");
            string cantBeKilled = element.GetAttribute("CantBeKilled");
            string cantUseSkill = element.GetAttribute("CantUseSkill");
            string collideRadius = element.GetAttribute("CollideRadius"); 
            string worldDropID = element.GetAttribute("WorldDropID");
            string dropID = element.GetAttribute("DropID");
            string exp = element.GetAttribute("Exp");
            string chatTypeID = element.GetAttribute("ChatTypeID");
            string call = element.GetAttribute("Call"); 
            string cantShowHeadInfo = element.GetAttribute("CantShowHeadInfo"); 
            string scale = element.GetAttribute("Scale"); 
            string cantMove = element.GetAttribute("CantMove"); 
            string motionNoRotate = element.GetAttribute("MotionNoRotate"); 
            string cantShowTips = element.GetAttribute("CantShowTips"); 
            string canBroken = element.GetAttribute("CanBroken");
            string brokenPack = element.GetAttribute("BrokenPack"); 
            string refreshTime = element.GetAttribute("RefreshTime"); 
            string callHelpType = element.GetAttribute("CallHelpType"); 
            string callHelpRange = element.GetAttribute("CallHelpRange"); 
            string cantBeLtd = element.GetAttribute("CantBeLtd"); 
            string bornBuff = element.GetAttribute("BornBuff"); 
            string beatBackType = element.GetAttribute("BeatBackType");
            string visualRange = element.GetAttribute("VisualRange"); 
            string defenseType = element.GetAttribute("DefenseType"); 
            string showHeadUI = element.GetAttribute("ShowHeadUI"); 
            string cantAttack = element.GetAttribute("CantAttack"); 
            string activeEscapPos = element.GetAttribute("ActiveEscapPos"); 
            string nPCCanSelect = element.GetAttribute("NPCCanSelect"); 
            string collideType = element.GetAttribute("CollideType"); 
            string suicideTime = element.GetAttribute("SuicideTime"); 
            string lifeTime = element.GetAttribute("LifeTime"); 
            string weaponName = element.GetAttribute("WeaponName"); 
            string weaponMode = element.GetAttribute("WeaponMode"); 
            string petItemID = element.GetAttribute("PetItemID"); 
            string aIParaNo = element.GetAttribute("AIParaNo"); 
            string moveSite = element.GetAttribute("MoveSite"); 
            string peaceAction = element.GetAttribute("PeaceAction");

            AttackNpcInfo info = new AttackNpcInfo();

            if (!string.IsNullOrEmpty(iD)) info.setId(iD);
            if (!string.IsNullOrEmpty(name)) info.setName(name);
            if (!string.IsNullOrEmpty(level)) info.setLevel(Convert.ToInt32(level));
            if (!string.IsNullOrEmpty(camp)) info.setCamp(Convert.ToInt32(camp));
            if (!string.IsNullOrEmpty(force)) info.setForce(Convert.ToInt32(force));
            if (!string.IsNullOrEmpty(resource)) info.setResource(resource);
            if (!string.IsNullOrEmpty(walkSpeed)) info.setWalkSpeed(Convert.ToSingle(walkSpeed));
            if (!string.IsNullOrEmpty(runSpeed)) info.setRunSpeed(Convert.ToSingle(runSpeed));
            if (!string.IsNullOrEmpty(patrolMode)) info.setPatrolMode(Convert.ToInt32(patrolMode));
            if (!string.IsNullOrEmpty(patrolRange)) info.setPatrolRange(Convert.ToSingle(patrolRange));
            if (!string.IsNullOrEmpty(chaseType)) info.setChaseType(Convert.ToInt32(chaseType));
            if (!string.IsNullOrEmpty(chaseProbability)) info.setChaseProbability(Convert.ToSingle(chaseProbability));
            if (!string.IsNullOrEmpty(aITemplate)) info.setAITemplate(Convert.ToInt32(aITemplate));
            if (!string.IsNullOrEmpty(script)) info.setScript(script);
            if (!string.IsNullOrEmpty(pickChangeTime)) info.setPickChangeTime(Convert.ToSingle(pickChangeTime));
            if (!string.IsNullOrEmpty(destroyTime1)) info.setDestroyTime1(Convert.ToSingle(destroyTime1));
            if (!string.IsNullOrEmpty(destroyTime2)) info.setDestroyTime2(Convert.ToSingle(destroyTime2));
            if (!string.IsNullOrEmpty(chaseRange)) info.setChaseRange(Convert.ToSingle(chaseRange));
            if (!string.IsNullOrEmpty(warnType)) info.setWarnType(Convert.ToInt32(warnType));
            if (!string.IsNullOrEmpty(warnTime)) info.setWarnTime(Convert.ToSingle(warnTime));
            if (!string.IsNullOrEmpty(sphereRadius)) info.setSphereRadius(Convert.ToSingle(sphereRadius));
            if (!string.IsNullOrEmpty(cylinderRadius)) info.setCylinderRadius(Convert.ToSingle(cylinderRadius));
            if (!string.IsNullOrEmpty(cylinderLowerHeight)) info.setCylinderLowerHeight(Convert.ToSingle(cylinderLowerHeight));
            if (!string.IsNullOrEmpty(cylinderUpperHeight)) info.setCylinderUpperHeight(Convert.ToSingle(cylinderUpperHeight));
            if (!string.IsNullOrEmpty(sectorHalfAngle)) info.setSectorHalfAngle(Convert.ToSingle(sectorHalfAngle));
            if (!string.IsNullOrEmpty(springRange)) info.setSpringRange(Convert.ToSingle(springRange));
            if (!string.IsNullOrEmpty(skillPackID)) info.setSkillPackID(skillPackID);
            if (!string.IsNullOrEmpty(fightID)) info.setFightID(fightID);
            if (!string.IsNullOrEmpty(cantBeAttack)) info.setCantBeAttack(Convert.ToInt32(cantBeAttack));
            if (!string.IsNullOrEmpty(cantBeKilled)) info.setCantBeKilled(Convert.ToInt32(cantBeKilled));
            if (!string.IsNullOrEmpty(cantUseSkill)) info.setCantUseSkill(Convert.ToInt32(cantUseSkill));
            if (!string.IsNullOrEmpty(collideRadius)) info.setCollideRadius(Convert.ToSingle(collideRadius));
            if (!string.IsNullOrEmpty(worldDropID)) info.setWorldDropID(worldDropID);
            if (!string.IsNullOrEmpty(dropID)) info.setDropID(dropID);
            if (!string.IsNullOrEmpty(exp)) info.setExp(Convert.ToSingle(exp));
            if (!string.IsNullOrEmpty(chatTypeID)) info.setChatTypeID(chatTypeID);
            if (!string.IsNullOrEmpty(call)) info.setCall(call);
            if (!string.IsNullOrEmpty(cantShowHeadInfo)) info.setCantShowHeadInfo(Convert.ToInt32(cantShowHeadInfo));
            if (!string.IsNullOrEmpty(scale)) info.setScale(scale);
            if (!string.IsNullOrEmpty(cantMove)) info.setCantMove(Convert.ToInt32(cantMove));
            if (!string.IsNullOrEmpty(motionNoRotate)) info.setMotionNoRotate(Convert.ToInt32(motionNoRotate));
            if (!string.IsNullOrEmpty(cantShowTips)) info.setCantShowTips(Convert.ToInt32(cantShowTips));
            if (!string.IsNullOrEmpty(canBroken)) info.setCanBroken(Convert.ToInt32(canBroken));
            if (!string.IsNullOrEmpty(brokenPack)) info.setBrokenPack(brokenPack);
            if (!string.IsNullOrEmpty(refreshTime)) info.setRefreshTime(Convert.ToSingle(refreshTime));
            if (!string.IsNullOrEmpty(callHelpType)) info.setCallHelpType(Convert.ToInt32(callHelpType));
            if (!string.IsNullOrEmpty(callHelpRange)) info.setCallHelpRange(Convert.ToSingle(callHelpRange));
            if (!string.IsNullOrEmpty(cantBeLtd)) info.setCantBeLtd(Convert.ToInt32(cantBeLtd));
            if (!string.IsNullOrEmpty(bornBuff)) info.setBornBuff(bornBuff);
            if (!string.IsNullOrEmpty(beatBackType)) info.setBeatBackType(Convert.ToInt32(beatBackType));
            if (!string.IsNullOrEmpty(visualRange)) info.setVisualRange(Convert.ToSingle(visualRange));
            if (!string.IsNullOrEmpty(defenseType)) info.setDefenseType(Convert.ToInt32(defenseType));
            if (!string.IsNullOrEmpty(showHeadUI)) info.setShowHeadUI(Convert.ToInt32(showHeadUI));
            if (!string.IsNullOrEmpty(cantAttack)) info.setCantAttack(Convert.ToInt32(cantAttack));
            if (!string.IsNullOrEmpty(activeEscapPos)) info.setActiveEscapPos(Convert.ToInt32(activeEscapPos));
            if (!string.IsNullOrEmpty(nPCCanSelect)) info.setNPCCanSelect(Convert.ToInt32(nPCCanSelect));
            if (!string.IsNullOrEmpty(collideType)) info.setCollideType(Convert.ToInt32(collideType));
            if (!string.IsNullOrEmpty(suicideTime)) info.setSuicideTime(Convert.ToSingle(suicideTime));
            if (!string.IsNullOrEmpty(lifeTime)) info.setLifeTime(Convert.ToSingle(lifeTime));
            if (!string.IsNullOrEmpty(weaponName)) info.setWeaponName(weaponName);
            if (!string.IsNullOrEmpty(weaponMode)) info.setWeaponMode(weaponMode);
            if (!string.IsNullOrEmpty(petItemID)) info.setPetItemID(petItemID);
            if (!string.IsNullOrEmpty(aIParaNo)) info.setAIParaNo(aIParaNo);
            if (!string.IsNullOrEmpty(moveSite)) info.setMoveSite(moveSite);
            if (!string.IsNullOrEmpty(peaceAction)) info.setPeaceAction(peaceAction);

            if(m_data.ContainsKey(info.getId())) m_data.Remove(info.getId());
            m_data.Add(info.getId(), info);
        }
    }

    public AttackNpcInfo GetNpcById(string id)
    {
        if (m_data.ContainsKey(id))
        {
            return m_data[id];
        }
        else
        {
            Debug.LogWarning("The key is not found,key=" + id);
            return null;
        }
    }
}
