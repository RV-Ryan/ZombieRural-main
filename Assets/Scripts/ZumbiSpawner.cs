using UnityEngine;
using System.Collections;

public class ZumbiSpawner : MonoBehaviour
{
    [Header("Prefabs dos Zumbis")]
    public GameObject prefabZumbi1Lento;
    public GameObject prefabZumbi2Agil;
    public GameObject prefabZumbi3Resistente;

    [Header("Pontos de Surgimento no Mapa")]
    public Transform[] pontosAbertos;
    public Transform[] pontosBecos;

    [Header("Configuração de Tempo")]
    public float tempoEntreSpawnsConstantes = 10f;

    [Header("Ponto de Resgate")]
    public Transform pontoHelicoptero;

    private bool pararSpawnNormal = false;

    void Start()
    {
        // Começa a rotina constante de spawn
        StartCoroutine(GereciadorSpawnConstante());
    }

    IEnumerator GereciadorSpawnConstante()
    {
        // Pequena espera antes de começar a brotar inimigos
        yield return new WaitForSeconds(2f);

        while (!pararSpawnNormal)
        {
            // Spawna 1 lento
            if (prefabZumbi1Lento != null && pontosAbertos.Length > 0)
            {
                Transform ponto = pontosAbertos[Random.Range(0, pontosAbertos.Length)];
                Instantiate(prefabZumbi1Lento, ponto.position, Quaternion.identity);
            }

            // Spawna 1 ágil
            if (prefabZumbi2Agil != null && pontosBecos.Length > 0)
            {
                Transform beco = pontosBecos[Random.Range(0, pontosBecos.Length)];
                Instantiate(prefabZumbi2Agil, beco.position, Quaternion.identity);
            }

            // Spawna 1 resistente
            if (prefabZumbi3Resistente != null && pontosAbertos.Length > 0)
            {
                Transform ponto = pontosAbertos[Random.Range(0, pontosAbertos.Length)];
                Instantiate(prefabZumbi3Resistente, ponto.position, Quaternion.identity);
            }

            yield return new WaitForSeconds(tempoEntreSpawnsConstantes);
        }
    }

    public void SpawnarHordaFinal(int quantidade)
    {
        pararSpawnNormal = true;
        StopAllCoroutines();

        Vector3 posicaoBaseHorda = Vector3.zero;
        if (pontoHelicoptero != null)
        {
            posicaoBaseHorda = pontoHelicoptero.position;
        }
        else if (pontosAbertos.Length > 0)
        {
            posicaoBaseHorda = pontosAbertos[0].position;
        }

        // Garante a horda exata de 5 de cada tipo
        SpawnarGrupoHorda(prefabZumbi1Lento, 5, posicaoBaseHorda);
        SpawnarGrupoHorda(prefabZumbi2Agil, 5, posicaoBaseHorda);
        SpawnarGrupoHorda(prefabZumbi3Resistente, 5, posicaoBaseHorda);
    }

    void SpawnarGrupoHorda(GameObject prefab, int quantidade, Vector3 posicaoCentral)
    {
        if (prefab == null) return;

        for (int i = 0; i < quantidade; i++)
        {
            Vector2 deslocamento = Random.insideUnitCircle * 4f;
            Vector3 posicaoSpawn = posicaoCentral + new Vector3(deslocamento.x, deslocamento.y, 0f);
            Instantiate(prefab, posicaoSpawn, Quaternion.identity);
        }
    }
}