using System.Collections;
using UnityEngine;

// A lantern post along the keepers' path. Starts dark and is relit when the
// player reaches the checkpoint for its challenge, so the lit trail behind the
// player shows how far they have climbed.
public class LanternPostLight : MonoBehaviour
{
    [Tooltip("Lit when this many lanterns have been lit (the checkpoint number). 0 = lit from the start.")]
    public int litAtLantern = 1;
    public Renderer glow;
    public Light pointLight;
    public Material litMaterial;
    public Material unlitMaterial;

    private float lightIntensity = 1;
    private bool lit;

    void Start()
    {
        if (pointLight != null) lightIntensity = pointLight.intensity;
        SetLit(LanternRun.lanternsLit >= litAtLantern, false);
    }

    public void Refresh()
    {
        bool should = LanternRun.lanternsLit >= litAtLantern;
        if (should != lit) SetLit(should, true);
    }

    void SetLit(bool on, bool animate)
    {
        lit = on;
        if (glow != null) glow.sharedMaterial = on ? litMaterial : unlitMaterial;
        if (pointLight != null)
        {
            pointLight.enabled = on;
            if (on && animate) StartCoroutine(Flicker());
            else pointLight.intensity = lightIntensity;
        }
    }

    IEnumerator Flicker()
    {
        float t = 0;
        while (t < 0.8f)
        {
            t += Time.deltaTime;
            pointLight.intensity = lightIntensity * Mathf.Clamp01(t / 0.8f) * (0.6f + 0.4f * Mathf.PerlinNoise(t * 12f, 0));
            yield return null;
        }
        pointLight.intensity = lightIntensity;
    }
}
