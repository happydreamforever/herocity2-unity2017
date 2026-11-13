using UnityEngine;
using System.Collections;

public static class UnityTimer 
{
    public static void Start(MonoBehaviour obj,float seconds,Callback action)
    {
        obj.StartCoroutine(Delay(seconds, action));
    }

    private static IEnumerator Delay(float seconds, Callback action)
    {
        yield return new WaitForSeconds(seconds);
        action();
    }
}
