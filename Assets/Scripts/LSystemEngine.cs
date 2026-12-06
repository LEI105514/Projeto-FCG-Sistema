using System.Collections.Generic;


public class LSystemEngine
{
    public List<List<LSystemSymbol>> history = new List<List<LSystemSymbol>>();
    public int currentStep = 0;

    List<Production> productions;
    System.Random rng;   

    public LSystemEngine(string axiom, List<Production> productions, int seed)
    {
        this.productions = productions;
        rng = new System.Random(seed);
        history.Add(new List<LSystemSymbol> { new LSystemSymbol(axiom) });
    }

    public List<LSystemSymbol> CurrentWord
    {
        get { return history[currentStep]; }
    }

    public void StepForward()
    {
        
        if (currentStep < history.Count - 1)
        {
            currentStep++;
            return;
        }
        history.Add(Derive(CurrentWord));
        currentStep++;
    }

    public void StepBack()
    {
        if (currentStep > 0) currentStep--;
    }

    List<LSystemSymbol> Derive(List<LSystemSymbol> word)
    {
        List<LSystemSymbol> next = new List<LSystemSymbol>();

        foreach (LSystemSymbol s in word)
        {
            
            List<Production> options = productions.FindAll(p => p.head == s.name);

            if (options.Count == 0)
            {
                
                next.Add(new LSystemSymbol(s.name, s.alpha, s.beta));
                continue;
            }

            
            int total = 0;
            foreach (Production p in options) total += p.weight;
            int roll = rng.Next(total);   

            Production chosen = options[0];
            foreach (Production p in options)
            {
                if (roll < p.weight) { chosen = p; break; }
                roll -= p.weight;
            }

            foreach (LSystemSymbol b in chosen.body)
                next.Add(new LSystemSymbol(b.name, b.alpha, b.beta));
        }
        return next;
    }
}
