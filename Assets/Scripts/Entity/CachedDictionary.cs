using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

public class CachedDictionary<Key, Value> : IEnumerable, IEnumerable<KeyValuePair<Key, Value>>
{
    private Dictionary<Key, KeyValuePair<Key, Value>> dict;
    private List<KeyValuePair<Key, Value>> list;
    private int maxNum;
    private int maxNumUp;
    public Action<Value> OnRemovedHandler;

    public CachedDictionary(int maxNum) : this(maxNum, 0, null)
    {
    }

    public CachedDictionary(int maxNum, int maxNumUp) : this(maxNum, maxNumUp, null)
    {
    }

    public CachedDictionary(int maxNum, int maxNumUp, Action<Value> onRemoved)
    {
        this.list = new List<KeyValuePair<Key, Value>>();
        this.dict = new Dictionary<Key, KeyValuePair<Key, Value>>();
        if (maxNumUp == 0)
        {
            maxNumUp = maxNum;
        }
        if ((maxNum < 0) || (maxNumUp < maxNum))
        {
            throw new ArgumentException();
        }
        this.maxNum = maxNum;
        this.maxNumUp = maxNumUp;
        this.OnRemovedHandler = onRemoved;
    }

    public void Add(Key key, Value value)
    {
        KeyValuePair<Key, Value> pair = new KeyValuePair<Key, Value>(key, value);
        this.dict.Add(key, pair);
        this.list.Insert(0, pair);
        this.CheckRemoveExpiredItems();
    }

    private void CheckRemoveExpiredItems()
    {
        if (this.list.Count >= this.maxNumUp)
        {
            int maxNum = this.maxNum;
            int count = this.list.Count - maxNum;
            List<KeyValuePair<Key, Value>> range = this.list.GetRange(maxNum, count);
            this.list.RemoveRange(maxNum, count);
            foreach (KeyValuePair<Key, Value> pair in range)
            {
                this.dict.Remove(pair.Key);
                if (this.OnRemovedHandler != null)
                {
                    this.OnRemovedHandler(pair.Value);
                }
            }
        }
    }

    public void Clear()
    {
        if (this.OnRemovedHandler != null)
        {
            foreach (KeyValuePair<Key, Value> pair in this.list)
            {
                this.OnRemovedHandler(pair.Value);
            }
        }
        this.list.Clear();
        this.dict.Clear();
    }

    public bool ContainsKey(Key key)
    {
        return this.dict.ContainsKey(key);
    }

    public IEnumerator<KeyValuePair<Key, Value>> GetEnumerator()
    {
        return this.list.GetEnumerator();
    }

    public void Remove(Key key)
    {
        if (this.dict.ContainsKey(key))
        {
            KeyValuePair<Key, Value> item = this.dict[key];
            this.list.Remove(item);
            this.dict.Remove(key);
            if (this.OnRemovedHandler != null)
            {
                this.OnRemovedHandler(item.Value);
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return this.list.GetEnumerator();
    }

    public bool TryGetValue(Key key, out Value value)
    {
        KeyValuePair<Key, Value> pair;
        if (this.dict.TryGetValue(key, out pair))
        {
            this.list.Remove(pair);
            this.list.Insert(0, pair);
            value = pair.Value;
            return true;
        }
        value = default(Value);
        return false;
    }

    public int Count
    {
        get
        {
            return this.list.Count;
        }
    }

    public int MaxNum
    {
        get
        {
            return this.maxNum;
        }
    }

    public int MaxNumUp
    {
        get
        {
            return this.maxNumUp;
        }
    }
}

