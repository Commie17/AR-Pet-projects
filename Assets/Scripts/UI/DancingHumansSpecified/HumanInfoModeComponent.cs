using System;
using UnityEngine;

using UnityEngine.InputSystem;


public class HumanInfoModeComponent : InteractionModeComponent
{
    [SerializeField] private Camera      arCamera;
    [SerializeField] private GameObject  informationPanel;
    [SerializeField] private PlayerInput uiPointerInput;

    private UIHumanInputPanel _inputFieldsPanel;
    private UIHumanInfoPanel  _infoFieldsPanel;
    private IDancingHuman     _dancingHumanComponent;


    private void Start()
    {
        CashObjects();
    }

    private void CashObjects()
    {
     
        _inputFieldsPanel = informationPanel.GetComponent<UIHumanInputPanel>();
        _infoFieldsPanel = informationPanel.GetComponent<UIHumanInfoPanel>();
        
        if(_infoFieldsPanel is null || _inputFieldsPanel is null)
            throw new NullReferenceException();
    }

    protected override void SubscribeToEvents()
    {
        uiPointerInput.actionEvents[1].AddListener(OnFirstTouch);
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        informationPanel.SetActive(false);
    }
    
    protected override void UnsubscribeFromEvents()
    {
        uiPointerInput.actionEvents[1].RemoveListener(OnFirstTouch);
    }

    private void OnFirstTouch(InputAction.CallbackContext context)
    {
        Vector2 touchPosition = context.ReadValue<Vector2>();
        
        if (touchPosition.IsPointOverUIObject())
        {
            return;
        }

        if (!TryGetRaycast(touchPosition, out var hit))
        {
            informationPanel.SetActive(false);
            return;
        }
        
        GameObject hitObject = hit.collider.gameObject;
        _dancingHumanComponent = hitObject.GetComponentInParent<IDancingHuman>();
        
        if(_dancingHumanComponent is null)
            throw new NullReferenceException("[HUMAN INFO MODE COMPONENT] IDancingHuman not found]");
        
        informationPanel.SetActive(true);
        SendObjectToUI();
    }

    private bool TryGetRaycast(Vector2 screenPoint, out RaycastHit hit)
    {
        Ray ray = arCamera.ScreenPointToRay(screenPoint);
        
        if(!Physics.Raycast(ray, out hit))
            return false;
        
        if(!hit.collider.gameObject.CompareTag("CreatedObject"))
            return false;
        
        return true;
    }

    private void SendObjectToUI()
    {
        _inputFieldsPanel.SetDancingHuman(_dancingHumanComponent);
        _infoFieldsPanel.SetDancingHuman(_dancingHumanComponent);
    }
    
}
