using System;
using System.Collections.Generic;
using System.Text;

namespace PlanetLSystem
{
    // Símbolo "cru" lido do texto: id + parâmetros ainda como strings.
    internal struct RawSymbol
    {
        public string id;
        public string[] args;
    }

    /// <summary>
    /// Motor de derivação (independente do Unity). Guarda o histórico das palavras
    /// e deteta o fim da evolução.
    /// Uso:
    ///   var engine = LSystemEngine.FromText(textoDasRegras);
    ///   while (engine.Step()) { ... }          // ou um passo de cada vez
    ///   engine.history[i]                      // List&lt;Symbol&gt; da palavra do passo i
    /// </summary>
    public class LSystemEngine
    {
        public List<Production> productions = new List<Production>();
        public List<Symbol> axiom = new List<Symbol>();

        /// <summary>history[i] = palavra do passo i (history[0] = axioma).</summary>
        public List<List<Symbol>> history = new List<List<Symbol>>();

        /// <summary>true quando um passo de derivação já não altera a palavra.</summary>
        public bool Finished { get; private set; }

        public int LastStep { get { return history.Count - 1; } }

        // ---------------------------------------------------------------- derivação

        /// <summary>
        /// Um passo de derivação: aplica em paralelo a primeira produção aplicável a cada
        /// símbolo (sem produção aplicável o símbolo é copiado). Devolve false se a
        /// evolução terminou (a palavra nova seria igual à anterior).
        /// </summary>
        public bool Step()
        {
            if (Finished) return false;
            List<Symbol> current = history[history.Count - 1];
            List<Symbol> next = new List<Symbol>();

            foreach (Symbol s in current)
            {
                bool applied = false;
                foreach (Production p in productions)
                {
                    if (p.TryApply(s, next)) { applied = true; break; }
                }
                if (!applied) next.Add(s.Clone());   // produção identidade
            }

            if (WordsEqual(current, next))
            {
                Finished = true;
                return false;
            }
            history.Add(next);
            return true;
        }

        /// <summary>Volta ao passo 0 (axioma), mantendo as regras.</summary>
        public void Reset()
        {
            history.Clear();
            List<Symbol> w = new List<Symbol>();
            foreach (Symbol s in axiom) w.Add(s.Clone());
            history.Add(w);
            Finished = false;
        }

        public string WordToString(int step)
        {
            StringBuilder sb = new StringBuilder();
            foreach (Symbol s in history[step])
            {
                if (sb.Length > 0) sb.Append(' ');
                sb.Append(s.ToString());
            }
            return sb.ToString();
        }

        public static bool WordsEqual(List<Symbol> a, List<Symbol> b)
        {
            if (a.Count != b.Count) return false;
            for (int i = 0; i < a.Count; i++)
                if (!a[i].SameAs(b[i])) return false;
            return true;
        }

        // ---------------------------------------------------------------- leitura das regras

        /// <summary>
        /// Lê regras de texto (ver rules.txt). Lança FormatException com o nº da linha se
        /// houver erro de sintaxe.
        /// </summary>
        public static LSystemEngine FromText(string text)
        {
            LSystemEngine engine = new LSystemEngine();
            string[] lines = text.Split('\n');

            for (int n = 0; n < lines.Length; n++)
            {
                string line = lines[n];
                int hash = line.IndexOf('#');
                if (hash >= 0) line = line.Substring(0, hash);   // remove comentários
                line = line.Trim();
                if (line.Length == 0) continue;

                try
                {
                    if (line.StartsWith("axiom"))
                    {
                        int eq = line.IndexOf('=');
                        if (eq < 0) throw new FormatException("Falta '=' no axioma");
                        engine.axiom = ParseWord(line.Substring(eq + 1));
                    }
                    else
                    {
                        engine.productions.Add(ParseProduction(line));
                    }
                }
                catch (FormatException e)
                {
                    throw new FormatException("Regras, linha " + (n + 1) + ": " + e.Message);
                }
            }

            if (engine.axiom.Count == 0) throw new FormatException("Regras: falta a linha 'axiom = ...'");
            engine.Reset();
            return engine;
        }

