using UnityEngine;
using System.Collections.Generic;

public class SimulationManager : MonoBehaviour
{
    public ConfigReader config;   
    public int seed = 1;

    LSystemEngine engine;
    List<GameObject> spawned = new List<GameObject>();

    void Update()
    {
        
        if (engine == null)
        {
            engine = new LSystemEngine(config.axiom, config.productions, seed);
            Draw();
        }

        if (Input.GetKeyDown(KeyCode.RightArrow)) { engine.StepForward(); Draw(); }
        if (Input.GetKeyDown(KeyCode.LeftArrow))  { engine.StepBack();    Draw(); }
    }

    void Draw()
    {
        foreach (GameObject g in spawned) Destroy(g);
        spawned.Clear();

        Vector3 local = Vector3.zero;    
        Vector3 origin = Vector3.zero;   
        Stack<(Vector3, Vector3)> stack = new Stack<(Vector3, Vector3)>();

        foreach (LSystemSymbol s in engine.CurrentWord)
        {
            switch (s.name)
            {
                case "ff": local += Vector3.forward * config.c; break;
                case "[_":
                    stack.Push((local, origin));
                    origin += local;       
                    local = Vector3.zero;
                    break;
                case "_]":
                    (local, origin) = stack.Pop();
                    break;
                case "Nv": Spawn(origin + local, 3f, Color.gray); break;
                case "Eb": Spawn(origin + local, config.radiusStar, new Color(1f, 0.5f, 0f)); break;
                case "Ea": Spawn(origin + local, config.radiusStar, Color.yellow); break;
                case "Pc": Spawn(origin + local, config.radiusPlanet, Color.gray); break;
                case "Pb": Spawn(origin + local, config.radiusPlanet, new Color(0.6f, 0.4f, 0.2f)); break;
                case "Pa": Spawn(origin + local, config.radiusPlanet, Color.cyan); break;
                case "La": Spawn(origin + local, config.radiusMoon, Color.white); break;
            }
        }
    }

    void Spawn(Vector3 pos, float radius, Color color)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.transform.position = pos;
        go.transform.localScale = Vector3.one * radius * 2f; 
        go.GetComponent<Renderer>().material.color = color;
        spawned.Add(go);
    }

    
    void OnGUI()
    {
        if (engine == null) return;
        string word = string.Join(" ", engine.CurrentWord);
        GUI.Label(new Rect(10, 10, 1200, 30), "Passo " + engine.currentStep + ": " + word);
    }
}
