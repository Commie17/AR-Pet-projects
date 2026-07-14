using UnityEngine;

[CreateAssetMenu(fileName = "SO_EnvironmentObject", menuName = "Scriptable Objects/SO_EnvironmentObject")]
public class SO_EnvironmentObject : ScriptableObject
{
    [SerializeField] public GameObject prefab;
}
