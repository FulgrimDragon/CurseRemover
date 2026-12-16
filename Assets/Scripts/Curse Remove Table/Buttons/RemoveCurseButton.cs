using CursedObject;
using CurseRemoveTable;
using UnityEngine;

namespace Button
{
    public class RemoveCurseButton : Button
    {
        [SerializeField] DetectCursedObj m_detectCursedObj;
        [SerializeField] CurseRemoveTableController m_curseRemoveTableController;

        protected override void Press()
        {
            if(m_detectCursedObj.cursedObjectController != null)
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
            else
            {
                Debug.Log("No cursed object in trigger zone or object is already cleansed/burnt");
            }

            
        }
    }
}
