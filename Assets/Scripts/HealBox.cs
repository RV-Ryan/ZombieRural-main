using UnityEngine;

public class CaixaCura : MonoBehaviour
{
    public int quantidadeCura = 20; // Quanto de vida vai curar

    private void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("Player"))
        {
            PlayerController player = outro.GetComponent<PlayerController>();

            // Só pega a cura se o player não estiver com a vida cheia
            if (player != null && player.vidaAtual < player.vidaMaxima)
            {
                player.CurarVida(quantidadeCura);
                Destroy(gameObject); // Some com a caixinha da cena
            }
        }
    }
}
