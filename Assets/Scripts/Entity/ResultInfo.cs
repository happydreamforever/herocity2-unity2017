using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ResultInfo
{

    public const int SUCCESS = 1;
    public const int SessionError = 6170257;

    Dictionary<int, string> errInfoMap = new Dictionary<int, string>();

    /// <summary>
    /// 添加错误信息
    /// </summary>
    /// <param name="code"></param>
    /// <param name="content"></param>
    public void addErrorInfo(int code, string content)
    {
        if (errInfoMap.ContainsKey(code))
        {
            errInfoMap.Remove(code);
        }
        errInfoMap.Add(code, content);
    }

    /// <summary>
    /// 获得错误内容
    /// </summary>
    /// <param name="code">服务端错误码</param>
    /// <returns>对应内容</returns>
    public string getErrorInfo(int code)
    {
        if (errInfoMap.ContainsKey(code))
        {
            return errInfoMap[code];
        }
        return "Undefined server error. Error code : " + code;
    }
}
