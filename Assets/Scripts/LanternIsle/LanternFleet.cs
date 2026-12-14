using UnityEngine;

// The fishing fleet, lost in the fog. Every lantern the player relights draws
// the boats closer to the island; when the beacon is lit they sail into the cove.
public class LanternFleet : MonoBehaviour
{
    [Tooltip("Where the fleet waits at the start (lost in the fog).")]
    public Transform farPoint;
    [Tooltip("Where the fleet is when the last lantern before the beacon is lit.")]
    public Transform nearPoint;
    [Tooltip("Where the fleet ends up once the beacon is lit (the cove).")]
    public Transform homePoint;
    public float moveSmoothTime = 6f;
    public float bobAmount = 0.35f;
    public float rockAngle = 4f;

    private Transform[] boats;
    private Vector3 velocity;

    void Start()
    {
        boats = new Transform[transform.childCount];
        for (int i = 0; i < boats.Length; i++) boats[i] = transform.GetChild(i);
        transform.position = Target();
    }

    Vector3 Target()
    {
        if (LanternRun.finished && homePoint != null) return homePoint.position;
        float p = Mathf.Clamp01(LanternRun.lanternsLit / (float)(LanternRun.ChallengeCount - 1));
        return Vector3.Lerp(farPoint.position, nearPoint.position, p);
    }

    void Update()
    {
        transform.position = Vector3.SmoothDamp(transform.position, Target(), ref velocity, moveSmoothTime);
        Quaternion face = Quaternion.LookRotation(Vector3.ProjectOnPlane(Target() - farPoint.position, Vector3.up).normalized + Vector3.forward * 0.001f);
        for (int i = 0; i < boats.Length; i++)
        {
            float t = Time.time * 0.9f + i * 1.3f;
            Vector3 lp = boats[i].localPosition;
            lp.y = Mathf.Sin(t) * bobAmount;
            boats[i].localPosition = lp;
            boats[i].rotation = face * Quaternion.Euler(Mathf.Sin(t * 0.8f) * rockAngle, 0, Mathf.Cos(t) * rockAngle);
        }
    }
}
