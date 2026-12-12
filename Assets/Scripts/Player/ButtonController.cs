using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class ButtonController : MonoBehaviour
    {
        public GameObject m_detectedButton;
        private InputAction m_interact;
        [SerializeField] private float m_detectionRange = 1f;

        private void Start()
        {
            m_interact = InputSystem.actions.FindAction("Interact");
        }

        private void Update()
        {
            DetectButton();
            if(m_interact.triggered)
            {
                PressButton();
            }
        }

        public void DetectButton()
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePos);
            RaycastHit hit;

            Debug.DrawRay(ray.origin, ray.direction * m_detectionRange, Color.green);

            if(Physics.Raycast(ray, out hit, m_detectionRange))
            {
                if(hit.collider.CompareTag("Button"))
                {
                    m_detectedButton = hit.collider.gameObject;
                }
                else
                {
                    m_detectedButton = null;
                }
            }
        }

        public void PressButton()
        {
            if (m_detectedButton != null)
            {
                m_detectedButton.GetComponent<Button.Button>().TriggerPress();
            }
        }
    }

}
