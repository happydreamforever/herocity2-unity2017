using UnityEngine;
using System.Collections;

public class AttackNpcInfo
{
    private string id;
    private string name;
    private int level;
    private int camp;
    private int force;
    private string resource;
    private float walkSpeed;
    private float runSpeed;
    private int patrolMode;
    private float patrolRange;
    private int chaseType;
    private float chaseProbability;
    private int aITemplate;
    private string script;
    private float pickChangeTime;
    private float destroyTime1;
    private float destroyTime2;
    private float chaseRange;
    private int warnType;
    private float warnTime;
    private float sphereRadius;
    private float cylinderRadius;
    private float cylinderLowerHeight;
    private float cylinderUpperHeight;
    private float sectorHalfAngle;
    private float springRange;
    private string skillPackID;
    private string fightID;
    private int cantBeAttack;
    private int cantBeKilled;
    private int cantUseSkill;
    private float collideRadius;
    private string worldDropID;
    private string dropID;
    private float exp;
    private string chatTypeID;

    private string call;
    private int cantShowHeadInfo;
    private string scale;
    private int cantMove;
    private int motionNoRotate;
    private int cantShowTips;
    private int canBroken;
    private string brokenPack;
    private float refreshTime;
    private int callHelpType;
    private float callHelpRange;
    private int cantBeLtd;
    private string bornBuff;
    private int beatBackType;
    private float visualRange;
    private int defenseType;
    private int showHeadUI;
    private int cantAttack;
    private int activeEscapPos;
    private int nPCCanSelect;
    private int collideType;
    private float suicideTime;
    private float lifeTime;
    private string weaponName;
    private string weaponMode;
    private string petItemID;
    private string aIParaNo;
    private string moveSite;
    private string peaceAction;

