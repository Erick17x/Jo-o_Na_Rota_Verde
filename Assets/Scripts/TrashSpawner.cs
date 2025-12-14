using UnityEngine;

public class TrashSpawner : MonoBehaviour
{
    public GameObject[] trashPrefabs;
    public float spawnInterval = 1.2f;
    public float edgeMargin = 0.3f; // margem pra não nascer colado na borda

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnTrash();
            timer = 0f;
        }
    }

    void SpawnTrash()
    {
        if (trashPrefabs == null || trashPrefabs.Length == 0) return;

        // pega bordas da câmera em coordenadas de mundo
        Camera cam = Camera.main;
        Vector3 leftWorld = cam.ViewportToWorldPoint(new Vector3(0f, 1f, 0f));
        Vector3 rightWorld = cam.ViewportToWorldPoint(new Vector3(1f, 1f, 0f));
        Vector3 topWorld = cam.ViewportToWorldPoint(new Vector3(0.5f, 1f, 0f));

        float x = Random.Range(leftWorld.x + edgeMargin, rightWorld.x - edgeMargin);
        float y = topWorld.y + 0.5f; // um pouco acima da borda

        int index = Random.Range(0, trashPrefabs.Length);
        Instantiate(trashPrefabs[index], new Vector3(x, y, 0f), Quaternion.identity);
    }
}
