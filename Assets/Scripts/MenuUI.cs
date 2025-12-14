using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuUI : MonoBehaviour
{
    [Header("Painel do Menu")]
    public GameObject panelMenuFases;   // arraste o PanelMenuFase aqui

    bool isOpen = false;

    private void Start()
    {
        if (panelMenuFases != null)
            panelMenuFases.SetActive(false);   // começa fechado
    }

    // Chamado pelo botão "Menu"
    public void ToggleMenu()
    {
        if (panelMenuFases == null) return;

        isOpen = !isOpen;
        panelMenuFases.SetActive(isOpen);

        // Pausa o jogo quando o menu abre, volta ao normal quando fecha
        Time.timeScale = isOpen ? 0f : 1f;
    }

    // Botões de seleção de fase
    public void GoToFase1()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Fase1");
    }

    public void GoToFase2()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Fase2");
    }

    public void GoToFase3()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Fase3");
    }
}
