using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [Header("Raio")]
    public TMP_Text radiusLabel;      
    public GameObject radiusPanel;    
    public Slider radiusSlider;
    public float minRadius = 1f;
    public float maxRadius = 10f;

    void Start()
    {
        radiusSlider.minValue = minRadius;
        radiusSlider.maxValue = maxRadius;
        radiusSlider.wholeNumbers = true;           
        radiusSlider.value = GameSettings.radius;   
        radiusSlider.onValueChanged.AddListener(OnRadiusChanged);

        radiusPanel.SetActive(false);
        UpdateRadiusLabel();
    }

    
    public void RadiusButton()
    {
        radiusPanel.SetActive(!radiusPanel.activeSelf);
    }

    
    void OnRadiusChanged(float value)
    {
        GameSettings.radius = value;
        UpdateRadiusLabel();
    }

    void UpdateRadiusLabel()
    {
        radiusLabel.text = " "+GameSettings.radius;
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Simulation");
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

    public void LoadedWordButton()
    {
        Debug.Log("Loaded word carregado");
    }
}