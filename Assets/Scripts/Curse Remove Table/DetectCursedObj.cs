using CursedObject;
using UnityEngine;

namespace CurseRemoveTable
{
    public class DetectCursedObj : MonoBehaviour
    {
        public bool isCursedObjInTriggerZone = false;
        public GameObject cursedObjectInZone = null;
        public CursedObjectController cursedObjectController;

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("CursedObject"))
            {
                isCursedObjInTriggerZone = true;
                cursedObjectInZone = other.gameObject;
                cursedObjectController = cursedObjectInZone.GetComponentInParent<CursedObjectController>();
            }
        }
        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("CursedObject"))
            {
                isCursedObjInTriggerZone = false;
                cursedObjectInZone = null;
                cursedObjectController = null;
            }
        }
    }
}
