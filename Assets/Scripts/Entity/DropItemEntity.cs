using System;
using System.Collections;

public class DropItemEntity {

    private int dropItemNo;
    private int dropItemNum;

    public DropItemEntity()
    {

    }

    public DropItemEntity(int dropItemNo, int dropItemNum)
    {
        this.dropItemNo = dropItemNo;
        this.dropItemNum = dropItemNum;
    }

    public int DropItemNo
    {
        get { return dropItemNo; }
        set { dropItemNo = value; }
    }

    public int DropItemNum
    {
        get { return dropItemNum; }
        set { dropItemNum = value; }
    }
}
