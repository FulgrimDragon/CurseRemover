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
                m_detectCursedObj.cursedObjectController.RemoveCurses();
                m_curseRemoveTableController.ResetCurseRemoveTable();
            }
        }
    }
}
