using UnityEngine;

public class DestinationMarker : MonoBehaviour
{
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField, Min(0f)]
    private float verticalOffset = 0.05f;
    
    private MaterialPropertyBlock propertyBlock;
    
    public void SetColor(Color color)
    {
        propertyBlock ??= new MaterialPropertyBlock();

        meshRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetColor("_BaseColor", color);
        meshRenderer.SetPropertyBlock(propertyBlock);
    }

    public void Show(Vector3 position)
    {
        transform.position = position + Vector3.up * verticalOffset;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
