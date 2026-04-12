using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject poacherPrefab;
    public AudioSource backgroundMusic;
    public AudioClip chaseMusic;
    public int startTime = 120;
    private float timer = 0.0f;
    public float spawnRate = 30.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnStartCountdown());
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnRate)
        {
            Instantiate(poacherPrefab, GenerateSpawnPosition(), poacherPrefab.transform.rotation);
            timer = 0.0f;
        }
    }

    IEnumerator SpawnStartCountdown()
    {
        yield return new WaitForSeconds(startTime);
        backgroundMusic.clip = chaseMusic;
        backgroundMusic.Play();
    }

    private Vector3 GenerateSpawnPosition()
    {
        float spawnPosX = Random.Range(-50, 110);
        float spawnPosZ = Random.Range(-60, 70);
        Vector3 randomPos = new Vector3(spawnPosX, 0, spawnPosZ);
        return randomPos;
    }
}
