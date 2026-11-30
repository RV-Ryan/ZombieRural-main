using UnityEngine;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    [Header("Telas Principais")]
    public GameObject menuInicial;      
    public GameObject telaSelecao;      
    public GameObject gameplay;         

    [Header("Painéis Informativos")]
    public GameObject painelObjetivo;   
    public GameObject painelComoJogar;  

    [Header("Seletor para Animações do Jogador no Mapa")]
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

    // Navegação da Interface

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

    // Botão "Voltar"
    public void FecharPaineisInformativos()
    {
        if (painelObjetivo != null) painelObjetivo.SetActive(false);
        if (painelComoJogar != null) painelComoJogar.SetActive(false);
    }

    // Seletor de Personagem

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