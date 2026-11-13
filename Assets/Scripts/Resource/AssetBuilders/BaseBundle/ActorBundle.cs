using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Resource;

public abstract class ActorBundle : BaseBundles
{
    protected Hashtable _animTable;

    public ActorBundle(string config) : base(config)
    {
    }

    public virtual ActorAnimation GetAnim(ActorAnimState state, int weapon)
    {
        if (this._animTable == null)
        {
            return null;
        }
        Hashtable hashtable = (Hashtable) this._animTable[weapon.ToString()];
        Assert.AssertTrue(hashtable != null);
        int num2 = (int) state;
        if (!hashtable.ContainsKey(num2.ToString()))
        {
            return null;
        }
        int num3 = (int) state;
        ArrayList list = (ArrayList) hashtable[num3.ToString()];
        if (list.Count == 0)
        {
            return null;
        }
        ActorAnimation animation = new ActorAnimation();
        Hashtable hashtable2 = null;
        if (list.Count > 1)
        {
            int num = ((int) (UnityEngine.Random.value * 100f)) % list.Count;
            hashtable2 = (Hashtable) list[num];
        }
        else
        {
            hashtable2 = (Hashtable) list[0];
        }
        if (hashtable2 == null)
        {
            return null;
        }
        IDictionaryEnumerator enumerator = hashtable2.GetEnumerator();
        try
        {
            while (enumerator.MoveNext())
            {
                DictionaryEntry current = (DictionaryEntry) enumerator.Current;
                if (current.Key.ToString().CompareTo("name") == 0)
                {
                    animation.animName = current.Value.ToString();
                }
                else
                {
                    if (animation.animEvent == null)
                    {
                        animation.animEvent = new List<ActorAnimation.ActorAnimEvent>();
                    }
                    ActorAnimation.ActorAnimEvent item = new ActorAnimation.ActorAnimEvent {
                        eventTime = float.Parse(current.Key.ToString()),
                        eventFunction = current.Value.ToString()
                    };
                    animation.animEvent.Add(item);
                }
            }
        }
        finally
        {
            IDisposable disposable = enumerator as IDisposable;
            if (disposable == null)
            {
            }
            disposable.Dispose();
        }
        animation.animFileName = this.AssetBunldePath + "_" + animation.animName + ResourceManager.RES_EXT;
        animation.roleState = state;
        return animation;
    }

    public class ActorAnimation
    {
        public List<ActorAnimEvent> animEvent;
        public string animFileName;
        public string animName;
        public ActorAnimState roleState;

        public class ActorAnimEvent
        {
            public string eventFunction;
            public float eventTime;
        }
    }
}

