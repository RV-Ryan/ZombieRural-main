using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class GameFlowManager : MonoBehaviour
{
    [Header("Cronômetro (Derrota se zerar)")]
    public float tempoRestante = 90f;
    public TextMeshProUGUI textoCronometro;

    [Header("Horda Final e Helicóptero")]
    public int killsParaHordaFinal = 20;
    public int totalZumbisHordaFinal = 15;
    public GameObject helicopteroResgate;
    public TextMeshProUGUI textoAvisoHorda;

    [Header("Mensagens de Alerta (Customizáveis)")]
    [TextArea(2, 4)] public string mensagemHordaIniciada = "HORDA FINAL! DERROTE TODOS PARA EVACUAR!";
    [TextArea(2, 4)] public string mensagemHelicopteroChegou = "O HELICÓPTERO CHEGOU! CORRA PARA O RESGATE!";
    [TextArea(2, 4)] public string mensagemTempoAcabou = "SEU TEMPO ACABOU!!";

    [Header("Telas de Fim de Jogo")]
    public GameObject telaGameOver;
    public TextMeshProUGUI textoMotivoDerrota;
    public TextMeshProUGUI textoPontuacaoDerrota; 
    public GameObject telaVitoria;
    public TextMeshProUGUI textoPontuacaoVitoria;

    [Header("Zombies")]
    private int zumbisMortosTotais = 0;
    private int zumbisMortosNaHordaFinal = 0;
    private bool hordaFinalAtiva = false;
    private bool jogoEncerrado = false;
    private ZumbiSpawner spawner;

    private int ultimoMinutoCalculado = -1;
    private int ultimoSegundoCalculado = -1;

    void Start()
    {
        spawner = FindFirstObjectByType<ZumbiSpawner>();
        ConfigurarInterfaceInicial();
    }
    
    void Update()
    // Cronômetro
    {
        if (jogoEncerrado || Time.timeScale == 0f) return;

        tempoRestante -= Time.deltaTime;

        if (tempoRestante <= 0f)
        {
            tempoRestante = 0f;
            AtualizarTextoCronometro(true);
            AcionarGameOver(mensagemTempoAcabou);
        }
        else
        {
            AtualizarTextoCronometro(false);
        }
    }

    void ConfigurarInterfaceInicial()
    {
        if (helicopteroResgate != null) helicopteroResgate.SetActive(false);
        if (telaGameOver != null) telaGameOver.SetActive(false);
        if (telaVitoria != null) telaVitoria.SetActive(false);
        if (textoAvisoHorda != null) textoAvisoHorda.gameObject.SetActive(false);
    }

    void UpdateTextoCronometro(bool forcarZerar)
    {
        AtualizarTextoCronometro(forcarZerar);
    }

    void AtualizarTextoCronometro(bool forcarZerar)
    {
        if (textoCronometro == null) return;

        int minutos = forcarZerar ? 0 : Mathf.FloorToInt(tempoRestante / 60f);
        int segundos = forcarZerar ? 0 : Mathf.FloorToInt(tempoRestante % 60f);

        if (minutos != ultimoMinutoCalculado || segundos != ultimoSegundoCalculado || forcarZerar)
        {
            ultimoMinutoCalculado = minutos;
            ultimoSegundoCalculado = segundos;
            textoCronometro.SetText("{0:00}:{1:00}", minutos, segundos);
        }
    }

    public void RegistrarZumbiMorto()
    // Horda final e Helicóptero
    {
        if (jogoEncerrado) return;

        zumbisMortosTotais++;

        if (!hordaFinalAtiva && zumbisMortosTotais >= killsParaHordaFinal)
        {
            IniciarHordaFinal();
        }
        else if (hordaFinalAtiva)
        {
            zumbisMortosNaHordaFinal++;

            if (zumbisMortosNaHordaFinal >= totalZumbisHordaFinal)
            {
                ChamarHelicoptero();
            }
        }
    }

    void IniciarHordaFinal()
    {
        hordaFinalAtiva = true;

        if (textoAvisoHorda != null)
        {
            textoAvisoHorda.gameObject.SetActive(true);
            textoAvisoHorda.SetText(mensagemHordaIniciada);
            StopAllCoroutines();
            StartCoroutine(SumirTextoDepoisDeTempo(5f));
        }

        if (spawner != null)
        {
            spawner.SpawnarHordaFinal(totalZumbisHordaFinal);
        }
    }

    public void ChamarHelicoptero()
    {
        if (textoAvisoHorda != null)
        {
            textoAvisoHorda.gameObject.SetActive(true);
            textoAvisoHorda.SetText(mensagemHelicopteroChegou);
            StopAllCoroutines();
            StartCoroutine(SumirTextoDepoisDeTempo(5f));
        }

        if (helicopteroResgate != null)
        {
            helicopteroResgate.SetActive(true);
        }
    }

    IEnumerator SumirTextoDepoisDeTempo(float tempo)
    // Não deixar a mensagem presa na tela do jogador
    {
        yield return new WaitForSeconds(tempo);
        if (textoAvisoHorda != null) textoAvisoHorda.gameObject.SetActive(false);
    }

    public void AcionarGameOver(string motivo)
    {
        if (jogoEncerrado) return;
        jogoEncerrado = true;

        if (telaGameOver != null) telaGameOver.SetActive(true);
        if (textoMotivoDerrota != null) textoMotivoDerrota.SetText(motivo);

        // Exibe a pontuação total de eliminações
        if (textoPontuacaoDerrota != null)
        {
            textoPontuacaoDerrota.SetText("ZUMBIS ELIMINADOS: {0}", zumbisMortosTotais);
        }

        Time.timeScale = 0f;
    }

    public void AcionarVitoria()
    {
        if (jogoEncerrado) return;
        jogoEncerrado = true;

        if (telaVitoria != null) telaVitoria.SetActive(true);

        // Exibe a pontuação total de eliminações
        if (textoPontuacaoVitoria != null)
        {
            textoPontuacaoVitoria.SetText("ZUMBIS ELIMINADOS: {0}", zumbisMortosTotais);
        }

        Time.timeScale = 0f;
    }

    public void ReiniciarJogo()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}