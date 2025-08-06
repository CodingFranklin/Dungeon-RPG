using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class SkeletonCombat : LivingEntity
{
    private Animator animator;
    public float attackRadius;
    public Vector3 attackOffset;
    public LayerMask playerMask;

    void Start()
    {
        animator = transform.GetChild(0).GetComponent<Animator>();
    }

    public override void DealDamage()
    {
        Collider[] targets = Physics.OverlapSphere(transform.TransformPoint(attackOffset), attackRadius, playerMask);
        
        if (targets.Length > 0)
        {
            LivingEntity player = targets[0].GetComponent<LivingEntity>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }
        }
    }
    
    public override void TakeDamage(float damage)
    {
        if (!isDead)
        {
            animator.ResetTrigger("isHit");
            animator.SetTrigger("isHit");
            base.TakeDamage(damage);
        }
    }
    
    public override void Die()
    {
        Debug.Log("敌人死亡");
        animator.SetTrigger("isDead");
        isDead = true;
        
        GetComponent<CapsuleCollider>().enabled = false;
        GetComponent<NavMeshAgent>().enabled = false;
        
        
        // 你可以加上掉落物、死亡动画等逻辑
        // 缓慢下沉
        StartCoroutine(SinkAfterDelay());
        Destroy(gameObject, 5f);
    }
    
    private IEnumerator SinkAfterDelay()
    {
        yield return new WaitForSeconds(2f); // 等待1秒

        float duration = 2f; // 下沉持续时间
        float elapsed = 0f;
        Vector3 startPos = transform.position;
        Vector3 endPos = startPos + Vector3.down * 1f; // 下沉1单位

        while (elapsed < duration)
        {
            transform.position = Vector3.Lerp(startPos, endPos, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = endPos; // 确保最终到达目标位置
    }


    // private void OnDrawGizmos()
    // {
    //     Gizmos.color = Color.cyan;
    //     Gizmos.DrawWireSphere(transform.TransformPoint(attackOffset), attackRadius);
    // }
}
