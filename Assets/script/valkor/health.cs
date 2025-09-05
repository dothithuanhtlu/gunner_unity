using System.Diagnostics;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class health : MonoBehaviour
{
    //[SerializeField] private float startingHealth;
    //public float currentHealth { get; private set; }

    //private Animator ani;
    //private bool dead;

    //// Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start()
    //{
    //    currentHealth = startingHealth;  
    //    ani = GetComponent<Animator>();
    //}

    //// Update is called once per frame
    //void Update()
    //{
    //    if (Input.GetKeyDown(KeyCode.E))
    //    {
    //        TakeDamage(2);
    //    }
    //}

    //public void TakeDamage(float _dama)
    //{
    //    currentHealth = Mathf.Clamp(currentHealth- _dama,0,startingHealth);
    //    if (currentHealth > 0)
    //    {
    //        ani.SetTrigger("hurt");
    //    }
    //    else
    //    {
    //        if (!dead) {
    //             ani.SetTrigger("die");
    //             GetComponent<move>().enabled = false;
    //            dead = true;
    //        }

    //    }
    //}

    //public void addHealth(float _value)
    //{
    //    currentHealth = Mathf.Clamp(currentHealth - _value, 0, startingHealth);
    //}

    [Header("Health Settings")]
    [SerializeField] private float startingHealth = 10f;
    public float currentHealth { get; private set; }

    private Animator ani;
    private bool dead;

    // Sự kiện được gọi khi máu thay đổi
    public delegate void HealthChanged(float currentHealth, float maxHealth);
    public event HealthChanged OnHealthChanged;

    private void Start()
    {
        currentHealth = startingHealth;
        ani = GetComponent<Animator>();
    }

    public void TakeDamage(float damage)
    {
        if (dead) return;

        currentHealth = Mathf.Clamp(currentHealth - damage, 0, startingHealth);
        OnHealthChanged?.Invoke(currentHealth, startingHealth); // Gọi sự kiện

        if (currentHealth > 0)
        {
            ani.SetTrigger("hurt");
        }
        else
        {
            if (!dead)
            {
                ani.SetTrigger("die");
                GetComponent<move>().enabled = false;
                dead = true;
            }
        }
    }

    public void addHealth(float value)
    {
        if (dead) return;

        currentHealth = Mathf.Clamp(currentHealth + value, 0, startingHealth);
        OnHealthChanged?.Invoke(currentHealth, startingHealth); // Gọi sự kiện
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "jinn" ||
        collision.gameObject.tag == "dwart" ||
        collision.gameObject.tag == "boss")
        {
            TakeDamage(1f); // Gọi phương thức trừ máu, giá trị sát thương là 1 (bạn có thể thay đổi)
        }
    }

}
