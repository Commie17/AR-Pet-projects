using System;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class FigureInfoModeComponent_CommonTask : InteractionModeComponent
{
    [SerializeField] private GameObject       infoPanel;
    [SerializeField] private PlayerInput      uiPointerInput;
    [SerializeField] private Camera           arCamera;
    [SerializeField] private ARRaycastManager arRaycastManager;
    
    private List<ARRaycastHit> _hits = new();
    
    private UIFigureInfoComponent _uiFigureInfoComponent;
    private FigureComponent       _figureComponent;
    private GameObject            _selectedFigure;
    
    
    private void Start()
    {
        CashObjects();
    }

    private void CashObjects()
    {
        _uiFigureInfoComponent = infoPanel.GetComponent<UIFigureInfoComponent>();
        
        if(_uiFigureInfoComponent is null)
            throw new NullReferenceException();
    }

    private void Update()
    {
        if (_selectedFigure is not null && Touch.activeTouches.Count > 0)
        {
            InteractWithSelectedFigure();
        }
    }

    private void InteractWithSelectedFigure()
    {
        ReadOnlyArray<Touch> touches = Touch.activeTouches;
        
        switch (touches.Count)
        {
            case 1:
            {
                MoveSelectedFigure(touches[0]);
                break;
            }
            case 2:
            {
                RotateSelectedFigure(touches);
                break;
            }
        }
    }

    private void MoveSelectedFigure(Touch touch)
    {
        if (Touch.activeTouches[0].phase == TouchPhase.Moved && !touch.screenPosition.IsPointOverUIObject())
        {
            if(_selectedFigure.TryGetComponent(out ARAnchor arAnchor))
                Destroy(arAnchor);
            
            if (arRaycastManager.Raycast(touch.screenPosition, _hits, TrackableType.Planes))
                _selectedFigure.transform.position = _hits[0].pose.position;
        }
        
        if (Touch.activeTouches[0].phase == TouchPhase.Ended)
            _selectedFigure.AddComponent<ARAnchor>();
    }

    private void RotateSelectedFigure(ReadOnlyArray<Touch> touches)
    {
        if (touches[0].phase == TouchPhase.Moved || touches[1].phase == TouchPhase.Moved)
        {
            if(_selectedFigure.TryGetComponent(out ARAnchor arAnchor))
                Destroy(arAnchor);
            
            float distance = Vector2.Distance(touches[0].screenPosition, touches[1].screenPosition);
            float previousDistance = Vector2.Distance(touches[0].screenPosition - touches[0].delta,
                touches[1].screenPosition - touches[1].delta);
            float delta = distance - previousDistance;

            if (Mathf.Abs(delta) > 0.0f)
                delta *= 0.1f;
            else
                delta *= -0.0f;

            _selectedFigure.transform.rotation *= Quaternion.Euler(0.0f, delta, 0.0f);
        }
        
        if (touches[0].phase == TouchPhase.Ended)
            _selectedFigure.AddComponent<ARAnchor>();
    }

    protected override void SubscribeToEvents()
    {
        uiPointerInput.actionEvents[1].AddListener(OnFirstTouch);
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        infoPanel.SetActive(false);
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
            return;
        }
        
        _selectedFigure = hit.collider.gameObject;
        _figureComponent = _selectedFigure.GetComponent<FigureComponent>();
        
        if(_figureComponent is null)
            throw new NullReferenceException("[FIGURE INFO MODE COMPONENT] Figure component not found]");
        
        infoPanel.SetActive(true);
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
        _uiFigureInfoComponent.SetFigure(_figureComponent);
    }

}
