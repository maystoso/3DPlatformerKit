using UnityEngine;

// Blob shadow that always sits directly under the player.
// The real shadow from the Directional Light falls at an angle, which makes it hard to
// judge where you will land in 3D. Most 3D platformers fake a straight-down shadow like this.
[RequireComponent(typeof(PlayerController))]
public class LandingShadow : MonoBehaviour
{
    [Tooltip("Material for the shadow disc (a dark, unlit material works best).")]
    public Material shadowMaterial;
    [Tooltip("Diameter of the shadow when the player is standing on the ground.")]
    public float size = 1.1f;
    [Tooltip("How far down to look for ground.")]
    public float maxDistance = 60f;
    [Tooltip("Shadow shrinks to this fraction of its size at max distance, so height is easy to read.")]
    [Range(0.1f, 1f)] public float minScale = 0.35f;

    private Transform shadow;
    private LayerMask groundMask;
    private Collider[] ownColliders;

    void Start()
    {
        groundMask = GetComponent<PlayerController>().systemVariables.groundMask;
        ownColliders = GetComponentsInChildren<Collider>();

        GameObject disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        disc.name = "LandingShadow";
        Destroy(disc.GetComponent<Collider>());
        var r = disc.GetComponent<MeshRenderer>();
        if (shadowMaterial != null) r.sharedMaterial = shadowMaterial;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        shadow = disc.transform;
    }

    void LateUpdate()
    {
        if (shadow == null) return;
        RaycastHit best = default;
        bool found = false;
        foreach (RaycastHit hit in Physics.RaycastAll(transform.position, Vector3.down, maxDistance, groundMask, QueryTriggerInteraction.Ignore))
        {
            if (System.Array.IndexOf(ownColliders, hit.collider) >= 0) continue;
            if (!found || hit.distance < best.distance) { best = hit; found = true; }
        }

        shadow.gameObject.SetActive(found);
        if (!found) return;

        float t = Mathf.Clamp01(best.distance / maxDistance);
        float s = size * Mathf.Lerp(1f, minScale, t);
        shadow.position = best.point + best.normal * 0.03f;
        shadow.up = best.normal;
        shadow.localScale = new Vector3(s, 0.01f, s);
    }

    void OnDestroy()
    {
        if (shadow != null) Destroy(shadow.gameObject);
    }
}
