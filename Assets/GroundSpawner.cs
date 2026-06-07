using System.Collections.Generic;
using UnityEngine;



public class GroundSpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] roadPrefabs;
    [SerializeField] private Transform player;
    [SerializeField] private float roadLength = 0f;


    private float spawnZ = 0f;
    private List<GameObject> spawnedRoads = new List<GameObject>();


    void Start()
    {
        for (int i = 0; i < 10; i++)
        {
            SpawnerRoad();
        }
    }

    void Update()
    {
        if (player.position.z + 50 > spawnZ)
        {
            SpawnerRoad();
        }

        DeleteOldRoads();
    }

    void SpawnerRoad()
    {
        int randomIndex = Random.Range(0, roadPrefabs.Length);
        GameObject selectedRoad = roadPrefabs[randomIndex];

        spawnZ += roadLength;
        GameObject road = Instantiate(
     selectedRoad,
     new Vector3(0, 0, spawnZ),
     Quaternion.identity
 );

        spawnedRoads.Add(road);

        spawnZ += roadLength;

    }
    
    void DeleteOldRoads()
    {
        GameObject[] roads = GameObject.FindGameObjectsWithTag("Road");

        foreach (GameObject road in roads)
        {
            if (road.transform.position.z < player.position.z - roadLength * 2)
            {
                Destroy(road);
            }
        }
    }

}
