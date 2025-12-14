using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager I { get; private set; }

    [Header("Coleta")]
    [Min(1)] public int totalTrash = 5;
    [SerializeField] private int collectedTrash = 0;

    [Header("Referências")]
    public TMP_Text trashCounterText;   // "Lixo: x/5"
    public DepositZone depositZone;     // arraste a DepositZone

    private void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
    }

    private void Start()
    {
        collectedTrash = 0;
        UpdateTrashUI();

        if (depositZone != null)
            depositZone.Initialize(active: false);   // começa desativada
    }

    public void AddCollected(int amount)
    {
        collectedTrash += amount;
        if (collectedTrash < 0) collectedTrash = 0;
        if (collectedTrash > totalTrash) collectedTrash = totalTrash;
        UpdateTrashUI();

        if (IsAllCollected() && depositZone != null)
            depositZone.SetReady(true);
    }

    public bool IsAllCollected() => collectedTrash >= totalTrash;

    void UpdateTrashUI()
    {
        if (trashCounterText != null)
            trashCounterText.text = $"Lixo: {collectedTrash}/{totalTrash}";
    }
}
