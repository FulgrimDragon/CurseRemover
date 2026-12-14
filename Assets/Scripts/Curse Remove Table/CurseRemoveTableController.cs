using CurseRemoveTable;
using UnityEngine;

namespace CurseRemoveTable
{
    public class CurseRemoveTableController : MonoBehaviour
    {
        [SerializeField] private CandlePoint[] m_candlePoints;
        private DetectCursedObj m_detectCursedObj;

        public bool m_curseCanBeRemoved = false;

        private void Start()
        {
            m_detectCursedObj = FindAnyObjectByType<DetectCursedObj>();
        }

        void Update()
        {
            if(CheckForCursedObject())
                CheckForBlueCurse();
        }

        bool CheckForCursedObject()
        {
            if(m_detectCursedObj.isCursedObjInTriggerZone)
            {
                Debug.Log("Cursed Object On Table");
                return true;
            }
            return false;
        }

        void CheckForBlueCurse()
        {
            if(m_candlePoints[1].isCandleInPlace && m_candlePoints[4].isCandleInPlace && m_candlePoints[7].isCandleInPlace)
            {
                Debug.Log("Blue curse can be removed");
                m_curseCanBeRemoved = true;
            }
        }
    }
}
