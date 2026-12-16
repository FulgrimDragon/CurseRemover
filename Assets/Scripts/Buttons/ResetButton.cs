using CurseRemoveTable;
using UnityEngine;

namespace Button
{
    public class ResetButton : Button
    {
        [SerializeField] CurseRemoveTableController m_curseRemoveTableController;

        protected override void Press()
        {
            m_curseRemoveTableController.ResetCurseRemoveTable();
            Debug.Log("Curse Remove Table Reset");
        }
    }
}
