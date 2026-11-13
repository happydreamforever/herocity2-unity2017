using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// 对象池主操作类
/// author:tianyt
/// </summary>
public class GameObjectCache
{
    private static GameObjectCache _instance;
    private Hashtable _instanceTable = new Hashtable();

    private GameObjectCache()
    {
    }

    private static GameObjectCache GetInstance()
    {
        if (_instance == null)
        {
            _instance = new GameObjectCache();
        }
        return _instance;
    }

    /// <summary>
    /// 预初始化对象池
    /// </summary>
    /// <param name="prefab">对象</param>
    /// <param name="requiredCount">初始大小</param>
    public static void PrecacheGameObject(GameObject prefab, int requiredCount)
    {
        if (prefab != null)
        {
            GetInstance().EnsureEntryIsPresent(prefab);
            (GetInstance()._instanceTable[prefab] as GameObjectCacheEntry).Precache(requiredCount);
        }
    }

    private void EnsureEntryIsPresent(GameObject prefab)
    {
        if (!this._instanceTable.ContainsKey(prefab))
        {
            this._instanceTable.Add(prefab, new GameObjectCacheEntry(prefab));
        }
    }

    /// <summary>
    /// 创建GameObject实例
    /// </summary>
    /// <param name="prefab">prefab对象</param>
    /// <returns>GameObject</returns>
    public static GameObject Instantiate(GameObject prefab)
    {
        return GetInstance().InternalInstantiate(prefab, Vector3.zero, Quaternion.identity);
    }

    /// <summary>
    /// 创建GameObject实例
    /// </summary>
    /// <param name="prefab">prefab对象</param>
    /// <param name="position">位置</param>
    /// <param name="rotation">旋转</param>
    /// <returns>GameObject</returns>
    public static GameObject Instantiate(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        return GetInstance().InternalInstantiate(prefab, position, rotation);
    }

    private GameObject InternalInstantiate(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (prefab == null)
        {
            return null;
        }
        this.EnsureEntryIsPresent(prefab);
        return (this._instanceTable[prefab] as GameObjectCacheEntry).Instantiate(position, rotation);
    }

    /// <summary>
    /// 销毁GameObject实例
    /// </summary>
    /// <param name="instance">prefab实例</param>
    public static void Destroy(GameObject instance)
    {
        if (instance != null)
        {
            GameObjectCacheIdentifier component = instance.GetComponent<GameObjectCacheIdentifier>();
            if ((component != null) && (component.originalPrefab != null))
            {
                Destroy(component.originalPrefab, instance);
            }
            else
            {
                UnityEngine.Object.Destroy(instance);
                Debug.Log("Inconsistent object instance passed to GameObjectCache.Destroy(instance)");
            }
        }
    }

    /// <summary>
    /// 销毁GameObject实例
    /// </summary>
    /// <param name="prefab">prefab对象</param>
    /// <param name="instance">prefab实例</param>
    public static void Destroy(GameObject prefab, GameObject instance)
    {
        if ((instance != null) && (prefab != null))
        {
            GetInstance().DestroyInstance(prefab, instance);
        }
    }

    private void DestroyInstance(GameObject prefab, GameObject instance)
    {
        if (!this._instanceTable.ContainsKey(prefab))
        {
            Debug.Log("Trying to destroy an object through the cache, that has no corresponding cache entry");
        }
        else
        {
            (this._instanceTable[prefab] as GameObjectCacheEntry).DestroyInstance(instance);
        }
    }

    /// <summary>
    /// 重置(清空)GameObject对象池
    /// </summary>
    public static void Reset()
    {
        IEnumerator enumerator = GetInstance()._instanceTable.Values.GetEnumerator();
        try
        {
            while (enumerator.MoveNext())
            {
                ((GameObjectCacheEntry)enumerator.Current).Reset();
            }
        }
        finally
        {
            IDisposable disposable = enumerator as IDisposable;
            if (disposable != null)
            {
                disposable.Dispose();
            }
        }
        GetInstance()._instanceTable.Clear();
        Resources.UnloadUnusedAssets();
    }

    /// <summary>
    /// 重置(清空)指定GameObject对象池
    /// </summary>
    /// <param name="prefab">prefab对象</param>
    public static void Reset(GameObject prefab)
    {
        if (GetInstance()._instanceTable.ContainsKey(prefab))
        {
            ((GameObjectCacheEntry)GetInstance()._instanceTable[prefab]).Reset();
        }
    }
}

