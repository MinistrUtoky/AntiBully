using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
public static class SaveManager
{
    [Serializable]
    private class Scores
    {
        public List<int> scores;
    }

    private const string BEST_SCORE = "BEST_SCORE";
    private const string BEST_SCORES = "BEST_SCORES";

    public static int BestScore => PlayerPrefs.GetInt(BEST_SCORE);
    public static IEnumerable<int> BestScores
    {
        get
        {
            string sc = PlayerPrefs.GetString(BEST_SCORES);
            if (sc == "") return new List<int>();
            return JsonUtility.FromJson<Scores>(sc).scores;
        }
    }
    public static void TrySaveBestScore(int score)
    {
        string sc = PlayerPrefs.GetString(BEST_SCORES);
        List<int> bs;
        if (sc == "") bs = new();
        else bs = JsonUtility.FromJson<Scores>(sc).scores;
        bs.Add(score);
        bs.Sort();
        bs.Reverse();
        bs = bs.GetRange(0, Mathf.Min(bs.Count, 10));
        SaveBestScores(bs);
        if (score < BestScore)
            return;
        PlayerPrefs.SetInt(BEST_SCORE, score);
        PlayerPrefs.Save();
    }

    private static void SaveBestScores(List<int> newScores)
    {
        Scores scores = new Scores() { scores = newScores };
        PlayerPrefs.SetString(BEST_SCORES, JsonUtility.ToJson(scores));
        PlayerPrefs.Save();
    }
}
