using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ImageRecognizingModeComponent : InteractionModeComponent
{
    [SerializeField] private ARTrackedImageManager arTrackedImageManager;
    [SerializeField] private List<GameObject>      objectsForPlacement;

    private int _refImageCount;
    
    private readonly IDictionary<string, GameObject> _placeableImagesDictionary = new Dictionary<string, GameObject>();
    private IReferenceImageLibrary                   _referenceImageLibrary;

    protected override void OnEnable()
    {
        arTrackedImageManager.trackablesChanged.AddListener(OnTrackedImagesChanged);
    }

    protected override void OnDisable()
    {
        arTrackedImageManager.trackablesChanged.RemoveListener(OnTrackedImagesChanged);
    }

    private void Start()
    {
        _referenceImageLibrary = arTrackedImageManager.referenceLibrary;
        _refImageCount = _referenceImageLibrary.count;
        LoadObjectsToDictionary();
    }

    private void LoadObjectsToDictionary()
    {
        for (int i = 0; i < _refImageCount; ++i)
        {
            GameObject newOverlay = new GameObject();
            newOverlay = objectsForPlacement[i];

            if (objectsForPlacement[i].gameObject.scene.rootCount == 0)
            {
                newOverlay = Instantiate(objectsForPlacement[i], transform.localPosition, Quaternion.identity);
            }
            
            _placeableImagesDictionary.Add(_referenceImageLibrary[i].name, newOverlay);
            Debug.Log($"[IMAGE DETECTION] {_placeableImagesDictionary[_referenceImageLibrary[i].name]}");
            newOverlay.SetActive(false);
        }
        
        Debug.Log(_placeableImagesDictionary.Count);
    }

    private void OnTrackedImagesChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        if (args.added.Count > 0)
        {
            foreach (var image in args.added)
            {
                Debug.Log($"[IMAGE DETECTION] On Tracked Images Changed: {image.referenceImage.name}");
                ActivateTrackedImage(image.referenceImage.name);
            }
        }

        if (args.updated.Count > 0)
        {
            foreach (var image in args.updated)
            {
                UpdateTrackedImage(image);
            }
        }

        if (args.removed.Count > 0)
        {
            foreach (var image in args.removed)
            {
                Destroy(image.Value.gameObject);
            }
        }
    }
    private void ActivateTrackedImage(string imageName)
    {
        if (!_placeableImagesDictionary.ContainsKey(imageName))
            return;
        Debug.Log($"[IMAGE DETECTION] Activating tracked image: {imageName}");
        _placeableImagesDictionary[imageName].SetActive(true);
        _placeableImagesDictionary[imageName].transform.localScale = new Vector3(0.001f, 0.001f, 0.001f); 
    }
    
    private void UpdateTrackedImage(ARTrackedImage image)
    {
        if (!_placeableImagesDictionary.ContainsKey(image.referenceImage.name))
            return;
        
        if(image.trackingState == TrackingState.Tracking)
        {
            _placeableImagesDictionary[image.referenceImage.name].SetActive(true);
            _placeableImagesDictionary[image.referenceImage.name].transform.position = image.transform.position;
            _placeableImagesDictionary[image.referenceImage.name].transform.rotation = image.transform.rotation;
        }
        else
        {
            _placeableImagesDictionary[image.referenceImage.name].SetActive(false);
        }
    }


}
