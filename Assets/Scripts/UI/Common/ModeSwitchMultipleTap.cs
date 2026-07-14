using Lean.Touch;
using UnityEngine;

public class ModeSwitchMultipleTap : MonoBehaviour
{
    [SerializeField] private InteractionStates interactionStateForSwitch;

    private void OnEnable()
    {
        LeanTouch.OnFingerTap += Switch;
    }

    private void OnDisable()
    {
        LeanTouch.OnFingerTap -= Switch;
    }

    private void Switch(LeanFinger finger)
    {
        if (finger.TapCount == 2)
            EventBus.OnInteractionStateSelected(interactionStateForSwitch);
    }
}
