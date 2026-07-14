using UnityEngine;


public class HumansPoolStorage : ObjectPoolStorageTemplate<HumansTypes>
{
    public override void Release(HumansTypes humanType, GameObject humanObject)
    {
        if (objectsPools.ContainsKey(humanType))
        {
            objectsPools[humanType].Release(gameObject);
        }
    }

    public override GameObject Get(HumansTypes humanType)
    {
        if (objectsPools.ContainsKey(humanType))
        {
            return objectsPools[humanType].Get();
        }
        return null;
    }

    public override int CountInactive(HumansTypes humanType)
    {
        if (objectsPools.ContainsKey(humanType))
        {
            return objectsPools[humanType].CountInactive;
        }

        return 0;
    }
}