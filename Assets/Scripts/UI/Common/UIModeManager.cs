using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using Debug = UnityEngine.Debug;

public enum ManagerStates
{
    ImageDetection = InteractionStates.ImageRecognizing,
    FacesDetection
}

public class UIModeManager : MonoBehaviour
{
    [Header("AR Managers")]
    [SerializeField] private ARPlaneManager        arPlaneManager;
    [SerializeField] private ARAnchorManager       arAnchorManager;
    [SerializeField] private ARTrackedImageManager arTrackedImageManager;
    [SerializeField] private ARFaceManager         arFaceManager;
    
    [Header("UI Modes")]
    [SerializeField] private GameObject[]      uiObjects;
    [SerializeField] private InteractionStates startMode;
    [SerializeField] private GameObject        hintPanel;
    
    private readonly Dictionary<InteractionStates, IInteractionMode<InteractionStates>> _uiModesObjects = new ();
    private IInteractionMode<InteractionStates>                                         _currentInteractionMode;

    private bool _isPlaneDetected = false;

    private void Start()
    {
        CollectIInteractionModes();
        OnManagerStateChanged(startMode);
    }
    
    private void CollectIInteractionModes()
    {
        foreach (var interactionMode in uiObjects)
        {
            var modeSwitcher = interactionMode.GetComponent<IInteractionMode<InteractionStates>>();
            _uiModesObjects.Add(modeSwitcher.GetInteractionState(), modeSwitcher);
        }
    }

    private void SetupStartMode()
    {
        if (_isPlaneDetected)
            return;
        
        _isPlaneDetected = true;
        
        foreach (var mode in _uiModesObjects)
        {
            mode.Value.DeactivateMode();
        }
        
        if (!_uiModesObjects.TryGetValue(startMode, out _currentInteractionMode))
            throw new NullReferenceException(
                $"$[UI MODE MANAGER] CollectIInteractionModes() : No IInteractionMode found for the start {startMode.ToString()} mode]");

        _currentInteractionMode.ActivateMode();
        
    }

    private void OnValidate()
    {
        ValidateListOfInteractionModes();
    }

    private void ValidateListOfInteractionModes()
    {
        for (int i = 0; i < uiObjects.Length; ++i)
        {
            if (uiObjects[i] == null)
            {
                continue;
            }
            
            if (!uiObjects[i].TryGetComponent(out IInteractionMode<InteractionStates> interactionMode))
            {
                Debug.LogError("[UI Mode Manager] Element " + i + " doesn't contain IInteractionMode component");
                uiObjects[i] = null;
            }
        }
    }

    private void OnDisable()
    {
        EventBus.OnInteractionStateSelected -= OnInteractionModeChanged;
        arPlaneManager.trackablesChanged.RemoveListener(OnPlanesChanged);
        arAnchorManager.trackablesChanged.RemoveListener(OnAnchorsChanged);
    }

    private void OnEnable()
    {
        EventBus.OnInteractionStateSelected += OnInteractionModeChanged;
        arPlaneManager.trackablesChanged.AddListener(OnPlanesChanged);
        arAnchorManager.trackablesChanged.AddListener(OnAnchorsChanged);
    }

    private void OnInteractionModeChanged(InteractionStates interactionMode)
    {
        _currentInteractionMode.DeactivateMode();
        
        if(!_uiModesObjects.TryGetValue(interactionMode, out _currentInteractionMode))
            throw new NullReferenceException($"[UI MODE MANAGER] OnInteractionModeChanged() : No IInteractionMode found for the {interactionMode.ToString()} mode]");
        
        _currentInteractionMode = _uiModesObjects[interactionMode];
        _currentInteractionMode.ActivateMode();
        OnManagerStateChanged(interactionMode);
    }

    private void OnPlanesChanged(ARTrackablesChangedEventArgs<ARPlane> args)
    {
        if (args.added.Count > 0)
        {
            foreach (var plane in args.added)
            {
                Debug.Log($"[UI MODE MANAGER] Plane {plane.name} added");
            }
        }

        if (args.removed.Count > 0)
        {
            foreach (var plane in args.removed)
            {
                Debug.Log($"[UI MODE MANAGER] Plane {plane.Value.name} removed");
            }
        }
        
        hintPanel.SetActive(false);
        SetupStartMode();
    }

    private void OnAnchorsChanged(ARTrackablesChangedEventArgs<ARAnchor> args)
    {
        if (args.added.Count > 0)
        {
            foreach (var anchor in args.added)
            {
                Debug.Log($"[UI MODE MANAGER] Anchor {anchor.name} added");
            }
        }

        if (args.removed.Count > 0)
        {
            foreach (var anchor in args.removed)
            {
                Debug.Log($"[UI MODE MANAGER] Anchor {anchor.Value.name} added");
            }
        }
    }

    private void OnManagerStateChanged(InteractionStates interactionState)
    {
        switch ((int)interactionState)
        {
            case (int) ManagerStates.ImageDetection:
            {
                ShowPlanes(false);
                ShowImages(true);
                ShowFaceMask(false);
                break;
            }

            case (int)ManagerStates.FacesDetection:
            {
                ShowPlanes(false);
                ShowImages(false);
                ShowFaceMask(true);
                break;
            }

            default:
            {
                ShowPlanes(true);
                ShowImages(false);
                ShowFaceMask(false);
                break;
            }
        }
    }
    
    private void ShowPlanes(bool state)
    {
        foreach (ARPlane plane in arPlaneManager.trackables)
            plane.gameObject.SetActive(state);
        arPlaneManager.enabled = state;
    }

    private void ShowImages(bool state)
    {
        foreach (ARTrackedImage trackedImage in arTrackedImageManager.trackables)
            trackedImage.gameObject.SetActive(state);
        arTrackedImageManager.enabled = state;
    }
    
    private void ShowFaceMask(bool state)
    {
        foreach (ARFace face in arFaceManager.trackables)
            face.gameObject.SetActive(state);
        arFaceManager.enabled = state;
    }
}
