using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;

using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;


public class ObjectCreationModeComponent : InteractionModeComponent
{
    [Header("Object Creation Settings")]
    [SerializeField] private GameObject uiPointer;
    [SerializeField] private ARRaycastManager arRaycastManager;
    [SerializeField] private PlayerInput uiPointerInput;
    
    private readonly List<ARRaycastHit> _hits = new();
    

    protected override void OnEnable()
    {
#if UNITY_EDITOR
        
#else
        EnhancedTouchSupport.Enable();
#endif
        
        base.OnEnable();

    }

    protected override void SubscribeToEvents()
    {
        uiPointerInput.actionEvents[0].AddListener(OnFirstTouchMove);
        
#if UNITY_EDITOR
        
        uiPointerInput.actionEvents[2].AddListener(OnClickStart);
        uiPointerInput.actionEvents[2].AddListener(OnClickPerformed);
#else
        
        Touch.onFingerUp += OnTouchPerformed;
        Touch.onFingerDown += OnTouchBegin;
#endif
    }
    
    protected override void OnDisable()
    {
        base.OnDisable();
        
#if UNITY_EDITOR
        
#else
        EnhancedTouchSupport.Disable();
#endif
    }

    protected override void UnsubscribeFromEvents()
    {
        uiPointerInput.actionEvents[0].RemoveListener(OnFirstTouchMove);
#if UNITY_EDITOR
        uiPointerInput.actionEvents[2].RemoveListener(OnClickPerformed);
        uiPointerInput.actionEvents[2].RemoveListener(OnClickStart);
#else 
        
        Touch.onFingerUp -= OnTouchPerformed;
        Touch.onFingerDown -= OnTouchBegin;
#endif
    }
    
    private void SetUIMarkerPositionRelativeToScreen(Vector2 screenSpacePosition)
    {
        if (!TryGetRaycast(screenSpacePosition))
        {
            return;
        }
        
        uiPointer.transform.position = _hits[0].pose.position;
    }
    
#if UNITY_EDITOR
    private void OnClickStart(InputAction.CallbackContext context)
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.position.ReadValue().IsPointOverUIObject())
        {
            return;
        }

        uiPointer.SetActive(true);
        SetUIMarkerPositionRelativeToScreen(Mouse.current.position.ReadValue());
    }

    
#else
    private void OnTouchBegin(Finger finger)
    {
        if (finger.screenPosition.IsPointOverUIObject())
        {
            return;
        }
        
        uiPointer.SetActive(true);
    }
#endif
    private void OnFirstTouchMove(InputAction.CallbackContext context)
    {
        if(!uiPointer.activeSelf || Mouse.current.leftButton.wasReleasedThisFrame)
            return;
        
        SetUIMarkerPositionRelativeToScreen(context.ReadValue<Vector2>());
    }
    
    private bool TryGetRaycast(Vector2 position)
    {
        arRaycastManager.Raycast(
            position, 
            _hits, 
            TrackableType.Planes);
        
        return _hits.Count > 0;
    }
    
    private void TryCreateObjectOnPosition()
    {
        if(_hits.Count > 0)
            EventBus.OnCreationPositionSelected(_hits[0].pose.position);
    }
    
#if UNITY_EDITOR
    private void OnClickPerformed(InputAction.CallbackContext context)
    {
        if (!Mouse.current.leftButton.wasReleasedThisFrame)
            return;
        
        TryCreateObjectOnPosition();
        uiPointer.SetActive(false);
        _hits.Clear();
    }


#else
    private void OnTouchPerformed(Finger finger)
    {
        uiPointer.SetActive(false);
        
        if(_hits.Count > 0)
            EventBus.OnCreationPositionSelected(_hits[0].pose.position);
        
        _hits.Clear();
    }
    #endif
}