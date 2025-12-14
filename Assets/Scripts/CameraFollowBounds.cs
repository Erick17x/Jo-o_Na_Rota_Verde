using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFollowBounds : MonoBehaviour
{
    [Header("Alvo")]
    public Transform target;                 // Truck

    [Header("Mapa (sprite do fundo)")]
    public SpriteRenderer mapRenderer;       // SpriteRenderer do objeto "Fase 1"

    [Header("Suavização")]
    [Range(0f, 0.5f)] public float smoothTime = 0.15f;

    Camera cam;
    Vector3 velocity;
    float minX, maxX, minY, maxY;

    void Awake()
    {
        cam = GetComponent<Camera>();
        RecalcBounds();
    }

    void LateUpdate()
    {
        if (!target) return;

        // posição desejada (mesmo X/Y do truck, Z da câmera)
        Vector3 desired = new Vector3(target.position.x, target.position.y, transform.position.z);
        Vector3 pos = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);

        if (mapRenderer)
        {
            // metade da visão da câmera em unidades de mundo
            float halfH = cam.orthographicSize;
            float halfW = halfH * cam.aspect;

            // recalc se o mapa for trocado/escalado
            RecalcBounds();

            // clampa dentro do mapa, levando em conta o tamanho da câmera
            float clampX = Mathf.Clamp(pos.x, minX + halfW, maxX - halfW);
            float clampY = Mathf.Clamp(pos.y, minY + halfH, maxY - halfH);

            // se o mapa for menor que a visão, centraliza nesse eixo
            if (maxX - minX <= 2f * halfW) clampX = (minX + maxX) * 0.5f;
            if (maxY - minY <= 2f * halfH) clampY = (minY + maxY) * 0.5f;

            pos = new Vector3(clampX, clampY, pos.z);
        }

        transform.position = pos;
    }

    void RecalcBounds()
    {
        if (!mapRenderer) return;
        Bounds b = mapRenderer.bounds;  // já em unidades de mundo (considera scale)
        minX = b.min.x; maxX = b.max.x;
        minY = b.min.y; maxY = b.max.y;
    }
}
