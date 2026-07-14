using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public abstract class ObjectPoolStorageTemplate<T> : MonoBehaviour, IObjectsPool<T> where T : Enum
{
    [SerializeField, Tooltip("Path to folder in Resources directory where SO_EnvironmentsObject was placed")] 
    private string pathToScriptableObjects = string.Empty;
    
    private readonly int _maxPlantsQuantityInPool = 8;
    
    private readonly IDictionary<T, GameObject> _objectsPrefabs = 
        new Dictionary<T, GameObject>();
    private readonly IDictionary<T, IObjectPool<GameObject>> _objectsPools =
        new Dictionary<T, IObjectPool<GameObject>>();

    protected IDictionary<T, IObjectPool<GameObject>> objectsPools => _objectsPools;

    protected void Awake()
    {
        DownloadResources();
        SetupPools();
    }

    private void DownloadResources()
    {
        foreach (T type in Enum.GetValues(typeof(T)))
        {
            GameObject obj = Resources.Load<SO_EnvironmentObject>(pathToScriptableObjects + "/" + Enum.GetName(typeof(T), type)).prefab;
            
            if (obj != null)
            {
                _objectsPrefabs.Add(type, obj);
                continue;
            }

            throw new NullReferenceException("Could not find environment object by name: " + Enum.GetName(typeof(T), type));
        }
    }

    private void SetupPools()
    {
        foreach (T type in Enum.GetValues(typeof(T)))
        {
            var pool = new LinkedPool<GameObject>(
                () => PoolCreate(type),
                (obj) =>
                {
                    obj.SetActive(true);
                },
                (obj) =>
                {
                    obj.SetActive(false);
                },
                Destroy,
                maxSize: _maxPlantsQuantityInPool
            );

            FillPool(pool);
            
            _objectsPools.Add(type, pool);
        }
    }

    private void FillPool(LinkedPool<GameObject> pool)
    {
        List<GameObject> poolObjects = new List<GameObject>();
            
        for (int j = 0; j < _maxPlantsQuantityInPool; ++j)
        {
            poolObjects.Add(pool.Get());
        }
            
        foreach (var t in poolObjects)
        {
            pool.Release(t);
        }
    }
    
    private GameObject PoolCreate(T type)
    {
        var obj = Instantiate(_objectsPrefabs[type]);
        obj.SetActive(false);
        
        return obj;
    }

    public abstract void Release(T type, GameObject gameObject);
    public abstract GameObject Get(T type);
    public abstract int CountInactive(T type);
}