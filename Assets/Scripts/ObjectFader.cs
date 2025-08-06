using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectFader : MonoBehaviour
{
    private float fadeInSpeed = 5f, fadeOutSpeed = 2f ,fadeAmount = 0.4f;
    public bool isHit = false;
    
    Material material;
    float originalAlpha;
    private float currentDelay;
    
    
    void Start()
    {
        material = GetComponent<MeshRenderer>().material;
        originalAlpha = material.color.a;
    }

    void Update()
    {
        // 若是被打到，则先把rendering mode设为Fade，再更改其Alpha值
        if (isHit)
        {
            SetMaterialRenderingMode(material, 2);
            FadeNow();
        }
        // 还原Alpha值后再把rendering mode还原为opaque
        else
        {
            ResetFade();
            SetMaterialRenderingMode(material, 0);
        }
    }

    void FadeNow()
    {
        Color currentColor = material.color;
        Color smoothColor = new Color(currentColor.r, currentColor.g, currentColor.b, 
            Mathf.Lerp(currentColor.a, fadeAmount, fadeInSpeed * Time.deltaTime));
        material.color = smoothColor;
    }

    void ResetFade()
    {
        Color currentColor = material.color;
        Color smoothColor = new Color(currentColor.r, currentColor.g, currentColor.b, 
            Mathf.Lerp(originalAlpha, fadeAmount, fadeOutSpeed * Time.deltaTime));
        material.color = smoothColor;
    }
    
    void SetMaterialRenderingMode(Material mat, int mode)
    {
        mat.SetFloat("_Mode", mode);

        if (mode == 0) // Opaque
        {
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
            mat.SetInt("_ZWrite", 1);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.DisableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = -1;
        }
        else if (mode == 2) // Fade
        {
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
        }
    }

}
