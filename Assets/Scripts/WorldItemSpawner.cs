using System.Collections.Generic;
using UnityEngine.Rendering;
using UnityEngine;

public class WorldItemSpawner : MonoBehaviour
{
    [System.Serializable]
    public class SpawnEntry
    {
        public string label;
        public GameObject pickupPrefab;
        public bool spawnInStartRoom = false;
        [Min(1)]
        public int count = 1;
        public Vector3 localOffset = new Vector3(0f, 0.2f, 0f);
    }

    public korytarzInstantiate corridorGenerator;
    public List<SpawnEntry> itemsToSpawn = new List<SpawnEntry>();
    public string spawnPointTag = "item_spawn";

    private readonly List<GameObject> spawnedObjects = new List<GameObject>();

    public List<GameObject>  get_spawnedObjects()
    {
        return spawnedObjects;
    }
    void Awake()
    {
        if (corridorGenerator == null)
            corridorGenerator = GetComponent<korytarzInstantiate>();
        if (corridorGenerator == null)
            corridorGenerator = FindFirstObjectByType<korytarzInstantiate>();
    }

    public void ClearSpawnedItems()
    {
        for (int i = 0; i < spawnedObjects.Count; i++)
        {
            if (spawnedObjects[i] != null)
                Destroy(spawnedObjects[i]);
        }
        spawnedObjects.Clear();
    }
    

    public void SpawnItems(Vector3 startPlayerPos, List<Vector3> corridorPoints)
    {
        ClearSpawnedItems();

        List<Vector3> candidatePoints = new List<Vector3>();

        if (spawnPointTag != "")
        {
            GameObject[] taggedPoints = GameObject.FindGameObjectsWithTag(spawnPointTag);
            foreach (GameObject go in taggedPoints)
            {
                if (go != null && go.activeInHierarchy)
                    candidatePoints.Add(go.transform.position);
            }
        }

        if (candidatePoints.Count == 0 && corridorPoints != null)
        {
            candidatePoints.AddRange(corridorPoints);
        }

        foreach (SpawnEntry entry in itemsToSpawn)
        {
            if (entry == null || entry.pickupPrefab == null) continue;

            if (entry.spawnInStartRoom)
            {
               // Debug.Log("spawning in start room");
                Vector3 pos = startPlayerPos + entry.localOffset;
                GameObject obj = Instantiate(entry.pickupPrefab, pos, Quaternion.identity);
                
                spawnedObjects.Add(obj);
                continue;
            }

            if (candidatePoints.Count == 0) continue;

            List<Vector3> pool = new List<Vector3>(candidatePoints);
            int toSpawn = Mathf.Min(entry.count, pool.Count);

            for (int i = 0; i < toSpawn; i++)
            {
                int idx = Random.Range(0, pool.Count);
                Vector3 pos = pool[idx] + entry.localOffset;
                pool.RemoveAt(idx);

                GameObject obj = Instantiate(entry.pickupPrefab, pos, Quaternion.identity);
                
                spawnedObjects.Add(obj);
            }
        }
    }
}