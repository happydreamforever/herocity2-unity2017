using System;
using System.Collections.Generic;
using System.IO;

public static class TextParser
{
    public static Dictionary<string, string> ParseUrl(string text)
    {
        Dictionary<string, string> dictionary = new Dictionary<string, string>();
        StringReader reader = new StringReader(text);
        while (true)
        {
            string str;
            do
            {
                str = reader.ReadLine();
                if (str == null)
                {
                    return dictionary;
                }
            }
            while (((str == string.Empty) || str.StartsWith("//")) || str.StartsWith("#"));
            char[] separator = new char[] { '&' };
            foreach (string str2 in str.Split(separator))
            {
                int index = str2.IndexOf('=');
                if (index > 0)
                {
                    string str3 = str2.Substring(0, index);
                    string str4 = str2.Substring(index + 1);
                    dictionary[str3] = str4;
                }
            }
        }
    }
}

