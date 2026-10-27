using Player;
using UnityEngine;

namespace Object
{
    public class ObjectBase : MonoBehaviour
    {
        [Header("Flags")]
        public bool isHeld = false;

        private PickupController m_pickupController;

        private void Start()
        {
            m_pickupController = FindAnyObjectByType<PickupController>();
        }

        private void Update()
        {
            isHeld = IsObjectBeingHeld();
            
        }

        bool IsObjectBeingHeld()
        {
            if (m_pickupController.m_heldObject != null)
            {
                return m_pickupController.m_heldObject == gameObject;
            }else return false;
        }
    }
}
