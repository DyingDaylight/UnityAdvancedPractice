using System;
using System.Collections.Generic;
using UnityEngine;

public class UnitPathView : MonoBehaviour
{
    [SerializeField] private LineRenderer activePath;
    [SerializeField] private LineRenderer queuedPath;
    [SerializeField] private LineRenderer previewPath;
    
    [SerializeField] private DestinationMarker activeDestination;
    [SerializeField] private Color activeColor;
    [SerializeField] private DestinationMarker markerPrefab;
    [SerializeField] private Color queuedColor;
    [SerializeField] private DestinationMarker previewDestination;
    [SerializeField] private Color previewColor;
    
    private readonly List<LineRenderer> queuedSegments = new List<LineRenderer>();
    private readonly List<DestinationMarker> queuedMarkers = new List<DestinationMarker>();
    
    [SerializeField, Min(0f)] 
    private float lineVerticalOffset = 0.05f;

    private void Start()
    {
        activeDestination.SetColor(activeColor);
        activeDestination.Hide();
        previewDestination.SetColor(previewColor);
        previewDestination.Hide();
    }

    public void ShowActivePath(Vector3[] points)
    {
        ShowPath(activePath, points);
        
        activeDestination.Show(points[^1]);
    }

    public void ShowQueuedPath(Vector3[] points)
    {
        ShowPath(queuedPath, points);
    }

    public void ShowPreviewPath(Vector3[] points)
    {
        ShowPath(previewPath, points);
        
        previewDestination.Show(points[^1]);
    }

    public void ShowQueuedPath(IReadOnlyList<Vector3[]> segments)
    {
        for (int i = 0; i < segments.Count; i++)
        {
            if (i >= queuedSegments.Count)
            {
                LineRenderer segment = Instantiate(queuedPath, transform);
                queuedSegments.Add(segment);
            }
            ShowPath(queuedSegments[i], segments[i]);
        }

        for (int i = segments.Count; i < queuedSegments.Count; i++)
            queuedSegments[i].positionCount = 0;
    }
    
    public void ShowQueuedMarkers(Vector3[] points)
    {
        for (int i = 0; i < points.Length; i++)
        {
            if (i >= queuedMarkers.Count)
            {
                DestinationMarker marker = Instantiate(markerPrefab, transform);
                marker.SetColor(queuedColor);
                queuedMarkers.Add(marker);
            }
            
            queuedMarkers[i].Show(points[i]);
        }
        
        for (int i = points.Length; i < queuedMarkers.Count; i++)
            queuedMarkers[i].Hide();
    }

    public void ClearActivePath()
    {
        activePath.positionCount = 0;
        activeDestination.Hide();
    }

    public void ClearQueuedPath()
    {
        foreach (LineRenderer segment in queuedSegments)
            segment.positionCount = 0;
        
        foreach (DestinationMarker marker in queuedMarkers)
            marker.Hide();
    }

    public void ClearPreviewPath()
    {
        previewPath.positionCount = 0;
        previewDestination.Hide();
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
            lineRenderer.SetPosition(i, points[i] + Vector3.up * lineVerticalOffset);
        }
    }
}
