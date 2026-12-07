using UnityEngine;
using System.Collections.Generic;

public class SimulationManager : MonoBehaviour
{
    public ConfigReader config;
    public int seed = 1;
    public ExploreMode exploreMode;

    LSystemEngine engine;
    List<GameObject> spawned = new List<GameObject>();

    SystemBuilder builder;                  // interpreta a palavra com a tartaruga
    PauseMenu pause;                        // menu ESC
    Camera cam;
    Vector3 camStartPos;
    Quaternion camStartRot;

    void Update()
    {

        if (engine == null)
        {
            engine = new LSystemEngine(config.axiom, config.productions, seed, BuildStartWord());
            builder = new SystemBuilder(config, config.c * SimulationSettings.orbitScale);
            pause = gameObject.AddComponent<PauseMenu>();
            cam = Camera.main;
            if (cam != null) { camStartPos = cam.transform.position; camStartRot = cam.transform.rotation; }
            Time.timeScale = 1f;
            Draw();
        }

        if (pause.IsPaused) return;

        // as orbitas e a rotacao propria avancam com o tempo (beta e alpha)
        foreach (LSystemSymbol s in engine.CurrentWord)
        {
            if (!s.IsOrbital) continue;
            s.angle += s.beta * Time.deltaTime;
            s.spin += s.alpha * Time.deltaTime;
        }

        if (!exploreMode.isExploring)
        {
            if (Input.GetKeyDown(KeyCode.RightArrow)) { engine.StepForward(); Draw(); }
            if (Input.GetKeyDown(KeyCode.LeftArrow)) { engine.StepBack(); Draw(); }
            if (engine.Finished) exploreMode.ShowExploreButton();
            else exploreMode.HideExploreButton();
        }
    }

    //a tartaruga completa esta no SystemBuilder.
    void Draw()
    {
        foreach (GameObject g in spawned) { g.SetActive(false); Destroy(g); }
        spawned.Clear();

        GameObject root = new GameObject("SystemRoot");
        builder.Build(engine.CurrentWord, root.transform);
        spawned.Add(root);
    }

    // Palavra inicial escolhida no botao Loaded Word (null, usa o axioma do ficheiro)
    List<LSystemSymbol> BuildStartWord()
    {
        List<string> tokens; string error;
        if (string.IsNullOrEmpty(SimulationSettings.customWord)) return null;
        if (!SimulationSettings.TryParseWord(SimulationSettings.customWord, out tokens, out error)) return null;

        List<LSystemSymbol> word = new List<LSystemSymbol>();
        foreach (string t in tokens)
        {
            LSystemSymbol s = new LSystemSymbol(t);
            if (s.IsOrbital)
                foreach (Production p in config.productions)
                    foreach (LSystemSymbol b in p.body)
                        if (b.name == s.name && s.beta == 0f) { s.alpha = b.alpha; s.beta = b.beta; }
            word.Add(s);
        }
        return word;
    }

    void OnGUI()
    {
        if (engine == null || pause.IsPaused) return;
        string word = string.Join(" ", engine.CurrentWord);
        GUI.Label(new Rect(10, 10, 1200, 30), "Passo " + engine.currentStep + ": " + word);

        string info;
        info = engine.Finished
            ? "Evolução terminada. [←] recuar  [ESC] pausa"
            : "[←] recuar  [→] avançar [ESC] pausa";
        GUI.Label(new Rect(10, 40, 1200, 30), info);
    }
}