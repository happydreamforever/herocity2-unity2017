namespace Resource
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    /// <summary>
    /// 文件缓存列表
    /// @author : tianyt
    /// </summary>
    public static class FileList
    {
        private static Dictionary<string, FileInfo> name2info = new Dictionary<string, FileInfo>();
        private static Dictionary<string, FileInfo> pathname2info = new Dictionary<string, FileInfo>();

        public static FileInfo GetFileInfo(string name)
        {
            FileInfo info = null;
            if (pathname2info.TryGetValue(name, out info))
            {
                return info;
            }
            if (name2info.TryGetValue(name, out info))
            {
                return info;
            }
            return null;
        }

        public static void ParseFileList(string text)
        {
            StringReader reader = new StringReader(text);
            while (true)
            {
                string str = reader.ReadLine();
                if (string.IsNullOrEmpty(str))
                {
                    return;
                }
                char[] separator = new char[] { ',' };
                string[] strArray = str.Split(separator);
                string path = strArray[0];
                int num = (int) double.Parse(strArray[1]);
                int num2 = int.Parse(strArray[2]);
                FileInfo info2 = new FileInfo {
                    pathname = path,
                    version = num,
                    size = num2
                };
                FileInfo info = info2;
                pathname2info.Add(info.pathname, info);
                string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
                if (!name2info.ContainsKey(fileNameWithoutExtension))
                {
                    name2info.Add(fileNameWithoutExtension, info);
                }
            }
        }

        public class FileInfo
        {
            public string pathname;
            public int size;
            public int version;
        }
    }
}

