using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

public class PlayerCombat : LivingEntity
{
    private RogueHAnimator rogueHAnimator;
    private Animator animator;
    
    [Header("近战")]
    public Transform firstSphereCenter;
    public Transform lastSphereCenter;
    public float damageableRadius;
    public LayerMask enemyMask;
    
    [Header("远程")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Transform playerBody;
    [SerializeField] private float recallRange;
    public int arrowMax = 10;
    public int arrowCurrent = 10;
    public float arrowDamage = 20f;
    public float arrowSpeed = 25f;
    public List<ArrowController> arrowsInScene = new List<ArrowController>();

    void Start()
    {
        rogueHAnimator = transform.GetChild(0).GetComponent<RogueHAnimator>();
        animator = transform.GetChild(0).gameObject.GetComponent<Animator>();
    }

    private void Update()
    {
        if (animator.GetBool("isAiming"))
        {
            LookAtMouse();
        }

        RecallArrows();
    }

    public override void DealDamage()
    {
        Collider[] targets = Physics.OverlapCapsule(firstSphereCenter.position, lastSphereCenter.position, damageableRadius, enemyMask);

        foreach (Collider target in targets)
        {
            LivingEntity targetEntity = target.GetComponent<LivingEntity>();

            if (targetEntity != null && targetEntity != this)
            {
                targetEntity.TakeDamage(damage);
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
    
    public void LookAtMouse()
    {
        Plane groundPlane = new Plane(Vector3.up, new Vector3(0, playerBody.position.y, 0)); 
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        if (groundPlane.Raycast(ray, out float enter))
        {
            Vector3 hitPoint = ray.GetPoint(enter); // 鼠标投影在 plane 上的点
            Vector3 lookDir = hitPoint - playerBody.position;
            lookDir.y = 0f;

            if (lookDir != Vector3.zero)
            {
                Quaternion targetRot = Quaternion.LookRotation(lookDir);
                playerBody.rotation = Quaternion.Slerp(playerBody.rotation, targetRot, Time.deltaTime * 20f);
            }

            // Gizmos 可视化调试（Scene 视图）
            Debug.DrawLine(playerBody.position + Vector3.up * 0.5f, hitPoint, Color.red);
        }
    }
    
    void RecallArrows()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            foreach (ArrowController arrow in arrowsInScene)
            {
                if (arrow == null)
                {
                    UnregisterArrow(arrow);
                    continue;
                }
                
                if (arrow.hasHit && !arrow.isReturning)
                {
                    float distance = Vector3.Distance(arrow.transform.position, transform.position);
                    if (distance <= recallRange)
                    {
                        arrow.StartReturn(transform);
                    }
                }
            }
        }
        
    }

    public void ArrowChecker(int delta)
    {
        arrowCurrent += delta;
        arrowCurrent = Mathf.Clamp(arrowCurrent, 0, arrowMax);
    }
    
    public void RegisterArrow(ArrowController arrow)
    {
        if (arrow != null && !arrowsInScene.Contains(arrow))
        {
            arrowsInScene.Add(arrow);
        }
    }

    public void UnregisterArrow(ArrowController arrow)
    {
        if (arrow != null)
        {
            arrowsInScene.Remove(arrow);
        }
    }

    public override void Die()
    {
        animator.ResetTrigger("isHit");
        GameManager.instance.isDead = true;
        animator.SetTrigger("isDead");
        base.Die();
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(firstSphereCenter.position, damageableRadius);
        Gizmos.DrawWireSphere(lastSphereCenter.position, damageableRadius);
    }
}
