using UnityEngine;
using System.Collections;
using System.IO;

public class UnityTool
{

    public static void CreateFold(string path)
    {
        if (!Directory.Exists(path))
            Directory.CreateDirectory(path);
    }

    public static void DeleteFile(string path, string name, string suffix)
    {
        string[] existingAssetbundles = Directory.GetFiles(path);
            foreach (string bundle in existingAssetbundles)
            {
                if (bundle.EndsWith(suffix) && bundle.Contains(path + name))
                    File.Delete(bundle);
            }
    }
}
