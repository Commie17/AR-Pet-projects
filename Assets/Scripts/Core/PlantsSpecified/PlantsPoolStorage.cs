using UnityEngine;


public class PlantsPoolStorage : ObjectPoolStorageTemplate<PlantsTypes>
{
    public override void Release(PlantsTypes plantType, GameObject plantGameObject)
    {
        objectsPools[plantType].Release(plantGameObject);
    }

    public override GameObject Get(PlantsTypes plantsType)
    {
        return objectsPools[plantsType].Get();
    }

    public override int CountInactive(PlantsTypes plantsType)
    {
        return objectsPools[plantsType].CountInactive;
    }
}
