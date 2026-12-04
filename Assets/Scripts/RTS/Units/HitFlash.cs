using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitFlash : MonoBehaviour
{
    [SerializeField] private Renderer[] targetRenderers;
    [SerializeField] private Color flashColor = Color.red;
    [SerializeField, Min(0f)] private float duration = 0.1f;
    
    private static readonly int BaseColorHash = Shader.PropertyToID("_BaseColor");
    
    private MaterialPropertyBlock propertyBlock;
    private Coroutine flashCoroutine;
    private Color[] originalColors;

    private void Awake()
    {
        propertyBlock = new MaterialPropertyBlock();
        originalColors = new Color[targetRenderers.Length];
        
        for (int i = 0; i < targetRenderers.Length; i++)
        {
            originalColors[i] = targetRenderers[i].sharedMaterial.GetColor(BaseColorHash);
        }
    }

    public void Play()
    {
        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(Flash());
    }

    private IEnumerator Flash()
    {
        SetColor(flashColor);
        
        yield return new WaitForSeconds(duration);

        RestoreColors();
        flashCoroutine = null;
    }

    private void SetColor(Color color)
    {
        foreach (Renderer targetRenderer in targetRenderers)
        {
            targetRenderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetColor(BaseColorHash, color);
            targetRenderer.SetPropertyBlock(propertyBlock);
        }
    }
    
    private void RestoreColors()
    {
        for (int i = 0; i < targetRenderers.Length; i++)
        {
            Renderer targetRenderer = targetRenderers[i];

            targetRenderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetColor(BaseColorHash, originalColors[i]);
            targetRenderer.SetPropertyBlock(propertyBlock);
        }
    }
}
