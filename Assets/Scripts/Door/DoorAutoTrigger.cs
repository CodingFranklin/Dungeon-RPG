using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorAutoTrigger : MonoBehaviour
{
    public GameObject model;
    private Transform player;
    private Animator animator;

    private int openHash = Animator.StringToHash("Open");
    private int closeHash = Animator.StringToHash("Close");
    private int directionHash = Animator.StringToHash("Direction");

    [SerializeField] private Vector3 offset;
    [SerializeField] private float triggerDistance;
    [SerializeField] private int direction;
    [SerializeField] private bool isOpen = false;
    [SerializeField] private bool showTriggerRange  = false;
    
    
    public bool isPlayerNearby { get; private set; } = false;
    
    
    void Start()
    {
        animator = model.GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        
        DoorController.RegisterDoor(this);
    }

    void Update()
    {
        TriggerDoor();
    }

    public void TriggerDoor()
    {
        // Check Direction
        Vector3 dir = player.position - transform.position;
        Vector3 localDir = transform.InverseTransformDirection(dir);
        direction = localDir.z < 0 ? -1 : 1;
        
        // Check Distance
        float distance = Vector3.Distance(player.position, transform.position);
        isPlayerNearby = distance < triggerDistance;
        if (isPlayerNearby)
        {
            // *** 可添加UI相关操作 ***
            
            
            // Trigger By Key
            if (Input.GetKeyDown(KeyCode.F))
            {
                // Open State
                if (isOpen)
                {
                    animator.SetTrigger(closeHash);
                    animator.SetInteger(directionHash, direction);
                    isOpen = false;
                }
                // Close State
                else
                {
                    animator.SetTrigger(openHash);
                    animator.SetInteger(directionHash, direction);
                    isOpen = true;
                }
            }
        }
    }

    void OnDrawGizmos()
    {
        if (showTriggerRange)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.TransformPoint(offset), triggerDistance);
        }
    }
}
