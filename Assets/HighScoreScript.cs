using TMPro;
using UnityEngine;

public class HighScoreScript : MonoBehaviour
{
    
    [SerializeField]
    TextMeshProUGUI textBox;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        updateHighScore(0, "No one");
    }

    public void updateHighScore(int score, string name)
    {
        if (!PlayerPrefs.HasKey("High Score"))
        {
            PlayerPrefs.SetString("High Score", name);
            PlayerPrefs.SetInt("High Score", score);
        }
        else if (PlayerPrefs.GetInt("High Score") < score)
        {
            PlayerPrefs.SetString("High Score", name);
            PlayerPrefs.SetInt("High Score", score);
        }
        textBox.text = $"High Score: {PlayerPrefs.GetInt("High Score")} {PlayerPrefs.GetString("High Score")}";
    }
}
