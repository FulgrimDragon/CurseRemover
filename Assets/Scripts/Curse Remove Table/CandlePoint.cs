using Object.Material;
using Player;
using UnityEngine;

namespace CurseRemoveTable
{
    public class CandlePoint : MonoBehaviour
    {
        [Header("Flags")]
        public bool isCandleInPlace = false;

        private PickupController m_pickupController;
        private GameObject m_candleObject;

        private void Start()
        {
            m_pickupController = FindAnyObjectByType<PickupController>();
            m_candleObject = transform.GetChild(0).gameObject;
            m_candleObject.SetActive(false);
        }

        public void ResetCandlePoint()
        {
            isCandleInPlace = false;
            m_candleObject.SetActive(false);
        }

        private void OnTriggerEnter(Collider other)
        {
            if(other.CompareTag("Candle"))
            {
                ObjectCandle candle = other.GetComponent<ObjectCandle>();
                if(candle != null)  m_pickupController.Drop(); 

                Destroy(other.gameObject);

                m_candleObject.SetActive(true);

                isCandleInPlace = true;

                Debug.Log("Candle is in place");
            }
        }
    }
}
