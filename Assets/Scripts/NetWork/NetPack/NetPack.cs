    using System;
public class NetPack
{
    private static ByteBufferCache _byte_cache = new ByteBufferCache(0x10);  //16
    public byte[] bdata; //暂时没用
    public int bpos;
    public int bsize;
    public int opcode;
    //public int packet_id;
    //public string str;
    public MessageBody messageBody;

    public static byte[] AllocByteBuffer(int length)
    {
        ByteBufferCache cache = _byte_cache;
        lock (cache)
        {
            return _byte_cache.AllocBuffer(length);
        }
    }

    public static void FreeByteBuffer(byte[] buffer)
    {
        ByteBufferCache cache = _byte_cache;
        lock (cache)
        {
            _byte_cache.FreeBuffer(buffer);
        }
    }
}
