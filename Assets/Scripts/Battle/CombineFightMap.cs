using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CombineFightMap : MonoBehaviour
{

    // Use this for initialization
    void Awake()
    {
#if UNITY_IPHONE||UNITY_ANDROID
        StaticBatchingUtility.Combine(this.gameObject);
#endif
    }
}
