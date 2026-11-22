using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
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
        Debug.Log("Radius Carregado");
    }

    public void LoadedWordButton()
    {
        Debug.Log("Loaded word carregado");    
    }


}