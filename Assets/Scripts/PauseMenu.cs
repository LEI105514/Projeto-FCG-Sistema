using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menu de pausa (tecla ESC). Desenhado com OnGUI para nao ser preciso mexer na cena.
public class PauseMenu : MonoBehaviour
{
    //esta propriedade pode ser lida por outros scripts, mas só alterada aqui
    public bool IsPaused { get; private set; }

    GUIStyle titleStyle, buttonStyle;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) SetPaused(!IsPaused);
    }

    public void SetPaused(bool paused)
    {
        IsPaused = paused;
        Time.timeScale = paused ? 0f : 1f;     // 0 = congela orbitas, nave, tudo
        UiUtil.SetUiInteractable(!paused);     // impede cliques nos botoes que estao por tras
    }

    void ReleaseCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
        UiUtil.SetUiInteractable(true);
    }

    //No OnGUI ficam todos os botões
    void OnGUI()
    {
        //Se não tiver paused, termina
        if (!IsPaused) return;

        //O estilo default para os botões
        if (buttonStyle == null)
        {
            buttonStyle = new GUIStyle(GUI.skin.button);
            buttonStyle.fontSize = 22;
            titleStyle = new GUIStyle(GUI.skin.label);
            titleStyle.fontSize = 32;
            titleStyle.alignment = TextAnchor.MiddleCenter;
            titleStyle.normal.textColor = Color.white;
        }

        //Côr e textura
        GUI.color = new Color(0f, 0f, 0f, 0.65f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        //Posições
        float w = 340f, bh = 50f, gap = 12f;
        float x = (Screen.width - w) / 2f;
        float y = Screen.height / 2f - 150f;

        //Label do menu
        GUI.Label(new Rect(x, y, w, 50f), "Pausa", titleStyle);
        y += 70f;
        //Botão de Continuar
        if (GUI.Button(new Rect(x, y, w, bh), "Continuar", buttonStyle)) SetPaused(false);
        y += bh + gap;
        //Botão de voltar ao início da simulação
        if (GUI.Button(new Rect(x, y, w, bh), "Reiniciar simulação", buttonStyle))
        {
            SetPaused(false);
            //O releaseCursor é se tivermos no modo Exploração
            ReleaseCursor();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        y += bh + gap;
        //Botão de voltar ao Menu principal/inicial
        if (GUI.Button(new Rect(x, y, w, bh), "Menu principal", buttonStyle))
        {
            SetPaused(false);
            //O releaseCursor é se tivermos no modo Exploração
            ReleaseCursor();
            SceneManager.LoadScene("MenuInicial");
        }
        y += bh + gap;
        //Botão terminar o jogo
        if (GUI.Button(new Rect(x, y, w, bh), "Sair do jogo", buttonStyle))
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}

// Liga/desliga os botoes uGUI da cena
//Ou seja um on/off
public static class UiUtil
{
    static List<Selectable> disabledByUs = new List<Selectable>();

    public static void SetUiInteractable(bool on)
    {
        if (on)
        {
            foreach (Selectable s in disabledByUs) if (s != null) s.interactable = true;
            disabledByUs.Clear();
        }
        else
        {
            foreach (Selectable s in Object.FindObjectsByType<Selectable>(FindObjectsSortMode.None))
            {
                if (s.interactable) { s.interactable = false; disabledByUs.Add(s); }
            }
        }
    }
}
