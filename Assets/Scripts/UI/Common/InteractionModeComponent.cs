using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionModeComponent : MonoBehaviour, IInteractionMode<InteractionStates>
{
    [Header("Mode parameters")]
    [SerializeField] private InteractionStates interactionStates;
    [SerializeField] private GameObject        controlledUi;

    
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
    
    public virtual void ActivateMode()
    {
        gameObject.SetActive(true);
        controlledUi.SetActive(true);
    }

    public virtual void DeactivateMode()
    {
        controlledUi.SetActive(false);
        gameObject.SetActive(false);
    }

    public virtual InteractionStates GetInteractionState()
    {
        return interactionStates;
    }
}