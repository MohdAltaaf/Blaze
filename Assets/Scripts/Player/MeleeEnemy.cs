using UnityEngine;

public class MeleeEnemy : Enemy
{
    [SerializeField] private float hitDamage;
    [SerializeField] private float attackRadius;
    [SerializeField] private float hitRadius;
    [SerializeField] private float attackCooldown = 1f;
    private float nextAttackTime = 0f; 

    private Vector2 target;
    private float distance; 
    private Vector2 direction;

    private void FixedUpdate()
    {
        
        Move();

    }

    public override void Move()
    {
        if(player == null)
            return;

        target = (Vector2)player.transform.position;
        direction = (target - (Vector2)transform.position).normalized;
        
        distance = Vector3.Magnitude(target - (Vector2)transform.position);

        if(distance > attackRadius)
        {
            rb.linearVelocity = speed * direction;
        }
        else
        {
           if(Time.time >= nextAttackTime)
            {
                rb.linearVelocity = new Vector2(0,0);
                Attack();
                nextAttackTime = Time.time + attackCooldown;
            }

        }
    }

    public override void Attack()
    {
        throw new System.NotImplementedException();
    }
  
  

}
