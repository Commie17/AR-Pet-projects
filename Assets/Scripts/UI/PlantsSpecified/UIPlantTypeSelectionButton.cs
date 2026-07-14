using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UIPlantTypeSelectionButton : MonoBehaviour
{
    [SerializeField] private PlantsTypes plantType;
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text text;
    
    
    private void Awake()
    {
        text.text = plantType.ToString();
    }

    private void OnEnable()
    {
        button.onClick.AddListener(OnButtonClicked);
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(OnButtonClicked);
    }

    private void OnButtonClicked()
    {
        EventBus.OnPlantTypeSelected.Invoke(plantType);
    }
}
