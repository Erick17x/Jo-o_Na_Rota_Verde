using UnityEngine;

public class DepositZone : MonoBehaviour
{
    [Header("UI de Conclusão")]
    public LevelCompleteUI completeUI;  // arraste aqui o componente LevelCompleteUI

    Collider2D _col;
    bool _isReady = false;             // só fica true após 5/5
    bool _playerInside = false;        // player está dentro agora?
    bool _armedForFreshEntry = false;  // exige "entrada fresca" após liberar

    private void Awake()
    {
        _col = GetComponent<Collider2D>();
        if (_col != null) _col.isTrigger = true; // deve ser trigger
        // NÃO pausamos o Time.timeScale aqui em hipótese alguma.
    }

    /// <summary>
    /// Chamada pelo GameManager no Start para forçar estado inicial.
    /// </summary>
    public void Initialize(bool active)
    {
        _isReady = active;
        _playerInside = false;
        _armedForFreshEntry = false;

        if (_col != null) _col.enabled = active;
        gameObject.SetActive(active);
    }

    /// <summary>
    /// Chamada pelo GameManager quando coletar 5/5. Ativa o objeto e arma a zona.
    /// </summary>
    public void SetReady(bool ready)
    {
        _isReady = ready;

        // Ativa visualmente e habilita trigger somente quando pronta
        if (!gameObject.activeSelf && ready)
            gameObject.SetActive(true);

        if (_col != null) _col.enabled = ready;

        // Arma somente se o player NÃO estiver dentro quando liberar
        _armedForFreshEntry = ready && !_playerInside;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        _playerInside = true;

        // Garante 5/5 (checagem dupla) e exige "entrada fresca"
        if (_isReady && GameManager.I != null && GameManager.I.IsAllCollected() && _armedForFreshEntry)
        {
            _armedForFreshEntry = false; // evita retrigger
            if (completeUI != null) completeUI.Show();
            else Debug.LogWarning("DepositZone: LevelCompleteUI não está referenciado!");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        _playerInside = false;

        // Se a zona já está pronta, armar para a próxima entrada
        if (_isReady) _armedForFreshEntry = true;
    }
}
