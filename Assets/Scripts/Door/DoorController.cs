using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorController : MonoBehaviour
{
    public static DoorController instance;
    public bool showIcon = false;
    [SerializeField] private GameObject icon;

    private static List<DoorAutoTrigger> doors = new List<DoorAutoTrigger>();
    
    void Start()
    {
        instance = this;
    }

    public static void RegisterDoor(DoorAutoTrigger door)
    {
        if (!doors.Contains(door))
        {
            doors.Add(door);
        }
        
    }

    public static void UnregisterDoor(DoorAutoTrigger door)
    {
        if (doors.Contains(door))
        {
            doors.Remove(door);
        }
    }

    void Update()
    {
        showIcon = false;

        foreach (DoorAutoTrigger door in doors)
        {
            if (door.isPlayerNearby)
            {
                showIcon = true;
                break;
            }
        }

        icon.SetActive(showIcon);
    }
}
