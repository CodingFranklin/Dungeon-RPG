using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnEndBehavior : StateMachineBehaviour
{
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        SkeletonController skeleton = animator.GetComponentInParent<SkeletonController>();
        if (skeleton != null)
        {
            skeleton.moveable = true;
        }
    }
}