        // "d(x) : x > 1 -> D d(x - 1)"  ->  Production
        private static Production ParseProduction(string line)
        {
            int arrow = line.IndexOf("->", StringComparison.Ordinal);
            if (arrow < 0) throw new FormatException("Falta '->' em: " + line);

            string left = line.Substring(0, arrow);
            string right = line.Substring(arrow + 2);

            string cond = null;
            int colon = left.IndexOf(':');
            if (colon >= 0)
            {
                cond = left.Substring(colon + 1).Trim();
                left = left.Substring(0, colon);
            }

            List<RawSymbol> pred = Tokenize(left);
            if (pred.Count != 1) throw new FormatException("O predecessor tem de ter exatamente 1 símbolo: " + line);

            Production p = new Production();
            p.source = line;
            p.predecessor = pred[0].id;
            p.paramNames = pred[0].args;
            p.condition = string.IsNullOrEmpty(cond) ? null : cond;

            foreach (RawSymbol r in Tokenize(right))
                p.successor.Add(new SymbolTemplate { id = r.id, argExprs = r.args });
            return p;
        }

        // Palavra com parâmetros numéricos (axioma): "n" ou "d(3) e"
        private static List<Symbol> ParseWord(string text)
        {
            List<Symbol> word = new List<Symbol>();
            foreach (RawSymbol r in Tokenize(text))
            {
                float[] a = new float[r.args.Length];
                for (int i = 0; i < a.Length; i++) a[i] = ExprParser.Eval(r.args[i], null);
                word.Add(new Symbol(r.id, a));
            }
            return word;
        }

        // Divide o texto em símbolos: [ e ] isolados; identificador (letras/dígitos/_)
        // seguido opcionalmente de "(arg, arg, ...)".
        private static List<RawSymbol> Tokenize(string text)
        {
            List<RawSymbol> list = new List<RawSymbol>();
            int i = 0;
            while (i < text.Length)
            {
                char c = text[i];
                if (char.IsWhiteSpace(c)) { i++; continue; }

                if (c == '[' || c == ']')
                {
                    list.Add(new RawSymbol { id = c.ToString(), args = new string[0] });
                    i++;
                    continue;
                }

                if (char.IsLetterOrDigit(c) || c == '_')
                {
                    int start = i;
                    while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] == '_')) i++;
                    string id = text.Substring(start, i - start);

                    string[] args = new string[0];
                    if (i < text.Length && text[i] == '(')
                    {
                        int open = i;
                        int depth = 0;
                        for (; i < text.Length; i++)
                        {
                            if (text[i] == '(') depth++;
                            else if (text[i] == ')') { depth--; if (depth == 0) break; }
                        }
                        if (depth != 0) throw new FormatException("Parêntese não fechado em: " + text);
                        args = SplitArgs(text.Substring(open + 1, i - open - 1));
                        i++;   // salta o ')'
                    }
                    list.Add(new RawSymbol { id = id, args = args });
                    continue;
                }

                throw new FormatException("Carácter inesperado '" + c + "' em: " + text);
            }
            return list;
        }

        // "x - 1, f(a,b)" -> {"x - 1", "f(a,b)"} (só divide nas vírgulas de nível 0)
        private static string[] SplitArgs(string inner)
        {
            List<string> parts = new List<string>();
            int depth = 0, start = 0;
            for (int i = 0; i < inner.Length; i++)
            {
                if (inner[i] == '(') depth++;
                else if (inner[i] == ')') depth--;
                else if (inner[i] == ',' && depth == 0)
                {
                    parts.Add(inner.Substring(start, i - start).Trim());
                    start = i + 1;
                }
            }
            parts.Add(inner.Substring(start).Trim());
            if (parts.Count == 1 && parts[0].Length == 0) return new string[0];
            return parts.ToArray();
        }
    }
}
