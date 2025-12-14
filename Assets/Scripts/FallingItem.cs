using UnityEngine;

public class FallingItem : MonoBehaviour
{
    public float speed = 3f;
    public float yDestroy = -6.0f;

    void Update()
    {
        // Faz o lixo descer
        transform.position += Vector3.down * speed * Time.deltaTime;

        // Se sair da tela (parte inferior), destrói o objeto
        if (transform.position.y < yDestroy)
        {
            Destroy(gameObject);
        }
    }
}
