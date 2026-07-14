using System;
using UnityEngine;

public interface IObjectsPool<in T> where T : Enum
{
    public void Release(T type, GameObject gameObject);
    public GameObject Get(T type);
    public int CountInactive(T type);
}