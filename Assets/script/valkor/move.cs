 using UnityEngine;

public class move : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private float speed;
    private Animator ani;
    private Rigidbody2D body;
    private bool grounded;





    // Start is called once before the first execution of Update after the MonoBehaviour is created


    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        ani = GetComponent<Animator>();

    }

    // Update is called once per frame
    private void Update()
    {
        //float hori = Input.GetAxis("Horizontal");
        //body.linearVelocity = new Vector2(hori * speed, body.linearVelocity.y);

        // Lấy giá trị hiện tại của localScale để chỉ thay đổi hướng mà không ảnh hưởng đến kích thước
        Vector3 currentScale = transform.localScale;



        if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.localScale = new Vector3(Mathf.Abs(currentScale.x), currentScale.y, currentScale.z);
            transform.Translate(Vector2.right * speed * Time.fixedDeltaTime);


            transform.position += Vector3.right * speed * Time.fixedDeltaTime;
        }
        else if (Input.GetKey(KeyCode.LeftArrow))
        {
            transform.localScale = new Vector3(-Mathf.Abs(currentScale.x), currentScale.y, currentScale.z);
            transform.Translate(Vector2.left * speed * Time.fixedDeltaTime);

            transform.position += Vector3.left * speed * Time.fixedDeltaTime;
        }

        if (Input.GetKey(KeyCode.UpArrow) && grounded)

            Jumpt();


        //ani.SetBool("run", hori != 0);
        ani.SetBool("run", Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.LeftArrow));
        ani.SetBool("grounded", grounded);




    }

    private void Jumpt()
    {
        body.linearVelocity = new Vector2(body.linearVelocity.x, speed);
        grounded = false;
        ani.SetTrigger("jump");

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground" )
        {
            grounded = true;

        }
        else if( collision.gameObject.tag == "wall")
        {
            if(body !=null)
            {
                body.linearVelocity = Vector2.zero;
            }
        }
    }




}
