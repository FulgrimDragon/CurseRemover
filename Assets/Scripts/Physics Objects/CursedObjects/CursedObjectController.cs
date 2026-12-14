using System.Collections;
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
        [Space(10)]
        [SerializeField] private float m_CurseLiftedJumpForce = 0.2f;
        [SerializeField] private float m_CurseLiftedJumpDuration = 0.1f;

        [Header("Cursed Object Components")]
        [SerializeField] private GameObject m_blueCurseComponent;
        [SerializeField] private GameObject m_redCurseComponent;

        private Rigidbody m_rigidbody;

        private void Start()
        {
            m_rigidbody = GetComponentInChildren<Rigidbody>();
        }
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
        public void RemoveCurses()
        {
            if(m_isCursed)
            {
                m_blueCurse = false;
                m_redCurse = false;
                StartCoroutine(CurseLifedJumpRoutine());
            }
        }

        private IEnumerator CurseLifedJumpRoutine()
        {
            float elapsedTime = 0f;
            
            while(elapsedTime < m_CurseLiftedJumpDuration)
            {
                m_rigidbody.AddForce(Vector3.up * m_CurseLiftedJumpForce, ForceMode.Impulse);
                elapsedTime += Time.deltaTime;
                yield return null;
            }
        }
    }
}
