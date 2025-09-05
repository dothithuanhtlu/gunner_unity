using UnityEngine;

public class jinnmove : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //public int health = 150;
    [SerializeField] private float startingHealth;
    public float currentHealth { get; private set; }

    [SerializeField] private Animator ani;

    public delegate void HealthChanged(float currentHealth, float maxHealth);
    public event HealthChanged OnHealthChanged;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       ani=GetComponent<Animator>();
        currentHealth = startingHealth;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void takeDamage(int damage)
    {
        currentHealth = Mathf.Clamp(currentHealth - damage, 0, startingHealth);
        OnHealthChanged?.Invoke(currentHealth, startingHealth); // Gọi sự kiện

        if (currentHealth > 0)
        {
            ani.SetTrigger("hurt");
        }
        else if(currentHealth <= 0)
        {
            
            ani.SetTrigger("die");
            Destroy(gameObject,1f);
        }
        




    }

}
