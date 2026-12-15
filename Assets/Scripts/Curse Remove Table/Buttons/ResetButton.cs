using CurseRemoveTable;
using UnityEngine;

namespace Button
{
    public class ResetButton : Button
    {
        CurseRemoveTableController m_curseRemoveTableController;

        private void Start()
        {
            m_curseRemoveTableController = FindAnyObjectByType<CurseRemoveTableController>();
        }
        protected override void Press()
        {
            m_curseRemoveTableController.ResetCurseRemoveTable();
            Debug.Log("Curse Remove Table Reset");
        }
    }
}
