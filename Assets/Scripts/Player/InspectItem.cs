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

        private float m_mouseSensitivity = 2f;
        private float m_rotationAngleY = 0f;
        private float m_rotationAngleX = 0f;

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
            Vector2 mouseDelta = new Vector2(Mouse.current.delta.x.ReadValue(), Mouse.current.delta.y.ReadValue());

            float frameRotationY = -mouseDelta.y * m_mouseSensitivity;
            float frameRotationX = mouseDelta.x * m_mouseSensitivity;
            Quaternion frameRotation = Quaternion.Euler(frameRotationY, frameRotationX, 0f);

            m_pickupController.m_heldObject.transform.localRotation *= frameRotation;
        }
    }
}
