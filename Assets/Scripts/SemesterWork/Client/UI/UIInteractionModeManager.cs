using System;
using System.Collections.Generic;
using SemesterWork.Client;
using SemesterWork.Client.UI;
using UnityEngine;

public class UIInteractionModeManager : MonoBehaviour
{
    [Header("UI Modes")]
    [SerializeField] private GameObject[]        uiObjects;
    [SerializeField] private StatesOfInteraction startMode;

    private readonly Dictionary<StatesOfInteraction, IInteractionMode<StatesOfInteraction>> _uiModesObjects = new ();
    private IInteractionMode<StatesOfInteraction>                                           _currentInteractionMode;
    
    public static UIInteractionModeManager Instance { get; private set; }
    
    private void Start()
    {
        if (Instance == null)
            Instance = this;
        
        CollectIInteractionModes();
        SetupStartMode();
    }
    
    private void CollectIInteractionModes()
    {
        foreach (var interactionMode in uiObjects)
        {
            var modeSwitcher = interactionMode.GetComponent<IInteractionMode<StatesOfInteraction>>();
            _uiModesObjects.Add(modeSwitcher.GetInteractionState(), modeSwitcher);
        }
    }
    
    private void SetupStartMode()
    {
        foreach (var mode in _uiModesObjects)
        {
            mode.Value.DeactivateMode();
        }
        
        if (!_uiModesObjects.TryGetValue(startMode, out _currentInteractionMode))
            throw new NullReferenceException(
                $"$[UI MODE MANAGER] CollectIInteractionModes() : No IInteractionMode found for the start {startMode.ToString()} mode]");

        _currentInteractionMode.ActivateMode();
        
    }
    
    private void OnInteractionModeChanged(StatesOfInteraction interactionMode)
    {
        if (interactionMode == _currentInteractionMode.GetInteractionState())
            return;
        
        _currentInteractionMode.DeactivateMode();
        
        if(!_uiModesObjects.TryGetValue(interactionMode, out _currentInteractionMode))
            throw new NullReferenceException($"[UI MODE MANAGER] OnInteractionModeChanged() : No IInteractionMode found for the {interactionMode.ToString()} mode]");
        
        _currentInteractionMode = _uiModesObjects[interactionMode];
        _currentInteractionMode.ActivateMode();
    }
    
    private void OnDisable()
    {
        UIEventBus.OnStateChange -= OnInteractionModeChanged;
    }

    private void OnEnable()
    {
        UIEventBus.OnStateChange += OnInteractionModeChanged;
    }
}
