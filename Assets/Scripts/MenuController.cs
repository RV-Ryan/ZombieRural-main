using UnityEngine;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    [Header("Telas Principais")]
    public GameObject menuInicial;      // Tela 1: Menu Principal
    public GameObject telaSelecao;      // Tela 2: Seleção de Personagem
    public GameObject gameplay;         // Tela 3: Cenário do jogo + HUD

    [Header("Painéis Informativos")]
    public GameObject painelObjetivo;   // Painel explicando a missão do jogo
    public GameObject painelComoJogar;  // Painel mostrando os controles (WASD, Mouse, R)

    [Header("Animações do Jogador no Mapa")]
    public Animator animatorDoJogador;
    public RuntimeAnimatorController animacoesCapitaSilva;
    public RuntimeAnimatorController animacoesCapitaoSilva;

    [Header("Retrato da HUD")]
    public Image imagemRetratoHUD;
    public Sprite retratoCapitaSilva;
    public Sprite retratoCapitaoSilva;

    void Start()
    {
        menuInicial.SetActive(true);
        if (telaSelecao != null) telaSelecao.SetActive(false);
        if (gameplay != null) gameplay.SetActive(false);
        if (painelObjetivo != null) painelObjetivo.SetActive(false);
        if (painelComoJogar != null) painelComoJogar.SetActive(false);

        Time.timeScale = 0f;
    }

    // --- NAVEGAÇÃO ENTRE TELAS ---

    public void AbrirSelecaoDePersonagem()
    {
        menuInicial.SetActive(false);
        if (telaSelecao != null) telaSelecao.SetActive(true);
    }

    public void AbrirObjetivo()
    {
        if (painelObjetivo != null) painelObjetivo.SetActive(true);
    }

    public void AbrirComoJogar()
    {
        if (painelComoJogar != null) painelComoJogar.SetActive(true);
    }

    // Conecte esta função nos botões "Voltar / Fechar" dentro dos painéis
    public void FecharPaineisInformativos()
    {
        if (painelObjetivo != null) painelObjetivo.SetActive(false);
        if (painelComoJogar != null) painelComoJogar.SetActive(false);
    }

    // --- SELEÇÃO DE PERSONAGEM ---

    public void EscolherCapitaSilva()
    {
        if (animatorDoJogador != null)
            animatorDoJogador.runtimeAnimatorController = animacoesCapitaSilva;

        if (imagemRetratoHUD != null)
            imagemRetratoHUD.sprite = retratoCapitaSilva;

        IniciarJogo();
    }

    public void EscolherCapitaoSilva()
    {
        if (animatorDoJogador != null)
            animatorDoJogador.runtimeAnimatorController = animacoesCapitaoSilva;

        if (imagemRetratoHUD != null)
            imagemRetratoHUD.sprite = retratoCapitaoSilva;

        IniciarJogo();
    }

    void IniciarJogo()
    {
        menuInicial.SetActive(false);
        if (telaSelecao != null) telaSelecao.SetActive(false);
        if (painelObjetivo != null) painelObjetivo.SetActive(false);
        if (painelComoJogar != null) painelComoJogar.SetActive(false);
        if (gameplay != null) gameplay.SetActive(true);

        Time.timeScale = 1f;
    }
}