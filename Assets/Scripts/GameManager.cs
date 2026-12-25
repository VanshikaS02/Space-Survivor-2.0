using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public float survivalTime = 120f;
    public TMP_Text timerText;
    public GameObject winText;
    public GameObject restartButton;
    public bool hasWon = false;
    public bool hasLost = false;

    void Update()
    {
        if (hasLost || hasWon)
        {
            return;
        }

        survivalTime -= Time.deltaTime;

        if (survivalTime < 0)
        {
            survivalTime = 0;
            hasWon = true;
            winText.SetActive(true);
            restartButton.SetActive(true);
        }

        int minutes = Mathf.FloorToInt(survivalTime / 60);
        int seconds = Mathf.CeilToInt(survivalTime % 60);

        if (seconds == 60)
        {
            seconds = 0;
            minutes += 1;
        }

        timerText.text = "EMERGENCY JUMP IN: "
            + minutes + ":" + seconds.ToString("00");
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}