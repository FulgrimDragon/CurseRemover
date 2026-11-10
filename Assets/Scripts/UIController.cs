using UnityEngine;
using UnityEngine.InputSystem;

namespace UI
{
    public class UIController : MonoBehaviour
    {
        [SerializeField] private GameObject m_compendiumGO;

        private InputAction m_toggleCompendium;

        private void Start()
        {
            m_toggleCompendium = InputSystem.actions.FindAction("CompendiumToggle");
        }

        private void Update()
        {
            if (m_toggleCompendium.triggered)
            {
                m_compendiumGO.SetActive(!m_compendiumGO.activeSelf);
            }
        }
    }
}
