using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UIModeSwitchButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField, Tooltip("Which state this button will make active")] private InteractionStates stateForSwitch;

    private void Awake()
    {
        button = GetComponent<Button>();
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
        EventBus.OnInteractionStateSelected.Invoke(stateForSwitch);
    }
}
