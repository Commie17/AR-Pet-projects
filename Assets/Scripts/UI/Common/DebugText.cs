using TMPro;
using UnityEngine;

public class DebugText : MonoBehaviour
{
    [SerializeField] private TMP_Text dancingHumanDebug;

    private IDancingHuman _dancingHuman = null;
    
    void Update()
    {
        if (_dancingHuman != null)
        {
            dancingHumanDebug.text = "DanceType: " + _dancingHuman.GetDanceType() + " Speed: " + _dancingHuman.GetSpeed() + " Energy: " + _dancingHuman.GetEnergy();;
        }
    }

    public void SetDancingHuman(IDancingHuman dancingHuman)
    {
        _dancingHuman = dancingHuman;
    }
}
