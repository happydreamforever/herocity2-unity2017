using UnityEngine;
using System.Collections;

public class NewFishGuideResp : MessageBody
{
    private int step;//第几步
    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("step");
    }

    public int getStep()
    {
        return this.step;
    }

    public void setStep(int step)
    {
        this.step = step;
    }
}
