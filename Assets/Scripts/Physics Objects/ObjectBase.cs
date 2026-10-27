using Player;
using UnityEngine;

namespace Object
{
    public class ObjectBase : MonoBehaviour
    {
        [Header("Flags")]
        public bool isHeld = false;

        [SerializeField]private PickupController m_pickupController;

        private void Start()
        {
            m_pickupController = FindAnyObjectByType<PickupController>();
        }

        private void Update()
        {
            IsObjectBeingHeld();
        }

        void IsObjectBeingHeld()
        {

        }
    }
}
