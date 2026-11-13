using System;
using System.Collections.Generic;
using UnityEngine;

public class GameObjectCacheEntry
{
    private Stack<GameObject> _instances = new Stack<GameObject>(4);
    private GameObject _prefab;

    public GameObjectCacheEntry(GameObject prefab)
    {
        this._prefab = prefab;
    }

    private GameObject CreateNew(Vector3 position, Quaternion rotation)
    {
        GameObject obj2 = (GameObject) UnityEngine.Object.Instantiate(this._prefab, position, rotation);
        obj2.AddComponent<GameObjectCacheIdentifier>().originalPrefab = this._prefab;
        return obj2;
    }

    public void DestroyInstance(GameObject obj)
    {
        obj.SetActiveRecursively(false);
        this._instances.Push(obj);
    }

    public GameObject Instantiate(Vector3 position, Quaternion rotation)
    {
        if (this._instances.Count > 0)
        {
            GameObject obj2 = this._instances.Pop();
            Transform transform = obj2.transform;
            transform.position = position;
            transform.rotation = rotation;
            obj2.SetActiveRecursively(true);
            return obj2;
        }
        return this.CreateNew(position, rotation);
    }

    public void Precache(int requiredCount)
    {
        for (int i = 0; i < requiredCount; i++)
        {
            this.DestroyInstance(this.CreateNew(Vector3.zero, Quaternion.identity));
        }

    }

    public void Reset()
    {
        this._instances.Clear();
    }
}

