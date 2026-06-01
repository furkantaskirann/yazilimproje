using UnityEngine;

public class OrangeSpawner : MonoBehaviour
{
    public GameObject orangePrefab;
    public GameObject minePrefab;        
    [Range(0f, 1f)] public float mineChance = 0.2f; 

    void Start()
    {
        if (GameManager.instance.level >= 3 && Random.value > 0.5f)
        {
            Invoke("SpawnObject", Random.Range(1f, 2f));
        }
    }

    void SpawnObject()
    {
        GameObject prefabToSpawn;

        if (Random.value < mineChance)
        {
            prefabToSpawn = minePrefab;
        }
        else
        {
            prefabToSpawn = orangePrefab;
        }

        GameObject obj = Instantiate(prefabToSpawn, transform);
        obj.transform.localPosition = new Vector3(0f, 1.5f, 0f); 
        Destroy(obj, 20f); 
    }
}