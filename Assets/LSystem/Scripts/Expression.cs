using System;
using System.Collections.Generic;
using System.Globalization;

namespace PlanetLSystem
{
    /// <summary>
    /// Avaliador de expressões aritméticas/lógicas simples, usado para condições
    /// e parâmetros das produções. Descida recursiva:
    ///   and  := cmp ('&amp;&amp;' cmp)*
    ///   cmp  := add [('&lt;'|'&gt;'|'&lt;='|'&gt;='|'=='|'!=') add]
    ///   add  := mul (('+'|'-') mul)*
    ///   mul  := unary (('*'|'/') unary)*
    ///   unary:= '-' unary | primary
    ///   primary := número | variável | '(' and ')'
    /// Valores lógicos: verdadeiro = 1, falso = 0.
    /// </summary>
    public class ExprParser
    {
        private string s;
        private int pos;
        private Dictionary<string, float> vars;

        public static float Eval(string text, Dictionary<string, float> vars)
        {
            ExprParser p = new ExprParser { s = text, pos = 0, vars = vars };
            float v = p.ParseAnd();
            p.SkipWs();
            if (p.pos < p.s.Length)
                throw new FormatException("Expressão inválida perto de '" + p.s.Substring(p.pos) + "' em: " + text);
            return v;
        }

        private void SkipWs() { while (pos < s.Length && char.IsWhiteSpace(s[pos])) pos++; }

        // Se o texto na posição atual começa por 'op', consome-o e devolve true.
        private bool Accept(string op)
        {
            SkipWs();
            if (string.CompareOrdinal(s, pos, op, 0, op.Length) == 0) { pos += op.Length; return true; }
            return false;
        }

        private float ParseAnd()
        {
            float v = ParseCmp();
            while (Accept("&&"))
            {
                float r = ParseCmp();
                v = (v != 0f && r != 0f) ? 1f : 0f;
            }
            return v;
        }

        private float ParseCmp()
        {
            float a = ParseAdd();
            // a ordem importa: "<=" antes de "<"
            if (Accept("<=")) return a <= ParseAdd() ? 1f : 0f;
            if (Accept(">=")) return a >= ParseAdd() ? 1f : 0f;
            if (Accept("==")) return Math.Abs(a - ParseAdd()) < 1e-5f ? 1f : 0f;
            if (Accept("!=")) return Math.Abs(a - ParseAdd()) >= 1e-5f ? 1f : 0f;
            if (Accept("<")) return a < ParseAdd() ? 1f : 0f;
            if (Accept(">")) return a > ParseAdd() ? 1f : 0f;
            return a;
        }

        private float ParseAdd()
        {
            float v = ParseMul();
            while (true)
            {
                if (Accept("+")) v += ParseMul();
                else if (Accept("-")) v -= ParseMul();
                else return v;
            }
        }

        private float ParseMul()
        {
            float v = ParseUnary();
            while (true)
            {
                if (Accept("*")) v *= ParseUnary();
                else if (Accept("/")) v /= ParseUnary();
                else return v;
            }
        }

        private float ParseUnary()
        {
            if (Accept("-")) return -ParseUnary();
            return ParsePrimary();
        }

        private float ParsePrimary()
        {
            SkipWs();
            if (pos >= s.Length) throw new FormatException("Expressão incompleta: " + s);

            if (Accept("("))
            {
                float v = ParseAnd();
                if (!Accept(")")) throw new FormatException("Falta ')' em: " + s);
                return v;
            }

            char c = s[pos];
            if (char.IsDigit(c) || c == '.')
            {
                int start = pos;
                while (pos < s.Length && (char.IsDigit(s[pos]) || s[pos] == '.')) pos++;
                return float.Parse(s.Substring(start, pos - start), CultureInfo.InvariantCulture);
            }

            if (char.IsLetter(c) || c == '_')
            {
                int start = pos;
                while (pos < s.Length && (char.IsLetterOrDigit(s[pos]) || s[pos] == '_')) pos++;
                string name = s.Substring(start, pos - start);
                float val;
                if (vars != null && vars.TryGetValue(name, out val)) return val;
                throw new FormatException("Variável desconhecida '" + name + "' em: " + s);
            }

            throw new FormatException("Carácter inesperado '" + c + "' em: " + s);
        }
    }
}
