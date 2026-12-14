using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Story captions for the kit's cutscene scenes. The kit's cutscene animation
// swaps the panel image; this shows the caption that belongs to the panel on
// screen, and lets the player skip ahead.
public class CutsceneCaptions : MonoBehaviour
{
    [System.Serializable]
    public class Panel
    {
        public Sprite image;
        [TextArea] public string caption;
    }

    public Image panelImage;
    public TMP_Text captionText;
    public TMP_Text chapterText;
    public TMP_Text skipText;
    public string chapter = "";
    public Panel[] panels;
    public float captionFadeSpeed = 3f;
    [Tooltip("Seconds before the skip prompt works, so a held key from the last scene doesn't skip.")]
    public float skipDelay = 0.75f;

    private Sprite current;
    private int shown = -1;
    private bool skipping;

    void Start()
    {
        if (chapterText != null) chapterText.text = chapter;
        if (captionText != null) captionText.alpha = 0;
    }

    void Update()
    {
        if (panelImage != null && panelImage.sprite != current)
        {
            current = panelImage.sprite;
            for (int i = 0; i < panels.Length; i++)
                if (panels[i].image == current && i != shown) { shown = i; captionText.text = panels[i].caption; captionText.alpha = 0; }
        }
        if (captionText != null) captionText.alpha = Mathf.MoveTowards(captionText.alpha, 1, Time.deltaTime * captionFadeSpeed);

        if (chapterText != null) chapterText.alpha = Mathf.Clamp01(Time.timeSinceLevelLoad * 1.5f) * 0.9f;

        if (!skipping && Time.timeSinceLevelLoad > skipDelay &&
            (Input.GetButtonDown("Jump") || Input.GetButtonDown("Pause") || Input.GetButtonDown("Submit") || Input.GetMouseButtonDown(0)))
        {
            skipping = true;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}
