using UnityEngine;

public class CurseRemoveTableController : MonoBehaviour
{
    [SerializeField] private GameObject[] m_candlePoints;

    void Start()
    {
        m_candlePoints = GameObject.FindGameObjectsWithTag("CandlePoint");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
