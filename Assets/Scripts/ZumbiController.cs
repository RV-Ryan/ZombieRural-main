using UnityEngine;
using System.Collections;

public class ZumbiController : MonoBehaviour
{
    [Header("Barra de Vida do Zumbi")]
    public UnityEngine.UI.Image barraVidaZumbi;

    [Header("Movimentação e Visão")]
    public float velocidadeAndar = 1.0f;
    public float velocidadeCorrer = 2.5f;
    public float distanciaVisao = 6.0f;    // Distância em que ele avista o jogador e dá o Taunt
    public float alcanceAtaque = 0.8f;

    [Header("Combate e Vida")]
    public int vidaMaxima = 100;
    public int danoAtaque = 10;
    public float tempoEntreAtaques = 1.2f;
    public float duracaoTaunt = 1.0f;      // Tempo que ele fica parado gritando antes de correr

    private int vidaAtual;
    private float proximoAtaque = 0f;
    private bool estaMorto = false;
    private bool jaAvistouJogador = false;
    private bool fazendoTaunt = false;

    private Transform alvoJogador;
    private Rigidbody2D rb;
    private Animator anim;

    void Start()
    {
        vidaAtual = vidaMaxima;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        // Busca pelo nome exato do objeto de imagem da barra de vida para não errar
        if (barraVidaZumbi == null)
        {
            // Altere "BarraHP" se o objeto da imagem vermelha dentro do zumbi tiver outro nome!
            Transform tBarra = transform.Find("Canvas/BarraHP");
            if (tBarra == null) tBarra = transform.Find("BarraHP");

            if (tBarra != null)
            {
                barraVidaZumbi = tBarra.GetComponent<UnityEngine.UI.Image>();
            }
        }

        BuscarJogadorNaCena();
    }

    // Procura diretamente o componente do script do jogador (evita falhas com Tags)
    void BuscarJogadorNaCena()
    {
        PlayerController playerReal = FindFirstObjectByType<PlayerController>();
        if (playerReal != null)
        {
            alvoJogador = playerReal.transform;
        }
    }

    void FixedUpdate()
    {
        // Se o jogador ainda não nasceu na cena (tela de seleção), o zumbi fica esperando e procurando
        if (alvoJogador == null)
        {
            BuscarJogadorNaCena();
            return;
        }

        if (estaMorto || fazendoTaunt) return;

        float distancia = Vector2.Distance(transform.position, alvoJogador.position);
        Vector2 direcao = (alvoJogador.position - transform.position).normalized;

        // Atualiza a direção nas Blend Trees do Zumbi
        if (anim != null)
        {
            anim.SetFloat("MoveX", direcao.x);
            anim.SetFloat("MoveY", direcao.y);
        }

        // 1. Avistou o jogador pela primeira vez -> Faz Taunt
        if (!jaAvistouJogador && distancia <= distanciaVisao)
        {
            StartCoroutine(ExecutarTaunt());
            return;
        }

        // 2. Comportamento de perseguição e ataque
        if (distancia <= alcanceAtaque)
        {
            // Chegou perto: para de andar/correr e ataca
            AtualizarEstadosMovimento(false, false);

            if (Time.time >= proximoAtaque)
            {
                AtacarJogador();
                proximoAtaque = Time.time + tempoEntreAtaques;
            }
        }
        else if (jaAvistouJogador)
        {
            // Já avistou o jogador: CORRE atrás dele
            AtualizarEstadosMovimento(false, true);
            rb.MovePosition(rb.position + direcao * velocidadeCorrer * Time.fixedDeltaTime);
        }
        else
        {
            // Ainda não avistou: ANDA devagar em direção ao alvo
            AtualizarEstadosMovimento(true, false);
            rb.MovePosition(rb.position + direcao * velocidadeAndar * Time.fixedDeltaTime);
        }
    }

    IEnumerator ExecutarTaunt()
    {
        jaAvistouJogador = true;
        fazendoTaunt = true;
        AtualizarEstadosMovimento(false, false);

        if (anim != null)
        {
            anim.SetTrigger("Taunt");
        }

        yield return new WaitForSeconds(duracaoTaunt);
        fazendoTaunt = false;
    }

    void UpdateEstadosMovimento(bool andando, bool correndo)
    {
        // Mantendo suporte ao nome antigo por precaução
        AtualizarEstadosMovimento(andando, correndo);
    }

    void AtualizarEstadosMovimento(bool andando, bool correndo)
    {
        if (anim == null) return;
        anim.SetBool("Walking", andando);
        anim.SetBool("Running", correndo);
    }

    void AtacarJogador()
    {
        if (anim != null) anim.SetTrigger("Attack");

        if (alvoJogador != null)
        {
            PlayerController player = alvoJogador.GetComponent<PlayerController>();
            if (player != null)
            {
                player.TomarDano(danoAtaque);
            }
        }
    }

    public void TomarDano(int dano)
    {
        if (estaMorto) return;

        vidaAtual -= dano;
        if (barraVidaZumbi != null)
        {
            barraVidaZumbi.fillAmount = (float)vidaAtual / vidaMaxima;
        }
        jaAvistouJogador = true; // Se levar tiro de longe, já entra em alerta

        if (vidaAtual <= 0)
        {
            Morrer();
        }
        else
        {
            if (anim != null) anim.SetTrigger("TakeDamage");
        }
    }

    void Morrer()
    {
        estaMorto = true;
        AtualizarEstadosMovimento(false, false);

        if (anim != null)
        {
            anim.SetTrigger("Die");
        }

        // Encontra o jogador direto pelo script e soma +1 no contador
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null)
        {
            player.AdicionarKill();
        }

        GameFlowManager flow = FindFirstObjectByType<GameFlowManager>();
        if (flow != null)
        {
            flow.RegistrarZumbiMorto();
        }

        GetComponent<Collider2D>().enabled = false;
        Destroy(gameObject, 3f);
    }
}