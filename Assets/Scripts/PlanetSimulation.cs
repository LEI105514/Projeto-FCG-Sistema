using System.Collections.Generic;
using UnityEngine;
using PlanetLSystem;

// Este script liga o motor de derivação ao ecrã:
//  - le as regras do rules.txt
//  - guarda o passo que esta a ser mostrado (view)
//  - desenha a palavra desse passo com esferas
// Teclas: seta direita = avancar, seta esquerda = recuar, R = reiniciar.
// Colocar num GameObject vazio na posicao (0, 0, 0).
public class PlanetSimulation : MonoBehaviour
{
    [SerializeField] private TextAsset rulesFile;
    [SerializeField] private float r = 3f;

    private PlanetLSystem.LSystemEngine engine;
    private int view;

    private void Start()
    {
        // Usa o espaçamento das órbitas escolhido no menu (Phase 1 > Orbit spacing).
        r = GameSettings.radius;
        engine = PlanetLSystem.LSystemEngine.FromText(rulesFile.text);
        view = 0;
        Draw();
    }

     private void Update()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow)) 
            Forward();
        if (Input.GetKeyDown(KeyCode.LeftArrow))
            Back();
        if (Input.GetKeyDown(KeyCode.R))
            Restart();
    }

    private void Forward()
    {
        if (view < engine.LastStep)
            view++;                 // ja tinha sido calculado (depois de recuar)
        else if (engine.Step())
            view++;                 // calcula um passo novo
        Draw();
    }

    private void Back()
    {
        if (view > 0) 
            view--;
        Draw();
    }

    private void Restart()
    {
        engine.Reset();
        view = 0;
        Draw();
    }

    private bool AtEnd
    {
        get { return engine.Finished && view == engine.LastStep; }
    }

    // Apaga tudo o que estava desenhado e desenha a palavra do passo "view".
    private void Draw()
    {
        // Apaga os objetos criados antes (são todos filhos deste GameObject).
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        List<Symbol> word = engine.history[view];
        Stack<GameObject> stack = new Stack<GameObject>();  // pilha para [ e ]
        GameObject currentBody = null;   // último corpo desenhado (planeta ou lua)
        int orbitIndex = 0;              // quantas órbitas já usámos (1, 2, 3...)
        int moonCount = 0;               // luas já criadas para o planeta atual

        foreach (Symbol s in word)
        {
            switch (s.id)
            {
                case "n":   // nuvem
                    CreateSphere(Vector3.zero, r * 4f, new Color(0.6f, 0.6f, 0.7f), "M_Nebula");
                    break;

                case "p":   // proto-estrela
                    CreateSphere(Vector3.zero, 2f, Color.red, "M_ProtoStar");
                    break;

                case "e":   // estrela
                    CreateSphere(Vector3.zero, 3f, Color.yellow, "M_Star");
                    break;

                case "d1":
                case "d2":
                case "d3":
                {
                    int n = int.Parse(s.id.Substring(1));
                    CreateDisk(r * n + 1f);
                    break;
                }

                case "D":   // anel de pequenas esferas
                    orbitIndex++;
                    CreateRing(r * orbitIndex);
                    break;

                case "M":   // planetesimal
                    orbitIndex++;
                    currentBody = CreateSphere(OrbitPosition(orbitIndex), 0.3f, Color.gray, "M_Planetesimal");
                    moonCount = 0;
                    break;

                case "N":   // proto-planeta
                    orbitIndex++;
                    currentBody = CreateSphere(OrbitPosition(orbitIndex), 0.6f, new Color(1f, 0.6f, 0.2f), "M_Protoplanet");
                    moonCount = 0;
                    break;

                case "P":   // planeta
                    orbitIndex++;
                    currentBody = CreateSphere(OrbitPosition(orbitIndex), 1f, Color.cyan, "M_Planet");
                    moonCount = 0;
                    break;

                case "l":   // lua
                    if (currentBody != null)
                    {
                        float angle = moonCount * 2.8f;   // ângulo em radianos
                        Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * 1.5f;
                        currentBody = CreateSphere(currentBody.transform.position + offset, 0.25f, Color.white, "M_Moon");
                        moonCount++;
                    }
                    break;

                case "[":   // guarda o corpo atual na pilha
                    stack.Push(currentBody);
                    break;

                case "]":   // volta ao corpo que estava guardado
                    if (stack.Count > 0) currentBody = stack.Pop();
                    break;
            }
        }
    }

    // Posicao na orbita numero i: distancia r*i da estrela, num angulo diferente
    // para cada orbita
    private Vector3 OrbitPosition(int i)
    {
        float angle = i * 1.2f;
        return new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * (r * i);
    }

    // Cria uma esfera com o material (textura) indicado; a cor só é usada
    // se o material não for encontrado (ver CelestialMaterials).
    private GameObject CreateSphere(Vector3 position, float size, Color color, string materialName)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        obj.transform.SetParent(transform);
        obj.transform.position = position;
        obj.transform.localScale = Vector3.one * size;
        CelestialMaterials.Apply(obj, materialName, color);
        return obj;
    }

    private void CreateRing(float radius)
    {
        int count = 36;
        for (int k = 0; k < count; k++)
        {
            float angle = 2f * Mathf.PI * k / count;
            Vector3 pos = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
            CreateSphere(pos, 0.2f, new Color(0.8f, 0.7f, 0.5f), "M_RockRing");
        }
    }

    private void CreateDisk(float radius)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        obj.transform.SetParent(transform);
        obj.transform.position = new Vector3(0f, -0.2f, 0f);
        obj.transform.localScale = new Vector3(radius * 2f, 0.02f, radius * 2f);
        CelestialMaterials.Apply(obj, "M_GasRing", new Color(0.5f, 0.3f, 0.2f));
    }

    private void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 22;
        style.normal.textColor = Color.white;

        string text = "Passo " + view + ": " + engine.WordToString(view);
        if (AtEnd) text += "\nEvolução terminada.";
        text += "\n[seta dir.] avançar   [seta esq.] recuar   [R] reiniciar";

        GUI.Label(new Rect(10, 10, Screen.width - 20, 150), text, style);
    }
}
