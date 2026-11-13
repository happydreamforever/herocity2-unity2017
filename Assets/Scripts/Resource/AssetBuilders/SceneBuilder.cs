    using System;
    using UnityEngine;
using Resource;

    public class SceneBuilder
    {
        public static int LightLevel = 2;

        public static byte[] GetSceneMapData(BaseBundles bundle)
        {
            return ((SceneBundles2) bundle).MapObs;
        }

        public static void Init()
        {
        }

        public static bool IsComplete(BaseBundles bundle)
        {
            return ((SceneBundles2) bundle).PostLoadComplete;
        }

        public static bool IsSceneTerrainOK(BaseBundles bundle)
        {
            return ((SceneBundles2) bundle).PostTerrainComplete;
        }

        public static BaseBundles LoadScene(string resname)
        {
            string str = Id2Config.id2config(Id2Config.ConfigType.NewScene, resname);
            if (string.IsNullOrEmpty(str))
            {
                Debug.LogError("Scene :" + resname + " not exists");
                return null;
            }
            SceneBundles2 bundles = ObjectBuilder.GetSceneBundle2(str);
            CoroutineManager.StartCoroutine(bundles.LoadLevel());
            return bundles;
        }

        public static SceneLoadStatusInfo SceneLoadState(BaseBundles bundle)
        {
            return ((SceneBundles2) bundle).GetLoadStatusInfo();
        }
    }
