using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlotPoints : MonoBehaviour
{
    [Header("Background")]
    public float width;
    public float height;
    public float pointDistance;
    
    [Header("Point")]
    public Color color = Color.white;
    public float pointRadius;
    public float yOffset;

    void OnDrawGizmos()
    {
        Gizmos.color = color;
        // 象限一
        for (int i = 0; i < width / 2; i++)
        {
            for (int j = 0; j < height / 2; j++)
            {
                Gizmos.DrawSphere(new Vector3(i, yOffset, j) * pointDistance, pointRadius);
            }
        }
        // 象限二
        for (int i = 0; i < width / 2; i++)
        {
            for (int j = 0; j < height / 2; j++)
            {
                Gizmos.DrawSphere(new Vector3(-i, yOffset, j) * pointDistance, pointRadius);
            }
        }
        // 象限三
        for (int i = 0; i < width / 2; i++)
        {
            for (int j = 0; j < height / 2; j++)
            {
                Gizmos.DrawSphere(new Vector3(-i, yOffset, -j) * pointDistance, pointRadius);
            }
        }
        // 象限四
        for (int i = 0; i < width / 2; i++)
        {
            for (int j = 0; j < height / 2; j++)
            {
                Gizmos.DrawSphere(new Vector3(i, yOffset, -j) * pointDistance, pointRadius);
            }
        }
        
    }
}
