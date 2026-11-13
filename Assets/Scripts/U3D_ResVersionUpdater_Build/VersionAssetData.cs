using UnityEngine;
using System.Collections;

public class VersionAssetData
{
    // Optional exact source filename for case-sensitive desktop filesystems.
    public string FileName;
    private string idField;
    private string pathField;
    private string md5Field;
    private string versionField;
    private int sizeField;

    public string ID
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    public string Path
    {
        get
        {
            return this.pathField;
        }
        set
        {
            this.pathField = value;
        }
    }

    public string Md5
    {
        get
        {
            return this.md5Field;
        }
        set
        {
            this.md5Field = value;
        }
    }

    public int Size
    {
        get
        {
            return this.sizeField;
        }
        set
        {
            this.sizeField = value;
        }
    }
}
