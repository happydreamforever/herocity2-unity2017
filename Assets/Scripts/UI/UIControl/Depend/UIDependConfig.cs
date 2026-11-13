using UnityEngine;
using System.Collections;

public class UIDependConfig{
    private string name;
    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    private string url;
    public string Url
    {
        get { return url; }
        set { url = "UI/Atlas/" + value; }
    }
}
