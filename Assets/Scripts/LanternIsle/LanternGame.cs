using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

// Runs one climb of Lantern Isle: the HUD, the challenge title cards, sparks,
// relighting lanterns at checkpoints, falls, the timer and the finale.
// The kit's Checkpoint triggers call ReachCheckpoint(n) and the BeaconTrigger
// calls FinishLevel().
public class LanternGame : MonoBehaviour
{
    [System.Serializable]
    public class Challenge
    {
        public string title;
    }

    public static LanternGame instance;

    [Header("Story")]
    public Challenge[] challenges = new Challenge[LanternRun.ChallengeCount];
    [TextArea] public string finaleLine = "The beacon burns again!";
    [Tooltip("Shown under \"Lantern relit n / 10\": what the fleet is doing. Index 0 = lantern 1.")]
    public string[] lanternLines =
    {
        "Somewhere out in the fog, the fleet is waiting.",
        "Far out at sea, a lamp flickers in reply.",
        "The fleet has seen the lanterns. They're turning for the island.",
        "The boats are getting closer.",
        "Out at sea, the fleet is following your lights.",
        "The wind is picking up.",
        "The fleet is more than halfway home.",
        "You can make out their sails now. Not far to go.",
        "The fleet can see the island!",
    };

    [Header("Look")]
    public TMP_FontAsset font;
    public Color accent = new Color(1f, 0.78f, 0.35f);
    public Color dim = new Color(1f, 1f, 1f, 0.25f);

    [Header("Audio")]
    public AudioMixerGroup sfxOutput;
    public AudioClip sparkSound;
    public AudioClip sparkSetSound;
    public AudioClip lanternSound;
    public AudioClip finishSound;
    [Tooltip("Track the music switches to after the courtyard (optional).")]
    public AudioClip ascentTrack;
    public int ascentAtLantern = 6;
    [Range(0, 1)] public float ascentVolume = 0.55f;

    [Header("Timing")]
    public float titleCardDelay = 1.5f;
    public float controlsHintTime = 14f;

    private LanternPostLight[] posts;
    private Rigidbody playerBody;
    private bool wasKinematic;
    private AudioSource sfx;
    private GameObject kitPauseContainer;

    // UI
    private TMP_Text sparkText, timerText, toastText, hintText;
    private TMP_Text cardKicker, cardTitle, cardJournal;
    private RectTransform cardBand;
    private CanvasGroup cardGroup, toastGroup, hintGroup, pauseGroup, hudGroup;
    private TMP_Text pauseStats;
    private Image[] pips;
    private Coroutine cardRoutine, toastRoutine;
    private int shownChallenge;

    void Awake()
    {
        instance = this;
        LanternRun.Reset();
    }

    void Start()
    {
        posts = FindObjectsByType<LanternPostLight>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        if (PlayerController.instance != null) playerBody = PlayerController.instance.GetComponent<Rigidbody>();
        var pause = FindFirstObjectByType<PauseController>();
        if (pause != null) kitPauseContainer = pause.pauseContainer;

        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;
        sfx.outputAudioMixerGroup = sfxOutput;

        BuildUI();
        RefreshHud();
        StartCoroutine(Opening());
    }

    IEnumerator Opening()
    {
        yield return new WaitForSeconds(titleCardDelay);
        ShowChallenge(1);
    }

    void Update()
    {
        if (!LanternRun.finished) LanternRun.time += Time.deltaTime;
        timerText.text = LanternRun.FormatTime(LanternRun.time);

        // The kit's PlayerController makes the body kinematic while it respawns.
        if (playerBody != null)
        {
            if (playerBody.isKinematic && !wasKinematic && !LanternRun.finished) LanternRun.deaths++;
            wasKinematic = playerBody.isKinematic;
        }

        if (hintGroup.alpha > 0 && Time.timeSinceLevelLoad > controlsHintTime)
            hintGroup.alpha = Mathf.MoveTowards(hintGroup.alpha, 0, Time.deltaTime);

        bool paused = kitPauseContainer != null && kitPauseContainer.activeInHierarchy;
        pauseGroup.alpha = paused ? 1 : 0;
        hudGroup.alpha = paused ? 0 : 1;
        if (paused) pauseStats.text = PauseStatsText();
    }

    // ---------- Called by the level ----------

