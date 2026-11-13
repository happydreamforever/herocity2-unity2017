using System;

public class NetState
{
    public DateTime CloseTime = DateTime.MinValue;
    public int ConnState;
    public string ErrMsg = string.Empty;
    public bool InWaitingList;
    public int QueueSize;
    public bool Register_OK;
}

