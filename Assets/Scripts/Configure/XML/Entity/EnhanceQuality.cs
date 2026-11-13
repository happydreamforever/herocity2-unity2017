using UnityEngine;
using System.Collections;

public class EnhanceQuality
{
    private int quality;
    private float consumeFactor;

    public int Quality
    {
        set { quality = value; }
        get { return quality; }
    }

    public float ConsumeFactor
    {
        set { consumeFactor = value; }
        get { return consumeFactor; }
    }
}
