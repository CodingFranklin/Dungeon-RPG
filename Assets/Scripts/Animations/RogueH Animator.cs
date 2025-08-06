using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class RogueHAnimator : MonoBehaviour
{
    private Animator animator;
    PlayerMovement playerMovement;
    PlayerCombat playerCombat;
    
    private int velocityHash;
    private int dodgeHash;
    private int attackHash;
    private int comboHash;
    private int aimingHash;
    private int shootHash;
    private int reloadHash;
    
    [Header("Melee Attack")]
    public int comboStep = 0;
    public float maxComboTimer = 1.5f;
    private float startTime;
    private float lastAttackTime = -1f;
    private bool allowNextCombo = true;
    
    [Header("Ranged Attack")]
    public float shootCooldown = 1.0f;
    private float lastShootTime = -999f;
    private bool isReloading = false;
    public GameObject arrowPrefab;
    public Transform firePoint;
    
    
    
    
    // Start is called before the first frame update
    void Start()
    {
        playerMovement = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
        playerCombat = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerCombat>();
        animator = GetComponent<Animator>();
        
        // Animator Parameters Hash Codes
        velocityHash = Animator.StringToHash("Speed");
        dodgeHash = Animator.StringToHash("Dodge");
        attackHash = Animator.StringToHash("isAttack");
        comboHash = Animator.StringToHash("comboStep");
        aimingHash = Animator.StringToHash("isAiming");
        shootHash = Animator.StringToHash("Shoot");
        reloadHash = Animator.StringToHash("Reload");

    }

    // Update is called once per frame
    void Update()
    {
        // Movement();
        // Dodge();
        // MeleeAttack();
        ComboResetChecker();
    }

    public void Movement()
    {
        // 瞄准时不移动
        if (animator.GetBool(aimingHash)) return;
        
        
        float movement = Mathf.Sqrt(Mathf.Pow(playerMovement.horizontalInput,2) + Mathf.Pow(playerMovement.verticalInput,2));
        
        float input = Mathf.Clamp(movement, 0, 1);
        
        animator.SetFloat(velocityHash, input);
    }

    // 动画触发
    public void Dodge()
    {
        animator.SetTrigger(dodgeHash);
    }

    public void MeleeAttack()
    {
        if (Input.GetMouseButtonDown(0) && !animator.GetBool(aimingHash))
        {
            // 若是可连段 (通过动画事件限制最小连段时间)
            if (allowNextCombo)
            {
                // 未超过最大连段时间
                if (Time.time - lastAttackTime <= maxComboTimer)
                {
                    comboStep++;
                    if (comboStep > 4)
                        comboStep = 1;
                }
                // 连段时间已过，重新回到第一步
                else
                {
                    comboStep = 1;
                }
            }
            

            lastAttackTime = Time.time;

            animator.SetBool(attackHash, true);
            animator.SetInteger(comboHash, comboStep);
            allowNextCombo = false;
        }
    }
    
    /**
     * 在没有鼠标点击的情况下，检查检查是否超过连段时间，若是则退出攻击状态
     */
    private void ComboResetChecker()
    {
        if (comboStep >= 0 && Time.time - lastAttackTime > maxComboTimer)
        {
            comboStep = 0;
            animator.SetInteger(comboHash, comboStep);
            animator.SetBool(attackHash, false);
        }
    }

    public void RangedAttack()
    {
        // Aiming
        if (Input.GetMouseButton(1))
        {
            SetLayerWeightInstant(animator, "Ranged", 1f);
            animator.SetBool(aimingHash, true);

            if (Input.GetMouseButtonDown(0) && playerCombat.arrowCurrent > 0)
            {
                // Shooting
                animator.ResetTrigger(shootHash);
                animator.SetTrigger(shootHash);
                playerCombat.ArrowChecker(-1);
                
                
                InstantiateArrow();
            }
        }
        else
        {
            SetLayerWeightSmooth(animator, "Ranged", 0f, 0.7f);
            animator.SetBool(aimingHash, false);
        }
    }
    

    public void InstantiateArrow()
    {
        // Instantiate and Register 
        GameObject arrowObj = Instantiate(arrowPrefab, firePoint.position, transform.rotation);
        ArrowController arrow = arrowObj.GetComponent<ArrowController>();
        if (arrow != null)
        {
            playerCombat.RegisterArrow(arrow); 
        }
    }

    

    public void EnableCombo()
    {
        allowNextCombo = true;
    }

    public void DealDamage()
    {
        Debug.Log("动画事件触发 Player: DealDamage()");
        playerCombat.DealDamage();
    }
    
    void SetLayerWeightInstant(Animator animator, string layerName, float targetWeight)
    {
        int layerIndex = animator.GetLayerIndex(layerName);
        if (layerIndex < 0) return;
        animator.SetLayerWeight(layerIndex, targetWeight);
    }
    
    void SetLayerWeightSmooth(Animator animator, string layerName, float targetWeight, float speed = 5f)
    {
        int layerIndex = animator.GetLayerIndex(layerName);
        if (layerIndex < 0) return; // 防止名称错误

        float currentWeight = animator.GetLayerWeight(layerIndex);
        float newWeight = Mathf.MoveTowards(currentWeight, targetWeight, Time.deltaTime * speed);
        animator.SetLayerWeight(layerIndex, newWeight);
    }
}
