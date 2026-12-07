using System.Collections.Generic;

// Valores escolhidos no menu inicial e lidos na cena Simulation.
public static class SimulationSettings
{
    public static float orbitScale = 1f;      // botao Radius: multiplica o "c" do ficheiro
    public static string customWord = "";     // botao Loaded Word: palavra inicial (vazio = axioma)

    static readonly HashSet<string> valid = new HashSet<string>
    {
        "Nv","Eb","Ea","G1","Pc","Pb","Pa","R1","La",
        "ff","y+","y-","x+","x-","z+","z-","[_","_]"
    };

    public static bool TryParseWord(string text, out List<string> tokens, out string error)
    {
        tokens = new List<string>();
        error = "";
        string[] parts = text.Split(new char[] { ' ', '\t', '\n', '\r' }, System.StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) { error = "A palavra está vazia."; return false; }

        int depth = 0;
        foreach (string p in parts)
        {
            if (!valid.Contains(p)) { error = "Símbolo desconhecido: " + p; return false; }
            if (p == "[_") depth++;
            if (p == "_]") depth--;
            if (depth < 0) { error = "\"_]\" sem \"[_\" correspondente."; return false; }
            tokens.Add(p);
        }
        if (depth != 0) { error = "Falta fechar \"[_\" com \"_]\"."; return false; }
        return true;
    }
}
