using UnityEngine;

public class LSystemSymbol
{
    public string name;
    public float alpha;
    public float beta;

    public LSystemSymbol(string name, float alpha = 0f, float beta = 0f)
    {
        this.name = name;
        this.alpha = alpha;
        this.beta = beta;
    }

    public override string ToString()
    {
        return name;
    }
}
