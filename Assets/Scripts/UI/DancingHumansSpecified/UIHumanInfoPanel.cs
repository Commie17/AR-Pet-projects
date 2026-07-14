using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIHumanInfoPanel : MonoBehaviour
{
    [Header("Dancing humans parameters UI fields")]
    [SerializeField] private Slider energySlider;
    [SerializeField] private TMP_Text speedText;
    [SerializeField] private TMP_Text danceTypeText;
    
    private IDancingHuman _selectedDancingHuman;

    private void LateUpdate()
    {
        if(_selectedDancingHuman is not null)
            UpdateInfo();
    }
    
    private void UpdateInfo()
    {
        energySlider.value = _selectedDancingHuman.GetEnergy();
        speedText.text = "Speed: " + _selectedDancingHuman.GetSpeed() + "X";
        danceTypeText.text = "Dance type is " + _selectedDancingHuman.GetDanceType();
    }

    public void SetDancingHuman(IDancingHuman dancingHuman)
    {
        _selectedDancingHuman = dancingHuman;
        UpdateInfo();
    }
}