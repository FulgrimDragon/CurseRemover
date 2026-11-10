using UI;
using UnityEngine;
using UnityEngine.InputSystem;


namespace Player
{
    [RequireComponent(typeof(CharacterController))]
    public class FirstPersonCharacterController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float m_moveSpeed = 5f;

        [Header("Mouse Look Settings")]
        [SerializeField] private float m_mouseSensitivity = 2f;
        [SerializeField] private float m_maxLookAngle = 90f;

        private Camera m_mainCamera;
        private CharacterController m_characterController;
        private InspectItem m_inspectItem;
        private UIController m_UIController;

        private InputAction m_moveInput;

        private Vector3 m_moveDirection = Vector3.zero;
        private float m_lookAngle = 0f;
        private float m_LockedYPosition;
        [SerializeField] private bool m_lookingEnabled;

        private void Start()
        {
            m_inspectItem = GetComponentInChildren<InspectItem>();
            m_mainCamera = GetComponentInChildren<Camera>();
            m_characterController = GetComponent<CharacterController>();
            m_UIController = FindAnyObjectByType<UIController>();

            m_moveInput = InputSystem.actions.FindAction("Move");

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            m_LockedYPosition = transform.position.y;
        }

        private void Update()
        {
            Vector2 moveInput = m_moveInput.ReadValue<Vector2>();
            Vector2 mouseDelta = new Vector2(Mouse.current.delta.x.ReadValue(), Mouse.current.delta.y.ReadValue());

            HandleMovement(moveInput);

            if (!m_inspectItem.inspectingItem && !m_UIController.CompendiumActive) m_lookingEnabled = true; else m_lookingEnabled = false;

            HandleMouseLook(mouseDelta, m_lookingEnabled);

        }

        void HandleMovement(Vector2 moveInput)
        {
            Vector3 forward = transform.TransformDirection(Vector3.forward);
            Vector3 right = transform.TransformDirection(Vector3.right);

            Vector2 speed = new Vector2(moveInput.x * m_moveSpeed, moveInput.y * m_moveSpeed);

            m_moveDirection = (forward * speed.y) + (right * speed.x);

            m_moveDirection.y = 0f;

            m_characterController.Move(m_moveDirection * Time.deltaTime);

            //Lock Y
            Vector3 currentPosition = transform.position;
            currentPosition.y = m_LockedYPosition;
            transform.position = currentPosition;
        }

        void HandleMouseLook(Vector2 mouseDelta, bool mouseLookEnabled)
        {
            if (mouseLookEnabled)
            {
                m_lookAngle += -mouseDelta.y * m_mouseSensitivity;
                m_lookAngle = Mathf.Clamp(m_lookAngle, -m_maxLookAngle, m_maxLookAngle);

                m_mainCamera.transform.localRotation = Quaternion.Euler(m_lookAngle, 0f, 0f);
                transform.rotation *= Quaternion.Euler(0f, mouseDelta.x * m_mouseSensitivity, 0f);
            }
        }
    }
}
