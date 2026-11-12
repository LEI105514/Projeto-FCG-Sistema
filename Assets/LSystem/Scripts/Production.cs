using System.Collections.Generic;

namespace PlanetLSystem
{
    /// <summary>
    /// Uma produção: predecessor (com nomes de parâmetros), condição opcional e sucessor.
    /// Ex.:  d(x) : x > 1 -> D d(x - 1)
    /// </summary>
    public class Production
    {
        public string predecessor;                 // "d"
        public string[] paramNames = new string[0]; // {"x"}
        public string condition;                   // "x > 1" ou null (sem condição)
        public List<SymbolTemplate> successor = new List<SymbolTemplate>();
        public string source;                      // linha original (para mensagens/debug)

        /// <summary>
        /// Se a produção for aplicável ao símbolo s (mesmo id, mesmo nº de parâmetros
        /// e condição verdadeira), acrescenta o sucessor a 'output' e devolve true.
        /// </summary>
        public bool TryApply(Symbol s, List<Symbol> output)
        {
            if (s.id != predecessor || s.args.Length != paramNames.Length) return false;

            // liga os nomes dos parâmetros aos valores do símbolo (x = 3, ...)
            Dictionary<string, float> vars = new Dictionary<string, float>();
            for (int i = 0; i < paramNames.Length; i++) vars[paramNames[i]] = s.args[i];

            if (!string.IsNullOrEmpty(condition) && ExprParser.Eval(condition, vars) == 0f)
                return false;

            // substitui os parâmetros no sucessor
            foreach (SymbolTemplate t in successor)
            {
                float[] a = new float[t.argExprs.Length];
                for (int i = 0; i < a.Length; i++) a[i] = ExprParser.Eval(t.argExprs[i], vars);
                output.Add(new Symbol(t.id, a));
            }
            return true;
        }
    }
}