    public string getId()
    {
        return id;
    }
    public void setId(string id)
    {
        this.id = id;
    }
    public string getName()
    {
        return name;
    }
    public void setName(string name)
    {
        this.name = name;
    }
    public int getLevel()
    {
        return level;
    }
    public void setLevel(int level)
    {
        this.level = level;
    }
    public int getCamp()
    {
        return camp;
    }
    public void setCamp(int camp)
    {
        this.camp = camp;
    }
    public int getForce()
    {
        return force;
    }
    public void setForce(int force)
    {
        this.force = force;
    }
    public string getResource()
    {
        return resource;
    }
    public void setResource(string resource)
    {
        this.resource = resource;
    }
    public float getWalkSpeed()
    {
        return walkSpeed;
    }
    public void setWalkSpeed(float walkSpeed)
    {
        this.walkSpeed = walkSpeed;
    }
    public float getRunSpeed()
    {
        return runSpeed;
    }
    public void setRunSpeed(float runSpeed)
    {
        this.runSpeed = runSpeed;
    }
    public int getPatrolMode()
    {
        return patrolMode;
    }
    public void setPatrolMode(int patrolMode)
    {
        this.patrolMode = patrolMode;
    }
    public float getPatrolRange()
    {
        return patrolRange;
    }
    public void setPatrolRange(float patrolRange)
    {
        this.patrolRange = patrolRange;
    }
    public int getChaseType()
    {
        return chaseType;
    }
    public void setChaseType(int chaseType)
    {
        this.chaseType = chaseType;
    }
    public float getChaseProbability()
    {
        return chaseProbability;
    }
    public void setChaseProbability(float chaseProbability)
    {
        this.chaseProbability = chaseProbability;
    }
    public int getAITemplate()
    {
        return aITemplate;
    }
    public void setAITemplate(int template)
    {
        aITemplate = template;
    }
    public string getScript()
    {
        return script;
    }
    public void setScript(string script)
    {
        this.script = script;
    }
    public float getPickChangeTime()
    {
        return pickChangeTime;
    }
    public void setPickChangeTime(float pickChangeTime)
    {
        this.pickChangeTime = pickChangeTime;
    }
    public float getDestroyTime1()
    {
        return destroyTime1;
    }
    public void setDestroyTime1(float destroyTime1)
    {
        this.destroyTime1 = destroyTime1;
    }
    public float getDestroyTime2()
    {
        return destroyTime2;
    }
    public void setDestroyTime2(float destroyTime2)
    {
        this.destroyTime2 = destroyTime2;
    }
    public float getChaseRange()
    {
        return chaseRange;
    }
    public void setChaseRange(float chaseRange)
    {
        this.chaseRange = chaseRange;
    }
    public int getWarnType()
    {
        return warnType;
    }
    public void setWarnType(int warnType)
    {
        this.warnType = warnType;
    }
    public float getWarnTime()
    {
        return warnTime;
    }
    public void setWarnTime(float warnTime)
    {
        this.warnTime = warnTime;
    }
    public float getSphereRadius()
    {
        return sphereRadius;
    }
    public void setSphereRadius(float sphereRadius)
    {
        this.sphereRadius = sphereRadius;
    }
    public float getCylinderRadius()
    {
        return cylinderRadius;
    }
    public void setCylinderRadius(float cylinderRadius)
    {
        this.cylinderRadius = cylinderRadius;
    }
    public float getCylinderLowerHeight()
    {
        return cylinderLowerHeight;
    }
    public void setCylinderLowerHeight(float cylinderLowerHeight)
    {
        this.cylinderLowerHeight = cylinderLowerHeight;
    }
    public float getCylinderUpperHeight()
    {
        return cylinderUpperHeight;
    }
    public void setCylinderUpperHeight(float cylinderUpperHeight)
    {
        this.cylinderUpperHeight = cylinderUpperHeight;
    }
    public float getSectorHalfAngle()
    {
        return sectorHalfAngle;
    }
    public void setSectorHalfAngle(float sectorHalfAngle)
    {
        this.sectorHalfAngle = sectorHalfAngle;
    }
    public float getSpringRange()
    {
        return springRange;
    }
    public void setSpringRange(float springRange)
    {
        this.springRange = springRange;
    }
    public string getSkillPackID()
    {
        return skillPackID;
    }
    public void setSkillPackID(string skillPackID)
    {
        this.skillPackID = skillPackID;
    }
    public string getFightID()
    {
        return fightID;
    }
    public void setFightID(string fightID)
    {
        this.fightID = fightID;
    }
    public int getCantBeAttack()
    {
        return cantBeAttack;
    }
    public void setCantBeAttack(int cantBeAttack)
    {
        this.cantBeAttack = cantBeAttack;
    }
    public int getCantBeKilled()
    {
        return cantBeKilled;
    }
    public void setCantBeKilled(int cantBeKilled)
    {
        this.cantBeKilled = cantBeKilled;
    }
    public int getCantUseSkill()
    {
        return cantUseSkill;
    }
    public void setCantUseSkill(int cantUseSkill)
    {
        this.cantUseSkill = cantUseSkill;
    }
    public float getCollideRadius()
    {
        return collideRadius;
    }
    public void setCollideRadius(float collideRadius)
    {
        this.collideRadius = collideRadius;
    }
    public string getWorldDropID()
    {
        return worldDropID;
    }
    public void setWorldDropID(string worldDropID)
    {
        this.worldDropID = worldDropID;
    }
    public string getDropID()
    {
        return dropID;
    }
    public void setDropID(string dropID)
    {
        this.dropID = dropID;
    }
    public float getExp()
    {
        return exp;
    }
    public void setExp(float exp)
    {
        this.exp = exp;
    }
    public string getChatTypeID()
    {
        return chatTypeID;
    }
    public void setChatTypeID(string chatTypeID)
    {
        this.chatTypeID = chatTypeID;
    }

