namespace Resource
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>
    /// AssetBundle资源包销毁处理
    /// @author : tianyt
    /// </summary>
    internal static class AssetBundleDestroyer
    {
        private static List<AssetBundle> assetBundle = new List<AssetBundle>();

        public static void Add(AssetBundle ab)
        {
            List<AssetBundle> assetBundle = AssetBundleDestroyer.assetBundle;
            lock (assetBundle)
            {
                AssetBundleDestroyer.assetBundle.Add(ab);
            }
        }

        public static void DoDestroy()
        {
            List<AssetBundle> assetBundle = AssetBundleDestroyer.assetBundle;
            lock (assetBundle)
            {
                if (AssetBundleDestroyer.assetBundle.Count > 0)
                {
                    foreach (AssetBundle bundle in AssetBundleDestroyer.assetBundle)
                    {
                        if (bundle != null)
                        {
                            bundle.Unload(false);
                        }
                    }
                    AssetBundleDestroyer.assetBundle.Clear();
                }
            }
        }
    }
}

