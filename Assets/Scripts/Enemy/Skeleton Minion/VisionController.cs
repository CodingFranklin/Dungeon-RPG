using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

public class VisionController : MonoBehaviour
{
    [Header("Vision Settings")]
    public float angleRange = 90f;
    public int rayCount = 10;
    public float viewDistance = 10f;
    public float detectInterval = 0.2f;
    public float forgetTime = 1.0f;
    private float lastSeenTime = -Mathf.Infinity;
    private bool isSeeing = false;
    
    [Header("LayerMasks")]
    public LayerMask targetLayer;
    public LayerMask obstacleLayer;
    
    // Vision Mesh
    private Mesh visionMesh;
    private MeshFilter meshFilter;
    private List<Vector3> vertices =  new List<Vector3>();
    private List<int> triangles =  new List<int>();
    
    
    public event Action<GameObject> OnTargetDetected;
    public event Action OnTargetLost;

    
    private GameObject target;
    private SkeletonController skeletonController;
    
   
    void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player");
        skeletonController = GetComponent<SkeletonController>();
        
        meshFilter = GetComponent<MeshFilter>();
        visionMesh = new Mesh();
        visionMesh.name = "View Mesh";
        meshFilter.mesh = visionMesh;
        
        StartCoroutine(VisionCoroutine());
    }

    IEnumerator VisionCoroutine()
    {
        while (true)
        {
            bool detected = Detect();
            if (detected)
            {
                lastSeenTime = Time.time;
                if (!isSeeing)
                {
                    isSeeing = true;
                    OnTargetDetected?.Invoke(target); // 触发“看见了”
                }
            }
            else if (isSeeing && Time.time - lastSeenTime > forgetTime)
            {
                isSeeing = false;
                OnTargetLost?.Invoke(); // 触发“看不到了”
            }
            
            // 每过detectInterval进行一轮检测
            yield return new WaitForSeconds(detectInterval);
        }
    }

    private bool Detect()
    {
        bool detected = false;
        
        Vector3 origin = transform.position;
        float startAngle = -angleRange / 2;
        float angleDiff = angleRange / rayCount;
        
        // 清空上一次的连接点
        vertices.Clear();
        triangles.Clear();

        vertices.Add(Vector3.zero); // Mesh 中心点（局部坐标）

        // 将射线从开始角度每次增加固定差值，实现扇形探测范围
        for (int i = 0; i <= rayCount; i++)
        {
            // 计算每一条射线的角度
            float angle = startAngle + angleDiff * i;
            Vector3 dir = Quaternion.Euler(0, angle, 0) * transform.forward;
            
            // 若是没有打到任何物品，则连接点设为射线尽头
            Vector3 localDir = Quaternion.Euler(0, angle, 0) * Vector3.forward;
            Vector3 hitPoint = origin + dir * viewDistance;

            if (Physics.Raycast(origin, dir, out RaycastHit hit, viewDistance, targetLayer | obstacleLayer))
            {
                // 若是打到墙体，那射线则到墙体处停止
                hitPoint = hit.point;
                
                // 检测到目标
                if (((1 << hit.collider.gameObject.layer) & targetLayer) != 0)
                {
                    
                    Debug.Log("检测到目标！！");
                    skeletonController.playerInSightRange = true;
                    detected = true;
                }
            }
            
            // 转为本地坐标
            Vector3 localPoint = transform.InverseTransformPoint(hitPoint);
            vertices.Add(localPoint);
            
            // 构建三角面片
            if (i >= 1)
            {
                triangles.Add(0);
                triangles.Add(i);
                triangles.Add(i + 1);
            }
            
            // 生成mesh
            visionMesh.Clear();
            visionMesh.vertices = vertices.ToArray();
            visionMesh.triangles = triangles.ToArray();
            visionMesh.RecalculateNormals();
        }
        
        return detected;
    }
}
