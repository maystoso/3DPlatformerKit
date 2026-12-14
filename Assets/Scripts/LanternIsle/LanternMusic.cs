using UnityEngine;
using UnityEngine.Audio;

// Put one in every scene with the track that scene wants. The first one lives
// across scene loads; later ones hand it their track and remove themselves,
// so music crossfades between scenes instead of cutting out.
public class LanternMusic : MonoBehaviour
{
    public static LanternMusic instance;
    public AudioClip track;
    [Range(0, 1)] public float volume = 0.6f;
    public float fadeTime = 1.5f;
    public AudioMixerGroup output;

    private AudioSource a, b;
    private float targetVolume;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            instance.Play(track, volume);
            Destroy(gameObject);
            return;
        }
        instance = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
        a = MakeSource();
        b = MakeSource();
        Play(track, volume);
    }

    AudioSource MakeSource()
    {
        var s = gameObject.AddComponent<AudioSource>();
        s.loop = true;
        s.playOnAwake = false;
        s.volume = 0;
        s.outputAudioMixerGroup = output;
        return s;
    }

    public void Play(AudioClip clip, float vol)
    {
        targetVolume = vol;
        if (clip == null || a.clip == clip) return;
        var t = a; a = b; b = t;   // a = new track, b = fading out
        a.clip = clip;
        a.volume = 0;
        a.Play();
    }

    void Update()
    {
        float step = Time.unscaledDeltaTime / Mathf.Max(0.01f, fadeTime);
        a.volume = Mathf.MoveTowards(a.volume, targetVolume, step * targetVolume);
        b.volume = Mathf.MoveTowards(b.volume, 0, step);
        if (b.isPlaying && b.volume <= 0) b.Stop();
    }
}
