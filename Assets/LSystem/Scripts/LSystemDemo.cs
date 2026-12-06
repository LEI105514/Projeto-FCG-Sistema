using UnityEngine;
using PlanetLSystem;

/// <summary>
/// Painel de teste do motor, sem depender de nenhuma cena/script existente.
/// Uso: cena nova -> GameObject vazio -> adicionar este script -> arrastar rules.txt
/// para o campo "Rules File" -> Play.
/// Mostra o passo, a palavra, e botões Recuar / Avançar / Auto / Reiniciar.
/// (Usa OnGUI só para não mexer em Canvas/EventSystem do menu.)
/// </summary>
public class LSystemDemo : MonoBehaviour
{
    [SerializeField] private TextAsset rulesFile;
    [SerializeField] private float autoInterval = 1.0f;   // segundos entre passos no modo auto
    [SerializeField] private bool logFullDerivation = true;

    private PlanetLSystem.LSystemEngine engine;
    private int view;          // passo que está a ser mostrado
    private bool auto;
    private float timer;

    private void Start()
    {
        Restart();
        if (logFullDerivation) LogFullDerivation();
    }

    private void Restart()
    {
        engine = PlanetLSystem.LSystemEngine.FromText(rulesFile.text);
        view = 0;
        auto = false;
        timer = 0f;
    }

    // Deriva tudo numa instância à parte e escreve na consola (útil para o vídeo).
    private void LogFullDerivation()
    {
        PlanetLSystem.LSystemEngine e = PlanetLSystem.LSystemEngine.FromText(rulesFile.text);
        while (e.Step()) { }
        for (int i = 0; i <= e.LastStep; i++)
            Debug.Log("Passo " + i + ": " + e.WordToString(i));
        Debug.Log("Evolução terminada no passo " + e.LastStep + " (o passo seguinte seria igual).");
    }

    private void Forward()
    {
        if (view < engine.LastStep) view++;          // já derivado (depois de recuar)
        else if (engine.Step()) view++;              // deriva um passo novo
    }

    private void Back()
    {
        if (view > 0) view--;
    }

    private bool AtEnd { get { return engine.Finished && view == engine.LastStep; } }

    private void Update()
    {
        if (!auto) return;
        if (AtEnd) { auto = false; return; }
        timer += Time.deltaTime;
        if (timer >= autoInterval) { timer = 0f; Forward(); }
    }

    private void OnGUI()
    {
        GUIStyle label = new GUIStyle(GUI.skin.label) { fontSize = 20, wordWrap = true };
        GUIStyle button = new GUIStyle(GUI.skin.button) { fontSize = 18 };

        GUILayout.BeginArea(new Rect(10, 10, Screen.width - 20, 200));
        GUILayout.Label("Passo " + view + ": " + engine.WordToString(view), label);
        if (AtEnd) GUILayout.Label("Evolução terminada.", label);

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("< Recuar", button, GUILayout.Height(40))) Back();
        GUI.enabled = !AtEnd;
        if (GUILayout.Button("Avançar >", button, GUILayout.Height(40))) Forward();
        if (GUILayout.Button(auto ? "Parar auto" : "Auto", button, GUILayout.Height(40))) auto = !auto;
        GUI.enabled = true;
        if (GUILayout.Button("Reiniciar", button, GUILayout.Height(40))) Restart();
        GUILayout.EndHorizontal();
        GUILayout.EndArea();
    }
}
