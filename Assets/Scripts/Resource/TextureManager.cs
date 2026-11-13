namespace Resource
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;
    using System.Text;
    using UnityEngine;
    using UnityEngine.Profiling;

    /// <summary>
    /// 纹理资源管理类
    /// @author : tianyt
    /// </summary>
    public static class TextureManager
    {
        private static CachedDictionary<string, Texture2D> dyn_pic_list = new CachedDictionary<string, Texture2D>(100, 120);
        private static Dictionary<string, WeakReference> dyn_weak_list = new Dictionary<string, WeakReference>();
        private static Dictionary<string, Texture2D> fix_pic_list = new Dictionary<string, Texture2D>();
        private static CachedDictionary<string, Texture2D> irregular_cache = new CachedDictionary<string, Texture2D>(20, 0x16);
        private static Dictionary<string, WeakReference> irregular_weak = new Dictionary<string, WeakReference>();

        public static void AddFixedTexture(string name, Texture2D tex)
        {
            if (fix_pic_list.ContainsKey(name) || dyn_pic_list.ContainsKey(name))
            {
                Debug.LogError("AddFixedTexture mutiple times!");
            }
            else
            {
                fix_pic_list.Add(name, tex);
            }
        }

        public static void AddPublicTexture(string name, Texture2D tex)
        {
            if (fix_pic_list.ContainsKey(name) || dyn_pic_list.ContainsKey(name))
            {
                Debug.LogError("AddPublicTexture mutiple times!");
            }
            else
            {
                dyn_pic_list.Add(name, tex);
            }
        }

        public static void ClearCache()
        {
            dyn_pic_list.Clear();
            irregular_cache.Clear();
        }

        public static Texture2D CreateIrregularPic(Texture2D pic, Texture2D mask)
        {
            Texture2D textured;
            string key = pic.name + "," + mask.name;
            if (irregular_cache.TryGetValue(key, out textured))
            {
                if (textured == null)
                {
                    Debug.LogError("The irregular picture lost!!!");
                }
                return textured;
            }
            Color32[] colors = pic.GetPixels32();
            Color32[] colorArray2 = mask.GetPixels32();
            int length = colors.Length;
            int num2 = colorArray2.Length;
            if (length != num2)
            {
                return null;
            }
            for (int i = 0; i < length; i++)
            {
                byte a = colors[i].a;
                byte num5 = colorArray2[i].a;
                if (a > num5)
                {
                    colors[i].a = num5;
                }
            }
            textured = ResourceManager.CreateTexture2D(pic.width, pic.height, TextureFormat.ARGB32, false);
            textured.name = key;
            textured.SetPixels32(colors);
            textured.Apply(false, true);
            irregular_cache.Add(key, textured);
            return textured;
        }

        public static string _DumpObjects()
        {
            DumpObjects storeya = new DumpObjects {
                sb = new StringBuilder()
            };
            storeya.sb.AppendFormat("TextureManager.DumpObjects\n", new object[0]);
            storeya.tsize = 0;
            storeya.tcount = 0;
            Action<string, Texture2D> action = new Action<string, Texture2D>(storeya.m_11);
            storeya.tsize = storeya.tcount = 0;
            storeya.sb.AppendFormat("  dyn_pic_list\n", new object[0]);
            IEnumerator<KeyValuePair<string, Texture2D>> enumerator = dyn_pic_list.GetEnumerator();
            try
            {
                while (enumerator.MoveNext())
                {
                    KeyValuePair<string, Texture2D> current = enumerator.Current;
                    action(current.Key, current.Value);
                }
            }
            finally
            {
                if (enumerator == null)
                {
                }
                enumerator.Dispose();
            }
            storeya.sb.AppendFormat("    count:{0}, size:{1:N0}\n", storeya.tcount, storeya.tsize);
            storeya.tsize = storeya.tcount = 0;
            storeya.sb.AppendFormat("  dyn_weak_list\n", new object[0]);
            foreach (KeyValuePair<string, WeakReference> pair2 in dyn_weak_list)
            {
                Texture2D target = pair2.Value.Target as Texture2D;
                action(pair2.Key, target);
            }
            storeya.sb.AppendFormat("    count:{0}, size:{1:N0}\n", storeya.tcount, storeya.tsize);
            storeya.tsize = storeya.tcount = 0;
            storeya.sb.AppendFormat("  irregular_cache\n", new object[0]);
            IEnumerator<KeyValuePair<string, Texture2D>> enumerator3 = irregular_cache.GetEnumerator();
            try
            {
                while (enumerator3.MoveNext())
                {
                    KeyValuePair<string, Texture2D> pair3 = enumerator3.Current;
                    action(pair3.Key, pair3.Value);
                }
            }
            finally
            {
                if (enumerator3 == null)
                {
                }
                enumerator3.Dispose();
            }
            storeya.sb.AppendFormat("    count:{0}, size:{1:N0}\n", storeya.tcount, storeya.tsize);
            storeya.tsize = storeya.tcount = 0;
            storeya.sb.AppendFormat("  irregular_weak\n", new object[0]);
            foreach (KeyValuePair<string, WeakReference> pair4 in irregular_weak)
            {
                Texture2D textured2 = pair4.Value.Target as Texture2D;
                action(pair4.Key, textured2);
            }
            storeya.sb.AppendFormat("    count:{0}, size:{1:N0}\n", storeya.tcount, storeya.tsize);
            return storeya.sb.ToString();
        }

        public static Texture2D GetPublicTexture(string name)
        {
            Texture2D textured = null;
            if (fix_pic_list.TryGetValue(name, out textured))
            {
                return textured;
            }
            if (dyn_pic_list.TryGetValue(name, out textured))
            {
                return textured;
            }
            return null;
        }

        public static Texture2D GetPublicTexture(string name, WWW www)
        {
            Texture2D publicTexture = GetPublicTexture(name);
            if (publicTexture == null)
            {
                publicTexture = new Texture2D(4, 4, TextureFormat.DXT1, false);
                www.LoadImageIntoTexture(publicTexture);
                publicTexture.Apply(false, true);
                AddPublicTexture(name, publicTexture);
            }
            return publicTexture;
        }

        [CompilerGenerated] //类名"<DumpObjects>c__AnonStorey9A"模拟处理
        private sealed class DumpObjects
        {
            internal StringBuilder sb;
            internal int tcount;
            internal int tsize;

            internal void m_11(string name, Texture2D tex)
            {
                if (tex != null)
                {
                    int runtimeMemorySize = (int)Profiler.GetRuntimeMemorySize(tex);
                    this.sb.AppendFormat("    id:{0}, name:{1}, size:{2:N0}\n", tex.GetInstanceID(), name, runtimeMemorySize);
                    this.tsize += runtimeMemorySize;
                    this.tcount++;
                }
            }
        }
    }
}

