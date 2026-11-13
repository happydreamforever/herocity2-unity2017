using System;
using System.Collections;

public interface ISysNoticeControl
{
    void DisplayErrorNotice(Hashtable arg);
    void DisplayNotice(Hashtable arg);
    void DisplayTipsNotice(Hashtable arg);
    string GetErrorMsg(int tipsId, ArrayList paramList);
    void ManualDisplayNotice(string tipsStr, SysNoticeControl.DisplayType displayType);
}

