using CurseRemoveTable;
using UnityEngine;

namespace Button
{
    public class ResetButton : Button
    {
        [SerializeField] CandlePoint[] m_candlePoint;

        private void Start()
        {
            m_candlePoint = FindObjectsByType<CandlePoint>();
        }
        protected override void Press()
        {
            foreach(CandlePoint candlePoint in m_candlePoint)
            {
                candlePoint.ResetCandlePoint();
            }
        }
    }
}
