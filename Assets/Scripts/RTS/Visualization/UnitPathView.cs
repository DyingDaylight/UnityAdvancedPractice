using UnityEngine;

public class UnitPathView : MonoBehaviour
{
    [SerializeField] private LineRenderer activePath;
    [SerializeField] private LineRenderer queuedPath;
    [SerializeField] private LineRenderer previewPath;
    
    [SerializeField, Min(0f)] 
    private float verticalOffset = 0.05f;

    public void ShowActivePath(Vector3[] points)
    {
        ShowPath(activePath, points);
    }

    public void ShowQueuedPath(Vector3[] points)
    {
        ShowPath(queuedPath, points);
    }

    public void ShowPreviewPath(Vector3[] points)
    {
        ShowPath(previewPath, points);
    }

    public void ClearActivePath()
    {
        activePath.positionCount = 0;
    }

    public void ClearQueuedPath()
    {
        queuedPath.positionCount = 0;
    }

    public void ClearPreviewPath()
    {
        previewPath.positionCount = 0;
    }

    public void Clear()
    {
        ClearActivePath();
        ClearQueuedPath();
        ClearPreviewPath();
    }

    private void ShowPath(LineRenderer lineRenderer, Vector3[] points)
    {
        lineRenderer.positionCount = points.Length;

        for (int i = 0; i < points.Length; i++)
        {
            lineRenderer.SetPosition(i, points[i] + Vector3.up * verticalOffset);
        }
    }
}
