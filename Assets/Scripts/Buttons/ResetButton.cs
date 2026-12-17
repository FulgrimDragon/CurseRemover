using CurseRemoveTable;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Button
{
    public class ResetButton : Button
    {
        [SerializeField] CurseRemoveTableController m_curseRemoveTableController;
        [SerializeField] GameObject m_materialRefundSpawnPoint;

        [Header("Material prefabs")]
        [SerializeField] GameObject m_candleMaterial;

        [Header("Settings")]
        [SerializeField] float spawnDelay = 0.2f;

        protected override void Press()
        {
            int candlesToRefund = 0;
            for(int i = 0;i < m_curseRemoveTableController.m_candlePoints.Length;i++)
            {
                if(m_curseRemoveTableController.m_candlePoints[i].isCandleInPlace)
                {
                    candlesToRefund++;
                    //Instantiate(m_candleMaterial, m_materialRefundSpawnPoint.transform.position, m_materialRefundSpawnPoint.transform.rotation);
                }
            }
            m_curseRemoveTableController.ResetCurseRemoveTable();
            Debug.Log("Curse Remove Table Reset");

            if(candlesToRefund > 0)
            {
                StartCoroutine(RefundCandlesOverTime(candlesToRefund));
            }
        }

        private IEnumerator RefundCandlesOverTime(int count)
        {
            for(int i = 0;i < count;i++)
            {
                Instantiate(m_candleMaterial, m_materialRefundSpawnPoint.transform.position, m_materialRefundSpawnPoint.transform.rotation);
                yield return new WaitForSeconds(spawnDelay);
            }
        }
    }
}

