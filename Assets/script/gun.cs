using UnityEngine;

public class gun : MonoBehaviour
{


    [SerializeField] private int damage = 10; // Sát thương gây ra
    [SerializeField] private float speed = 5f; // Tốc độ bay của đạn
    [SerializeField] private float lifetime = 5f; // Thời gian sống của đạn

    [SerializeField] private float maxDistance = 100f; // Khoảng cách tối đa mà đạn có thể bay

    
    private Vector2 startPosition;

    private Vector2 direction;

    public void SetDirection(Vector2 _direction)
    {
        direction = _direction.normalized; // Đảm bảo hướng được chuẩn hóa
        // Lật hướng viên đạn nếu nó bay sang bên trái
        if (direction.x < 0)
        {
            transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
        }
    }

    private void Start()
    {
        Destroy(gameObject, lifetime); // Hủy đạn sau thời gian sống
    }

    private void Update()
    {
        // Di chuyển đạn theo hướng đã thiết lập
        transform.Translate(direction * speed * Time.deltaTime);
        if (Vector2.Distance(startPosition, transform.position) > maxDistance)
        {
            Destroy(gameObject); // Hủy viên đạn nếu vượt quá khoảng cách tối đa
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground"))
        {
            // Gây sát thương cho người chơi
            health playerHealth = collision.GetComponent<health>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }

            // Hủy viên đạn
            Destroy(gameObject);
        }

       
    }





}