    public void ReachCheckpoint(int number)
    {
        if (number <= LanternRun.lanternsLit) return;
        int previous = LanternRun.lanternsLit;
        LanternRun.lanternsLit = number;
        foreach (var p in posts) p.Refresh();
        Play(lanternSound, 1f, 0.8f);
        string line = number - 1 < lanternLines.Length ? lanternLines[number - 1] : "";
        Toast("Lantern relit  " + number + " / " + LanternRun.ChallengeCount +
              (string.IsNullOrEmpty(line) ? "" : "\n<size=75%><color=#FFE2B0>" + line + "</color></size>"), 4f);
        // ">=" so the music still changes if a checkpoint was skipped somehow
        if (ascentTrack != null && previous < ascentAtLantern && number >= ascentAtLantern && LanternMusic.instance != null)
            LanternMusic.instance.Play(ascentTrack, ascentVolume);
        RefreshHud();
        StartCoroutine(NextCardAfter(number + 1, 2.5f));
    }

    IEnumerator NextCardAfter(int challenge, float wait)
    {
        yield return new WaitForSeconds(wait);
        ShowChallenge(challenge);
    }

    public void CollectSpark(Spark s)
    {
        if (LanternRun.sparkTaken[s.Id]) return;
        LanternRun.sparkTaken[s.Id] = true;
        int inChallenge = LanternRun.SparksIn(s.challenge);
        if (inChallenge == LanternRun.SparksPerChallenge)
        {
            Play(sparkSetSound, 1f, 1f);
            Toast("All 3 sparks found in " + challenges[s.challenge - 1].title + "!", 3f);
        }
        else
        {
            Play(sparkSound, 0.95f + 0.12f * inChallenge, 0.9f);
        }
        RefreshHud();
        StartCoroutine(Pulse(sparkText.transform));
    }

    private readonly bool[] switches = new bool[2];

    // Courtyard switch buttons call this with their slot (0 or 1).
    public void SwitchPressed(int slot)
    {
        if (slot < 0 || slot >= switches.Length || switches[slot]) return;
        switches[slot] = true;
        int n = 0; foreach (bool b in switches) if (b) n++;
        if (n < switches.Length) Toast("Gate switch " + n + " of " + switches.Length + " pressed", 3f);
    }

    // For one-off story beats wired up in the Inspector.
    public void Announce(string text)
    {
        Play(sparkSetSound, 0.8f, 0.8f);
        Toast(text, 3.5f);
    }

    public void FinishLevel()
    {
        if (LanternRun.finished) return;
        LanternRun.lanternsLit = LanternRun.ChallengeCount;
        LanternRun.RecordFinish();
        foreach (var p in posts) p.Refresh();
        Play(finishSound, 1f, 1f);
        RefreshHud();
        if (cardRoutine != null) StopCoroutine(cardRoutine);
        cardRoutine = StartCoroutine(Card("", finaleLine, "Sparks " + LanternRun.Sparks + " / " + LanternRun.TotalSparks + "   ·   " + LanternRun.FormatTime(LanternRun.time), 5f));
    }

    // ---------- HUD ----------

    void ShowChallenge(int n)
    {
        if (n < 1 || n > LanternRun.ChallengeCount || n <= shownChallenge || LanternRun.finished) return;
        shownChallenge = n;
        var c = challenges[n - 1];
        if (cardRoutine != null) StopCoroutine(cardRoutine);
        cardRoutine = StartCoroutine(Card("", c.title, "", 3.5f));
    }

    IEnumerator Card(string kicker, string title, string journal, float hold)
    {
        cardKicker.text = kicker;
        cardTitle.text = title;
        cardJournal.text = journal;
        // A place name alone gets a slimmer band with the name centred in it.
        bool full = kicker != "" || journal != "";
        cardBand.sizeDelta = new Vector2(1400, full ? 250 : 140);
        cardTitle.rectTransform.anchoredPosition = new Vector2(0, full ? 14 : 0);
        for (float t = cardGroup.alpha; t < 1; t += Time.deltaTime * 2.5f) { cardGroup.alpha = t; yield return null; }
        cardGroup.alpha = 1;
        yield return new WaitForSeconds(hold);
        for (float t = 1; t > 0; t -= Time.deltaTime * 1.5f) { cardGroup.alpha = t; yield return null; }
        cardGroup.alpha = 0;
    }

    void Toast(string text, float hold)
    {
        if (toastRoutine != null) StopCoroutine(toastRoutine);
        toastRoutine = StartCoroutine(ToastRoutine(text, hold));
    }

    IEnumerator ToastRoutine(string text, float hold)
    {
        toastText.text = text;
        for (float t = toastGroup.alpha; t < 1; t += Time.deltaTime * 4f) { toastGroup.alpha = t; yield return null; }
        toastGroup.alpha = 1;
        yield return new WaitForSeconds(hold);
        for (float t = 1; t > 0; t -= Time.deltaTime * 2f) { toastGroup.alpha = t; yield return null; }
        toastGroup.alpha = 0;
    }

