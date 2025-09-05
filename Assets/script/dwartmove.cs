using UnityEngine;

public class dwartmove : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private float startingHealth;
    public float currentHealth { get; private set; }

    [SerializeField] private Animator ani;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ani = GetComponent<Animator>();
        currentHealth = startingHealth;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void takeDamage(int damage)
    {
        currentHealth = Mathf.Clamp(currentHealth - damage, 0, startingHealth);

        if (currentHealth > 0)
        {
            ani.SetTrigger("hurt");
        }
        else if (currentHealth <= 0)
        {

            ani.SetTrigger("die");
            Destroy(gameObject, 1f);
        }





    }
}
