using System;

public interface IInteractionMode <out T> where T : Enum
{
    public void ActivateMode();
    public void DeactivateMode();
    public T GetInteractionState();
}