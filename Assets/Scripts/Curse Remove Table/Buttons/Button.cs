using UnityEngine;

namespace Button
{
    public class Button : MonoBehaviour
    {
        public void TriggerPress()
        {
            Press();
        }
        protected virtual void Press()
        {
            Debug.Log("Button Pressed (this button does nothing)");
        }
    }
}
