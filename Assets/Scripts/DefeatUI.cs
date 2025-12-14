using UnityEngine;
using UnityEngine.SceneManagement;

public class DefeatUI : MonoBehaviour
{
    [Header("Referência do painel de derrota")]
    public GameObject panelDefeat;   // Arraste aqui o PanelDefeat no Inspector

    private void Awake()
    {
        // Garante que o painel comece escondido
        if (panelDefeat != null)
            panelDefeat.SetActive(false);
    }

    // Chamado pelo botão "Reiniciar"
    public void Retry()
    {
        // Volta o tempo ao normal
        Time.timeScale = 1f;

        // Recarrega a cena atual
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.buildIndex);
    }
}
