using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class ControlHoldDistance : MonoBehaviour
    {
        [SerializeField] Transform m_holdPoint;

        [Header("Scroll Settings")]
        [SerializeField] private float m_defaultDistance = 1.5f;
        [SerializeField] private float m_maxDistance = 1.5f;
        [SerializeField] private float m_minDistance = 0.4f;
        [SerializeField] private float m_scrollIncriment = 0.1f;

        private float m_currentDistance;

        private InputAction m_scrollDown;
        private InputAction m_scrollUp;
        private PickupController m_pickUpController;

        private void Start()
        {
            m_scrollDown = InputSystem.actions.FindAction("ScrollDown");
            m_scrollUp = InputSystem.actions.FindAction("ScrollUp");
            m_pickUpController = GetComponent<PickupController>();

        }

        private void Update()
        {
            if(m_pickUpController.isItemHeld == true)
            {
                HandleScrolling();
            }else
            {
                m_currentDistance = m_defaultDistance;
                m_holdPoint.localPosition = new Vector3(m_holdPoint.localPosition.x, m_holdPoint.localPosition.y, m_currentDistance);
            }
        }

        void HandleScrolling()
        {
            m_currentDistance = m_holdPoint.localPosition.z;

            if (m_scrollDown.triggered && m_currentDistance >= m_minDistance)
            {
                m_currentDistance -= m_scrollIncriment;

                if(m_currentDistance < m_minDistance )
                {
                    m_currentDistance = m_minDistance;
                }

                m_holdPoint.localPosition = new Vector3(m_holdPoint.localPosition.x, m_holdPoint.localPosition.y, m_currentDistance);


            }

            if (m_scrollUp.triggered && m_currentDistance <= m_maxDistance)
            {
                m_currentDistance += m_scrollIncriment;

                if(m_currentDistance > m_maxDistance)
                {
                    m_currentDistance = m_maxDistance;
                }

                m_holdPoint.localPosition = new Vector3(m_holdPoint.localPosition.x, m_holdPoint.localPosition.y, m_currentDistance);
            }

        }
    }
}
