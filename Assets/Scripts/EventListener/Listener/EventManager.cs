using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public static class EventManager
{
    private static Dictionary<string, EventListener> _eventList = new Dictionary<string, EventListener>();
    private static List<string> _eventQueue = new List<string>();
    private static List<EventParamInterface> _paramQueue = new List<EventParamInterface>();

    public static string DumpListeners()
    {
        StringBuilder builder = new StringBuilder();
        builder.AppendFormat("EventManager.DumpListeners\n", new object[0]);
        foreach (KeyValuePair<string, EventListener> pair in _eventList)
        {
            builder.AppendFormat("  event: {0}, count: {1}\n", pair.Key, pair.Value.listeners.Count);
            foreach (EventProcessInterface interface2 in pair.Value.listeners)
            {
                builder.AppendFormat("    {0}\n", interface2);
            }
        }
        return builder.ToString();
    }

    public static int GetListenersCount()
    {
        int num = 0;
        foreach (KeyValuePair<string, EventListener> pair in _eventList)
        {
            num += pair.Value.listeners.Count;
        }
        return num;
    }

    public static void Init()
    {
        _eventList = new Dictionary<string, EventListener>();
        _eventQueue = new List<string>();
    }

    public static void PostCombineEvent(string evt, EventParamInterface param)
    {
        if (_eventList.ContainsKey(evt))
        {
            int index = _eventQueue.IndexOf(evt);
            if ((index < 0) || (_paramQueue[index] != param))
            {
                _eventQueue.Add(evt);
                _paramQueue.Add(param);
            }
        }
    }

    public static void PostEvent(string evt, EventParamInterface param)
    {
        if (_eventList.ContainsKey(evt))
        {
            _eventQueue.Add(evt);
            _paramQueue.Add(param);
        }
    }

    public static void RegisterEvent(string evt, EventProcessInterface processor)
    {
        EventListener listener = null;
        if (!_eventList.TryGetValue(evt, out listener))
        {
            listener = new EventListener();
            _eventList.Add(evt, listener);
        }
        if (listener.listeners.Contains(processor))
        {
            Debug.LogError("Event listener already registered!" + evt);
        }
        else
        {
            listener.listeners.Add(processor);
            IEventUnregisterable unregisterable = processor as IEventUnregisterable;
            if (unregisterable != null)
            {
                unregisterable.HasRegisterEvent = true;
            }
        }
    }

    public static void SendEvent(string evt, EventParamInterface param)
    {
        if (_eventList.ContainsKey(evt))
        {
            foreach (EventProcessInterface interface2 in _eventList[evt].listeners.ToArray())
            {
                interface2.ProcessEvent(evt, param);
            }
        }
    }

    public static void UnRegisterAll(IEventUnregisterable processor)
    {
        if (processor.HasRegisterEvent)
        {
            foreach (KeyValuePair<string, EventListener> pair in _eventList)
            {
                List<EventProcessInterface> listeners = pair.Value.listeners;
                if (listeners.Contains(processor))
                {
                    List<EventProcessInterface> list2 = new List<EventProcessInterface>();
                    foreach (EventProcessInterface interface2 in listeners)
                    {
                        if (interface2 != processor)
                        {
                            list2.Add(interface2);
                        }
                    }
                    pair.Value.listeners = list2;
                }
            }
        }
    }

    public static void UnRegisterEvent(string evt, EventProcessInterface processor)
    {
        EventListener listener = null;
        if (_eventList.TryGetValue(evt, out listener))
        {
            listener.listeners.Remove(processor);
        }
    }
    /// <summary>
    ///  被主启动类Update函数驱动
    /// </summary>
    public static void Update()
    {
        if (_eventQueue.Count != 0)
        {
            List<string> list = _eventQueue;
            List<EventParamInterface> list2 = _paramQueue;
            _eventQueue = new List<string>();
            _paramQueue = new List<EventParamInterface>();
            for (int i = 0; i < list.Count; i++)
            {
                string evt = list[i];
                EventParamInterface param = list2[i];
                foreach (EventProcessInterface interface3 in _eventList[evt].listeners.ToArray())
                {
                    try
                    {
                        interface3.ProcessEvent(evt, param);
                    }
                    catch (Exception exception)
                    {
                        string str = string.Empty;
                        if (exception.InnerException != null)
                        {
                            str = exception.InnerException.Message + "\n" + exception.InnerException.StackTrace;
                        }
                        else
                        {
                            str = exception.Message + "\n" + exception.StackTrace;
                        }
                        Utility.AddException(str);
                    }
                }
            }
        }
    }

    private class EventListener
    {
        public List<EventManager.EventProcessInterface> listeners = new List<EventManager.EventProcessInterface>();
    }

    public interface EventParamInterface
    {
    }

    public interface EventProcessInterface
    {
        void ProcessEvent(string evt, EventManager.EventParamInterface param);
    }

    public class HashtableParams : EventManager.EventParamInterface
    {
        public Hashtable table;
    }

    public interface IEventUnregisterable : EventManager.EventProcessInterface
    {
        bool HasRegisterEvent { get; set; }
    }

    public class ObjectParams : EventManager.EventParamInterface
    {
        public object param;
    }
}

