using UnityEngine;

public class LaserPointer : MonoBehaviour
{
    public LineRenderer lineRenderer;
    public Transform shootPoint;
    public float maxDistance = 50f;

    void Start()
    {
        if (lineRenderer == null)
        {
            lineRenderer = GetComponent<LineRenderer>();
        }

        if (lineRenderer != null)
        {
            lineRenderer.enabled = true;
            lineRenderer.positionCount = 2;
        }
    }

    void Update()
    {
        if (lineRenderer == null || shootPoint == null)
        {
            return;
        }

        Vector3 startPoint = shootPoint.position;
        Vector3 endPoint = shootPoint.position + shootPoint.forward * maxDistance;

        RaycastHit hit;
        if (Physics.Raycast(shootPoint.position, shootPoint.forward, out hit, maxDistance))
        {
            endPoint = hit.point;
        }

        lineRenderer.SetPosition(0, startPoint);
        lineRenderer.SetPosition(1, endPoint);
    }
}