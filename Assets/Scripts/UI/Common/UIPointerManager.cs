using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class UIPointerManager : MonoBehaviour
{
    [SerializeField] private GameObject uiPointer;
    [SerializeField] private ARRaycastManager arRaycastManager;
    [SerializeField] private PlayerInput uiPointerInput;
    
    private InputAction _uiPointerAction;
    
    private readonly List<ARRaycastHit> _hits = new();
    

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();
        SubscribeToEvents();
    }

    private void SubscribeToEvents()
    {
        uiPointerInput.actionEvents[0].AddListener(OnFirstTouchMove);
        Touch.onFingerUp += SetMarkerInactive;
        Touch.onFingerDown += SetMarkerActive;
    }

    private void OnDisable()
    {
        UnsubscribeFromEvents();
        EnhancedTouchSupport.Disable();
    }

    private void UnsubscribeFromEvents()
    {
        uiPointerInput.actionEvents[0].RemoveListener(OnFirstTouchMove);
        Touch.onFingerUp -= SetMarkerInactive;
        Touch.onFingerDown -= SetMarkerActive;
    }
    
    private void OnFirstTouchMove(InputAction.CallbackContext context)
    {
        if (!uiPointer.activeSelf)
            return;
        
        _hits.Clear();
        arRaycastManager.Raycast(context.ReadValue<Vector2>(), _hits, TrackableType.Planes);

        if (_hits.Count > 0)
        {
            uiPointer.transform.position = _hits[0].pose.position;
        }
    }

    private void SetMarkerActive(Finger finger)
    {
        if (finger.screenPosition.IsPointOverUIObject())
            return;
        
        uiPointer.SetActive(true);
    }

    private void SetMarkerInactive(Finger finger)
    {
        uiPointer.SetActive(false);
        
        if (_hits.Count > 0)
            EventBus.OnCreationPositionSelected(_hits[0].pose.position);
    }
}
