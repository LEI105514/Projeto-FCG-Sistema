using System;
using System.Globalization;

namespace PlanetLSystem
{
    /// <summary>
    /// Um símbolo da palavra: identificador + parâmetros numéricos.
    /// Ex.: "n" (sem parâmetros), "d(3)" (id = "d", args = {3}), "[" e "]".
    /// O id é uma string (e não um char) porque há símbolos como d1, d2, d3.
    /// </summary>
    public class Symbol
    {
        public string id;
        public float[] args;

        public Symbol(string id, params float[] args)
        {
            this.id = id;
            this.args = args ?? new float[0];
        }

        public Symbol Clone() { return new Symbol(id, (float[])args.Clone()); }

        /// <summary>Igualdade por valor (usada para detetar o fim da evolução).</summary>
        public bool SameAs(Symbol other)
        {
            if (other == null || id != other.id || args.Length != other.args.Length) return false;
            for (int i = 0; i < args.Length; i++)
                if (Math.Abs(args[i] - other.args[i]) > 1e-5f) return false;
            return true;
        }

        public override string ToString()
        {
            if (args.Length == 0) return id;
            string[] parts = new string[args.Length];
            for (int i = 0; i < args.Length; i++)
                parts[i] = args[i].ToString("0.###", CultureInfo.InvariantCulture);
            return id + "(" + string.Join(",", parts) + ")";
        }
    }

    /// <summary>
    /// Símbolo do lado direito de uma produção. Os parâmetros ficam como texto
    /// (expressões, ex.: "x - 1") e só são avaliados quando a produção é aplicada.
    /// </summary>
    public class SymbolTemplate
    {
        public string id;
        public string[] argExprs;
    }
}
