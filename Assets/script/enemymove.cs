using UnityEngine;

public class enemymove : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Patrol Points")]
    [SerializeField] private Transform leftPoint;  // Điểm tuần tra bên trái
    [SerializeField] private Transform rightPoint; // Điểm tuần tra bên phải

    [Header("Movement Parameters")]
    [SerializeField] private float speed = 2f;     // Tốc độ di chuyển
    private Vector3 initScale;                    // Kích thước ban đầu của quái
    private bool movingLeft;                      // Cờ để xác định hướng di chuyển

    [Header("Idle Behaviour")]
    [SerializeField] private float idleDuration;
    private float idleTimer;

    [Header("Enemy Animation")]
    [SerializeField] private Animator ani;

    [Header("Enemy")]
    [SerializeField] private Transform enemy;     // Transform của quái

    private void Awake()
    {
        // Lưu lại kích thước ban đầu của quái
        initScale = enemy.localScale;

        

        // Hướng ban đầu là di chuyển sang phải
        movingLeft = false;
    }

    private void Update()
    {

        if (enemy == null || leftPoint == null || rightPoint == null)
        {
            Debug.LogWarning("One of the Transforms is null. Please check the references.");
            return;
        }
        // Di chuyển quái theo hướng hiện tại
        if (movingLeft)
        {
            if (enemy.position.x > leftPoint.position.x)
            {
                MoveInDirection(-1); // Di chuyển sang trái
            }
            else
            {
                // Đổi hướng di chuyển sang phải
                ChangeDirection();
            }
        }
        else
        {
            if (enemy.position.x < rightPoint.position.x)
            {
                MoveInDirection(1); // Di chuyển sang phải
            }
            else
            {
                // Đổi hướng di chuyển sang trái
                ChangeDirection();
            }
        }
    }

    private void MoveInDirection(int direction)
    {
        if (enemy == null) return;
        idleTimer = 0;
        ani.SetBool("moving", true);
        // Đổi hướng mặt của quái
        enemy.localScale = new Vector3(Mathf.Abs(initScale.x) * direction, initScale.y, initScale.z);

        // Di chuyển quái theo hướng chỉ định
        enemy.position += new Vector3(direction * speed * Time.deltaTime, 0, 0);
    }

    private void OnDisable()
    {
        if (ani != null)
        {
            ani.SetBool("moving", false);
        }
    }

    private void ChangeDirection()
    {
        ani.SetBool("moving", false);
        idleTimer += Time.deltaTime;
        if (idleTimer > idleDuration)
        // Đổi hướng di chuyển
        movingLeft = !movingLeft;
    }

    private void OnDrawGizmos()
    {
        // Vẽ các điểm tuần tra để dễ dàng kiểm tra trong Editor
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(leftPoint.position, 0.1f);

        Gizmos.color = Color.green;
        Gizmos.DrawSphere(rightPoint.position, 0.1f);
    }

}
