using UnityEngine;
using System.Collections;

public class DestoryThisTimed : MonoBehaviour
{
    public float desTimes = 3.0f;
    public float DesTimes
    {
        set
        {
            desTimes = value;
        }
        get
        {
            return desTimes;
        }
    }
    // Use this for initialization
    void Start()
    {
        Destroy(this.gameObject, DesTimes);
    }
}
