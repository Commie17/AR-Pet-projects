using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class FiguresCreator : ObjectCreatorTemplate<FiguresTypes>
{
    private void OnEnable()
    {
        EventBus.OnFigureTypeSelected += UpdateCurrentObjectType;
        EventBus.OnCreationPositionSelected += SpawnObject;
    }

    private void OnDisable()
    {
        EventBus.OnFigureTypeSelected -= UpdateCurrentObjectType;
        EventBus.OnCreationPositionSelected -= SpawnObject;
    }
    
    protected override void SpawnObject(Vector3 position)
    {
        Vector3 positionForSpawn = new Vector3(position.x, position.y + 2.0f, position.z);
        base.SpawnObject(positionForSpawn);
        _activeObjects[_currentObjectType][_activeObjects[_currentObjectType].Count - 1].AddComponent<ARAnchor>();
    }
    
}