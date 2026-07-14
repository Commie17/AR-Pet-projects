using System;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;


public class ObjectCreatorTemplate<T> : MonoBehaviour where T : Enum
{
    [SerializeField]
    private GameObject objectsPool;
    
    private IObjectsPool<T> _objectsPool;
    protected readonly IDictionary<T,List<GameObject>> _activeObjects = new Dictionary<T, List<GameObject>>();
    
    protected T _currentObjectType = Enum.GetValues(typeof(T)).Cast<T>().First();
    
    
    protected void Awake()
    {
        SetupPlantsContainers();
    }

    private void SetupPlantsContainers()
    {
        foreach (T type in Enum.GetValues(typeof(T)))
        {
            _activeObjects[type] = new List<GameObject>();
        }
    }

    protected void Start()
    {
        CashObjectsInStart();
    }

    private void CashObjectsInStart()
    {
        _objectsPool = objectsPool.GetComponent<IObjectsPool<T>>();

        if (_objectsPool == null)
        {
            throw new NullReferenceException("No plants pool found");
        }
    }
    
    protected void UpdateCurrentObjectType(T type){_currentObjectType = type;}

    private void OnValidate()
    {
        if (objectsPool != null)
        {
            bool hasInterface = objectsPool.GetComponents<MonoBehaviour>()
                .Any(mb => mb is IObjectsPool<T>);

            if (!hasInterface)
            {
                Debug.LogWarning($"Prefab {objectsPool.name} does not have a component implementing IPlantPool!", this);
                objectsPool = null;
            }
        }
    }

    protected virtual void SpawnObject(Vector3 position)
    {
        bool isHaveInactive = _objectsPool.CountInactive(_currentObjectType) != 0;
        
        if (!isHaveInactive)
        {
            //ReleasePlants();
            //_currentPlantType = PlantsTypes.Tree;
            return;
        }
        
        //_currentPlantType += isHaveInactive ? 1 : 0;
        
        GameObject newObject = _objectsPool.Get(_currentObjectType);
        newObject.transform.position = position;
        
        _activeObjects[_currentObjectType].Add(newObject);
    }

    protected void ReleasePlants()
    {
        foreach (T type in Enum.GetValues(typeof(T)))
        {
            _activeObjects[type].ForEach(
                plantObject => _objectsPool.Release(type, plantObject));
            
            _activeObjects[type].Clear();
        }
    }
}