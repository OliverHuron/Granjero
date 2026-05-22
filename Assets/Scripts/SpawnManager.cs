using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] enemigos;
    public int AnimalIndex;

    private float spawnRangeX = 20;

    private float spawnPosZ;

    private float startDelay = 2f;

    private float spawnInterval = 1.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnPosZ = this.transform.position.z;
        InvokeRepeating("SpawnRandomAnimal", startDelay, spawnInterval);
    }

    // Update is called once per frame
   
    private  void SpawnRandomAnimal()
    {
        Vector3 spawnPos = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), 0, spawnPosZ);

        AnimalIndex = Random.Range(0, enemigos.Length);
        Instantiate(enemigos[AnimalIndex], spawnPos, enemigos[AnimalIndex].transform.rotation);
    }
}

