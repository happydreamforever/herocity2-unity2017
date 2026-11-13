using System;
using System.Collections.Generic;
using UnityEngine;

public class ObjectBuilder
{
    private static Dictionary<System.Type, CachedDictionary<string, BaseBundles>> caches;

    public static UnityEngine.Object Build(BaseBundles bundle)
    {
        return Build(bundle, Vector3.zero, Vector3.zero);
    }

    public static UnityEngine.Object Build(BaseBundles bundle, Vector3 position, Vector3 rotation)
    {
        System.Type type = bundle.GetType();
        UnityEngine.Object obj2 = null;
        try
        {
            if (type == typeof(SingleBundles))
            {
                return BundleSingle((SingleBundles) bundle, position, rotation);
            }
            if (type == typeof(SpecialBundles))
            {
                return BundleSpecial((SpecialBundles) bundle, position, rotation);
            }
            obj2 = bundle._build();
        }
        catch (Exception exception)
        {
            Debug.LogError("Build error: " + exception.ToString());
        }
        return obj2;
    }

    private static GameObject BundleSingle(SingleBundles bundle, Vector3 position, Vector3 rotation)
    {
        return (bundle._build(position, rotation) as GameObject);
    }

    private static GameObject BundleSpecial(SpecialBundles bundle, Vector3 position, Vector3 rotation)
    {
        return (bundle._build(position, rotation) as GameObject);
    }

    public static void ClearCache()
    {
        if (caches != null)
        {
            foreach (KeyValuePair<System.Type, CachedDictionary<string, BaseBundles>> pair in caches)
            {
                pair.Value.Clear();
            }
        }
    }

    public static AnimationBundles GetAnimationBundles(string config)
    {
        return GetBundles<AnimationBundles>(config);
    }

    public static T GetBundles<T>(string config) where T: class
    {
        return (GetBundles(typeof(T), config) as T);
    }

    public static BaseBundles GetBundles(System.Type type, string config)
    {
        BaseBundles bundles;
        if (string.IsNullOrEmpty(config))
        {
            return null;
        }
        if (caches == null)
        {
            InitCaches();
        }
        CachedDictionary<string, BaseBundles> dictionary = caches[type];
        if (!dictionary.TryGetValue(config, out bundles))
        {
            object[] args = new object[] { config };
            bundles = Activator.CreateInstance(type, args) as BaseBundles;
            dictionary.Add(config, bundles);
        }
        return bundles;
    }

    public static Dictionary<System.Type, CachedDictionary<string, BaseBundles>> GetCaches()
    {
        if (caches == null)
        {
            InitCaches();
        }
        return caches;
    }

    public static CharacterBundle GetCharacterBundle(string config)
    {
        return GetBundles<CharacterBundle>(config);
    }

    public static FlagBundles GetFlagBundles(string config)
    {
        return GetBundles<FlagBundles>(config);
    }

    public static GoodsBundles GetGoodsBundle(string config)
    {
        return GetBundles<GoodsBundles>(config);
    }

    public static Texture2D GetHeadPic(BaseBundles bundle)
    {
        if (bundle.GetType() == typeof(GoodsBundles))
        {
            return ((GoodsBundles) bundle).GetHead();
        }
        return null;
    }

    public static NpcBundles GetNpcBundle(string config)
    {
        return GetBundles<NpcBundles>(config);
    }

    public static UnityEngine.Object GetResource(BaseBundles bundle)
    {
        if (bundle.GetType() == typeof(SingleBundles))
        {
            return ((SingleBundles) bundle)._getResource();
        }
        return null;
    }

    public static SceneBundles2 GetSceneBundle2(string config)
    {
        return GetBundles<SceneBundles2>(config);
    }

    public static SingleBundles GetSingleBundles(string config)
    {
        return GetBundles<SingleBundles>(config);
    }

    public static SpecialBundles GetSpecialBundles(string config)
    {
        return GetBundles<SpecialBundles>(config);
    }

    private static void InitCaches()
    {
        if (caches == null)
        {
            Dictionary<System.Type, CachedDictionary<string, BaseBundles>> dictionary = new Dictionary<System.Type, CachedDictionary<string, BaseBundles>>();
            dictionary.Add(typeof(CharacterBundle), new CachedDictionary<string, BaseBundles>(50));
            dictionary.Add(typeof(NpcBundles), new CachedDictionary<string, BaseBundles>(20));
            dictionary.Add(typeof(GoodsBundles), new CachedDictionary<string, BaseBundles>(50));
            dictionary.Add(typeof(SpecialBundles), new CachedDictionary<string, BaseBundles>(50));
            dictionary.Add(typeof(SingleBundles), new CachedDictionary<string, BaseBundles>(50));
            dictionary.Add(typeof(FlagBundles), new CachedDictionary<string, BaseBundles>(10));
            dictionary.Add(typeof(AnimationBundles), new CachedDictionary<string, BaseBundles>(50));
            dictionary.Add(typeof(SceneBundles2), new CachedDictionary<string, BaseBundles>(3));
            caches = dictionary;
        }
    }

    public static bool IsDone(BaseBundles bundle)
    {
        return bundle.IsDone;
    }

    public static bool IsHeadDown(BaseBundles bundle)
    {
        return ((bundle.GetType() == typeof(GoodsBundles)) && ((GoodsBundles) bundle).IsHeadLoad);
    }

    public static void StartHeadPicLoad(BaseBundles bundle)
    {
        if (bundle.GetType() == typeof(GoodsBundles))
        {
            ((GoodsBundles) bundle).LoadHead();
        }
    }
}

