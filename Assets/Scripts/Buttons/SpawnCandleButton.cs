using UnityEngine;

namespace Button
{
    public class SpawnCandleButton : Button
    {
        [SerializeField] GameObject m_materialSpawnPoint;
        [SerializeField] GameObject m_candle;

        [SerializeField] GameManager.GameManager m_gameManager;

        private void Start()
        {
            m_gameManager = FindAnyObjectByType<GameManager.GameManager>();
        }

        protected override void Press()
        {
            if(m_gameManager.m_playerMoney < m_gameManager.m_candleCost)
            {
                Debug.Log("Not enough money to spawn candle");
                return;
            }

            Transform objTrans = m_materialSpawnPoint.transform;
            GameObject instance = Instantiate(m_candle, objTrans);
            instance.transform.SetParent(null, true);

            m_gameManager.m_playerMoney -= m_gameManager.m_candleCost;
        }
    }
}
