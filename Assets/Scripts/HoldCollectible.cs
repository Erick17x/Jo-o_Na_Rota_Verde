using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class HoldCollectible : MonoBehaviour
{
    public Image progressImage;   // arraste a Image "Bar" aqui
    public float holdTime = 3f;   // tempo para coletar

    [Header("Som da coleta")]
    public AudioClip pickupClip;       // arraste o .mp3 aqui
    [Range(0f, 1f)] public float pickupVolume = 0.9f;

    bool isPlayerInside = false;
    bool isCollecting = false;
    float timer = 0f;

    void Start()
    {
        if (progressImage) progressImage.fillAmount = 0f;
    }

    void Update()
    {
        if (isPlayerInside && !isCollecting)
        {
            StartCoroutine(FillBar());
        }
    }

    IEnumerator FillBar()
    {
        isCollecting = true;
        timer = 0f;

        while (timer < holdTime)
        {
            timer += Time.deltaTime;
            if (progressImage) progressImage.fillAmount = timer / holdTime;
            yield return null;
        }

        // ✅ toca o som da coleta
        if (pickupClip && Camera.main)
            AudioSource.PlayClipAtPoint(pickupClip, Camera.main.transform.position, pickupVolume);

        // ✅ soma no GameManager
        if (GameManager.I) GameManager.I.AddCollected(1);

        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) isPlayerInside = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInside = false;
            isCollecting = false;
            StopAllCoroutines();
            if (progressImage) progressImage.fillAmount = 0f;
        }
    }
}
