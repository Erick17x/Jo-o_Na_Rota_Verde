using UnityEngine;
using TMPro;

public class CountdownTimer : MonoBehaviour
{
    [Header("Configuração")]
    [Tooltip("Tempo inicial em segundos (ex: 60 = 1 minuto)")]
    public float startTimeSeconds = 60f;

    [Header("Referências")]
    public TMP_Text timeText;      // Texto "Tempo: 00:00"
    public GameObject defeatPanel; // PanelDefeat

    [Header("Estado")]
    public bool autoStart = true;  // Começa contando automaticamente

    private bool isRunning = false;
    private float remainingTime;
    private bool alreadyEnded = false;

    private void Start()
    {
        remainingTime = startTimeSeconds;
        isRunning = autoStart;
        alreadyEnded = false;

        // Garante que o painel começa escondido
        if (defeatPanel != null)
            defeatPanel.SetActive(false);

        UpdateTimeText();
    }

    private void Update()
    {
        if (!isRunning || timeText == null || alreadyEnded)
            return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            UpdateTimeText();

            alreadyEnded = true;
            isRunning = false;

            // Mostra o painel de derrota e pausa o jogo
            if (defeatPanel != null)
                defeatPanel.SetActive(true);

            Time.timeScale = 0f;
            return;
        }

        UpdateTimeText();
    }

    private void UpdateTimeText()
    {
        if (timeText == null)
            return;

        int minutes = Mathf.FloorToInt(remainingTime / 60f);
        int seconds = Mathf.FloorToInt(remainingTime % 60f);
        timeText.text = $"Tempo: {minutes:00}:{seconds:00}";
    }
}
