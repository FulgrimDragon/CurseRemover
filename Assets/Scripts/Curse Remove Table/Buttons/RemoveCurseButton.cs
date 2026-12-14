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
            m_detectCursedObj.cursedObjectController.RemoveCurses();
        }
    }
}
