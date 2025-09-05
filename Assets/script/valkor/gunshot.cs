using UnityEngine;

public class gunshot : MonoBehaviour
{
    public Transform gunPoint;
    public GameObject gunFab;
    private Animator anim;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.J))
        {
            shoot();

        }
       
    }
    void shoot()
    {
        GameObject bullet = Instantiate(gunFab, gunPoint.position, gunPoint.rotation);


        float direction = transform.localScale.x > 0 ? 1f : -1f;




        // Truyền hướng bắn vào script của viên đạn
        shot bulletScript = bullet.GetComponent<shot>();
        bulletScript.direction = direction;

        // Xoay viên đạn nếu cần thiết
        if (direction < 0)
        {
            bullet.transform.localScale = new Vector3(-Mathf.Abs(bullet.transform.localScale.x),
                                                      bullet.transform.localScale.y,
                                                      bullet.transform.localScale.z);
        }

        //if (bullet == waller)
        //{
        //    Destroy(bullet);
        //}



        anim.SetTrigger("attack");

    }

}
