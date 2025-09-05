using UnityEngine;
using UnityEngine.UI;

public class dwartHealth : MonoBehaviour
{
    [SerializeField] private dwartmove playerHealth;
    [SerializeField] private Image totalHealthBar;
    [SerializeField] private Image currentHealtbar;
    [SerializeField] private Transform player;
    [SerializeField] private Vector3 offset;

    private Camera mainCamera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCamera = Camera.main;
        totalHealthBar.fillAmount = playerHealth.currentHealth / 10;
    }

    // Update is called once per frame
    void Update()
    {
        currentHealtbar.fillAmount = playerHealth.currentHealth / 10;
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
}
