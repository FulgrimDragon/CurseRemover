using CursedObject;
using CurseRemoveTable;
using UnityEngine;

namespace Button
{
    public class RemoveCurseButton : Button
    {
        DetectCursedObj m_detectCursedObj;
        CurseRemoveTableController m_curseRemoveTableController;

        private void Start()
        {
            m_detectCursedObj = FindAnyObjectByType<DetectCursedObj>();
            m_curseRemoveTableController = FindAnyObjectByType<CurseRemoveTableController>();
        }


        protected override void Press()
        {
            if(m_curseRemoveTableController.m_curseCanBeRemoved)
            {
                m_detectCursedObj.cursedObjectController.ClenseObject();
                m_curseRemoveTableController.ResetCurseRemoveTable();
                Debug.Log("Curses removed from object");
            }
            else
            {
                m_detectCursedObj.cursedObjectController.BurnObject();
                m_curseRemoveTableController.ResetCurseRemoveTable();
                Debug.Log("burnt object, wrong ritual");
            }
        }
    }
}
