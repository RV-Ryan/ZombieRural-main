using UnityEngine;

public class HelicopteroResgate : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("Player"))
        // Ativa a Wincondition
        {   
            GameFlowManager flow = FindFirstObjectByType<GameFlowManager>();
            if (flow != null) flow.AcionarVitoria();
        }
    }
}
