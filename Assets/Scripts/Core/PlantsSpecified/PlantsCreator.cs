public class PlantsCreator : ObjectCreatorTemplate<PlantsTypes>
{
    private void OnEnable()
    {
        EventBus.OnPlantTypeSelected += UpdateCurrentObjectType;
        EventBus.OnCreationPositionSelected += SpawnObject;
    }

    private void OnDisable()
    {
        EventBus.OnPlantTypeSelected -= UpdateCurrentObjectType;
        EventBus.OnCreationPositionSelected -= SpawnObject;
    }
}
