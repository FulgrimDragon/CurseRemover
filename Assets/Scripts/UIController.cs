using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UI
{
    public class UIController : MonoBehaviour
    {
        [SerializeField] private GameObject m_compendiumGO;
        [SerializeField] private GameManager.GameManager m_gameManager;
        public TMP_Text displayMoney;

        private InputAction m_toggleCompendium;
        public bool CompendiumActive;

        private void Start()
        {
            m_toggleCompendium = InputSystem.actions.FindAction("CompendiumToggle");
            m_gameManager = FindAnyObjectByType<GameManager.GameManager>();

            CompendiumActive = false;
        }

        private void Update()
        {
            if (m_toggleCompendium.triggered)
            {
                m_compendiumGO.SetActive(!m_compendiumGO.activeSelf);
                CompendiumActive = !CompendiumActive;

                Cursor.visible = !Cursor.visible;
                if (Cursor.lockState == CursorLockMode.Locked)
                {
                    Cursor.lockState = CursorLockMode.None;
                }
                else
                {
                    Cursor.lockState = CursorLockMode.Locked;
                }
            }

            displayMoney.text = "Money: " + m_gameManager.m_playerMoney;
        }


    }
}
