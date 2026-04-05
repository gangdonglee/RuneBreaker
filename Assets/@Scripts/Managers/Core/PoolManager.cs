using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class PoolManager
{
    private class Pool
    {
        private GameObject _prefab;
        private ObjectPool<GameObject> _pool;
        private Transform _root;

        public Pool(GameObject prefab)
        {
            _prefab = prefab;

            _root = new GameObject($"@{prefab.name}Pool").transform;
            _pool = new ObjectPool<GameObject>(
                OnCreate,
                OnGet,
                OnRelease,
                OnPoolDestroy,
                defaultCapacity: 5,
                maxSize: 100
            );
        }

        private GameObject OnCreate()
        {
            GameObject go = Object.Instantiate(_prefab, _root);
            go.name = _prefab.name;
            return go;
        }

        private void OnGet(GameObject go)
        {
            go.SetActive(true);
        }

        private void OnRelease(GameObject go)
        {
            go.SetActive(false);
            go.transform.SetParent(_root);
        }

        private void OnPoolDestroy(GameObject go)
        {
            Object.Destroy(go);
        }

        public GameObject Pop()
        {
            return _pool.Get();
        }

        public void Push(GameObject go)
        {
            _pool.Release(go);
        }

        public void Clear()
        {
            _pool.Clear();
            if (_root != null)
                Object.Destroy(_root.gameObject);
        }
    }

    private Dictionary<string, Pool> _pools = new Dictionary<string, Pool>();

    public void CreatePool(string key, GameObject prefab, int count = 5)
    {
        if (_pools.ContainsKey(key))
            return;

        Pool pool = new Pool(prefab);
        _pools[key] = pool;
    }

    public GameObject Pop(string key)
    {
        if (_pools.TryGetValue(key, out Pool pool))
            return pool.Pop();
        return null;
    }

    public void Push(GameObject go)
    {
        string key = go.name;
        if (_pools.TryGetValue(key, out Pool pool))
        {
            pool.Push(go);
            return;
        }

        Object.Destroy(go);
    }

    public void Clear()
    {
        foreach (var pool in _pools.Values)
            pool.Clear();
        _pools.Clear();
    }
}
