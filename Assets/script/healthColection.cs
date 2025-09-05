using UnityEngine;

public class healthColection : MonoBehaviour
{
    [SerializeField] private float healthValue;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "player")
        {
            collision.GetComponent<health>().addHealth(healthValue);
            gameObject.SetActive(false);
        }
    }
}
