using UnityEngine;
using System.Collections;

public class ServerInfo
{
    int no;
    public int No
    {
        set
        {
            no = value;
        }
        get
        {
            return no;
        }
    }

    string name;
    public string Name
    {
        set
        {
            name = value;
        }
        get
        {
            return name;
        }
    }

    int state;
    public int State
    {
        set
        {
            state = value;
        }
        get
        {
            return state;
        }
    }

    string port;
    public string Port
    {
        set
        {
            port = value;
        }
        get
        {
            return port;
        }
    }

    int condition;
    public int Condition
    {
        set
        {
            condition = value;
        }
        get
        {
            return condition;
        }
    }

    string serverip;
    public string Serverip
    {
        set
        {
            serverip = value;
        }
        get
        {
            return serverip;
        }
    }

    string serverid;
    public string Serverid
    {
        set
        {
            serverid = value;
        }
        get
        {
            return serverid;
        }
    }

    string maintaintips;
    public string Maintaintips
    {
        set
        {
            maintaintips = value;
        }
        get
        {
            return maintaintips;
        }
    }

    string groupname;
    public string Groupname
    {
        set
        {
            groupname = value;
        }
        get
        {
            return groupname;
        }
    }
}
