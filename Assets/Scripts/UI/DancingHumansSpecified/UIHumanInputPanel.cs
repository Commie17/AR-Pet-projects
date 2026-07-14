using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIHumanInputPanel : MonoBehaviour
{
    [Header("Dancing humans parameters management UI")]
    [SerializeField] private Button changeDanceTypeButton;
    [SerializeField] private TMP_Dropdown changeSpeedDropdown;
    
    private IDancingHuman _selectedDancingHuman;

    private readonly float _step                 = 0.5f;
    private readonly float _dancingSpeedModifier = 1.0f;

    private int _counter;
    private readonly int _dividerForCounter = Enum.GetValues(typeof(HumansTypes)).Length;

    public void SetDancingHuman(IDancingHuman dancingHuman)
    {
        _selectedDancingHuman = dancingHuman;
        _counter = (int)dancingHuman.GetDanceType();
    }

    private void OnEnable()
    {
        SubscribeOnEvents();
    }

    private void SubscribeOnEvents()
    {
        changeSpeedDropdown.onValueChanged.AddListener(OnSpeedChanged);
        changeDanceTypeButton.onClick.AddListener(OntAnimationChanged);
    }

    private void OnDisable()
    {
        UnsubscribeFromEvents();
    }

    private void UnsubscribeFromEvents()
    {
        changeSpeedDropdown.onValueChanged.RemoveAllListeners();
        changeDanceTypeButton.onClick.RemoveAllListeners();
    }

    private void OnSpeedChanged(int value)
    {
        _selectedDancingHuman.SetSpeed(_dancingSpeedModifier + _step * value);
    }

    private void OntAnimationChanged()
    {
        _counter = (_counter + 1) % _dividerForCounter;
        _selectedDancingHuman.SetDanceType((HumansTypes)_counter);
    }
}
