using UnityEngine;
using System.Collections;
using System.IO;

public class StorageFoWData
{
    public static string saveFileName = "Fog";

    private static bool ByteArrayEquals(byte[] strA, byte[] strB)
    {
        int length = strA.Length;
        if (length != strB.Length)
            return false;
        for (int i = 0; i < length; i++)
        {
            if (strA[i] != strB[i])
                return false;
        }
        return true;
    }

    public static string PersistentDataPath
    {
        get
        {
            return Application.persistentDataPath;
        }
    }

    public static string TemporaryCachePath
    {
        get
        {
            return Application.temporaryCachePath;
        }
    }

    public static byte[] Read(string fileName)
    {
        if (!PlayerPrefs.HasKey(fileName))
            return null;
        //Debug.Log("Read fog data now");
        return System.Convert.FromBase64String(PlayerPrefs.GetString(fileName));//System.Text.Encoding.Default.GetBytes(PlayerPrefs.GetString(fileName));

        //fileName = fileName + ".dat";
        //if (!File.Exists(System.IO.Path.Combine(PersistentDataPath, fileName)))
        //    return null;
        //return File.ReadAllBytes(System.IO.Path.Combine(PersistentDataPath, fileName));
    }

    public static void Write(string fileName, byte[] data)
    {
        //Debug.Log("Write fog data now");
        string dataString = System.Convert.ToBase64String(data);//System.Text.Encoding.Default.GetString(data);
        //Debug.Log("dataString = " + dataString);
        PlayerPrefs.SetString(fileName, dataString);

        //fileName = fileName + ".dat";
        //using (FileStream stream = File.Create(System.IO.Path.Combine(PersistentDataPath, fileName)))
        //{
        //    stream.Write(data, 0, data.Length);
        //}
    }
}
