using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Movimentação")]
    public float speed = 3.0f;
    private Rigidbody2D rb;
    private Animator anim;
    private Vector2 movementDirection;
    private Vector2 ultimaDirecao = new Vector2(1f, 0f);
    private bool estaAtirando = false;

    [Header("Combate e Vida")]
    public int vidaMaxima = 100;
    public int vidaAtual;
    public KeyCode teclaAtaque = KeyCode.Space;
    private bool estaMorto = false;

    [Header("Sistema de Munição e Recarga")]
    public int balasNoPenteMax = 30;       // Capacidade máxima do pente
    public int balasNoPenteAtual;          // Balas prontas para atirar
    public int municaoReservaMax = 90;     // Máximo de munição reserva carregada
    public int municaoReservaAtual;        // Munição total na mochila
    public KeyCode teclaRecarregar = KeyCode.R;
    private bool estaRecarregando = false;

    [Header("Sistema de Tiro e BulletLine")]
    public LineRenderer bulletLine;
    public Animator animClarao;
    public float alcanceTiro = 8f;
    public int danoDoTiro = 25;
    public float distanciaArma = 0.4f;
    public float velocidadTraco = 45f;
    public LayerMask camadasAtingiveis;

    [Header("HUD")]
    public Image barraVidaHUD;
    public TextMeshProUGUI textoKills;
    public TextMeshProUGUI textoMunicao;   // Arraste um texto TMP aqui para exibir "30 / 90"
    private int totalKills = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        vidaAtual = vidaMaxima;

        // Inicializa a munição cheia
        balasNoPenteAtual = balasNoPenteMax;
        municaoReservaAtual = municaoReservaMax;
        AtualizarHUDMunicao();

        if (bulletLine != null) bulletLine.enabled = false;
    }

    void Update()
    {
        if (estaMorto) return;

        HandleMovement();
        HandleAttack();
        HandleReload();
        UpdateAnimations();
    }

    void FixedUpdate()
    {
        if (estaMorto || estaAtirando || estaRecarregando)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (movementDirection == Vector2.zero)
        {
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            rb.MovePosition(rb.position + movementDirection * speed * Time.fixedDeltaTime);
        }
    }

    void HandleMovement()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) vertical = 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) vertical = -1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) horizontal = 1f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) horizontal = -1f;

        movementDirection = new Vector2(horizontal, vertical).normalized;
    }

    void HandleAttack()
    {
        if (estaRecarregando) return; // Não atira enquanto recarrega

        if (Input.GetKeyDown(teclaAtaque) || Input.GetMouseButtonDown(0))
        {
            // Verifica se tem bala no pente
            if (balasNoPenteAtual <= 0)
            {
                // Pente vazio! Tenta recarregar automaticamente
                StartCoroutine(RecarregarArma());
                return;
            }

            Vector3 posicaoMouseMundo = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            posicaoMouseMundo.z = 0f;
            Vector2 direcaoMouse = (posicaoMouseMundo - transform.position).normalized;

            if (direcaoMouse != Vector2.zero)
            {
                ultimaDirecao = direcaoMouse;
                if (anim != null)
                {
                    anim.SetFloat("MoveX", direcaoMouse.x);
                    anim.SetFloat("MoveY", direcaoMouse.y);
                }
            }

            if (anim != null) anim.SetTrigger("Attack");

            if (animClarao != null)
            {
                animClarao.SetFloat("MoveX", ultimaDirecao.x);
                animClarao.SetFloat("MoveY", ultimaDirecao.y);
                animClarao.SetTrigger("Atirar");
            }

            // Gasta 1 bala por tiro
            balasNoPenteAtual--;
            AtualizarHUDMunicao();

            Atirar();

            StopCoroutine(nameof(TravaMovimentoTiro));
            StartCoroutine(nameof(TravaMovimentoTiro));
        }
    }

    void HandleReload()
    {
        // Se apertar R, não estiver recarregando, e o pente não estiver cheio
        if (Input.GetKeyDown(teclaRecarregar) && !estaRecarregando && balasNoPenteAtual < balasNoPenteMax)
        {
            if (municaoReservaAtual > 0)
            {
                StartCoroutine(RecarregarArma());
            }
        }
    }

    IEnumerator RecarregarArma()
    {
        estaRecarregando = true;
        if (anim != null) anim.SetTrigger("Reload"); // Ativa animação de recarga se tiver

        yield return new WaitForSeconds(1.5f); // Tempo de recarga (1.5 segundos)

        int balasNecessarias = balasNoPenteMax - balasNoPenteAtual;
        int balasParaColocar = Mathf.Min(balasNecessarias, municaoReservaAtual);

        balasNoPenteAtual += balasParaColocar;
        municaoReservaAtual -= balasParaColocar;

        estaRecarregando = false;
        AtualizarHUDMunicao();
    }

    void Atirar()
    {
        Vector2 origemTiro = (Vector2)transform.position + new Vector2(0f, 0.25f) + (ultimaDirecao * distanciaArma);
        RaycastHit2D hit = Physics2D.CircleCast(origemTiro, 0.35f, ultimaDirecao, alcanceTiro, camadasAtingiveis);
        Vector2 pontoFinal;

        if (hit.collider != null && !hit.collider.CompareTag("Player"))
        {
            pontoFinal = hit.point;
            hit.collider.SendMessage("TomarDano", danoDoTiro, SendMessageOptions.DontRequireReceiver);
        }
        else
        {
            pontoFinal = origemTiro + (ultimaDirecao * alcanceTiro);
        }

        if (bulletLine != null)
        {
            StopCoroutine("AnimarBulletLine");
            StartCoroutine(AnimarBulletLine(origemTiro, pontoFinal));
        }
    }

    IEnumerator AnimarBulletLine(Vector2 inicio, Vector2 fim)
    {
        bulletLine.enabled = true;
        bulletLine.positionCount = 2;

        float distanciaTotal = Vector2.Distance(inicio, fim);
        float distanciaPercorrida = 0f;
        float comprimentoTraco = 0.8f;

        while (distanciaPercorrida < distanciaTotal)
        {
            distanciaPercorrida += velocidadTraco * Time.deltaTime;
            Vector2 pontaFrente = Vector2.Lerp(inicio, fim, distanciaPercorrida / distanciaTotal);
            float distanciaTras = Mathf.Max(0f, distanciaPercorrida - comprimentoTraco);
            Vector2 pontaTras = Vector2.Lerp(inicio, fim, distanciaTras / distanciaTotal);

            bulletLine.SetPosition(0, pontaTras);
            bulletLine.SetPosition(1, pontaFrente);
            yield return null;
        }

        bulletLine.enabled = false;
    }

    void UpdateAnimations()
    {
        if (anim == null) return;

        bool isMoving = movementDirection != Vector2.zero;
        anim.SetBool("Walking", isMoving);

        if (isMoving)
        {
            if (!estaAtirando)
            {
                ultimaDirecao = movementDirection;
                anim.SetFloat("MoveX", movementDirection.x);
                anim.SetFloat("MoveY", movementDirection.y);
            }
            else
            {
                anim.SetFloat("MoveX", ultimaDirecao.x);
                anim.SetFloat("MoveY", ultimaDirecao.y);
            }
        }
    }

    public void TomarDano(int quantidadeDano)
    {
        if (estaMorto) return;
        vidaAtual -= quantidadeDano;

        AtualizarHUDVida();

        if (vidaAtual <= 0)
        {
            vidaAtual = 0;
            Morrer();
        }
        else
        {
            if (anim != null) anim.SetTrigger("TakeDamage");
        }
    }

    // Método chamado externamente pela caixa de cura
    public void CurarVida(int quantidadeCura)
    {
        if (estaMorto) return;
        vidaAtual += quantidadeCura;
        if (vidaAtual > vidaMaxima) vidaAtual = vidaMaxima;

        AtualizarHUDVida();
    }

    // Método chamado externamente pela caixa de munição
    public void GanharMunicao(int quantidadeMunicao)
    {
        if (estaMorto) return;
        municaoReservaAtual += quantidadeMunicao;
        if (municaoReservaAtual > municaoReservaMax) municaoReservaAtual = municaoReservaMax;

        AtualizarHUDMunicao();
    }

    void AtualizarHUDVida()
    {
        if (barraVidaHUD != null)
        {
            barraVidaHUD.fillAmount = (float)vidaAtual / vidaMaxima;
        }
    }

    void AtualizarHUDMunicao()
    {
        if (textoMunicao != null)
        {
            textoMunicao.SetText("{0} / {1}", balasNoPenteAtual, municaoReservaAtual);
        }
    }

    public void AdicionarKill()
    {
        totalKills++;
        if (textoKills != null)
        {
            textoKills.text = "KILL COUNT: <color=#FF0000>" + totalKills + "</color>";
        }
    }

    void Morrer()
    {
        estaMorto = true;
        movementDirection = Vector2.zero;
        rb.linearVelocity = Vector2.zero;

        if (anim != null)
        {
            anim.SetBool("Walking", false);
            anim.SetTrigger("Die");
        }

        GameFlowManager flow = FindFirstObjectByType<GameFlowManager>();
        if (flow != null) flow.AcionarGameOver("VOCÊ FOI MORTO PELOS ZUMBIS!!");
    }

    IEnumerator TravaMovimentoTiro()
    {
        estaAtirando = true;
        yield return new WaitForSeconds(0.25f);
        estaAtirando = false;
    }
}