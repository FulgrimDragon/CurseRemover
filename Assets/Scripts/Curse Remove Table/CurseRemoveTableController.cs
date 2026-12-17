using CursedObject;
using CurseRemoveTable;
using UnityEngine;

namespace CurseRemoveTable
{
    public class CurseRemoveTableController : MonoBehaviour
    {
        [SerializeField] private CandlePoint[] m_candlePoints;
        [SerializeField] private DetectCursedObj m_detectCursedObj;

        private CursedObjectController m_cursedObjectController;
        public bool m_curseCanBeRemoved = false;

        void Update()
        {
            bool previousState = m_curseCanBeRemoved;

            bool hasCursedObject = CheckForCursedObject();
            bool hasCorrectCandles = CheckCurseCandles();

            m_curseCanBeRemoved = hasCursedObject && hasCorrectCandles;

            if(m_curseCanBeRemoved && !previousState)
            {
                Debug.Log("Curse can be removed");
            }
        }
        bool CheckForCursedObject()
        {
            if(m_detectCursedObj != null && m_detectCursedObj.isCursedObjInTriggerZone)
            {
                m_cursedObjectController = m_detectCursedObj.cursedObjectController;
                return m_cursedObjectController != null;
            }

            m_cursedObjectController = null;
            return false;
        }

        private bool CheckCurseCandles()
        {
            if(m_cursedObjectController == null)
                return false;

            bool blue = m_cursedObjectController.m_blueCurse;
            bool red = m_cursedObjectController.m_redCurse;

            if(blue && red)
            {
                return HasExactCandles(0, 1, 3, 4, 5, 7);
            }
            if(blue)
            {
                return HasExactCandles(1, 4, 7);
            }
            if(red)
            {
                return HasExactCandles(0, 3, 5);
            }

            return false;
        }

        private bool HasExactCandles(params int[] requiredIndices)
        {
            for(int i = 0;i < m_candlePoints.Length;i++)
            {
                bool shouldHaveCandle = System.Array.IndexOf(requiredIndices, i) >= 0;

                if(m_candlePoints[i].isCandleInPlace != shouldHaveCandle)
                {
                    return false;
                }
            }
            return true;
        }
        public void ResetCurseRemoveTable()
        {
            foreach(CandlePoint candlePoints in m_candlePoints)
            {
                candlePoints.ResetCandlePoint();
            }
            m_cursedObjectController = null;
            m_curseCanBeRemoved = false;
        }

        //bool CheckForBlueCurse()
        //{
        //    if(m_cursedObjectController != null && m_cursedObjectController.m_blueCurse)
        //    {
        //        if(m_candlePoints[1].isCandleInPlace && m_candlePoints[4].isCandleInPlace && m_candlePoints[7].isCandleInPlace)
        //        {
        //            Debug.Log("Blue Curse can be removed");
        //            return true;

        //        }
        //    }
        //    return false;
        //}

        //bool CheckForRedCurse()
        //{
        //    if(m_cursedObjectController != null && m_cursedObjectController.m_redCurse)
        //    {
        //        if(m_candlePoints[0].isCandleInPlace && m_candlePoints[3].isCandleInPlace && m_candlePoints[5].isCandleInPlace)
        //        {
        //            Debug.Log("Red Curse can be removed");
        //            return true;
        //        }
        //    }
        //    return false;
        //}

    }
}
