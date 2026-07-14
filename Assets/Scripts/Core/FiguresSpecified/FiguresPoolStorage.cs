using System;
using UnityEngine;

public class FiguresPoolStorage : ObjectPoolStorageTemplate<FiguresTypes>
{
    private void OnEnable()
    {
        EventBus.OnReleaseFigureObject += Release;
    }

    private void OnDisable()
    {
        EventBus.OnReleaseFigureObject -= Release;
    }

    public override void Release(FiguresTypes figureType, GameObject humanObject)
    {
        if (objectsPools.TryGetValue(figureType, out var pool))
        {
            pool.Release(gameObject);
        }
    }

    public override GameObject Get(FiguresTypes figureType)
    {
        if (objectsPools.TryGetValue(figureType, out var pool))
        {
            return pool.Get();
        }
        return null;
    }

    public override int CountInactive(FiguresTypes figureType)
    {
        if (objectsPools.TryGetValue(figureType, out var pool))
        {
            return pool.CountInactive;
        }

        return 0;
    }  
}