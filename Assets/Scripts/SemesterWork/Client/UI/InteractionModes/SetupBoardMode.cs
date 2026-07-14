using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class SetupBoardMode : InteractionMode
{
    [Header("Setup Board Mode")]
    [SerializeField] private GameObject           markerController;
    [SerializeField] private GameObject           boardPrefab;
    [SerializeField] private GameObject           cameraObject;
    [SerializeField] private GameObject           anchorObjectPrefab;
    [SerializeField] private InputActionReference touchActionReference;
    
    [SerializeField] private ARRaycastManager     arRaycastManager;
    [SerializeField] private ARAnchorManager      arAnchorManager;
    [SerializeField] private Button               nextStepButton;
    [SerializeField] private ARPlaneManager       arPlaneManager;
    
    private bool _isBoardActive = false;
    private GameObject _previousParent;
    private Vector2 _lastTouchPosition;
    private GameObject _anchorObject;

    protected override void OnEnable()
    {
        base.OnEnable();
        markerController.SetActive(true);
        arPlaneManager.enabled = true;
    }

    protected override void OnDisable()
    {
        markerController.SetActive(false);
        arPlaneManager.enabled = false;
        base.OnDisable();
    }

    protected override void SubscribeToEvents()
    {
        touchActionReference.action.performed += OnTouchContinue;
        touchActionReference.action.canceled += OnTouchFinished;
    }

    protected override void UnsubscribeFromEvents()
    {
        touchActionReference.action.canceled -= OnTouchFinished;
        touchActionReference.action.performed -= OnTouchContinue;
    }

    private void OnTouchContinue(InputAction.CallbackContext context)
    {
        if (!context.ReadValue<Vector2>().IsPointOverUIObject())
            _lastTouchPosition = context.ReadValue<Vector2>();
    }

    private void OnTouchFinished(InputAction.CallbackContext context)
    {
        if (_isBoardActive)
        {
            boardPrefab.transform.SetParent(null);
        }
        
        
        var hit = RaycastOnTouchFinished(_lastTouchPosition);
        
        if (hit != Vector3.zero)
            CreateBoard(hit);
        
        nextStepButton.interactable = true;
    }

    private Vector3 RaycastOnTouchFinished(Vector2 touchPosition)
    {
        var hits = new List<ARRaycastHit>();
        
        arRaycastManager.Raycast(
            touchPosition, 
            hits, 
            TrackableType.Planes);

        return hits.Count > 0 ? hits[0].pose.position : Vector3.zero;
    }

    private void CreateBoard(Vector3 position)
    {
        boardPrefab.transform.position = position;
        RotateBoardToCamera();
        
        if (!_isBoardActive)
        {
            boardPrefab.SetActive(true);
            _isBoardActive = true;
            CreateAnchor();
        }
        
        boardPrefab.transform.parent = _anchorObject.transform;
    }

    private void RotateBoardToCamera()
    {
        Vector3 targetPosition = Camera.main.transform.position;
        targetPosition.y = boardPrefab.gameObject.transform.position.y;
        boardPrefab.gameObject.transform.LookAt(targetPosition);
        boardPrefab.transform.RotateAround(boardPrefab.gameObject.transform.position, Vector3.up, -90f);
    }

    private void CreateAnchor()
    {
        _anchorObject = Instantiate(anchorObjectPrefab);
    }
}
