using UnityEngine;

// A spark of the beacon's flame, scattered across the island by the storm.
// Three per challenge, usually just off the main path.
[RequireComponent(typeof(SphereCollider))]
public class Spark : MonoBehaviour
{
    [Tooltip("Which challenge (1-10) this spark belongs to.")]
    public int challenge = 1;
    [Tooltip("Which of the challenge's sparks this is (0-2).")]
    public int index = 0;
    public float spinSpeed = 120f;
    public float bobHeight = 0.25f;
    public float bobSpeed = 2f;
    [Tooltip("Spawned where the spark is collected (kit CollectableGetParticle).")]
    public GameObject collectParticle;
    public Transform visual;

    private Vector3 basePosition;
    private float phase;

    public int Id => (challenge - 1) * LanternRun.SparksPerChallenge + index;

    void Start()
    {
        basePosition = visual != null ? visual.localPosition : Vector3.zero;
        phase = Id * 0.7f;
        GetComponent<SphereCollider>().isTrigger = true;
        if (LanternRun.sparkTaken[Id]) gameObject.SetActive(false);
    }

    void Update()
    {
        if (visual == null) return;
        visual.Rotate(0, spinSpeed * Time.deltaTime, 0, Space.World);
        visual.localPosition = basePosition + Vector3.up * Mathf.Sin(Time.time * bobSpeed + phase) * bobHeight;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerController>() == null) return;
        if (collectParticle != null) Instantiate(collectParticle, transform.position, Quaternion.identity);
        if (LanternGame.instance != null) LanternGame.instance.CollectSpark(this);
        else LanternRun.sparkTaken[Id] = true;
        gameObject.SetActive(false);
    }
}
