using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class MainMenu : MonoBehaviour
{
    enum Panel { None, Radius, Word }
    Panel panel = Panel.None;
    float scaleInput = 1f;
    string wordInput = "";
    string wordError = "";
    GUIStyle label, button, field;

    void Start()
    {
        Time.timeScale = 1f;   // caso se venha do menu de pausa
    }

    public void ExitGame()
    {
        Debug.Log("Exit Game carregado");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void StartGame()
    {
                SceneManager.LoadScene("Simulation");
    }

    public void RadiusButton()
    {
        scaleInput = SimulationSettings.orbitScale;
        OpenPanel(Panel.Radius);
    }

    public void LoadedWordButton()
    {
        wordInput = SimulationSettings.customWord;
        wordError = "";
        OpenPanel(Panel.Word);
    }

    void OpenPanel(Panel p)
    {
        panel = p;
        UiUtil.SetUiInteractable(false);   // os outros botões ficam inativos enquanto o painel do loaded word esta aberto
    }

    void ClosePanel()
    {
        panel = Panel.None;
        UiUtil.SetUiInteractable(true);
    }

    void Update()
    {
        if (panel != Panel.None && Input.GetKeyDown(KeyCode.Escape)) ClosePanel();
    }

    void OnGUI()
    {
        if (label == null)
        {
            label = new GUIStyle(GUI.skin.label); label.fontSize = 20; label.wordWrap = true;
            label.normal.textColor = Color.white;
            button = new GUIStyle(GUI.skin.button); button.fontSize = 20;
            field = new GUIStyle(GUI.skin.textField); field.fontSize = 20;
        }

        string state = "Escala das órbitas: x" + SimulationSettings.orbitScale.ToString("F2") +
                       "   |   Palavra inicial: " + (string.IsNullOrEmpty(SimulationSettings.customWord) ? "axioma do ficheiro" : "personalizada");
        GUI.Label(new Rect(10, Screen.height - 40, Screen.width - 20, 30), state, label);

        if (panel == Panel.None) return;

        float w = Mathf.Min(620f, Screen.width - 40f), h = 260f;
        Rect box = new Rect((Screen.width - w) / 2f, (Screen.height - h) / 2f, w, h);
        GUI.color = new Color(0f, 0f, 0f, 0.85f);
        GUI.DrawTexture(box, Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUILayout.BeginArea(new Rect(box.x + 15, box.y + 15, box.width - 30, box.height - 30));

        if (panel == Panel.Radius)
        {
            GUILayout.Label("Escala do raio das órbitas: x" + scaleInput.ToString("F2") +
                            "\n(multiplica o deslocamento c do ficheiro de configuração)", label);
            scaleInput = GUILayout.HorizontalSlider(scaleInput, 0.5f, 3f);
            GUILayout.Space(20);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Aplicar", button)) { SimulationSettings.orbitScale = scaleInput; ClosePanel(); }
            if (GUILayout.Button("Repor x1", button)) { scaleInput = 1f; }
            if (GUILayout.Button("Fechar", button)) ClosePanel();
            GUILayout.EndHorizontal();
        }
        else
        {
            GUILayout.Label("Palavra inicial (símbolos separados por espaço).\nEx.: Ea ff ff Pa [_ ff La _]", label);
            wordInput = GUILayout.TextField(wordInput, field);
            if (wordError != "") GUILayout.Label(wordError, label);
            GUILayout.Space(10);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Aplicar", button))
            {
                List<string> tokens; string error;
                if (SimulationSettings.TryParseWord(wordInput, out tokens, out error))
                {
                    SimulationSettings.customWord = string.Join(" ", tokens);
                    ClosePanel();
                }
                else wordError = error;
            }
            if (GUILayout.Button("Usar axioma", button)) { SimulationSettings.customWord = ""; wordInput = ""; ClosePanel(); }
            if (GUILayout.Button("Fechar", button)) ClosePanel();
            GUILayout.EndHorizontal();
        }
        GUILayout.EndArea();
    }


}
