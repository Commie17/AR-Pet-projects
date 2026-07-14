using SemesterWork.Client.UI;
using UnityEngine.Events;

namespace SemesterWork.Client
{
    public class UIEventBus
    {
        public static UnityAction<StatesOfInteraction> OnStateChange;
    }
}