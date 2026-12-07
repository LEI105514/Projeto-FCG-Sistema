using UnityEngine;

public class LSystemSymbol
{
    public string name;
    public float alpha;
    public float beta;
    public float angle;   // angulo orbital atual (fase)
    public float spin;    // angulo de rotação propria atual

    public LSystemSymbol(string name, float alpha = 0f, float beta = 0f)
    {
        this.name = name;
        this.alpha = alpha;
        this.beta = beta;
    }

    // Pc, Pb, Pa e La sao os que tem orbita
    public bool IsOrbital
    {
        get { return name == "Pc" || name == "Pb" || name == "Pa" || name == "La"; }
    }

    public override string ToString()
    {
        return name;
    }
}
