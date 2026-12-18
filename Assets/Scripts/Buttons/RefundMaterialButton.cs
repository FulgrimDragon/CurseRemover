using Abertay.Analytics;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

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

                        Dictionary<string, object> RefundedCandleData = new Dictionary<string, object>();
                        RefundedCandleData.Add("Refunded Candle for ", m_gameManager.m_candleSellPrice);
                        RefundedCandleData.Add("Player Money remaining ", m_gameManager.m_playerMoney);
                        AnalyticsManager.SendCustomEvent("Refunded candles", RefundedCandleData);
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
