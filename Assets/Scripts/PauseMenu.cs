using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menu de pausa (tecla ESC). Desenhado com OnGUI para nao ser preciso mexer na cena.
public class PauseMenu : MonoBehaviour
{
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

    void OnDestroy()
    {
        Time.timeScale = 1f;
        UiUtil.SetUiInteractable(true);
    }

    void OnGUI()
    {
        if (!IsPaused) return;

        if (buttonStyle == null)
        {
            buttonStyle = new GUIStyle(GUI.skin.button);
            buttonStyle.fontSize = 22;
            titleStyle = new GUIStyle(GUI.skin.label);
            titleStyle.fontSize = 32;
            titleStyle.alignment = TextAnchor.MiddleCenter;
            titleStyle.normal.textColor = Color.white;
        }

        GUI.color = new Color(0f, 0f, 0f, 0.65f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        float w = 340f, bh = 50f, gap = 12f;
        float x = (Screen.width - w) / 2f;
        float y = Screen.height / 2f - 150f;

        GUI.Label(new Rect(x, y, w, 50f), "Pausa", titleStyle);
        y += 70f;

        if (GUI.Button(new Rect(x, y, w, bh), "Continuar", buttonStyle)) SetPaused(false);
        y += bh + gap;

        if (GUI.Button(new Rect(x, y, w, bh), "Reiniciar simulação", buttonStyle))
        {
            SetPaused(false);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        y += bh + gap;

        if (GUI.Button(new Rect(x, y, w, bh), "Menu principal", buttonStyle))
        {
            SetPaused(false);
            SceneManager.LoadScene("MenuInicial");
        }
        y += bh + gap;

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
