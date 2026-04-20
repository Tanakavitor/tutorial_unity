using UnityEngine;
using TMPro;

public class TimerScript : MonoBehaviour
{
    public float time;
    public TextMeshProUGUI timerText;
    private bool isRunning = true;

    void Update()
    {
        if (isRunning && !GameController.gameOver)
        {
            time += Time.deltaTime;
            timerText.text = time.ToString("F2");
        }
        else
        {
            isRunning = false;
        }
    }
}