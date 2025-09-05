using UnityEngine;

public class shot : MonoBehaviour
{
    public float speed = 20f;
    public Rigidbody2D rb;

    public float direction = 1f;


    public float maxDistance = 10f; // Khoảng cách tối đa đạn có thể bay
    private Vector3 startPosition;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        //rb.linearVelocity = transform.right * speed;
        rb.linearVelocity = transform.right * speed * direction;
        startPosition = transform.position;


    }

    // Update is called once per frame
    void Update()
    {
        float distanceTraveled = Vector3.Distance(startPosition, transform.position);

        // Kiểm tra nếu đạn đã bay quá khoảng cách tối đa, thì hủy nó
        if (distanceTraveled >= maxDistance)
        {
            Destroy(gameObject);
        }
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        jinnmove dwa = collision.GetComponent<jinnmove>();


        if (dwa != null)
        {
            dwa.takeDamage(10);

        }

        Destroy(gameObject);
    }

}
