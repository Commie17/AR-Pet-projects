using System;
using System.Collections.Generic;
using UnityEngine;

using Lean.Touch;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;

using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;


public class FigureInfoModeComponent_IdividualTask : InteractionModeComponent
{
    [SerializeField] private GameObject       infoPanel;
    [SerializeField] private Camera           arCamera;
    [SerializeField] private PlayerInput      playerInput;
    [SerializeField] private ARRaycastManager arRaycastManager;
    
    private readonly List<ARRaycastHit> _hits = new();
    
    private UIFigureInfoComponent _uiFigureInfoComponent;
    private FigureComponent       _figureComponent;
    private GameObject            _selectedFigure;
    private Rigidbody             _selectedFigureRigidBody;
    
    private float       _baseMass;
    
    private const float Sensitivity = 0.1f;
    private const float ImpulsePower = 5.0f;
    
    
    private void Start()
    {
        CashObjects();
    }

    private void Update()
    {
        if (_figureComponent is not null && _figureComponent.GetFigureType() != FiguresTypes.Sphere)
        {
            ChangeFigureScale();
        }
    }

    private void CashObjects()
    {
        _uiFigureInfoComponent = infoPanel.GetComponent<UIFigureInfoComponent>();
        
        if(_uiFigureInfoComponent is null)
            throw new NullReferenceException();
    }

    protected override void SubscribeToEvents()
    {
        LeanTouch.OnFingerSwipe += OnFingerSwipe;
        LeanTouch.OnFingerTap += OnFingerTap;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        infoPanel.SetActive(false);
    }
    
    protected override void UnsubscribeFromEvents()
    {
        LeanTouch.OnFingerSwipe -= OnFingerSwipe;
        LeanTouch.OnFingerTap -= OnFingerTap;
    }

    
    private void OnFingerTap(LeanFinger finger)
    {
        SelectObject(finger.StartScreenPosition);
    }
    
    private void SelectObject(Vector2 tapScreenPosition)
    {
        if (tapScreenPosition.IsPointOverUIObject())
        {
            return;
        }

        if (!TryGetRaycast(tapScreenPosition, out var hit))
        {
            return;
        }
        
        GameObject hitObject = hit.collider.gameObject;
        
        if(hitObject == _selectedFigure)
            return;
        
        _selectedFigure = hitObject;
        _figureComponent = _selectedFigure.GetComponent<FigureComponent>();
        _selectedFigureRigidBody = _selectedFigure.GetComponent<Rigidbody>();
        _baseMass = _selectedFigureRigidBody.mass;
        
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

    private void OnFingerSwipe(LeanFinger finger)
    {
        if(_selectedFigure is null || _figureComponent.GetFigureType() != FiguresTypes.Sphere)
            return;
        
        Vector2 swipe = finger.LastScreenPosition - finger.StartScreenPosition;
        
        Vector3 camRight = arCamera.transform.right;
        camRight.y = 0f;
        camRight.Normalize();

        Vector3 camForward = arCamera.transform.forward;
        camForward.y = 0f;
        camForward.Normalize();
        
        Vector3 worldForce = camRight * swipe.x + camForward * swipe.y;
        
        worldForce = worldForce.normalized * swipe.magnitude * ImpulsePower;
        _selectedFigureRigidBody.AddForce(worldForce, ForceMode.Impulse);
    }

    private void ChangeFigureScale()
    {
        if (Touch.activeTouches.Count != 2)
            return;
        
        var touches = Touch.activeTouches;
        
        if (touches[0].phase == TouchPhase.Moved || touches[1].phase == TouchPhase.Moved)
        {
            float distance = Vector2.Distance(touches[0].screenPosition, touches[1].screenPosition);
            float previousDistance = Vector2.Distance(touches[0].screenPosition - touches[0].delta,
                touches[1].screenPosition - touches[1].delta);
            
            float delta = distance - previousDistance;
            

            if (Mathf.Abs(delta) > 0.0f)
                delta *= 0.1f;
            else
                delta *= -0.0f;

            Vector3 scale = _selectedFigure.transform.localScale;
            scale *= (1 + delta * Sensitivity);
            _selectedFigure.transform.localScale = scale;
            
            _selectedFigureRigidBody.mass = _baseMass * scale.x * scale.y * scale.z;
        }
    }
}
