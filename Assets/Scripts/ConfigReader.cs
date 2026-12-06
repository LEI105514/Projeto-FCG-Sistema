using UnityEngine;
using System.IO;
using System.Globalization;
using System.Collections.Generic;

public class ConfigReader : MonoBehaviour
{
    public float c;      
    public float angle;
    public float massStar, massPlanet, massMoon;
    public float shipMass;
    public float radiusStar, radiusPlanet, radiusMoon;
    public float ringWidthG, ringWidthR;
    public float G;

    public string axiom;
    public List<Production> productions = new List<Production>();

    void Start()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "config.txt");
        string[] lines = File.ReadAllLines(path);

        
        string[] parts = lines[0].Split(' ');
        c = float.Parse(parts[0], CultureInfo.InvariantCulture);
        angle = float.Parse(parts[1], CultureInfo.InvariantCulture);

        string[] m = lines[1].Split(' ');
        massStar = float.Parse(m[0], CultureInfo.InvariantCulture);
        massPlanet = float.Parse(m[1], CultureInfo.InvariantCulture);
        massMoon = float.Parse(m[2], CultureInfo.InvariantCulture);

        shipMass = float.Parse(lines[2], CultureInfo.InvariantCulture);

        string[] r = lines[3].Split(' ');
        radiusStar = float.Parse(r[0], CultureInfo.InvariantCulture);
        radiusPlanet = float.Parse(r[1], CultureInfo.InvariantCulture);
        radiusMoon = float.Parse(r[2], CultureInfo.InvariantCulture);

        string[] w = lines[4].Split(' ');
        ringWidthG = float.Parse(w[0], CultureInfo.InvariantCulture);
        ringWidthR = float.Parse(w[1], CultureInfo.InvariantCulture);

        G = float.Parse(lines[5], CultureInfo.InvariantCulture);

        axiom = lines[6].Trim();
        int count = int.Parse(lines[7].Trim());
        int i = 8;

        for(int p = 0; p < count; p++)
        {
            string[] tokens = lines[i].Trim().Split(' ', System.StringSplitOptions.RemoveEmptyEntries);
            i++;

            Production prod = new Production();
            prod.weight = int.Parse(tokens[0]);
            prod.head = tokens[1];

            for (int t = 3; t < tokens.Length; t++)
            {
                LSystemSymbol s = new LSystemSymbol(tokens[t]);

                if (IsOrbital(tokens[t]))
                {
                    string[] ab = lines[i].Trim().Split(' ', System.StringSplitOptions.RemoveEmptyEntries);
                    i++;
                    s.alpha = float.Parse(ab[0], CultureInfo.InvariantCulture);
                    s.beta = float.Parse(ab[1], CultureInfo.InvariantCulture);
                }

                prod.body.Add(s);
            }

            productions.Add(prod);
        }

        Debug.Log("c = " + c + ", angle = " + angle + ", G = " + G +
          " | Axioma: " + axiom + " | Produções lidas: " + productions.Count);
    }

    bool IsOrbital(string name)
    {
        return name == "Pc" || name == "Pb" || name == "Pa" || name == "La";
    }
}
