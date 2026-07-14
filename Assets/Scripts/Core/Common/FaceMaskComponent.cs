using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class FaceMaskComponent : MonoBehaviour, IFaceMask
{
    [SerializeField] private FaceMaskTypes faceMaskType;
    
    private ARFace _arFace;
    private Vector3 _vertexPositionRelativeToFace;
    
    public void SetARFace(ARFace face)
    {
        _arFace = face;
        transform.localScale *= 0.25f;
    }

    private void Update()
    {
        AttachToFaceVertex();
    }

    private void AttachToFaceVertex()
    {
        switch (faceMaskType)
        {
            case FaceMaskTypes.Hat:
            {
                _vertexPositionRelativeToFace = _arFace.vertices[151];
                _vertexPositionRelativeToFace.y += 0.02f;
                break;
            }
            case FaceMaskTypes.Mustache:
            {
                _vertexPositionRelativeToFace = _arFace.vertices[0];
                break;
            }
            case FaceMaskTypes.Glasses:
            {
                _vertexPositionRelativeToFace = _arFace.vertices[6];
                break;
            }
        }
        
        transform.localPosition = _vertexPositionRelativeToFace;
    }
}
