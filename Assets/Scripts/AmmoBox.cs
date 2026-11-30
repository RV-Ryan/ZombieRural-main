using UnityEngine;

public class CaixaMunicao : MonoBehaviour
{
    public int quantidadeBalas = 30; // Quantidade de munição reserva concedida

    private void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("Player"))
        {
            PlayerController player = outro.GetComponent<PlayerController>();

            // Só pega munição se a reserva não estiver lotada
            if (player != null && player.municaoReservaAtual < player.municaoReservaMax)
            {
                player.GanharMunicao(quantidadeBalas);
                Destroy(gameObject); // Some com a caixinha da cena
            }
        }
    }
}