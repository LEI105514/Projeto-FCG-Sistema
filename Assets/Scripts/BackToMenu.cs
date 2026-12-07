using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToMenu : MonoBehaviour //Volta ao menu principal a partir de uma cena de simulação
{
    [SerializeField] private string menuScene = "MenuInicial";
    [SerializeField] private bool useEscape = true;

    public bool UseEscape { get { return useEscape; } set { useEscape = value; } }

    // Esc: volta ao menu
    private void Update()
    {
        if (useEscape && Input.GetKeyDown(KeyCode.Escape))
            GoToMenu();
    }

    // Carrega a cena do menu
    public void GoToMenu()
    {
        SceneManager.LoadScene(menuScene);
    }
}
