using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class PickupController : MonoBehaviour
    {
        [Header("Flags")]
        public bool isItemHeld = false;
        public GameObject m_heldObject;

        [Header("Pickup Settings")]
        [SerializeField] Transform m_holdPoint;
        private Rigidbody m_heldObjectRB;

        [Header("Physics Parameters")]
        [SerializeField] private float m_pickupRange = 5f;
        [SerializeField] private float m_pickupForce = 5f;
        [SerializeField] private float m_snappiness = 10f;
        [SerializeField] private float m_rotationSpeed = 10f;

        private InputAction m_pickupInput;
        private InspectItem m_inspectItem;

        private void Start()
        {
            m_pickupInput = InputSystem.actions.FindAction("Interact");
            m_inspectItem = GetComponent<InspectItem>();
        }

        private void Update()
        {
            if(m_pickupInput.triggered)
            {
                if(m_heldObject == null)
                {
                    RaycastHit hit;
                    if(Physics.Raycast(transform.position, transform.forward, out hit, m_pickupRange, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                    {

                        TryPickup(hit.transform.gameObject);

                    }
                }
                else
                {
                    Drop();
                }
            }
        }

        private void FixedUpdate()
        {

            if(m_heldObject != null)
            {
                MoveHeldObject();
                if (!m_inspectItem.inspectingItem)
                {
                    RotateTowardsPlayer();
                }
                isItemHeld = true;
            }
            else
            {
                isItemHeld= false;
            }

        }

        void TryPickup(GameObject pickObj)
        {
            if(pickObj.TryGetComponent<Rigidbody>(out m_heldObjectRB))
            {
                m_heldObject = pickObj;

                m_heldObjectRB.useGravity = false;
                m_heldObjectRB.linearDamping = 15;
                m_heldObjectRB.angularDamping = 15;
            }
        }

        public void Drop()
        {
            m_heldObjectRB.useGravity = true;
            m_heldObjectRB.linearDamping = 0;
            m_heldObjectRB.angularDamping = 0.05f;

            m_inspectItem.inspectingItem = false;
            m_heldObject = null;
        }

        void MoveHeldObject()
        {
            Vector3 targetDirection = m_holdPoint.position - m_heldObject.transform.position;
            float distance = targetDirection.magnitude;

            if(distance > 0.01f)
            {
                Vector3 targetVelocity = targetDirection * m_snappiness;

                m_heldObjectRB.linearVelocity = Vector3.Lerp(m_heldObjectRB.linearVelocity, targetVelocity, Time.fixedDeltaTime * m_pickupForce);
            }
            else
            {
                m_heldObjectRB.linearVelocity = Vector3.zero;
            }
        }

        void RotateTowardsPlayer()
        {

            Vector3 lookDirection = transform.position - m_heldObject.transform.position;


            if(lookDirection.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(lookDirection);

                Quaternion smoothedRotation = Quaternion.Slerp(m_heldObjectRB.rotation, targetRotation, Time.fixedDeltaTime * m_rotationSpeed);

                m_heldObjectRB.MoveRotation(smoothedRotation);
            }
        }
    }
}
