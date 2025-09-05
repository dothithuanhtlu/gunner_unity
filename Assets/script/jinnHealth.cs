using UnityEngine;
using UnityEngine.UI;

public class jinnHealth : MonoBehaviour
{
    //Start is called once before the first execution of Update after the MonoBehaviour is created
   [SerializeField] private jinnmove playerHealth;
    [SerializeField] private Image totalHealthBar;
    [SerializeField] private Image currentHealtbar;
   
    [SerializeField] private Transform player;
    [SerializeField] private Vector3 offset;

    private Camera mainCamera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCamera = Camera.main;
        //totalHealthBar.fillAmount = playerHealth.currentHealth / 10;
        totalHealthBar.fillAmount = 1f;

        // Đăng ký sự kiện
          playerHealth.OnHealthChanged += UpdateHealthBar;
    }

    // Update is called once per frame
    void Update()
    {
        //currentHealtbar.fillAmount = playerHealth.currentHealth / 10;
        UpdateHealthBarPosition();
    }
    private void UpdateHealthBar(float currentHealth, float maxHealth)
    {
        // Cập nhật thanh máu hiện tại
        currentHealtbar.fillAmount = currentHealth / maxHealth;

        // Cập nhật vị trí thanh máu
        UpdateHealthBarPosition();
    }
    private void UpdateHealthBarPosition()
    {
        if (player == null || mainCamera == null)
            return;

        // Chuyển vị trí nhân vật từ không gian thế giới sang tọa độ màn hình
        Vector3 screenPosition = mainCamera.WorldToScreenPoint(player.position + offset);

        // Di chuyển thanh máu đến vị trí đã chuyển đổi
        transform.position = screenPosition;
    }
    //[SerializeField] private jinnmove playerHealth;
    //[SerializeField] private Image totalHealthBar;
    //[SerializeField] private Image currentHealthBar;
    //[SerializeField] private Transform player;
    //[SerializeField] private Vector3 offset;

    //private Camera mainCamera;

    //private void Start()
    //{
    //    mainCamera = Camera.main;

    //    // Cập nhật thanh máu ban đầu
    //    totalHealthBar.fillAmount = 1f;

    //    // Đăng ký sự kiện
    //    playerHealth.OnHealthChanged += UpdateHealthBar;
    //}

    //private void UpdateHealthBar(float currentHealth, float maxHealth)
    //{
    //    // Cập nhật thanh máu hiện tại
    //    currentHealthBar.fillAmount = currentHealth / maxHealth;

    //    // Cập nhật vị trí thanh máu
    //    UpdateHealthBarPosition();
    //}

    //private void UpdateHealthBarPosition()
    //{

    //    if (player == null || mainCamera == null)
    //        return;

    //    // Chuyển vị trí nhân vật từ không gian thế giới sang tọa độ màn hình
    //    Vector3 screenPosition = mainCamera.WorldToScreenPoint(player.position + offset);

    //    // Di chuyển thanh máu đến vị trí đã chuyển đổi
    //    transform.position = screenPosition;

    //}

    private void OnDestroy()
    {
        // Hủy đăng ký sự kiện để tránh lỗi
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -= UpdateHealthBar;
        }
    }
}
