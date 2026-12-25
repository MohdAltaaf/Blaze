using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public abstract class Enemy : MonoBehaviour
{
    [SerializeField] protected float health;
    [SerializeField] protected float speed; 
    [SerializeField] protected float armor;
    protected GameObject player;
    protected Rigidbody2D rb;



    protected virtual void Awake()
    {

        player = GameObject.FindGameObjectWithTag("Player");
        if(player == null )
            Debug.Log("No Player in scene");

    }
    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    public abstract void Move();
    public abstract void Attack();
    public virtual void TakeDamage(float damage)
    {
        health -= Mathf.Max(0, damage - armor);
        if(health <= 0)
            Die();
    }
    public virtual void Die()
    {
        Destroy(gameObject);
    }



    
}
