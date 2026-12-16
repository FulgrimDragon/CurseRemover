using System.Collections;
using UnityEngine;

namespace CursedObject
{
    public class CursedObjectController : MonoBehaviour
    {
        [Header("Cursed Object Parameters")]
        public bool m_isCursed = false;
        public bool m_isBurnt = false;
        [Space(10)]
        public bool m_blueCurse = false;
        public bool m_redCurse = false;
        [Space(10)]
        [SerializeField] private float m_objectJumpForce = 0.2f;
        [SerializeField] private float m_objectJumpDuration = 0.1f;

        [Header("Cursed Object Components")]
        [SerializeField] private GameObject m_blueCurseComponent;
        [SerializeField] private GameObject m_redCurseComponent;

        [SerializeField] private GameObject m_normalModel;
        [SerializeField] private GameObject m_burntModel;

        private Rigidbody m_rigidbody;

        private void Start()
        {
            m_rigidbody = GetComponentInChildren<Rigidbody>();
            HandleStates();
        }
        private void Update()
        {
            m_isCursed = CheckIfCursed();
            HandleStates();
        }

        void HandleStates()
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

            if(m_isBurnt)
            {
                m_normalModel.SetActive(false);
                m_burntModel.SetActive(true);
            }
            else
            {
                m_normalModel.SetActive(true);
                m_burntModel.SetActive(false);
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
        public void ClenseObject()
        {
            if(m_isCursed)
            {
                m_blueCurse = false;
                m_redCurse = false;
                StartCoroutine(ObjectJumpRoutine());
            }
        }

        public void BurnObject()
        {
            if(m_isCursed)
            {
                m_blueCurse = false;
                m_redCurse = false;
                m_isBurnt = true;
                StartCoroutine(ObjectJumpRoutine());
            }
        }

        private IEnumerator ObjectJumpRoutine()
        {
            float elapsedTime = 0f;

            while(elapsedTime < m_objectJumpDuration)
            {
                m_rigidbody.AddForce(Vector3.up * m_objectJumpForce, ForceMode.Impulse);
                elapsedTime += Time.deltaTime;
                yield return null;
            }
        }
    }
}
