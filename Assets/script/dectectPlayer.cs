using UnityEditor;
using UnityEngine;

public class dectectPlayer : MonoBehaviour
{

    [SerializeField] private float attackCoolDown; // Thời gian hồi giữa các lần tấn công
    [SerializeField] private float range; // Phạm vi tấn công
    [SerializeField] private float colliderDistance; // Khoảng cách từ tâm boxcast
    [SerializeField] private int damage; // Sát thương gây ra

    [Header("Fireball Parameters")]
    [SerializeField] private Transform firePoint; // Vị trí xuất hiện đạn
    [SerializeField] private GameObject fireBallPrefab; // Prefab đạn

    [Header("References")]
    [SerializeField] private BoxCollider2D boxCollider; // Collider kiểm tra phạm vi tấn công
    [SerializeField] private LayerMask playerLayer; // Layer của người chơi

    private float coolDownTimer = Mathf.Infinity; // Bộ đếm thời gian hồi chiêu
    private Animator animator; // Animator quản lý hoạt ảnh
    private health playerHealth; // Tham chiếu đến máu của người chơi
    private enemymove enemyPatrol; // Tham chiếu đến script di chuyển quái

    private void Awake()
    {
        animator = GetComponent<Animator>();
        enemyPatrol = GetComponentInParent<enemymove>();
    }

    private void Update()
    {
        coolDownTimer += Time.deltaTime;

        if (PlayerInSight())
        {
            if (coolDownTimer >= attackCoolDown)
            {
                coolDownTimer = 0;
                Attack(); // Thực hiện hành động tấn công
            }

            if (enemyPatrol != null)
                enemyPatrol.enabled = false; // Dừng di chuyển nếu phát hiện người chơi
        }
        else
        {
            if (enemyPatrol != null)
                enemyPatrol.enabled = true; // Tiếp tục di chuyển nếu không phát hiện người chơi
        }
    }

    private bool PlayerInSight()
    {
        RaycastHit2D hit = Physics2D.BoxCast(
            boxCollider.bounds.center + transform.right * range * transform.localScale.x * colliderDistance,
            new Vector3(boxCollider.bounds.size.x * range, boxCollider.bounds.size.y, boxCollider.bounds.size.z),
            0,
            Vector2.left,
            0,
            playerLayer);

        if (hit.collider != null)
        {
            playerHealth = hit.transform.GetComponent<health>();
        }

        return hit.collider != null;
    }

    private void OnDrawGizmos()
    {
        if (boxCollider == null)
        {
            Debug.LogWarning("BoxCollider2D is not assigned in the Inspector!");
            return;
        }

        if (transform == null)
        {
            Debug.LogWarning("Transform is missing or not assigned!");
            return;
        }

        // Nếu tất cả các tham chiếu đều hợp lệ, vẽ Gizmos
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(
            boxCollider.bounds.center + transform.right * range * transform.localScale.x * colliderDistance,
            new Vector3(boxCollider.bounds.size.x * range, boxCollider.bounds.size.y, boxCollider.bounds.size.z));
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(
            boxCollider.bounds.center + transform.right * -range * transform.localScale.x * colliderDistance,
            new Vector3(boxCollider.bounds.size.x * range, boxCollider.bounds.size.y, boxCollider.bounds.size.z));
    }


    private void Attack()
    {
        animator.SetTrigger("attack"); // Gọi hoạt ảnh tấn công

        GameObject fireBall = Instantiate(fireBallPrefab, firePoint.position, Quaternion.identity);

        // Xác định hướng của nhân vật
        Vector2 bulletDirection = transform.localScale.x > 0 ? Vector2.right : Vector2.left;

        // Truyền hướng cho viên đạn
        fireBall.GetComponent<gun>().SetDirection(bulletDirection);
    }

    private void Damage()
    {
        if (PlayerInSight())
        {
            playerHealth.TakeDamage(damage); // Gây sát thương cho người chơi
        }
    }
}






