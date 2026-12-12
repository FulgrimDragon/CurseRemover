using CurseRemoveTable;
using UnityEngine;

namespace CurseRemoveTable
{
    public class CurseRemoveTableController : MonoBehaviour
    {
        [SerializeField] private GameObject[] m_candlePoints;
        [SerializeField] private CandlePoint[] m_candlePointScripts;

        void Start()
        {
            m_candlePointScripts = new CandlePoint[m_candlePoints.Length];
            for(int i = 0;i < m_candlePoints.Length;i++)
            {
                m_candlePointScripts[i] = m_candlePoints[i].GetComponent<CandlePoint>();
            }
        }

        void Update()
        {
            CheckForBlueCurse();
        }

        void CheckForBlueCurse()
        {
            if(m_candlePointScripts[1].isCandleInPlace && m_candlePointScripts[4].isCandleInPlace && m_candlePointScripts[7].isCandleInPlace)
            {
                Debug.Log("Blue Curse Can be Removed");
            }
        }
    }
}
