using Unity.VisualScripting;
using UnityEngine;

namespace Button
{
    public class RefundMaterialButton : Button
    {
        [SerializeField] DetectMaterialObject m_detectMaterialObj;

        [SerializeField] GameManager.GameManager m_gameManager;

        private void Start()
        {
            m_gameManager = FindAnyObjectByType<GameManager.GameManager>();
        }

        protected override void Press()
        {
            if(m_detectMaterialObj.materialObjectsInZone.Count > 0)
            {
                foreach(GameObject material in m_detectMaterialObj.materialObjectsInZone)
                {
                    if(material != null && material.CompareTag("Candle"))
                    {
                        Destroy(material);
                        Debug.Log("Refunded candle(s)");
                        m_gameManager.m_playerMoney += m_gameManager.m_candleSellPrice;
                    }
                }
            }
            else
            {
                Debug.Log("No materials to refund");
            }
        }
    }
}
