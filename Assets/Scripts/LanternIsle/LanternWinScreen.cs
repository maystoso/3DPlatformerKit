using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Shows how the climb went on the kit's Win Screen, then returns to the title.
public class LanternWinScreen : MonoBehaviour
{
    public TMP_Text statsText;
    public TMP_Text promptText;
    public CanvasGroup statsGroup;
    public float noInputTime = 3f;
    public string titleScene = "TitleScreen";

    private bool leaving;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        statsText.text = Build();
        if (statsGroup != null) statsGroup.alpha = 0;
        if (promptText != null)
        {
            promptText.alpha = 0;
#if UNITY_WEBGL
            // A browser tab can't be quit, so every key goes back to the title.
            promptText.text = "Press any key to return to the title";
#endif
        }
    }

    string Build()
    {
        var sb = new System.Text.StringBuilder();
        if (!LanternRun.finished)
        {
            sb.Append("Play through Lantern Isle to see your results here.");
            return sb.ToString();
        }
        sb.Append("<color=#FFC85A>").Append(LanternRun.Rank.ToUpper()).Append("</color>\n\n");
        sb.Append("Time  ").Append(LanternRun.FormatTime(LanternRun.time));
        if (LanternRun.newBestTime) sb.Append("  <color=#FFC85A>new best!</color>");
        sb.Append("\nSparks  ").Append(LanternRun.Sparks).Append(" / ").Append(LanternRun.TotalSparks);
        if (LanternRun.newBestSparks) sb.Append("  <color=#FFC85A>new best!</color>");
        sb.Append("\nFalls  ").Append(LanternRun.deaths);
        sb.Append("\n\n<size=70%>Best time ").Append(LanternRun.FormatTime(LanternRun.BestTime));
        sb.Append("   ·   Most sparks ").Append(LanternRun.BestSparks).Append(" / ").Append(LanternRun.TotalSparks).Append("</size>");
        if (LanternRun.Sparks < LanternRun.TotalSparks)
            sb.Append("\n<size=70%><alpha=#BB>Some sparks are still out there. Look up, look behind you.</size>");
        return sb.ToString();
    }

    void Update()
    {
        float t = Time.timeSinceLevelLoad;
        if (statsGroup != null) statsGroup.alpha = Mathf.Clamp01((t - 1f) * 1.5f);
        if (promptText != null) promptText.alpha = t > noInputTime ? 0.6f + 0.4f * Mathf.Sin(t * 3f) : 0;

        if (leaving || t < noInputTime) return;
#if !UNITY_WEBGL
        if (Input.GetKeyDown(KeyCode.Escape)) { leaving = true; Application.Quit(); }
        else
#endif
        if (Input.anyKeyDown) { leaving = true; StartCoroutine(Leave()); }
    }

    IEnumerator Leave()
    {
        yield return new WaitForSeconds(0.3f);
        SceneManager.LoadScene(titleScene);
    }
}
