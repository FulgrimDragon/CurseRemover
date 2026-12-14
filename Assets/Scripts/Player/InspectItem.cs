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
        private Camera m_mainCamera;

        [Header("Inspection Look Settings")]
        [SerializeField] private float m_mouseSensitivity = 2f;
        [SerializeField] private float m_zoomSpeed = 10f;
        [SerializeField] private float m_zoomAmount = 30f;

        private float m_targetFOV = 60f;

        private void Start()
        {
            m_inspectButton = InputSystem.actions.FindAction("Inspect");
            m_pickupController = GetComponent<PickupController>();
            m_mainCamera = GetComponent<Camera>();
        }

        private void Update()
        {
            if(m_pickupController.isItemHeld && m_inspectButton.IsPressed())
            {
                Debug.Log("Inspecting item");
                inspectingItem = true;
                HandleItemInspection();
                m_targetFOV = m_zoomAmount;
            }
            else
            {
                inspectingItem = false;
                m_targetFOV = 60f;
            }

            m_mainCamera.fieldOfView = Mathf.Lerp(m_mainCamera.fieldOfView, m_targetFOV, m_zoomSpeed * Time.deltaTime);
        }

        void HandleItemInspection()
        {
            Vector2 mouseDelta = new Vector2(Mouse.current.delta.x.ReadValue(), Mouse.current.delta.y.ReadValue());

            float frameRotationY = -mouseDelta.y * m_mouseSensitivity;
            float frameRotationX = mouseDelta.x * m_mouseSensitivity;
            Quaternion frameRotation = Quaternion.Euler(frameRotationY, frameRotationX, 0f);

            if(m_pickupController.m_heldObject != null)
                m_pickupController.m_heldObject.transform.localRotation *= frameRotation;
        }
    }
}
