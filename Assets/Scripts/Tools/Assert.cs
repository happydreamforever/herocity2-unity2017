using System;

public static class Assert
{
    public static void AssertTrue(bool exp)
    {
        if (!exp)
        {
            throw new Exception("Asset Failed");
        }
    }

    public static void AssertTrue(bool exp, string msg)
    {
        if (!exp)
        {
            throw new Exception("Asset Failed: " + msg);
        }
    }
}

