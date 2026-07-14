using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UIHumanTypeSelectionButton : MonoBehaviour
{
    [SerializeField] private HumansTypes type;
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text text;
    
    
    private void Awake()
    {
        text.text = type.ToString();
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
        EventBus.OnHumanTypeSelected.Invoke(type);
    }
}
