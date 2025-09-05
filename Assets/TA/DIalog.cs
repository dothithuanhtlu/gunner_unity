using UnityEngine;
using TMPro;
using System.Collections;

public class Dialog : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public GameObject playButton; // Tham chiếu đến nút Play Button
    public string[] lines;
    public float textSpeed;
    private int index;

    // Start is called before the first frame update
    void Start()
    {
        textComponent.text = string.Empty;

        if (playButton != null) // Kiểm tra playButton có được tham chiếu không
        {
            playButton.SetActive(false); // Ẩn nút Play Button
        }
        else
        {
            Debug.LogWarning("Play Button is not assigned in the Inspector!");
        }

        StartDialogue();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (textComponent.text == lines[index]) // Nếu đoạn hiện tại đã hiển thị xong
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines(); // Dừng hiệu ứng gõ chữ
                textComponent.text = lines[index]; // Hiển thị toàn bộ đoạn văn

                // Nếu đây là đoạn cuối, hiển thị nút Play Button ngay lập tức
                if (index == lines.Length - 1 && playButton != null)
                {
                    playButton.SetActive(true);
                }
            }
        }
    }

    void StartDialogue()
    {
        index = 0;
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        textComponent.text = string.Empty; // Đảm bảo xóa nội dung trước khi gõ
        foreach (char c in lines[index].ToCharArray()) // Hiển thị từng ký tự
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }

        // Chỉ hiển thị nút nếu đây là đoạn cuối cùng
        if (index == lines.Length - 1 && playButton != null)
        {
            yield return new WaitForSeconds(0.5f); // Tùy chọn thêm thời gian chờ để tự nhiên hơn
            playButton.SetActive(true);
        }
    }

    void NextLine()
    {
        if (index < lines.Length - 1)
        {
            index++;
            if (playButton != null)
            {
                playButton.SetActive(false); // Đảm bảo nút luôn ẩn trước khi hiển thị đoạn tiếp theo
            }
            StartCoroutine(TypeLine());
        }
        else
        {
            gameObject.SetActive(false); // Tắt đoạn hội thoại khi kết thúc tất cả các dòng
        }
    }
}











//using UnityEngine;
//using TMPro;
//using System.Collections;
//using System.Collections.Generic;

//public class DIalog : MonoBehaviour
//{
//    public TextMeshProUGUI textComponent;
//    public string[] lines;
//    public float textSpeed;
//    private int index;
//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    void Start()
//    {
//        textComponent.text = string.Empty;
//        StartDialogue();
//    }

//    // Update is called once per frame
//    void Update()
//    {
//        if (Input.GetMouseButtonDown(0))
//        {
//            if (textComponent.text == lines[index])
//            {
//                NextLine();
//            }
//            else
//            {
//                StopAllCoroutines();
//                textComponent.text = lines[index];
//            }
//        }

//    }
//    void StartDialogue()
//    {
//        index = 0;
//        StartCoroutine(TypeLine());
//    }
//    IEnumerator TypeLine()
//    {
//        foreach (char c in lines[index].ToCharArray())
//        {
//            textComponent.text += c;
//            yield return new WaitForSeconds(textSpeed);
//        }
//    }
//    void NextLine()
//    {
//        if (index < lines.Length - 1)
//        {
//            index++;
//            textComponent.text = string.Empty;
//            StartCoroutine(TypeLine());
//        }
//        else
//        {
//            gameObject.SetActive(false);
//        }
//    }
//}



//using UnityEngine;
//using TMPro;
//using System.Collections;

//public class Dialog : MonoBehaviour
//{
//    public TextMeshProUGUI textComponent;
//    public GameObject playButton; // Tham chiếu đến nút Play Button
//    public string[] lines;
//    public float textSpeed;
//    private int index;

//    // Start is called before the first frame update
//    void Start()
//    {
//        textComponent.text = string.Empty;

//        if (playButton != null) // Kiểm tra playButton có được tham chiếu không
//        {
//            playButton.SetActive(false); // Ẩn nút Play Button
//        }
//        else
//        {
//            Debug.LogWarning("Play Button is not assigned in the Inspector!");
//        }

//        StartDialogue();
//    }

//    // Update is called once per frame
//    void Update()
//    {
//        if (Input.GetMouseButtonDown(0))
//        {
//            if (textComponent.text == lines[index])
//            {
//                NextLine();
//            }
//            else
//            {
//                StopAllCoroutines();
//                textComponent.text = lines[index];
//            }
//        }
//    }

//    void StartDialogue()
//    {
//        index = 0;
//        StartCoroutine(TypeLine());
//    }

