using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Collectible : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // aqui depois vamos somar ponto no GameManager
            Destroy(gameObject); // faz o lixo "sumir" ao encostar no caminhão
        }
    }
}
