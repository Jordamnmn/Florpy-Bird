using System;
using TMPro;
using UnityEngine;

public class HighScoreScript : MonoBehaviour
{

    [SerializeField]
    TextMeshProUGUI textBox;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!PlayerPrefs.HasKey("HighScoreName"))
        {
            updateHighScore(0, "No one");
        }
        else
        {
            printHighScore();
        }
    }

    private void printHighScore()
    {
        string name = PlayerPrefs.GetString("HighScoreName");
        int score = PlayerPrefs.GetInt("HighScore");

        textBox.text = $"High Score: {name} {score}";
        Debug.Log($"High Score: {name} {score}");
    }
    public void updateHighScore(int score, string name)
    {
        PlayerPrefs.SetInt("HighScore", score);
        PlayerPrefs.SetString("HighScoreName", name);
        PlayerPrefs.Save();
        // Debug.Log($"Saved Name {PlayerPrefs.GetString("A")}");
        printHighScore();
    }

    public int getHighScore()
    {
        return PlayerPrefs.GetInt("HighScore", 0);
    }

    [ContextMenu("Reset High Score")]
    void resetHighScore()
    {
        PlayerPrefs.SetString("HighScoreName", "Default");
        PlayerPrefs.SetInt("HighScore", 0);
        printHighScore();
    }

    [ContextMenu("Set String")]
    void setStringToPrefs()
    {
        string bruh = UnityEngine.Random.Range(0, 20).ToString();
        PlayerPrefs.SetString("B", bruh);
    }

    [ContextMenu("Get String")]
    void getStringFromPrefs()
    {
        Debug.Log(PlayerPrefs.GetString("B"));
    }
}
