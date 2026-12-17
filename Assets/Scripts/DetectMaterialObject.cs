using CursedObject;
using System.Collections.Generic;
using UnityEngine;

public class DetectMaterialObject : MonoBehaviour
{
    public bool areMaterialsInTriggerZone = false;
    public List<GameObject> materialObjectsInZone = new List<GameObject>();

    [SerializeField] private List<string> targetTags = new List<string> { "Candle" };

    private void OnTriggerEnter(Collider other)
    {
        if(HasMatchingTag(other.gameObject, targetTags))
        {
            areMaterialsInTriggerZone = true;
            materialObjectsInZone.Add(other.gameObject);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if(HasMatchingTag(other.gameObject, targetTags))
        {
            areMaterialsInTriggerZone = false;
            materialObjectsInZone.Remove(other.gameObject);
        }
    }

    private void Update()
    {
        for(int i = materialObjectsInZone.Count - 1;i >= 0;i--)
        {
            if(materialObjectsInZone[i] == null || !materialObjectsInZone[i].activeInHierarchy)
            {
                materialObjectsInZone.RemoveAt(i);
            }
        }
    }

    public bool HasMatchingTag(GameObject obj, List<string> tags)
    {
        for(int i = 0;i < tags.Count;i++)
        {
            if(obj.CompareTag(tags[i]))
            {
                return true;
            }
        }
        return false;
    }
}