    public string getCall()
    {
        return call;
    }
    public void setCall(string call)
    {
        this.call = call;
    }
    public int getCantShowHeadInfo()
    {
        return cantShowHeadInfo;
    }
    public void setCantShowHeadInfo(int cantShowHeadInfo)
    {
        this.cantShowHeadInfo = cantShowHeadInfo;
    }
    public string getScale()
    {
        return scale;
    }
    public void setScale(string scale)
    {
        this.scale = scale;
    }
    public int getCantMove()
    {
        return cantMove;
    }
    public void setCantMove(int cantMove)
    {
        this.cantMove = cantMove;
    }
    public int getMotionNoRotate()
    {
        return motionNoRotate;
    }
    public void setMotionNoRotate(int motionNoRotate)
    {
        this.motionNoRotate = motionNoRotate;
    }
    public int getCantShowTips()
    {
        return cantShowTips;
    }
    public void setCantShowTips(int cantShowTips)
    {
        this.cantShowTips = cantShowTips;
    }
    public int getCanBroken()
    {
        return canBroken;
    }
    public void setCanBroken(int canBroken)
    {
        this.canBroken = canBroken;
    }
    public string getBrokenPack()
    {
        return brokenPack;
    }
    public void setBrokenPack(string brokenPack)
    {
        this.brokenPack = brokenPack;
    }
    public float getRefreshTime()
    {
        return refreshTime;
    }
    public void setRefreshTime(float refreshTime)
    {
        this.refreshTime = refreshTime;
    }
    public int getCallHelpType()
    {
        return callHelpType;
    }
    public void setCallHelpType(int callHelpType)
    {
        this.callHelpType = callHelpType;
    }
    public float getCallHelpRange()
    {
        return callHelpRange;
    }
    public void setCallHelpRange(float callHelpRange)
    {
        this.callHelpRange = callHelpRange;
    }
    public int getCantBeLtd()
    {
        return cantBeLtd;
    }
    public void setCantBeLtd(int cantBeLtd)
    {
        this.cantBeLtd = cantBeLtd;
    }
    public string getBornBuff()
    {
        return bornBuff;
    }
    public void setBornBuff(string bornBuff)
    {
        this.bornBuff = bornBuff;
    }
    public int getBeatBackType()
    {
        return beatBackType;
    }
    public void setBeatBackType(int beatBackType)
    {
        this.beatBackType = beatBackType;
    }
    public float getVisualRange()
    {
        return visualRange;
    }
    public void setVisualRange(float visualRange)
    {
        this.visualRange = visualRange;
    }
    public int getDefenseType()
    {
        return defenseType;
    }
    public void setDefenseType(int defenseType)
    {
        this.defenseType = defenseType;
    }
    public int getShowHeadUI()
    {
        return showHeadUI;
    }
    public void setShowHeadUI(int showHeadUI)
    {
        this.showHeadUI = showHeadUI;
    }
    public int getCantAttack()
    {
        return cantAttack;
    }
    public void setCantAttack(int cantAttack)
    {
        this.cantAttack = cantAttack;
    }
    public int getActiveEscapPos()
    {
        return activeEscapPos;
    }
    public void setActiveEscapPos(int activeEscapPos)
    {
        this.activeEscapPos = activeEscapPos;
    }
    public int getNPCCanSelect()
    {
        return nPCCanSelect;
    }
    public void setNPCCanSelect(int canSelect)
    {
        nPCCanSelect = canSelect;
    }
    public int getCollideType()
    {
        return collideType;
    }
    public void setCollideType(int collideType)
    {
        this.collideType = collideType;
    }
    public float getSuicideTime()
    {
        return suicideTime;
    }
    public void setSuicideTime(float suicideTime)
    {
        this.suicideTime = suicideTime;
    }
    public float getLifeTime()
    {
        return lifeTime;
    }
    public void setLifeTime(float lifeTime)
    {
        this.lifeTime = lifeTime;
    }
    public string getWeaponName()
    {
        return weaponName;
    }
    public void setWeaponName(string weaponName)
    {
        this.weaponName = weaponName;
    }
    public string getWeaponMode()
    {
        return weaponMode;
    }
    public void setWeaponMode(string weaponMode)
    {
        this.weaponMode = weaponMode;
    }
    public string getPetItemID()
    {
        return petItemID;
    }
    public void setPetItemID(string petItemID)
    {
        this.petItemID = petItemID;
    }
    public string getAIParaNo()
    {
        return aIParaNo;
    }
    public void setAIParaNo(string paraNo)
    {
        aIParaNo = paraNo;
    }
    public string getMoveSite()
    {
        return moveSite;
    }
    public void setMoveSite(string moveSite)
    {
        this.moveSite = moveSite;
    }
    public string getPeaceAction()
    {
        return peaceAction;
    }
    public void setPeaceAction(string peaceAction)
    {
        this.peaceAction = peaceAction;
    }
}
