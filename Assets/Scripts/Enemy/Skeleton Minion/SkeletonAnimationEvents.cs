using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonAnimationEvents : MonoBehaviour
{
    private SkeletonController controller;

    private void Start()
    {
        controller = transform.parent.GetComponent<SkeletonController>();
    }

    public void SetMoveable()
    {
        controller.moveable = true;
    }

    public void SetUnmoveable()
    {
        controller.moveable = false;
    }

    public void DealDamage()
    {
        controller.DealDamage();
    }
}
