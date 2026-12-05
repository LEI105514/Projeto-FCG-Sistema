using System.Collections.Generic;


public class LSystemEngine
{
    public List<List<LSystemSymbol>> history = new List<List<LSystemSymbol>>();
    public int currentStep = 0;

    List<Production> productions;
    System.Random rng;   

    public LSystemEngine(string axiom, List<Production> productions, int seed, List<LSystemSymbol> startWord = null)
    {
        this.productions = productions;
        rng = new System.Random(seed);
        if (startWord != null && startWord.Count > 0)
            history.Add(startWord);                 // palavra escolhida no menu (Loaded Word)
        else
            history.Add(new List<LSystemSymbol> { new LSystemSymbol(axiom) });
    }

    public List<LSystemSymbol> CurrentWord
    {
        get { return history[currentStep]; }
    }

    public bool AtLastStep { get { return currentStep == history.Count - 1; } }

    // nenhum simbolo da ultima palavra tem producao no ficheiro
    public bool EvolutionEnded { get { return !CanDerive(history[history.Count - 1]); } }

    public bool Finished { get { return AtLastStep && EvolutionEnded; } }

    bool CanDerive(List<LSystemSymbol> word)
    {
        foreach (LSystemSymbol s in word)
            if (productions.Exists(p => p.head == s.name)) return true;
        return false;
    }

    public void StepForward()
    {
        
        if (currentStep < history.Count - 1)
        {
            currentStep++;
            return;
        }
        if (EvolutionEnded) return;   // verifica se é possivel derivar mais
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
                
                LSystemSymbol copy = new LSystemSymbol(s.name, s.alpha, s.beta);
                copy.angle = s.angle;     // mantem a fase
                copy.spin = s.spin;
                next.Add(copy);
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

            bool phaseGiven = false;
            foreach (LSystemSymbol b in chosen.body)
            {
                LSystemSymbol n = new LSystemSymbol(b.name, b.alpha, b.beta);
                // Pc -> Pb -> Pa: o novo objeto herda a fase do anterior
                if (s.IsOrbital && n.IsOrbital && !phaseGiven)
                {
                    n.angle = s.angle;
                    n.spin = s.spin;
                    phaseGiven = true;
                }
                next.Add(n);
            }
        }
        return next;
    }
}
