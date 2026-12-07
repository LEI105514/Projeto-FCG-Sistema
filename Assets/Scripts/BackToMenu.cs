using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToMenu : MonoBehaviour //Volta ao menu principal a partir de uma cena de simulação
{
    [SerializeField] private string menuScene = "MenuInicial";
    [SerializeField] private bool useEscape = true;

    // Esc: volta ao menu.
    private void Update()
    {
        if (useEscape && Input.GetKeyDown(KeyCode.Escape))
            GoToMenu();
    }

    // Carrega a cena do menu. Ligado ao botão "Menu"
    public void GoToMenu()
    {
        SceneManager.LoadScene(menuScene);
    }
}
