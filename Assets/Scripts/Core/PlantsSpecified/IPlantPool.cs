using UnityEngine;

public interface IPlantPool
{
     public void Release(PlantsTypes plantType, GameObject gameObject);
     public GameObject Get(PlantsTypes plantsType);
     public int CountInactive(PlantsTypes plantsType);
}