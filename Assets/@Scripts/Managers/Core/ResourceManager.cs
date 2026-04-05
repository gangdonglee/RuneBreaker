using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Object = UnityEngine.Object;

public class ResourceManager
{
    private Dictionary<string, Object> _cache = new Dictionary<string, Object>();
    private Dictionary<string, AsyncOperationHandle> _handles = new Dictionary<string, AsyncOperationHandle>();

    #region Load (Addressables)

    public void LoadAsync<T>(string key, Action<T> callback = null) where T : Object
    {
        if (_cache.TryGetValue(key, out Object cached))
        {
            callback?.Invoke(cached as T);
            return;
        }

        var handle = Addressables.LoadAssetAsync<T>(key);
        handle.Completed += (op) =>
        {
            if (op.Status == AsyncOperationStatus.Succeeded)
            {
                _cache[key] = op.Result;
                _handles[key] = op;
                callback?.Invoke(op.Result);
            }
            else
            {
                Debug.LogError($"[ResourceManager] Failed to load: {key}");
                callback?.Invoke(null);
            }
        };
    }

    public void LoadAllAsync<T>(string label, Action<string, int, int> callback = null) where T : Object
    {
        var handle = Addressables.LoadResourceLocationsAsync(label, typeof(T));
        handle.Completed += (op) =>
        {
            int totalCount = op.Result.Count;
            int loadedCount = 0;

            foreach (var location in op.Result)
            {
                LoadAsync<T>(location.PrimaryKey, (obj) =>
                {
                    loadedCount++;
                    callback?.Invoke(location.PrimaryKey, loadedCount, totalCount);
                });
            }
        };
    }

    #endregion

    #region Instantiate / Destroy

    public void InstantiateAsync(string key, Transform parent = null, Action<GameObject> callback = null, bool pooling = false)
    {
        if (pooling)
        {
            GameObject pooled = Managers.Pool.Pop(key);
            if (pooled != null)
            {
                if (parent != null)
                    pooled.transform.SetParent(parent);
                callback?.Invoke(pooled);
                return;
            }
        }

        LoadAsync<GameObject>(key, (prefab) =>
        {
            if (prefab == null)
            {
                Debug.LogError($"[ResourceManager] Failed to instantiate: {key}");
                callback?.Invoke(null);
                return;
            }

            GameObject go = Object.Instantiate(prefab, parent);
            go.name = prefab.name;
            callback?.Invoke(go);
        });
    }

    public GameObject Instantiate(string key, Transform parent = null, bool pooling = false)
    {
        if (pooling)
        {
            GameObject pooled = Managers.Pool.Pop(key);
            if (pooled != null)
            {
                if (parent != null)
                    pooled.transform.SetParent(parent);
                return pooled;
            }
        }

        // Addressables 동기 로드 (캐시에 있는 경우만 즉시 반환)
        if (_cache.TryGetValue(key, out Object cached))
        {
            GameObject prefab = cached as GameObject;
            if (prefab != null)
            {
                GameObject go = Object.Instantiate(prefab, parent);
                go.name = prefab.name;
                return go;
            }
        }

        // 캐시에 없으면 동기 로드 시도
        var handle = Addressables.LoadAssetAsync<GameObject>(key);
        handle.WaitForCompletion();

        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            _cache[key] = handle.Result;
            _handles[key] = handle;

            GameObject go = Object.Instantiate(handle.Result, parent);
            go.name = handle.Result.name;
            return go;
        }

        Debug.LogError($"[ResourceManager] Failed to load sync: {key}");
        return null;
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

    #endregion

    #region Release

    public void Release(string key)
    {
        if (_handles.TryGetValue(key, out AsyncOperationHandle handle))
        {
            Addressables.Release(handle);
            _handles.Remove(key);
        }

        _cache.Remove(key);
    }

    public void Clear()
    {
        foreach (var handle in _handles.Values)
        {
            if (handle.IsValid())
                Addressables.Release(handle);
        }

        _handles.Clear();
        _cache.Clear();
    }

    #endregion
}
