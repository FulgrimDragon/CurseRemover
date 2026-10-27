using Object.Material;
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
                ObjectCandle candle = other.GetComponent<ObjectCandle>();
                if (candle != null)
                {
                    // DO THING
                }
            }
        }
    }
}