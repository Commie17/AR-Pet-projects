using System;
using System.Collections;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class FigureComponent : MonoBehaviour
{
    [SerializeField] private FiguresTypes figureName;
    [SerializeField] private string figureDescription;
    [SerializeField] private MeshRenderer meshRenderer;
    
    private float _speedForDestroyingFigure = 2.5f;
    private Material _temporaryMaterial;
    private Material _originalMaterial;
    private readonly float _speedOfDisrupting = 0.8f;
    
    
    public string GetFigureDescription() => figureDescription;
    public string GetFigureName() => Enum.GetName(typeof(FiguresTypes), figureName);
    public FiguresTypes GetFigureType() => figureName;

    private void Awake() => _originalMaterial =  meshRenderer.sharedMaterial;

    private void OnEnable()
    {
        _temporaryMaterial = new Material(meshRenderer.sharedMaterial);
        meshRenderer.material = _temporaryMaterial;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        Destroy(_temporaryMaterial);
        meshRenderer.sharedMaterial = _originalMaterial;
    }

    private void OnCollisionEnter(Collision other)
    {
        if (!other.gameObject.TryGetComponent(out FigureComponent figureComponent))
            return;
        
        if (figureName != FiguresTypes.Sphere && figureComponent.GetFigureType() != FiguresTypes.Sphere)
            return;
        
        if(other.relativeVelocity.sqrMagnitude > _speedForDestroyingFigure)
            StartCoroutine(DestroyFigure());
    }

    private IEnumerator DestroyFigure()
    {
        Color color = _temporaryMaterial.color;
        
        while (_temporaryMaterial.color.a > 0.0f)
        {
            color.a -= Time.deltaTime * _speedOfDisrupting;
            color.a = Mathf.Max(0f, color.a);
            _temporaryMaterial.SetColor("_BaseColor", color);
            yield return null;
        }
        
        Destroy(gameObject);
        yield break;
    }
}
