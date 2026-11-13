using System.Security.Cryptography;
using System .Text;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Text.RegularExpressions;
using System.Collections;



public class StrUtil
{

    public static string GetMd5PathStr(string name)
    {
        byte[] bytes = System.Text.Encoding.UTF8.GetBytes(name);
        MD5 md5 = MD5.Create();
        byte[] mdss = md5.ComputeHash(bytes);
        byte[] mds = md5.ComputeHash(mdss);
        string md5Str = "";
        for (int i = 0; i < mds.Length; i++)
        {
            md5Str = md5Str + mds[i].ToString("X");
        }

        return md5Str;
    }
	
	public static string getMa5PassStr(string str)
	{
		byte [] b = Encoding.Default.GetBytes(str);
		MD5 md5 = new MD5CryptoServiceProvider();
		byte [] c = md5.ComputeHash(b);
		
		return System.BitConverter.ToString(c).Replace("-","");
	}

    public static List<Vector3> strToVector3(string moveList)
    {
        if (moveList != null && moveList.Length > 0)
        {
            List<Vector3> list = new List<Vector3>();
            string[] movePath = moveList.Split(',');

            for (int i = 0; i < movePath.Length - 2; i = i + 3)
            {
                Vector3 v = new Vector3(
                float.Parse(movePath.GetValue(i).ToString()),
                float.Parse(movePath.GetValue(i + 1).ToString()),
                float.Parse(movePath.GetValue(i + 2).ToString())
                );
                list.Add(v);
            }
            return list;
        }
        return null;
    }
	
    /// <summary>
    /// 须序格式化字符串
    /// </summary>
    /// <param name="format">字符串格式串，格式符号说明：{@参数索引:参数注释}，这个接口中参数索引无效</param>
    /// <param name="param">要传入格式串中的参数列表</param>
    /// <returns></returns>
    public static string FormatStringNoIndex(string format, params string[] param)
    {
        if (format == null || param == null || param.Length <= 0)
        {
            return format;
        }
        string[] formatArray = format.Split(new string[] { Global.RegExp_ReParamMark }, StringSplitOptions.None);
        string resultString = "";

        int formatArrayCount = formatArray.Length;
        int paramCount = param.Length;
        for (int i = 0; i < formatArrayCount; ++i)
        {
            resultString += formatArray[i];
            if (i < paramCount && i < formatArrayCount - 1)
            {
                resultString += param[i];
            }
            else
            {
                if (i < formatArrayCount - 1)
                {
                    resultString += "{@Error:param not enough}";
                }
            }
        }

        return resultString;
    }

    /// <summary>
    /// 按参数索引格式化字符串
    /// </summary>
    /// <param name="format">字符串格式串，格式符号说明：{@参数索引:参数注释}</param>
    /// <param name="args">替代的参数列表, 可以用string[]，也可以用:str1,str2,str3 ....</param>
    /// <returns></returns>
	public static string FormatStringByIndex(string format, params string[] args)
	{
        if (args == null || args == null || args.Length <= 0)
		{
			return format;
		}
    
        MatchCollection replaceArray = Regex.Matches(format, Global.RegExp_ReParamMark);

        List<string> param = new List<string>(args);
		int replaceArrayCount = replaceArray.Count;
        int paramCount = param.Count;

		for (int i = 0; i < replaceArrayCount; ++i)
		{
            string replaceStr = replaceArray[i].Value;
            MatchCollection numArray = Regex.Matches(replaceStr, Global.RegExp_ReNumberMark);
			if (numArray.Count >= 1)
			{
                int index;
                int.TryParse(numArray[0].Value, out index);
				if (index < paramCount)
				{
                    format = format.Replace(replaceStr, param[index]);
				}
				else
				{
                    format = format.Replace(replaceStr, "{@Error:param not enough}");
				}
			}
			else
			{
                format = format.Replace(replaceStr, "{@Error:param index error}");
			}
		}

        return format;
	}

    public static string TranslateInfomation(string content)
    {
        List<string> param = new List<string>(content.Split(new char[] { ',' }));
        if (param.Count == 0) return content;
        int infoNo = int.Parse(param[0]);
        param.RemoveAt(0);

        string translate = XMLManager.Information.GetInfomationTranslate(infoNo);
        
        for (int i = 0; i < param.Count; i++)
        {
            //translate标识字符串中的某个字符为1时，表示相应位置的参数需要翻译为特定文本
            if (translate.IndexOf("1") == i)
            {
                //进行转换
            }
        }

        string format = XMLManager.Information.GetInfomationFormat(infoNo);

        return FormatStringByIndex(format, param.ToArray());
    }

    public static bool ReciveCommandLine(string[] args)
    {
        MatchCollection replaceArray = Regex.Matches(string.Join(";", args), Global.RexExp_Validate);
        if (null != replaceArray && replaceArray.Count > 0)
        {
            string[] param = replaceArray[0].Value.Split(';');
            if (param.Length < 5) 
                return false;

            int nStartupType = int.Parse(param[1]);
            if (3 == nStartupType) //启动类型，串登录用3
            {
                ServiceInfo.account = param[2]; //登录账号，对应于发送验证消息时的账号
                ServiceInfo.validate = param[3]; //登录串
                return true;
            }
        }
        return false;
    }
}
