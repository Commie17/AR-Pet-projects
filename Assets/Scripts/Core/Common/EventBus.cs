using UnityEngine;
using UnityEngine.Events;

public class EventBus
{
    public static UnityAction<PlantsTypes>  OnPlantTypeSelected;
    public static UnityAction<HumansTypes>  OnHumanTypeSelected;
    public static UnityAction<FiguresTypes> OnFigureTypeSelected;
    
    public static UnityAction<Vector3> OnCreationPositionSelected;
    public static UnityAction<InteractionStates> OnInteractionStateSelected;

    public static UnityAction<FiguresTypes, GameObject> OnReleaseFigureObject;
}