using UnityEngine;

namespace GameManager
{
    public class GameManager : MonoBehaviour
    {
        [Header("Player Variables")]
        public float m_playerMoney = 100;

        [Header("Item Variables")]
        public float m_cursedObjectSellPrice = 70;
        public float m_candleCost = 10;
        public float m_candleSellPrice = 8;
    }
}
