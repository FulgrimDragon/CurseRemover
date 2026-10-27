using UnityEngine;

namespace CurseRemoveTable
{
    public class CandlePoint : MonoBehaviour
    {
        [Header("Flags")]
        public bool isCandleInPlace = false;

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Candle"))
            {

            }
        }
    }
}