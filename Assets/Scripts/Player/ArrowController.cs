using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ArrowController : MonoBehaviour
{
    private PlayerCombat playercombat;
    private TrailRenderer trailRenderer;
    
    public float insertDistance = 0.5f;
    public bool hasHit = false;
    public bool isReturning = false;
    
    public float controlPercentage = 0.5f;
    public float returnHeightCurve = 0.5f;
    
    private Transform returnTarget;
    private float returnSpeed = 15f;
    private float returnRotationSpeed = 720f;
    private float t;
    private Vector3 startPos;
    private Quaternion initRotation;
    private Vector3 direction;
    
    
    
    void Start()
    {
        playercombat = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerCombat>();
        
        trailRenderer = transform.GetChild(1).GetComponent<TrailRenderer>();
        
        trailRenderer.emitting = true;
        
        direction = transform.forward;
        
        initRotation = transform.rotation;
    }

    
    void Update()
    {
        if (isReturning)
        {
            ReturnBack();
            return;
        }

        if (!hasHit)
        {
            float distance = playercombat.arrowSpeed * Time.deltaTime;

            if (Physics.Raycast(transform.position, direction, out RaycastHit hit, distance))
            {
                OnHit(hit);
            }
            else
            {
                transform.position += direction * distance;
            }
        }
    }

    private void OnHit(RaycastHit hit)
    {
        hasHit = true;
        
        LivingEntity target = hit.collider.GetComponent<LivingEntity>();
        if (target != null)
        {
            target.TakeDamage(playercombat.arrowDamage);
        }
        
        
        // 碰撞后固定位置
        transform.position = hit.point + direction * insertDistance;

        // 用飞行方向朝墙面插入
        transform.rotation = Quaternion.LookRotation(direction);
        
        // 并入子物体
        transform.parent = hit.transform;
        
        

        // 可拾取设置（可选）
        // gameObject.tag = "ArrowPickup";

        // 停止箭矢更新
        trailRenderer.emitting = false;
    }

    /**
     *  “贝塞尔曲线“  ?
     */
    private void ReturnBack()
    {
        t += Time.deltaTime * 1.5f;
            
        // 曲线轨迹 （二阶贝塞尔曲线）
        // 注：Lerp(A, B, t) = A + (B - A) * t
        // 即，在 A 和 B 之间插值，返回位于两者之间 t 百分比位置的点。
        Vector3 controlPoint = Vector3.Lerp(startPos, returnTarget.position, controlPercentage) + Vector3.up * returnHeightCurve;
        Vector3 p1 = Vector3.Lerp(startPos, controlPoint, t);
        Vector3 p2 = Vector3.Lerp(controlPoint, returnTarget.position, t);
        transform.position = Vector3.Lerp(p1, p2, t);
            
        // 朝向控制
        Vector3 dir = returnTarget.position - transform.position;
        if (dir != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(initRotation, targetRot, t); 
        }
            
        // 到达终点
        if (Vector3.Distance(transform.position, returnTarget.transform.position) <= 0.5f)
        {
            //可做相应调整，回收箭矢，箭矢数量+1等等
            playercombat.UnregisterArrow(this);
            playercombat.ArrowChecker(+1);
            Destroy(gameObject);
        }
    }
    
    public void StartReturn(Transform target)
    {
        isReturning = true;
        returnTarget = target;
        t = 0f;
        startPos = transform.position;

        // 取消父物体，避免位置被绑定
        transform.SetParent(null);
    }
}
