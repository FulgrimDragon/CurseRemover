using CursedObject;
using CurseRemoveTable;
using UnityEngine;

namespace CurseRemoveTable
{
    public class CurseRemoveTableController : MonoBehaviour
    {
        [SerializeField] private CandlePoint[] m_candlePoints;
        private DetectCursedObj m_detectCursedObj;
        private CursedObjectController m_cursedObjectController;

        public bool m_curseCanBeRemoved = false;

        private void Start()
        {
            m_detectCursedObj = FindAnyObjectByType<DetectCursedObj>();
        }

        void Update()
        {
            if(CheckForCursedObject())
                CheckForBlueCurse();
           else m_curseCanBeRemoved = false;
        }

        bool CheckForCursedObject()
        {
            if(m_detectCursedObj.isCursedObjInTriggerZone)
            {
                Debug.Log("Cursed Object On Table");
                m_cursedObjectController = m_detectCursedObj.cursedObjectController;
                return true;
            }
            return false;
        }

        void CheckForBlueCurse()
        {
            if(m_candlePoints[1].isCandleInPlace && m_candlePoints[4].isCandleInPlace && m_candlePoints[7].isCandleInPlace)
            {
                Debug.Log("Blue Curse candles in place");
                if(m_cursedObjectController.m_blueCurse)
                {
                    Debug.Log("Blue curse can be removed");
                    m_curseCanBeRemoved = true;
                }
            }
            else
            {
                m_curseCanBeRemoved = false;
            }
        }

        public void ResetCurseRemoveTable()
        {
            foreach(CandlePoint candlePoints in m_candlePoints)
            {
                candlePoints.ResetCandlePoint();
            }
        }
    }
}
