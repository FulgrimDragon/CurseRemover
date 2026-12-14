using UnityEngine;

namespace CursedObject
{
    public class CursedObjectController : MonoBehaviour
    {
        [Header("Cursed Object Parameters")]
        [SerializeField] private bool m_isCursed = false;
        [Space(10)]
        [SerializeField] private bool m_blueCurse = false;
        [SerializeField] private bool m_redCurse = false;

        [Header("Cursed Object Components")]
        [SerializeField] private GameObject m_blueCurseComponent;
        [SerializeField] private GameObject m_redCurseComponent;

        private void Update()
        {
            m_isCursed = CheckIfCursed();
            HandleCurseStates();
        }

        void HandleCurseStates()
        {
            if(m_blueCurse)
            {
                m_blueCurseComponent.SetActive(true);
            }
            else
            {
                m_blueCurseComponent.SetActive(false);
            }

            if(m_redCurse)
            {
                m_redCurseComponent.SetActive(true);
            }
            else
            {
                m_redCurseComponent.SetActive(false);
            }
        }

        bool CheckIfCursed() 
        { 
            if(m_blueCurse || m_redCurse)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
