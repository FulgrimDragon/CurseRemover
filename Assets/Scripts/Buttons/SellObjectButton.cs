using CurseRemoveTable;
using UnityEngine;

namespace Button
{
    public class SellObjectButton : Button
    {
        [SerializeField] DetectCursedObj m_detectCursedObj;

        [SerializeField] GameManager.GameManager m_gameManager;

        private void Start()
        {
            m_gameManager = FindAnyObjectByType<GameManager.GameManager>();
        }

        protected override void Press()
        {
            if(m_detectCursedObj.cursedObjectController != null)
            {
                if(!m_detectCursedObj.cursedObjectController.m_isCursed)
                {
                    Destroy(m_detectCursedObj.cursedObjectController.gameObject);
                    if(m_detectCursedObj.cursedObjectController.m_isBurnt)
                    {
                        Debug.Log("Object is burnt, sold for no value");
                    }
                    else
                    {
                        Debug.Log("Sold object");

                        m_gameManager.m_playerMoney += m_gameManager.m_cursedObjectSellPrice;
                    }
                }
                else
                {
                    Debug.Log("Cannot sell cursed object");
                }
            }
            else
            {
                Debug.Log("No object to sell");
            }
        }
    }
}
           
