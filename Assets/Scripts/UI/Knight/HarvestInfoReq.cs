using UnityEngine;
using System.Collections;

public class HarvestInfoReq : MessageBody
{
    /**
	 * 0--正常收取 1--强制收取
	 */
	private byte flag;

    public override void setSequnce(ProtocolSequence ps)
    {
		ps.add("flag");
	}
	/**
	 * 0--正常收取 1--强制收取
	 */
	public byte getFlag() {
		return flag;
	}

	public void setFlag(byte flag) {
		this.flag = flag;
	}
}
