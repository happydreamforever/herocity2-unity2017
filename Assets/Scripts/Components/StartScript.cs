using UnityEngine;
using System.Collections;

public class StartScript : MonoBehaviour {

    void Awake()
    {
        GameObject owner = transform.gameObject;
        MonoScriptManager.Init(owner);
    }
}
