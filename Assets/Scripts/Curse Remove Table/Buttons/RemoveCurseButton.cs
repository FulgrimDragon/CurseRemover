using CurseRemoveTable;
using UnityEngine;

namespace Button
{
    public class RemoveCurseButton : Button
    {
        private CurseRemoveTableController m_curseRemoveTableController;

        private void Start()
        {
            m_curseRemoveTableController = FindAnyObjectByType<CurseRemoveTableController>();
        }
        protected override void Press()
        {
            if(m_curseRemoveTableController.m_curseCanBeRemoved)
            {
                Debug.Log("Curse Removed");
            }
            else
            {
                Debug.Log("Curse Cannot Be Removed");
            }
        }
    }
}
