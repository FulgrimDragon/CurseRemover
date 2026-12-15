using CursedObject;
using CurseRemoveTable;
using UnityEngine;
using UnityEngine.InputSystem;

public class DevTools : MonoBehaviour
{

    //make list for different material types to spawn

    [SerializeField] GameObject m_materialSpawnPoint; 
    [SerializeField] GameObject[] m_materials;
    [SerializeField] CandlePoint[] m_candlePoint;
    [SerializeField] CursedObjectController m_cursedObjectController;

    private InputAction m_spawnMaterial;
    private InputAction m_resetTable;
    private InputAction m_removeCursesAll;

    private void Start()
    {
        m_spawnMaterial = InputSystem.actions.FindAction("SpawnMaterial");
        m_resetTable = InputSystem.actions.FindAction("ResetTable");
        m_removeCursesAll = InputSystem.actions.FindAction("RemoveCursesAll");
    }

    private void Update()
    {
        if (m_spawnMaterial.triggered)
        {
            SpawnMaterial();
        }

        if (m_resetTable.triggered)
        {
            ResetCurseRemoveTable();
        }

        if (m_removeCursesAll.triggered)
        {
            RemoveCursesFromObject();
        }
    }

    void SpawnMaterial()
    {
        Debug.Log("Spawning Material");

        Transform objTrans = m_materialSpawnPoint.transform;
        GameObject instance = Instantiate(m_materials[0], objTrans); 
        instance.transform.SetParent(null, true);
    }

    void ResetCurseRemoveTable()
    {
        Debug.Log("Resetting Curse Remove Table");
        
        foreach (CandlePoint candlePoint in m_candlePoint)
        {
            candlePoint.ResetCandlePoint();
        }
    }

    void RemoveCursesFromObject()
    {
        if (m_cursedObjectController != null)
        {
            m_cursedObjectController.ClenseObject();

            Debug.Log("Removing Curses From Object");
        }
    }
}
