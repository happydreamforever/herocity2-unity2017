using UnityEngine;
using System.Collections;
using System;
public abstract class IDynamicPageDataControl{

    private UIDynamicLoadPage mPage;
    //public Action<int> reqData;
    private bool inReq = false;
    public void Init(UIDynamicLoadPage dynamicPage)
    {
        this.mPage = dynamicPage;
        this.mPage.reqPageData += new System.Action(StartReq);
    }

    protected virtual void StartReq()//(int startIndex)
    {
        if (inReq == false)
        {
            int nextIndex = mPage.ReqItemIndex;
            if (nextIndex != -1)
            {
                ReqData(nextIndex);
                inReq = true;
            }
        }
    }

    public virtual Transform HandleAndNext()
    {
        int nextIndex = mPage.ReqItemIndex;
        if (nextIndex != -1)
            ReqData(nextIndex);
        else
            inReq = false;
        return mPage.ItemNeedInit;
    }

    protected abstract void ReqData(int nextIndex);
}