    IEnumerator Pulse(Transform t)
    {
        for (float x = 0; x < 1; x += Time.deltaTime * 4f)
        {
            t.localScale = Vector3.one * (1 + 0.35f * Mathf.Sin(x * Mathf.PI));
            yield return null;
        }
        t.localScale = Vector3.one;
    }

    void RefreshHud()
    {
        sparkText.text = LanternRun.Sparks + " / " + LanternRun.TotalSparks;
        for (int i = 0; i < pips.Length; i++) pips[i].color = i < LanternRun.lanternsLit ? accent : dim;
    }

    string PauseStatsText()
    {
        var sb = new System.Text.StringBuilder();
        sb.Append("<size=120%><color=#FFC85A>THE CLIMB SO FAR</color></size>\n\n");
        sb.Append("Time  ").Append(LanternRun.FormatTime(LanternRun.time)).Append("     Falls  ").Append(LanternRun.deaths).Append("\n");
        sb.Append("Lanterns  ").Append(LanternRun.lanternsLit).Append(" / ").Append(LanternRun.ChallengeCount);
        sb.Append("     Sparks  ").Append(LanternRun.Sparks).Append(" / ").Append(LanternRun.TotalSparks).Append("\n\n");
        for (int i = 1; i <= LanternRun.ChallengeCount; i++)
        {
            int got = LanternRun.SparksIn(i);
            bool reached = i <= Mathf.Max(1, LanternRun.lanternsLit + 1);
            sb.Append(reached ? "" : "<alpha=#55>");
            sb.Append(reached ? challenges[i - 1].title : "???").Append("  ");
            sb.Append(got == LanternRun.SparksPerChallenge ? "<color=#FFC85A>" : "").Append(got).Append("/").Append(LanternRun.SparksPerChallenge).Append(got == LanternRun.SparksPerChallenge ? "</color>" : "");
            sb.Append("<alpha=#FF>\n");
        }
        return sb.ToString();
    }

    void Play(AudioClip clip, float pitch, float volume)
    {
        if (clip == null) return;
        sfx.pitch = pitch;
        sfx.PlayOneShot(clip, volume);
    }

    // ---------- UI construction ----------

    void BuildUI()
    {
        var canvasGo = new GameObject("LanternHUD", typeof(Canvas), typeof(CanvasScaler));
        canvasGo.transform.SetParent(transform, false);
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -1;   // the kit's pause menu draws on top
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        var main = new GameObject("Main", typeof(RectTransform), typeof(CanvasGroup));
        main.transform.SetParent(canvasGo.transform, false);
        var mrt = (RectTransform)main.transform;
        mrt.anchorMin = Vector2.zero; mrt.anchorMax = Vector2.one;
        mrt.offsetMin = mrt.offsetMax = Vector2.zero;
        hudGroup = main.GetComponent<CanvasGroup>();
        hudGroup.blocksRaycasts = false;
        var root = main.transform;

        // Sparks (top left)
        var sparkPanel = Panel(root, new Vector2(0, 1), new Vector2(40, -36), new Vector2(330, 128));
        var icon = Box(sparkPanel, new Vector2(0, 1), new Vector2(46, -40), new Vector2(30, 30), accent);
        icon.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
        sparkText = Text(sparkPanel, new Vector2(0, 1), new Vector2(84, -14), new Vector2(240, 54), 46, TextAlignmentOptions.Left);
        var lanternLabel = Text(sparkPanel, new Vector2(0, 1), new Vector2(26, -74), new Vector2(120, 34), 22, TextAlignmentOptions.Left);
        lanternLabel.text = "LANTERNS";
        lanternLabel.color = new Color(1, 1, 1, 0.7f);
        pips = new Image[LanternRun.ChallengeCount];
        for (int i = 0; i < pips.Length; i++)
        {
            pips[i] = Box(sparkPanel, new Vector2(0, 1), new Vector2(150 + i * 17, -91), new Vector2(11, 11), dim);
            pips[i].rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
        }

        // Timer (top right)
        var timerPanel = Panel(root, new Vector2(1, 1), new Vector2(-40, -36), new Vector2(230, 70));
        timerText = Text(timerPanel, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(220, 60), 40, TextAlignmentOptions.Center);

        // Title card (upper middle)
        var card = new GameObject("TitleCard", typeof(RectTransform), typeof(CanvasGroup));
        card.transform.SetParent(root, false);
        var crt = (RectTransform)card.transform;
        crt.anchorMin = crt.anchorMax = new Vector2(0.5f, 0.72f);
        crt.sizeDelta = new Vector2(1400, 300);
        cardGroup = card.GetComponent<CanvasGroup>();
        cardGroup.alpha = 0;
        var band = Box(card.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1400, 250), new Color(0.05f, 0.04f, 0.1f, 0.45f));
        band.raycastTarget = false;
        cardBand = band.rectTransform;
        cardKicker = Text(card.transform, new Vector2(0.5f, 0.5f), new Vector2(0, 82), new Vector2(1300, 40), 30, TextAlignmentOptions.Center);
        cardKicker.color = accent;
        cardKicker.characterSpacing = 12;
        cardTitle = Text(card.transform, new Vector2(0.5f, 0.5f), new Vector2(0, 14), new Vector2(1300, 100), 86, TextAlignmentOptions.Center);
        cardJournal = Text(card.transform, new Vector2(0.5f, 0.5f), new Vector2(0, -70), new Vector2(1300, 80), 32, TextAlignmentOptions.Center);
        cardJournal.fontStyle = FontStyles.Italic;
        cardJournal.color = new Color(1, 0.95f, 0.88f, 0.92f);

