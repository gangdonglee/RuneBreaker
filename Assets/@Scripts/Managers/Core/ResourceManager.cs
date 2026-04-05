using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public class ResourceManager
{
    private Dictionary<string, Object> _cache = new Dictionary<string, Object>();

    public T Load<T>(string path) where T : Object
    {
        if (_cache.TryGetValue(path, out Object resource))
            return resource as T;

        T loaded = Resources.Load<T>(path);
        if (loaded != null)
            _cache[path] = loaded;

        return loaded;
    }

    public GameObject Instantiate(string path, Transform parent = null, bool pooling = false)
    {
        if (pooling)
        {
            GameObject pooled = Managers.Pool.Pop(path);
            if (pooled != null)
            {
                if (parent != null)
                    pooled.transform.SetParent(parent);
                return pooled;
            }
        }

        GameObject prefab = Load<GameObject>($"Prefabs/{path}");
        if (prefab == null)
        {
            Debug.LogError($"[ResourceManager] Failed to load prefab: Prefabs/{path}");
            return null;
        }

        GameObject go = Object.Instantiate(prefab, parent);
        go.name = prefab.name;
        return go;
    }

    public void Destroy(GameObject go, bool pooling = false)
    {
        if (go == null)
            return;

        if (pooling)
        {
            Managers.Pool.Push(go);
            return;
        }

        Object.Destroy(go);
    }

    public void Clear()
    {
        _cache.Clear();
    }
}
