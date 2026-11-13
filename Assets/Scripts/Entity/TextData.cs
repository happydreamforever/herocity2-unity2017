using System.Collections;
using System.Collections.Generic;

public class TextData
{

    Dictionary<string, object> m_data;

    public TextData()
    {
        m_data = new Dictionary<string, object>();
    }


	// textData : 语方包数据
	public void AddData(string textNo, object textData)
	{
		if (textData != null)
		{
            if (m_data.ContainsKey(textNo))
                m_data[textNo] = textData;
            else
                m_data.Add(textNo, textData);
		}
	}
	
	// 获取文本
	// textNo : 文本编号
	public string GetText(string textNo)
	{
		object text;
		if (m_data.TryGetValue(textNo, out text))
		{
			return text.ToString();
		}
		else
		{
			return textNo;
		}
	}
		
	// 获取文本键值对
	// textNo : 文本编号
	public object GetObject(string textNo ) 
	{
        object text;
		if(m_data.TryGetValue(textNo, out text))
        {
            return (string[])text;
        }
        return null;
	}
}
