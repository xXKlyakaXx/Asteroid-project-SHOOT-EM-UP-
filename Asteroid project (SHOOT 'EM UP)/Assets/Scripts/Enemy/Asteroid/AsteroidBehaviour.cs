using UnityEngine;

public class AsteroidBehaviour : MonoBehaviour
{
    [Header("AsteroidProperities")]
    [SerializeField] private float minSpeed = 1f, maxSpeed = 7f; // Минимальная и максимальная скорость движения
    [SerializeField] private float minRotation = 10f, maxRotation = 50f; // Минимальная и максимальная скорость вращения
    [SerializeField] private float minScale = 1f, maxScale = 5f; // Минимальный и максимальный размер
    [SerializeField] private int health = 10; // Количество жизней
    [SerializeField] private int scoreValue = 10; // Количество очков 
    [SerializeField] private float maxLifetime = 2f; // Максимальное время жизни

    private float speed; // Cкорость движения
    private float speedRotation; // Cкорость вращения
    private float scale; // Размер
    private float lifeTime; // Время жизни

    private Rigidbody2D rb;
    private bool isDead = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        speed = Random.Range(minSpeed, maxSpeed);
        speedRotation = Random.Range(minRotation, maxRotation) * (Random.value < 0.5f ? -1f : 1f);
        scale = Random.Range(minScale, maxScale);

        maxLifetime = 9f / speed + scale + 4f;
        Debug.Log(maxLifetime);

        transform.localScale = new Vector3(scale, scale, 1f);
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + Vector2.down * speed * Time.fixedDeltaTime);
        rb.MoveRotation(rb.rotation + speedRotation * Time.fixedDeltaTime);
    }

    private void Update()
    {
        CheckLife();
        Die();
    }

    private void OnTriggerEnter2D(Collider2D collider2)
    {
        if (collider2.CompareTag("Player"))
        {
            isDead = true;
        }
    }

    private void CheckLife()
    {
        lifeTime += Time.deltaTime;
        if (lifeTime >= maxLifetime)
        {
            isDead = true;
        }
    }

    private void Die()
    {
        if (isDead)
        {
            Destroy(gameObject);
        }
    }

}
