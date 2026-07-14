using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace SemesterWork.Client.UI
{
    public class MarkerController : MonoBehaviour
    {
        [Header("Marker Settings")]
        [SerializeField] private GameObject           uiPointer;
        [SerializeField] private ARRaycastManager     arRaycastManager;
        [SerializeField] private InputActionReference touchActionAsset;
    
        private readonly List<ARRaycastHit> _hits = new();
        
        
        private void OnEnable()
        {
            touchActionAsset.action.started += OnStartUserInput;
            touchActionAsset.action.performed += OnContinueUserInput;
            touchActionAsset.action.canceled += OnEndUserInput;
        }

        private void OnDisable()
        {
            touchActionAsset.action.started -= OnStartUserInput;
            touchActionAsset.action.performed -= OnContinueUserInput;
            touchActionAsset.action.canceled -= OnEndUserInput;
        }

        private void OnStartUserInput(InputAction.CallbackContext context)
        {
            Debug.Log($"OnStartUserInput: {context.ReadValue<Vector2>()}");
            
            if (context.ReadValue<Vector2>().IsPointOverUIObject())
            {
                return;
            }

            uiPointer.SetActive(true);
            SetMarkerPositionRelativeToScreen(context.ReadValue<Vector2>());
        }

        private void OnContinueUserInput(InputAction.CallbackContext context)
        {
            Debug.Log($"OnContinueUserInput: {context.ReadValue<Vector2>()}");
            SetMarkerPositionRelativeToScreen(context.ReadValue<Vector2>());
        }

        private void OnEndUserInput(InputAction.CallbackContext context)
        {
            Debug.Log($"OnEndUserInput: {context.ReadValue<Vector2>()}");
            SetMarkerPositionRelativeToScreen(context.ReadValue<Vector2>());
            uiPointer.SetActive(false);
        }

        private void SetMarkerPositionRelativeToScreen(Vector2 screenTouchPosition)
        {
            if (!TryGetRaycast(screenTouchPosition))
            {
                return;
            }
        
            uiPointer.transform.position = _hits[0].pose.position;
        }
    
        private bool TryGetRaycast(Vector2 position)
        {
            _hits.Clear();
        
            arRaycastManager.Raycast(
                position, 
                _hits, 
                TrackableType.Planes);
        
            return _hits.Count > 0;
        }
    
    }
}
