using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public static class Vector2Extensions
{
    private static readonly PointerEventData DummyPointer = new (EventSystem.current);
    private static readonly List<RaycastResult> RaycastResults = new ();

    /// <summary>
    /// Проверяет, находится ли точка (в экранных координатах) над UI-объектом.
    /// </summary>
    public static bool IsPointOverUIObject(this Vector2 screenPosition)
    {
        DummyPointer.position = screenPosition;
        RaycastResults.Clear();
        
        EventSystem.current.RaycastAll(DummyPointer, RaycastResults);
        
        return RaycastResults.Count > 0;
    }
}