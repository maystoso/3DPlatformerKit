using TMPro;
using UnityEngine;

// Shows the player's best run under the title, once they have one.
public class LanternTitleInfo : MonoBehaviour
{
    public TMP_Text bestText;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        if (bestText == null) return;
        bestText.text = LanternRun.HasPlayed
            ? "Best time " + LanternRun.FormatTime(LanternRun.BestTime) + "   ·   Most sparks " + LanternRun.BestSparks + " / " + LanternRun.TotalSparks
            : "";
    }
}
