using UnityEngine;
using System.Collections.Generic;

public class VadaPawPrefab : MonoBehaviour
{
    public float initialRadius = 5f;
    public float fanBlowDistance = 8f;
    public float fanCatchRadius = 2.5f;
    public int maxFanChain = 5;

    public LayerMask wallLayer;
    public LayerMask fanLayer;

    private TeacherController teacherController;
    private Transform teacher;
    private LineRenderer line;

    private bool hasNotifiedTeacher;

    void Start()
    {
        GameObject teacherObject = GameObject.FindWithTag("Teacher");

        if (teacherObject != null)
            teacher = teacherObject.transform;

        teacherController = FindObjectOfType<TeacherController>();
        line = GetComponent<LineRenderer>();

        if (line == null)
        {
            Debug.LogError("VadaPawPrefab needs a LineRenderer!");
            enabled = false;
            return;
        }

        line.useWorldSpace = true;
        line.startWidth = 0.15f;
        line.endWidth = 0.15f;

    }

    void Update()
    {
        if (teacher == null)
        {
            line.positionCount = 0;
            return;
        }

        List<Vector3> path = new List<Vector3>
        {
            transform.position
        };

        HashSet<Transform> visited = new HashSet<Transform>();

        Transform fan = FindNearestFan(transform.position, initialRadius);

        if (fan == null)
        {
            if (CanReachTeacher(transform.position, initialRadius))
                path.Add(teacher.position);
        }
        else
        {
            path.Add(fan.position);
            visited.Add(fan);

            for (int i = 0; i < maxFanChain; i++)
            {
                Vector3 start = fan.position;
                Vector3 direction = fan.forward.normalized;

                float distance = fanBlowDistance;

                if (Physics.Raycast(start, direction, out RaycastHit wallHit,
                    distance, wallLayer))
                {
                    distance = wallHit.distance;
                }

                Vector3 end = start + direction * distance;

                if (IsInWind(start, direction, distance, teacher.position))
                {
                    path.Add(teacher.position);
                    WakeUpTeacher();
                    break;
                }

                Transform nextFan = FindNextFan(
                    start, direction, distance, visited);

                if (nextFan == null)
                {
                    path.Add(end);
                    break;
                }

                path.Add(nextFan.position);
                visited.Add(nextFan);
                fan = nextFan;
            }
        }

        DrawPath(path);
    }

    Transform FindNearestFan(Vector3 center, float radius)
    {
        Collider[] hits = Physics.OverlapSphere(center, radius, fanLayer);

        Transform closest = null;
        float minDistance = Mathf.Infinity;

        foreach (Collider hit in hits)
        {
            float distance = Vector3.Distance(center, hit.transform.position);

            if (distance < minDistance &&
                !Physics.Linecast(center, hit.transform.position, wallLayer))
            {
                minDistance = distance;
                closest = hit.transform;
            }
        }

        return closest;
    }

    Transform FindNextFan(Vector3 start, Vector3 direction,
        float distance, HashSet<Transform> visited)
    {
        RaycastHit[] hits = Physics.SphereCastAll(
            start, fanCatchRadius, direction, distance, fanLayer);

        foreach (RaycastHit hit in hits)
        {
            if (!visited.Contains(hit.transform))
                return hit.transform;
        }

        return null;
    }

    bool IsInWind(Vector3 start, Vector3 direction,
        float distance, Vector3 target)
    {
        Vector3 toTarget = target - start;
        float forwardDistance = Vector3.Dot(toTarget, direction);

        if (forwardDistance <= 0 || forwardDistance > distance)
            return false;

        Vector3 closestPoint = start + direction * forwardDistance;

        return Vector3.Distance(closestPoint, target) <= fanCatchRadius;
    }

    bool CanReachTeacher(Vector3 start, float radius)
    {
        return Vector3.Distance(start, teacher.position) <= radius &&
               !Physics.Linecast(start, teacher.position, wallLayer);
    }

    void DrawPath(List<Vector3> path)
    {
        if (path.Count < 2)
        {
            line.positionCount = 0;
            return;
        }

        int pointsPerSegment = 12;

        line.positionCount = (path.Count - 1) * pointsPerSegment;


        Debug.Log("Expected start: " + path[0]);
        Debug.Log("World Space: " + line.useWorldSpace);

        int index = 0;

        for (int segment = 0; segment < path.Count - 1; segment++)
        {
            Vector3 start = path[segment];
            Vector3 end = path[segment + 1];

            Vector3 side = Vector3.Cross(
                (end - start).normalized, Vector3.up);

            for (int i = 0; i < pointsPerSegment; i++)
            {
                float t = i / (float)(pointsPerSegment - 1);

                float wave = Mathf.Sin(t * 10f - Time.time * 5f)
                             * 0.15f * Mathf.Sin(t * Mathf.PI);

                line.SetPosition(index++,
                    Vector3.Lerp(start, end, t) + side * wave);
            }
        }
        Debug.Log("Actual start: " + line.GetPosition(0));
    }

    void WakeUpTeacher()
    {
        if (hasNotifiedTeacher || teacherController == null)
            return;

        hasNotifiedTeacher = true;

        teacherController.ChangeState(
            new VadaPawState(teacherController, transform, gameObject));
    }

    public void DestroyVadaPawPrefab()
    {
        Destroy(gameObject, 5f);
    }
}