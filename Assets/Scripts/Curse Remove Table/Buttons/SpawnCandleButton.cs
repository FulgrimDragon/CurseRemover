using UnityEngine;

namespace Button
{
    public class SpawnCandleButton : Button
    {
        [SerializeField] GameObject m_materialSpawnPoint;
        [SerializeField] GameObject m_candle;

        protected override void Press()
        {
            Transform objTrans = m_materialSpawnPoint.transform;
            GameObject instance = Instantiate(m_candle, objTrans);
            instance.transform.SetParent(null, true);
        }
    }
}
