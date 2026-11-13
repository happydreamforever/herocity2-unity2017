using UnityEngine;
using System.Collections;

public  class MissionProgress {
    private int total;
    private int current;
    private bool finish;

    private MissionProgress()
    {
        total = 1;
        current = 0;
        finish = false;
    }
    public MissionProgress(int total)
    {
        this.total = total;
        this.current = 0;
        this.finish = false;
    }

    public MissionProgress(int total, int current)
    {
        this.total = total;
        this.current = current;
        if (current >= total)
        {
            this.current = total;
            this.finish = true;
        } else
            this.finish = false;
    }

    public void Improve(int degree)
    {
        if (this.current + degree > total)
            this.current = total;
        else
            this.current += degree;
        if (this.current == this.total)
            finish = true;
    }

    public void To(int toNum)
    {
        if (toNum > total)
            this.current = total;
        else
            this.current = toNum;
        if (this.current == this.total)
            finish = true;
    }

    public bool IsFinished
    {
        get
        {
            return this.finish;
        }
    }

    public override string ToString()
    {
        return this.current + "/" + this.total;
    }

}
