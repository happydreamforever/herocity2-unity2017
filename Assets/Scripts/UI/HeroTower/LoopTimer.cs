using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public static class LoopTimer{

    private static  float interval = 0.5f;
    private static Dictionary<MonoBehaviour, Action> loopEvents;
    private static Dictionary<string, MonoBehaviour> identifiers = new Dictionary<string, MonoBehaviour>();
    private static Dictionary<MonoBehaviour, float> loopIntervals = new Dictionary<MonoBehaviour, float>();
    public static void Run(float interval, MonoBehaviour depend, Action action, bool oneObjectMulti = false, float incompleteInterval = 0, string identifier = null)
    {
        if (loopEvents == null)
            loopEvents = new Dictionary<MonoBehaviour, Action>();
        LoopTimerAttach attach = null;
        if (!oneObjectMulti)
        {
            // Components removed this frame are destroyed at the end of it.
            // Reuse only a registered timer, never one scheduled for removal.
            foreach (LoopTimerAttach candidate in depend.GetComponents<LoopTimerAttach>())
            {
                if (loopEvents.ContainsKey(candidate))
                {
                    attach = candidate;
                    break;
                }
            }
        }
        if (!attach)
            attach = depend.gameObject.AddComponent<LoopTimerAttach>();
        if (interval > 0 && !loopIntervals.ContainsKey(attach))
        {
            loopIntervals.Add(attach, interval);
        }
        if (!string.IsNullOrEmpty(identifier))
        {
            if (!identifiers.ContainsKey(identifier))
                identifiers.Add(identifier, attach);
            else
                Debugging.LogError("Existing LoopTimerAttach ID: " + identifier);
        }
        if (!loopEvents.ContainsKey(attach))
        {
            //12.24感觉MonoBehaviour 在enable后会自动继续之前已设置的coroutine，可能就不需要手动重设了，除非是在Disable中stopall coroutine
            //暂时没用到该特性，用到时再测试下吧
            attach.enableHandler += new Action<MonoBehaviour>(EnableHandler);
            attach.destroyHander += new Action<MonoBehaviour>(DestroyHandler);
            loopEvents.Add(attach, action);
            LoopTimer.interval = interval;
            attach.StartCoroutine(Running(action, incompleteInterval));//attach.StartCoroutine("Running",action); then when stop can use attach.StopCoroutine("Running"); but take run time
        }   
    }


    /// <summary>
    /// 停止正在运行的协同函数，并重新运行新的action
    /// </summary>
    /// <param name="interval"></param>
    /// <param name="attach"></param>
    /// <param name="action"></param>
    public static void ResetRun(float interval, LoopTimerAttach attach, Action action, float incompleteInterval = 0)
    {
        if (!loopEvents.ContainsKey(attach))
            return;
        attach.StopAllCoroutines();//attach.StopCoroutine("Running"); cost high to use with string function name when start the coroutine
        LoopTimer.interval = interval;
        attach.StartCoroutine(Running(action, incompleteInterval));
    }

    /// <summary>
    /// 停止正在运行的协同函数，并重新运行新的action
    /// </summary>
    /// <param name="interval"></param>
    /// <param name="attach"></param>
    /// <param name="action"></param>
    public static void ResetRun(float interval, string attachIdentifier, Action action, float incompleteInterval = 0)
    {
        if ((!identifiers.ContainsKey(attachIdentifier)) || (identifiers[attachIdentifier] == null))
            return;

        identifiers[attachIdentifier].StopAllCoroutines();//attach.StopCoroutine("Running"); cost high to use with string function name when start the coroutine
        LoopTimer.interval = interval;
        identifiers[attachIdentifier].StartCoroutine(Running(action, incompleteInterval));
    }

    /// <summary>
    /// 停止指定宿主上所有loopTime协同函数，不推荐使用，因为如果需要永久停止则只需移除宿主物体上指定LoopTimerAttach即可
    /// 使用该函数情形假定及后续：停止并重新开始协同--后续对取得的LoopTimerAttach组件分别调用Run来设置新的协同
    /// </summary>
    /// <param name="hostObject"></param>
    /// <returns></returns>
    public static LoopTimerAttach[] StopRun(GameObject hostObject)
    {
        LoopTimerAttach[] attaches = hostObject.GetComponents<LoopTimerAttach>();
        foreach (LoopTimerAttach attach in attaches)
        {
            attach.StopAllCoroutines();
        }
        return attaches;
    }

    // Permanently remove timers owned by a role session. GameInit survives
    // scene changes, so stopping its coroutines alone leaves stale callbacks.
    public static void RemoveAll(GameObject hostObject)
    {
        if (hostObject == null)
            return;
        LoopTimerAttach[] attaches = hostObject.GetComponents<LoopTimerAttach>();
        foreach (LoopTimerAttach attach in attaches)
        {
            attach.StopAllCoroutines();
            attach.enableHandler -= EnableHandler;
            attach.destroyHander -= DestroyHandler;
            DestroyHandler(attach);
            UnityEngine.Object.Destroy(attach);
        }
        Debug.Log("LoopTimer cleanup host=" + hostObject.name + " removed=" + attaches.Length);
    }

    //continue the corountine when re-enable the monobehaviour component
    static void EnableHandler(MonoBehaviour attach)
    {
        if (loopEvents.ContainsKey(attach))
        {
            attach.StartCoroutine(Running(loopEvents[attach]));
        }
    }

    static void DestroyHandler(MonoBehaviour attach)
    {
        if (loopEvents != null)
            loopEvents.Remove(attach);
        loopIntervals.Remove(attach);
        List<string> removedIdentifiers = new List<string>();
        foreach (KeyValuePair<string, MonoBehaviour> entry in identifiers)
        {
            if (object.ReferenceEquals(entry.Value, attach))
                removedIdentifiers.Add(entry.Key);
        }
        foreach (string identifier in removedIdentifiers)
            identifiers.Remove(identifier);
    }

    static IEnumerator Running(Action action, float incompleteInterval = 0)
    {
        float interval = LoopTimer.interval;
        if (interval <= 0)
            interval = 0.5f;
        Debug.Log("~~~~~~~~~~~~~incompleteInterval = " + incompleteInterval);
        if (incompleteInterval > 0)
        {
            yield return new WaitForSeconds(incompleteInterval);
            if (action != null)
            {
                action();
                Debug.Log("Executing initial partial loop timer action, " + Time.realtimeSinceStartup);
            }
        }
        while (true)
        {
            yield return new WaitForSeconds(interval);
            if (action != null)
            {
                action();
                Debug.Log("Executing complete loop timer action, " + Time.realtimeSinceStartup);
            }
        }
    }

    //public static void Run(float interval, MonoBehaviour depend, Action action, bool oneObjectMulti = false)
    //{
    //    if(interval > 0)
    //        LoopTimer.interval = interval;
    //    Run(depend, action, oneObjectMulti);
    //}
}
