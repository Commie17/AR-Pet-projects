using SemesterWork.Client.UI;
using UnityEngine;

public class InteractionMode : MonoBehaviour, IInteractionMode<StatesOfInteraction>
{
    [Header("Mode parameters")]
    [SerializeField] private StatesOfInteraction interactionStates;
    [SerializeField] private GameObject          controlledUi;
    
    
    protected virtual void OnEnable()
    {
        SubscribeToEvents();
    }

    protected virtual void OnDisable()
    {
        UnsubscribeFromEvents();
    }

    protected virtual void SubscribeToEvents()
    {
        
    }

    protected virtual void UnsubscribeFromEvents()
    {
        
    }

    public void ActivateMode()
    {
        gameObject.SetActive(true);
        controlledUi.SetActive(true);
    }

    public void DeactivateMode()
    {
        controlledUi.SetActive(false);
        gameObject.SetActive(false);
    }

    public StatesOfInteraction GetInteractionState()
    {
        return interactionStates;
    }
}
