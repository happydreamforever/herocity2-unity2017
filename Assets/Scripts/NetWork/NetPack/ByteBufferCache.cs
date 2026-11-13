using System;
using System.Collections.Generic;
using System.Text;

public class ByteBufferCache
{
    private List<byte[]> _list;
    private int _max_count;

    public ByteBufferCache(int max_count)
    {
        this._max_count = max_count;
        this._list = new List<byte[]>();
    }

    public byte[] AllocBuffer(int length)
    {
        for (int i = 0; i < this._list.Count; i++)
        {
            byte[] item = this._list[i];
            if (item.Length >= length)
            {
                this._list.Remove(item);
                return item;
            }
        }
        return new byte[MathUtils.NextPowerOfTwo((uint) length)];
    }

    public string Dump()
    {
        StringBuilder builder = new StringBuilder();
        builder.AppendFormat("ByteBufferCache.Dump(count:{0}): ", this._list.Count);
        foreach (byte[] buffer in this._list)
        {
            builder.AppendFormat("{0}, ", buffer.Length);
        }
        return builder.ToString();
    }

    public void FreeBuffer(byte[] buffer)
    {
        if (this._list.Count < this._max_count)
        {
            for (int i = 0; i < this._list.Count; i++)
            {
                if (this._list[i].Length > buffer.Length)
                {
                    this._list.Insert(i, buffer);
                    return;
                }
            }
            this._list.Add(buffer);
        }
    }
}

