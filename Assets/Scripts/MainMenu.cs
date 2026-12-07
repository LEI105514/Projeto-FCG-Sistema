using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [Header("Painéis")]
    [Tooltip("Todos os painéis do menu. O ShowPanel esconde todos exceto o pedido.")]
    public GameObject[] panels;
    [Tooltip("Painel que aparece quando o menu abre.")]
    public GameObject firstPanel;

    [Header("Fase 2 - Seed")]
    public TMP_Text seedLabel;          // texto que mostra a seed atual
    public int maxSeed = 99999;         // valor máximo da seed

    void Start()
    {
        UpdateSeedLabel();

        // Mostra apenas o painel inicial
        if (firstPanel != null)
            ShowPanel(firstPanel);
    }

    // Mostra o painel indicado e esconde todos os outros
    // Usado pelos botões Start, Controls, Phase 1, Phase 2 e Back
    public void ShowPanel(GameObject panel)
    {
        foreach (GameObject p in panels)
            if (p != null)
                p.SetActive(p == panel);
    }

    // Muda a seed
    public void ChangeSeed(int amount)
    {
        GameSettings.seed = Mathf.Clamp(GameSettings.seed + amount, 0, maxSeed);
        UpdateSeedLabel();
    }

    // Escolhe uma seed aleatória
    public void RandomSeed()
    {
        GameSettings.seed = Random.Range(0, maxSeed + 1);
        UpdateSeedLabel();
    }

    // Atualiza o número que aparece ao lado de "Seed"
    void UpdateSeedLabel()
    {
        if (seedLabel != null)
            seedLabel.text = GameSettings.seed.ToString();
    }

    // Fase 1: L-System determinístico e evolução
    public void StartPhase1()
    {
        SceneManager.LoadScene("PlanetSystem");
    }

    // Fase 2: L-System gerado por seed e navegação
    public void StartPhase2()
    {
        SceneManager.LoadScene("Simulation");
    }

    // Sai do jogo no editor.
    public void ExitGame()
    {
        Debug.Log("Exit Game carregado");
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
