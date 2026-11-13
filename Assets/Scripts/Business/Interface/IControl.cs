using System;
using System.Collections;

public interface IControl
{
    void AskSystemTime();
    void GetServerConfig(Hashtable data);
    void GetServerTime(Hashtable data);
}

