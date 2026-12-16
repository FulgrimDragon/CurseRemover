using CursedObject;
using UnityEngine;

namespace Button
{
    public class SpawnCursedObjectButton : Button
    {
        [Header("Cursed object refs")]
        [SerializeField] GameObject m_cursedObjectPrefab;
        [SerializeField] GameObject m_spawnPoint;

        [Header("Curse Spawn chances")]
        [Tooltip("Blue curse chance")]
        [Range(0f, 100f)]
        [SerializeField] private float m_blueCurseWeight = 45f;

        [Tooltip("Red curse chance")]
        [Range(0f, 100f)]
        [SerializeField] private float m_redCurseWeight = 45f;

        [Tooltip("Both curses chance")]
        [Range(0f, 100f)]
        [SerializeField] private float m_bothCursesWeight = 20f;

        private GameObject m_currentCursedObject;
        private CursedObjectController m_cursedObjectController;

        protected override void Press()
        {
            if(m_currentCursedObject != null)
            {
                Debug.Log("Cursed object already spawned, cannot spawn another");
                return;
            }

            m_currentCursedObject = Instantiate(m_cursedObjectPrefab, m_spawnPoint.transform.position, m_spawnPoint.transform.rotation);
            m_cursedObjectController = m_currentCursedObject.GetComponent<CursedObjectController>();
            WeightedCurseSelection();
        }

        private void WeightedCurseSelection()
        {
            float totalWeight = m_blueCurseWeight + m_redCurseWeight + m_bothCursesWeight;

            if(totalWeight <= 0f)
            {
                Debug.LogError("Total weight must be greater than zero.");
                return;
            }

            float randomValue = Random.Range(0f, totalWeight);

            if(randomValue < m_blueCurseWeight)
            {
                m_cursedObjectController.m_blueCurse = true;
                m_cursedObjectController.m_redCurse = false;
            }
            else if(randomValue < m_blueCurseWeight + m_redCurseWeight)
            {
                m_cursedObjectController.m_blueCurse = false;
                m_cursedObjectController.m_redCurse = true;
            }
            else
            {
                m_cursedObjectController.m_blueCurse = true;
                m_cursedObjectController.m_redCurse = true;
            }
        }
    }
}
