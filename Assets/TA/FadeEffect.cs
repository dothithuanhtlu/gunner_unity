using UnityEngine;
using UnityEngine.UI; // Để sử dụng UI Image
using System.Collections;  // Thêm thư viện này để sử dụng IEnumerator

public class FadeEffect : MonoBehaviour
{
    // Tốc độ tăng dần màu R, G, B
    public float colorChangeSpeed = 1f;

    private Image objectImage; // Thay thế Renderer bằng Image component
    private Color targetColor;

    void Start()
    {
        // Lấy Image component của đối tượng
        objectImage = GetComponent<Image>();

        // Kiểm tra nếu chưa gắn Image component
        if (objectImage == null)
        {
            Debug.LogError("Image component is missing from this GameObject.");
            return;
        }

        // Khởi tạo màu đích với các giá trị R, G, B = 255 (1f trong Unity)
        targetColor = new Color(1f, 1f, 1f); // Giá trị 1f tương ứng với 255 trên thang RGB (0-1 scale)

        // Bắt đầu Coroutine để thay đổi màu
          StartCoroutine(ChangeColor());    
        
    }

    // Coroutine để tăng dần giá trị R, G, B
    IEnumerator ChangeColor()
    {
        Color startColor = objectImage.color; // Lấy màu hiện tại của Image

        // Tăng dần màu sắc cho đến khi đạt được giá trị 255 (hoặc 1f trên thang màu Unity)
        while (startColor.r < 1f || startColor.g < 1f || startColor.b < 1f)
        {
            // Tăng dần R, G, B một cách mượt mà
            startColor.r = Mathf.MoveTowards(startColor.r, targetColor.r, colorChangeSpeed * Time.deltaTime);
            startColor.g = Mathf.MoveTowards(startColor.g, targetColor.g, colorChangeSpeed * Time.deltaTime);
            startColor.b = Mathf.MoveTowards(startColor.b, targetColor.b, colorChangeSpeed * Time.deltaTime);

            // Cập nhật màu sắc của Image
            objectImage.color = startColor;

            // Đợi đến frame tiếp theo
            yield return null;
        }
    }
}
