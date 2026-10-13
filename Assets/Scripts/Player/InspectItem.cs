using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class InspectItem : MonoBehaviour
    {
        public bool inspectingItem = false;

        [SerializeField] Transform m_holdPoint;

        private InputAction m_inspectButton;
        private PickupController m_pickupController;

        private void Start()
        {
            m_inspectButton = InputSystem.actions.FindAction("Inspect");
            m_pickupController = GetComponent<PickupController>();
        }

        private void Update()
        {
            if (m_pickupController.isItemHeld && m_inspectButton.IsPressed())
            {
                Debug.Log("Inspecting item");
                inspectingItem = true;
                HandleItemInspection();
            }
            else
            {
                inspectingItem = false;
            }
        }

        void HandleItemInspection()
        {
            //do inspection logic here
        }
    }
}
