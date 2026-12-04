using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float damage = 10f;
    [SerializeField] private string targetTag = "Player";
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private float coinSpawnOffset = 1.5f;
    [SerializeField] private float speed = 1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        target = GameManager.GetInstance().GetPlayer();
    }

    // Update is called once per frame
    void Update()
    {
        transform.rotation = Quaternion.LookRotation(target.position - transform.position, Vector3.up);
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag(targetTag))
        {
            PlayerMovement player = collision.gameObject.GetComponent<PlayerMovement>();
            player.TakeDamage(damage);
            Destroy(gameObject);
        }
    }

    public void Die()
    {
        Instantiate(coinPrefab, transform.position + coinSpawnOffset * Vector3.up, transform.rotation);
        Destroy(gameObject);
    }
}
