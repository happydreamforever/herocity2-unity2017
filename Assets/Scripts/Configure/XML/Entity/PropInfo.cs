using UnityEngine;
using System.Collections;
/// <summary>
/// 道具类
/// </summary>
public class PropInfo
{
    private string id;
    private string name;
    private string photo;//图标
    private int wealthPack;
    private int funcPack;
    private string script;
    private int itemType;
    private int colorLevel;
    private int level;
    private int bindType;
    private int cantDelete;
    private int cantDepot;
    private int cantExchange;
    private int cantSell;
    private int task;
    private int deleteOff;
    private int deleteOut;
    private int amount;
    private int maxAmount;
    private int useNumber;
    private int disappear;
    private float sellPrice1;
    private float buyPrice1;
    private int textureType;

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
    public string getPhoto()
    {
        return photo;
    }
    public void setPhoto(string photo)
    {
        this.photo = photo;
    }
    public int getWealthPack()
    {
        return wealthPack;
    }
    public void setWealthPack(int wealthPack)
    {
        this.wealthPack = wealthPack;
    }
    public int getFuncPack()
    {
        return funcPack;
    }
    public void setFuncPack(int funcPack)
    {
        this.funcPack = funcPack;
    }
    public string getScript()
    {
        return script;
    }
    public void setScript(string script)
    {
        this.script = script;
    }
    public int getItemType()
    {
        return itemType;
    }
    public void setItemType(int itemType)
    {
        this.itemType = itemType;
    }
    public int getColorLevel()
    {
        return colorLevel;
    }
    public void setColorLevel(int colorLevel)
    {
        this.colorLevel = colorLevel;
    }
    public int getLevel()
    {
        return level;
    }
    public void setLevel(int level)
    {
        this.level = level;
    }
    public int getBindType()
    {
        return bindType;
    }
    public void setBindType(int bindType)
    {
        this.bindType = bindType;
    }
    public int getCantDelete()
    {
        return cantDelete;
    }
    public void setCantDelete(int cantDelete)
    {
        this.cantDelete = cantDelete;
    }
    public int getCantDepot()
    {
        return cantDepot;
    }
    public void setCantDepot(int cantDepot)
    {
        this.cantDepot = cantDepot;
    }
    public int getCantExchange()
    {
        return cantExchange;
    }
    public void setCantExchange(int cantExchange)
    {
        this.cantExchange = cantExchange;
    }
    public int getCantSell()
    {
        return cantSell;
    }
    public void setCantSell(int cantSell)
    {
        this.cantSell = cantSell;
    }
    public int getTask()
    {
        return task;
    }
    public void setTask(int task)
    {
        this.task = task;
    }
    public int getDeleteOff()
    {
        return deleteOff;
    }
    public void setDeleteOff(int deleteOff)
    {
        this.deleteOff = deleteOff;
    }
    public int getDeleteOut()
    {
        return deleteOut;
    }
    public void setDeleteOut(int deleteOut)
    {
        this.deleteOut = deleteOut;
    }
    public int getAmount()
    {
        return amount;
    }
    public void setAmount(int amount)
    {
        this.amount = amount;
    }
    public int getMaxAmount()
    {
        return maxAmount;
    }
    public void setMaxAmount(int maxAmount)
    {
        this.maxAmount = maxAmount;
    }
    public int getUseNumber()
    {
        return useNumber;
    }
    public void setUseNumber(int useNumber)
    {
        this.useNumber = useNumber;
    }
    public int getDisappear()
    {
        return disappear;
    }
    public void setDisappear(int disappear)
    {
        this.disappear = disappear;
    }
    public float getSellPrice1()
    {
        return sellPrice1;
    }
    public void setSellPrice1(float sellPrice1)
    {
        this.sellPrice1 = sellPrice1;
    }
    public float getBuyPrice1()
    {
        return buyPrice1;
    }
    public void setBuyPrice1(float buyPrice1)
    {
        this.buyPrice1 = buyPrice1;
    }
    public int getTextureType()
    {
        return textureType;
    }
    public void setTextureType(int textureType)
    {
        this.textureType = textureType;
    }
}
