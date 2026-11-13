using UnityEngine;
using System.Collections;
using System;

public class MinePageDataControl : IDynamicPageDataControl {

    private Action<int> reqData;
    public void Init(UIDynamicLoadPage dynamicPage, Action<int> reqData)
    {
        this.Init(dynamicPage);
        this.reqData = reqData;
    }
    protected override void ReqData(int nextIndex)
    {
        if (reqData != null)
            reqData(nextIndex);
    }
    public MinePage HandlePageAndReqNext()
    {
        return this.HandleAndNext().GetComponent<MinePage>();
    }
}
