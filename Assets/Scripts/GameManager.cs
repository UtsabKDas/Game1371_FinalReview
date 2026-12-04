using UnityEngine;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;
    private float score = 0;
    private float winScore = 10;
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private Transform player;


    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        GameObject playerObject = GameObject.FindWithTag("Player");
        if(playerObject != null)
        {
            player = playerObject.transform;
        }
        InvokeRepeating(nameof(SpawnEnemy), 0.0f, 2.0f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void SpawnEnemy()
    {
        Vector3 spawnPosition = new Vector3(Random.Range(-10f, 10f), 0, Random.Range(-10f, 10f));
        GameObject enemyPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    }

    public Transform GetPlayer()
    {
        return player;
    }

    public void AddScore(int value)
    {
        score += value;
        Debug.Log("Score: " + score);
        if(score >= winScore)
        {
            Debug.Log("Game Over, you win!");
        }
    }

    public static GameManager GetInstance()
    {
        return instance;
    }
}
