using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class LivingEntity : MonoBehaviour
{
    [Header("基础状态")]
    public float health = 100f;
    public float armor = 5f;
    public float damage;
    public bool isDead = false;

    public void SetHealth(float value)
    {
        health = value;
    }
    
    public void SetArmor(float value)
    {
        armor = value;
    }
    
    public void SetDamage(float value)
    {
        damage = value;
    }
    
    public abstract void DealDamage();

    public virtual void TakeDamage(float receivingDamage)
    {
        float finalDamage =  CalculateDamage(receivingDamage);
        
        health -= finalDamage;
        
        Debug.Log($"{gameObject.name} 受到伤害：{finalDamage}，剩余血量：{health}");

        if (health <= 0)
        {
            health = 0;
            Die();
        }
    }
    
    
    // 可以根据实体身上的状态变化，如“易伤”等
    protected virtual float CalculateDamage(float receivingDamage)
    {
        return Mathf.Max(1, receivingDamage - armor);
    }

    public virtual void Die()
    {
        isDead = true;
        Destroy(gameObject, 5f);
    }
    
    
    
    
}
