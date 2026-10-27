using UnityEngine;
using UnityEngine.InputSystem;

public class DevTools : MonoBehaviour
{

    //make list for different material types to spawn

    [SerializeField] GameObject m_materialSpawnPoint; 
    [SerializeField] GameObject[] m_materials;
    private InputAction m_spawnMaterial;

    private void Start()
    {
        m_spawnMaterial = InputSystem.actions.FindAction("SpawnMaterial");
    }

    private void Update()
    {
        if (m_spawnMaterial.triggered)
        {
            SpawnMaterial();
        }
    }

    void SpawnMaterial()
    {
        Transform objTrans = m_materialSpawnPoint.transform;
        GameObject instance = Instantiate(m_materials[0], objTrans); 
        instance.transform.SetParent(null, true);
    }
}
