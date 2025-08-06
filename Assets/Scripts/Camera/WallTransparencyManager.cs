using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class WallTransparencyManager : MonoBehaviour
{
    public LayerMask layerMask;
    public float radius;
    public float maxDistance;
    
    private Vector3 direction;
    private ObjectFader lastFader;
    private Transform player;
    private ObjectFader fader;
    
    
    private RaycastHit[] hits;
    private List<ObjectFader> currentFaders = new List<ObjectFader>();
    private List<ObjectFader> lastFaders = new List<ObjectFader>();
    
    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        direction = player.position - transform.position;

        hits = Physics.SphereCastAll(transform.position, radius, direction, maxDistance, layerMask);
        
        // 更新currentFaders和lastFaders
        lastFaders.Clear();
        lastFaders.AddRange(currentFaders);
        currentFaders.Clear();

        foreach (RaycastHit hit in hits)
        {
            // 若是打到Player则直接跳过
            if (hit.collider.gameObject.transform == player)
                continue;

            // 用while loop找到带有ObjectFader脚本的物体
            Transform current = hit.collider.gameObject.transform;
            fader = null;

            while (current != null)
            {
                fader = current.GetComponent<ObjectFader>();
                if (fader != null)
                    break;
                current = current.parent;
            }

            // 更新currentFaders并调用打到墙体的ObjectFader
            if (fader != null && !currentFaders.Contains(fader))
            {
                fader.isHit = true;
                currentFaders.Add(fader);
            }
        }
        
        // 将上一次调用过的还原
        foreach (ObjectFader lastFader in lastFaders)
        {
            if (!currentFaders.Contains(lastFader))
                lastFader.isHit = false;
        }
    }
    private void OnDrawGizmos()
    {
        if (player == null)
            return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + direction.normalized * maxDistance, radius);
    }
}
