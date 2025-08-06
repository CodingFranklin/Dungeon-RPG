using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class SkeletonController : MonoBehaviour
{
    [Header("Skeleton Properties")]
    public NavMeshAgent agent;
    
    private Transform player;
    
    private Animator animator;
    
    private VisionController visionController;
    
    SkeletonCombat skeletonCombat;
    
    public LayerMask floorMask, playerMask, wallLayer;

    public bool moveable = false;
    
    [Header("Patrol")]
    public Vector3 walkPoint;
    public bool walkPointSet;
    public float walkPointRange;
    public float walkSpeed; 
    public bool wasChasingPlayer = false;
    
    [Header("Attack")]
    public float timeBetweenAttacks;
    public float attackRecovery;
    bool alreadyAttacked;
    bool isAttacking = false;
    public float attackRange;

    [Header("Chase")] 
    public float chaseRotationSpeed = 5f;
    public float runSpeed;
    
    
    [Header("Range")]
    public float nearbyRange;
    public bool isPlayerNearBy;
    public bool playerInSightRange;
    public bool playerInAttackRange;


    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        agent = GetComponent<NavMeshAgent>();
        animator = transform.GetChild(0).GetComponent<Animator>();
        visionController = GetComponent<VisionController>();
        skeletonCombat = GetComponent<SkeletonCombat>();
        
        // 看见目标，就设置为 true
        visionController.OnTargetDetected += (gameObject) => playerInSightRange = true;

        // 看不到目标，设置为 false
        visionController.OnTargetLost += () => playerInSightRange = false;
        
        animator.applyRootMotion = false;
    }

    void Update()
    {
        // playerInSightRange 由 VisionController 控制
        isPlayerNearBy = Physics.CheckSphere(transform.position, nearbyRange, playerMask);
        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, playerMask);

        if (moveable && !skeletonCombat.isDead)
        {
            // 若是在攻击状态中，则不触发其他动画
            if (isAttacking)
            {
                return;
            }
            
            if (wasChasingPlayer && !playerInSightRange && !playerInAttackRange)
            {
                walkPointSet = false;
            }
            
            if (!playerInSightRange && !playerInAttackRange && !isPlayerNearBy)
            {
                Patrol();
                animator.SetBool("isPatrol", true);
                animator.SetBool("hasTarget", false);
            }

            if ((playerInSightRange || isPlayerNearBy) && !playerInAttackRange)
            {
                Chase();
                animator.SetBool("isPatrol", false);
                animator.SetBool("hasTarget", true);
            }

            if ((playerInSightRange || isPlayerNearBy) && playerInAttackRange)
            {
                Attack();
                animator.SetBool("isPatrol", false);
                animator.SetBool("hasTarget", false);
                
            }
            
            wasChasingPlayer = playerInSightRange && !playerInAttackRange;
        }
    }

    private void Patrol()
    {
        agent.speed = walkSpeed;
        
        if (!walkPointSet) SearchWalkPoint();

        // 若路径点与敌人间有墙体，则重新生成路径点
        if (Physics.Raycast(transform.position, walkPoint - transform.position, out RaycastHit hit,
                Vector3.Distance(walkPoint, transform.position), wallLayer))
        {
            walkPointSet = false;
            return;
        }

        if (walkPointSet) agent.SetDestination(walkPoint);
        
        
        Vector3 distanceToWalkPoint = transform.position - walkPoint;

        if (distanceToWalkPoint.magnitude < 0.2f)
            // 
            walkPointSet = false;
    }
    
    private void Chase()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0; // 保持水平
        
        // 保证追逐过程中始终面朝玩家
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * chaseRotationSpeed); 
        }
        
        agent.speed = runSpeed;
        agent.SetDestination(player.position);
    }
    
    private void Attack()
    {
        // make sure enemy does not move while attacking
        agent.SetDestination(transform.position);
        
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0; // 保持水平
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f); // 5f 是旋转速度
        }

        if (!alreadyAttacked)
        {
            // add attack code here if needed
            isAttacking = true;
            animator.SetTrigger("attack");
            
            alreadyAttacked = true;
            Invoke(nameof(AttackRecovery), attackRecovery);
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }

    private void AttackRecovery()
    {
        isAttacking = false;
    }
    
    private void ResetAttack()
    {
        alreadyAttacked = false;
    }

    private void SearchWalkPoint()
    {
        float randomZ = UnityEngine.Random.Range(-walkPointRange, walkPointRange);
        float randomX = UnityEngine.Random.Range(-walkPointRange, walkPointRange);
        
        Vector3 randomPoint = new Vector3(
            transform.position.x + randomX,
            transform.position.y,
            transform.position.z + randomZ
        );

        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPoint, out hit, 2f, NavMesh.AllAreas))
        {
            walkPoint = hit.position;
        }
        
        if (Physics.Raycast(walkPoint, -transform.up, 2f, floorMask)) 
            walkPointSet = true;
    }

    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(walkPoint, 0.3f);
    }
    
    public void DealDamage()
    {
        Debug.Log("动画事件触发 Skeleton: DealDamage()");
        skeletonCombat.DealDamage();
    }
}
