using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class LevelCompleteUI : MonoBehaviour
{
    [Header("Refs")]
    public GameObject panelComplete;   // arraste o PanelComplete
    public TMP_Text titleText;         // arraste o Title (TMP)
    public Button nextButton;          // arraste o BtnNext (Button)

    [Header("Texto")]
    [TextArea] public string title = "Muito bem";

    void Awake()
    {
        if (panelComplete) panelComplete.SetActive(false);
        if (nextButton) nextButton.onClick.AddListener(OnNextClicked);
    }

    public void Show()
    {
        if (titleText) titleText.text = title;
        if (panelComplete) panelComplete.SetActive(true);

        // Opcional: trava o jogador aqui (se tiver PlayerController)
        // var pc = FindObjectOfType<PlayerController>();
        // if (pc) pc.enabled = false;

        Time.timeScale = 0f; // pausa o jogo (UI continua funcionando)
    }

    public void OnNextClicked()
    {
        Time.timeScale = 1f;

        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextIndex);
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // reinicia se não houver próxima
    }
}