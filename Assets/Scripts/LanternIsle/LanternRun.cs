using UnityEngine;

// Stats for one run of Lantern Isle. Static so they survive the scene change
// from the level to the Homecoming cutscene and the Win Screen.
public static class LanternRun
{
    public const int ChallengeCount = 10;
    public const int SparksPerChallenge = 3;
    public const int TotalSparks = ChallengeCount * SparksPerChallenge;

    public static float time;
    public static int deaths;
    public static int lanternsLit;
    public static bool finished;
    public static bool[] sparkTaken = new bool[TotalSparks];

    public static bool newBestTime;
    public static bool newBestSparks;

    public static void Reset()
    {
        time = 0;
        deaths = 0;
        lanternsLit = 0;
        finished = false;
        newBestTime = false;
        newBestSparks = false;
        sparkTaken = new bool[TotalSparks];
    }

    public static int Sparks
    {
        get { int n = 0; foreach (bool b in sparkTaken) if (b) n++; return n; }
    }

    public static int SparksIn(int challenge)
    {
        int n = 0;
        for (int i = 0; i < SparksPerChallenge; i++)
            if (sparkTaken[(challenge - 1) * SparksPerChallenge + i]) n++;
        return n;
    }

    public static float BestTime => PlayerPrefs.GetFloat("LanternIsle.BestTime", 0);
    public static int BestSparks => PlayerPrefs.GetInt("LanternIsle.BestSparks", 0);
    public static bool HasPlayed => BestTime > 0;

    public static void RecordFinish()
    {
        finished = true;
        if (BestTime <= 0 || time < BestTime)
        {
            newBestTime = HasPlayed;
            PlayerPrefs.SetFloat("LanternIsle.BestTime", time);
        }
        if (Sparks > BestSparks)
        {
            newBestSparks = BestSparks > 0;
            PlayerPrefs.SetInt("LanternIsle.BestSparks", Sparks);
        }
        PlayerPrefs.Save();
    }

    public static string Rank
    {
        get
        {
            int s = Sparks;
            if (s >= TotalSparks && deaths == 0) return "Legendary Keeper";
            if (s >= TotalSparks) return "Master Keeper";
            if (s >= 20) return "Keeper";
            if (s >= 10) return "Lamplighter";
            return "Apprentice";
        }
    }

    public static string FormatTime(float t)
    {
        int m = (int)(t / 60);
        float s = t - m * 60;
        return string.Format("{0}:{1:00.0}", m, s);
    }
}