//    IEnumerator TypeLine()
//    {
//        foreach (char c in lines[index].ToCharArray())
//        {
//            textComponent.text += c;
//            yield return new WaitForSeconds(textSpeed);
//        }

//        // Nếu là dòng cuối cùng, hiển thị nút Play Button
//        if (index == lines.Length - 1 && playButton != null)
//        {
//            playButton.SetActive(true);
//        }
//    }

//    void NextLine()
//    {
//        if (index < lines.Length - 1)
//        {
//            index++;
//            textComponent.text = string.Empty;

//            if (playButton != null)
//            {
//                playButton.SetActive(false); // Đảm bảo nút luôn ẩn cho đến dòng cuối
//            }

//            StartCoroutine(TypeLine());
//        }
//        else
//        {
//            gameObject.SetActive(false); // Tắt đoạn hội thoại
//        }
//    }
//}
//vuacmt

//using UnityEngine;
//using TMPro;
//using UnityEngine.UI; // Thêm để sử dụng Button
//using System.Collections;

//public class Dialog : MonoBehaviour
//{
//    public TextMeshProUGUI textComponent; // Thành phần hiển thị text
//    public string[] lines; // Các câu thoại
//    public float textSpeed; // Tốc độ hiển thị chữ
//    public Button nextButton; // Nút Button để hiển thị sau khi hết textlog
//    private int index; // Chỉ số của câu thoại hiện tại

//    void Start()
//    {
//        // Kiểm tra nếu các thành phần đã được gán
//        if (textComponent == null)
//        {
//            Debug.LogError("Text Component is not assigned!");
//            return;
//        }

//        if (nextButton == null)
//        {
//            Debug.LogError("Next Button is not assigned!");
//            return;
//        }

//        textComponent.text = string.Empty;
//        nextButton.gameObject.SetActive(false); // Ẩn nút Button ban đầu
//        StartDialogue();
//    }

//    void Update()
//    {
//        if (Input.GetMouseButtonDown(0))
//        {
//            if (textComponent.text == lines[index])
//            {
//                NextLine();
//            }
//            else
//            {
//                StopAllCoroutines();
//                textComponent.text = lines[index];
//            }
//        }
//    }

//    void StartDialogue()
//    {
//        index = 0;
//        StartCoroutine(TypeLine());
//    }

//    IEnumerator TypeLine()
//    {
//        foreach (char c in lines[index].ToCharArray())
//        {
//            textComponent.text += c;
//            yield return new WaitForSeconds(textSpeed);
//        }
//    }

//    void NextLine()
//    {
//        if (index < lines.Length - 1) // Nếu chưa phải câu cuối
//        {
//            index++;
//            textComponent.text = string.Empty;
//            StartCoroutine(TypeLine());
//        }
//        else
//        {
//            // Hiển thị nút Button khi hết textlog
//            nextButton.gameObject.SetActive(true);
//        }
//    }
//}




//using UnityEngine;
//using TMPro;
//using UnityEngine.UI; // Để sử dụng Button
//using UnityEngine.SceneManagement; // Để chuyển scene
//using System.Collections;

//public class Dialog : MonoBehaviour
//{
//    public TextMeshProUGUI textComponent;
//    public string[] lines;
//    public float textSpeed;
//    public Button playButton;
//    private int index;

//    void Start()
//    {
//        if (lines == null || lines.Length == 0)
//        {
//            Debug.LogError("The 'lines' array is empty. Please assign dialogue lines in the Inspector.");
//            return;
//        }
//        textComponent.text = string.Empty;
//        playButton.gameObject.SetActive(false);
//        StartDialogue();
//    }

//    void Update()
//    {
//        if (Input.GetMouseButtonDown(0))
//        {
//            if (textComponent.text == lines[index])
//            {
//                NextLine();
//            }
//            else
//            {
//                StopAllCoroutines();
//                textComponent.text = lines[index];
//            }
//        }
//    }

//    void StartDialogue()
//    {
//        index = 0;
//        if (index < lines.Length)
//        {
//            StartCoroutine(TypeLine());
//        }
//    }

//    IEnumerator TypeLine()
//    {
//        if (index < 0 || index >= lines.Length)
//        {
//            Debug.LogError("Index is out of range for the 'lines' array.");
//            yield break;
//        }

//        foreach (char c in lines[index].ToCharArray())
//        {
//            textComponent.text += c;
//            yield return new WaitForSeconds(textSpeed);
//        }
//    }

//    void NextLine()
//    {
//        if (index < lines.Length - 1)
//        {
//            index++;
//            textComponent.text = string.Empty;
//            StartCoroutine(TypeLine());
//        }
//        else
//        {
//            playButton.gameObject.SetActive(true);
//            gameObject.SetActive(false);
//        }
//    }
//}


