using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float health = 100f;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject projectilePrefab;
    private InputSystem_Actions inputs;

    private void OnEnable()
    {
        inputs.Enable();
    }

    private void OnDisable()
    {
        inputs.Disable();
    }

    private void Awake()
    {
        inputs = new InputSystem_Actions();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 moveInput = inputs.Player.Move.ReadValue<Vector2>();
        Vector3 moveDirection = moveInput.y * Vector3.forward + moveInput.x * Vector3.right;
        transform.Translate(moveDirection * speed * Time.deltaTime, Space.World);

        if (moveInput.sqrMagnitude > 0)
        {
            transform.rotation = Quaternion.LookRotation(moveDirection, Vector3.up);
        }

        bool didFire = inputs.Player.Jump.WasPressedThisFrame();
        if(didFire)
        {
            Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
        }
        
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        if(health <= 0f)
        {
            health = 0f;
            Debug.Log("Game Over");
        }
    }
}
