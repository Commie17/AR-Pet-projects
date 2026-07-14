public class HumansCreator : ObjectCreatorTemplate<HumansTypes>
{
    private void OnEnable()
    {
        EventBus.OnHumanTypeSelected += UpdateCurrentObjectType;
        EventBus.OnCreationPositionSelected += SpawnObject;
    }

    private void OnDisable()
    {
        EventBus.OnHumanTypeSelected -= UpdateCurrentObjectType;
        EventBus.OnCreationPositionSelected -= SpawnObject;
    }
}
