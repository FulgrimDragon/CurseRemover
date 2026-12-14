using UnityEngine;

namespace CurseRemoveTable
{
    public class DetectCursedObj : MonoBehaviour
    {
        public bool isCursedObjInTriggerZone = false;

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("CursedObject"))
            {
                isCursedObjInTriggerZone = true;
            }
        }
    }
}
