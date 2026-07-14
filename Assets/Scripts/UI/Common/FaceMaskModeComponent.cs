using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

public class FaceMaskModeComponent : InteractionModeComponent
{
    [Header("AR Managers")]
    [SerializeField] private ARFaceManager    arFaceManager;
    [SerializeField] private ARCameraManager  arCameraManager;
    [SerializeField] private ARRaycastManager arRaycastManager;
    [SerializeField] private ARAnchorManager  arAnchorManager;
    [Space(10)]
    
    [SerializeField] private Button           setNewMaskButton;
    
    [SerializeField] private GameObject[]     facePrefabs;

    private GameObject  _currentFaceMaskObject;
    private ARFace      _currentFace;
    private IEnumerator _faceMaskEnumerator;
    private IFaceMask   _currentFaceMaskComponent;
    
    private Quaternion _originalFaceRotation;
    
    private const float MaskMaxRotationAngleDegrees = 20.0f;
    
    
    private void Awake()
    {
        _faceMaskEnumerator = facePrefabs.GetEnumerator();
        SetNextIEnumeratorObject();
    }
    
    public override void ActivateMode()
    {
        base.ActivateMode();
        SetFrontalCamera(true);
    }

    public override void DeactivateMode()
    {
        base.DeactivateMode();
        SetFrontalCamera(false);
    }

    private void SetFrontalCamera(bool isFrontal)
    {
        arRaycastManager.enabled = !isFrontal;
        arAnchorManager.enabled = !isFrontal;

        if (isFrontal)
        {
            arCameraManager.requestedFacingDirection = CameraFacingDirection.User;
            return;
        }
        
        arCameraManager.requestedFacingDirection = CameraFacingDirection.World;
    }

    protected override void OnEnable()
    {
        arFaceManager.trackablesChanged.AddListener(OnFaceUpdated);
        setNewMaskButton.onClick.AddListener(SetNextMaskObject);
    }
    
    private void OnFaceUpdated(ARTrackablesChangedEventArgs<ARFace> eventArgs)
    {
        if (eventArgs.added.Count > 0)
        {
            _currentFace = eventArgs.added[0];
            
            CreateNewFaceMaskObject();
            
            _originalFaceRotation = _currentFace.transform.rotation;
        }

        if (eventArgs.updated.Count > 0)
        {
            float deviationAngle = Quaternion.Angle(_originalFaceRotation, _currentFace.transform.rotation);
            bool isOutOfRangeOfVisibilityAngle = deviationAngle > MaskMaxRotationAngleDegrees;
            
            if (!isOutOfRangeOfVisibilityAngle != _currentFaceMaskObject.activeSelf)
                _currentFaceMaskObject.SetActive(!isOutOfRangeOfVisibilityAngle);
        }

        if (eventArgs.removed.Count > 0)
        {
            Destroy(_currentFaceMaskObject);
            _currentFace = null;
        }
    }

    private void SetNextMaskObject()
    {
        if (_currentFace == null)
            return;

        SetNextIEnumeratorObject();
        SwitchCurrentMaskWithNewOne();
    }

    private void SetNextIEnumeratorObject()
    {
        if (!_faceMaskEnumerator.MoveNext())
        {
            _faceMaskEnumerator.Reset();
            _faceMaskEnumerator.MoveNext();
        }
    }

    private void SwitchCurrentMaskWithNewOne()
    {
        Destroy(_currentFaceMaskObject);
        CreateNewFaceMaskObject();
    }

    private void CreateNewFaceMaskObject()
    {
        _currentFaceMaskObject = Instantiate(_faceMaskEnumerator.Current as GameObject, _currentFace.transform, false);
        
        _currentFaceMaskComponent = _currentFaceMaskObject.GetComponent<IFaceMask>();
        _currentFaceMaskComponent.SetARFace(_currentFace);
    }

    protected override void OnDisable()
    {
        arFaceManager.trackablesChanged.RemoveListener(OnFaceUpdated);
        setNewMaskButton.onClick.RemoveListener(SetNextMaskObject);
    }
    
}