        // Toast (lower middle)
        var toast = new GameObject("Toast", typeof(RectTransform), typeof(CanvasGroup));
        toast.transform.SetParent(root, false);
        var trt = (RectTransform)toast.transform;
        trt.anchorMin = trt.anchorMax = new Vector2(0.5f, 0.2f);
        trt.sizeDelta = new Vector2(1300, 140);
        toastGroup = toast.GetComponent<CanvasGroup>();
        toastGroup.alpha = 0;
        Box(toast.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1300, 140), new Color(0.05f, 0.04f, 0.1f, 0.45f));
        toastText = Text(toast.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1260, 130), 34, TextAlignmentOptions.Center);

        // Controls hint (bottom)
        var hint = new GameObject("ControlsHint", typeof(RectTransform), typeof(CanvasGroup));
        hint.transform.SetParent(root, false);
        var hrt = (RectTransform)hint.transform;
        hrt.anchorMin = hrt.anchorMax = new Vector2(0.5f, 0);
        hrt.anchoredPosition = new Vector2(0, 50);
        hrt.sizeDelta = new Vector2(1600, 50);
        hintGroup = hint.GetComponent<CanvasGroup>();
        hintText = Text(hint.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1600, 50), 26, TextAlignmentOptions.Center);
        hintText.text = "<color=#FFC85A>WASD</color> / Left Stick  move      <color=#FFC85A>Space</color>  jump (hold for height)      <color=#FFC85A>Mouse</color> / Right Stick  look      <color=#FFC85A>Esc</color>  pause";

        // Run stats beside the kit pause menu
        var ps = new GameObject("PauseStats", typeof(RectTransform), typeof(CanvasGroup));
        ps.transform.SetParent(canvasGo.transform, false);
        var prt = (RectTransform)ps.transform;
        prt.anchorMin = prt.anchorMax = new Vector2(1, 0.5f);
        prt.anchoredPosition = new Vector2(-300, 0);
        prt.sizeDelta = new Vector2(520, 640);
        pauseGroup = ps.GetComponent<CanvasGroup>();
        pauseGroup.alpha = 0;
        var pcanvas = ps.AddComponent<Canvas>();
        pcanvas.overrideSorting = true;
        pcanvas.sortingOrder = 50;   // above the kit's pause background
        Box(ps.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(520, 640), new Color(0.05f, 0.04f, 0.1f, 0.8f));
        pauseStats = Text(ps.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(460, 590), 26, TextAlignmentOptions.TopLeft);
    }

    RectTransform Panel(Transform parent, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        var img = Box(parent, anchor, pos, size, new Color(0.05f, 0.04f, 0.1f, 0.4f));
        img.rectTransform.pivot = anchor;
        return img.rectTransform;
    }

    Image Box(Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, Color color)
    {
        var go = new GameObject("Box", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        var img = go.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    TMP_Text Text(Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, float fontSize, TextAlignmentOptions align)
    {
        var go = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = anchor.x == 0 ? new Vector2(0, 1) : new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        var t = go.GetComponent<TextMeshProUGUI>();
        if (font != null) t.font = font;
        t.fontSize = fontSize;
        t.alignment = align;
        t.color = Color.white;
        t.raycastTarget = false;
        t.textWrappingMode = TextWrappingModes.Normal;
        return t;
    }
}
