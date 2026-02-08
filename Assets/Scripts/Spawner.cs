using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject prefabProjectile; 
    [SerializeField] private float spawnInterval = 2f;    
    [SerializeField] private float spawnXOffset = 1f;     
    [SerializeField] private Transform targetCamera;
    private float timer;
    private bool isSpawning = true;

    void Update()
    {
        if (!isSpawning) return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnProjectile();
            timer = 0;
        }
    }

    private void SpawnProjectile()
    {
        float offset = Random.Range(-spawnXOffset, spawnXOffset);
        Vector3 spawnPos = new Vector3(targetCamera.position.x + offset, transform.position.y, 0);

        Instantiate(prefabProjectile, spawnPos, Quaternion.identity);
    }

    public void StopSpawning()
    {
        isSpawning = false; 
    }
    void SpawnFireball()
    {
        if (isSpawning)
        {
            Instantiate(prefabProjectile, transform.position, Quaternion.identity);
        }
    }
}
