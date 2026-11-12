MOTOR DE DERIVACAO - como usar
================================
1. Copiar a pasta "LSystem" para dentro de Assets/ do projeto.
   (Nao altera nenhum ficheiro existente. Tudo esta no namespace PlanetLSystem.)
2. Teste rapido: criar uma cena nova (ex.: LSystemTest), GameObject vazio,
   adicionar o script LSystemDemo, arrastar rules.txt para "Rules File", Play.
   Na consola aparece a derivacao completa (comparar com a Tabela 3 do enunciado).
3. Para usar no resto do projeto (menu, interpretacao grafica):

   using PlanetLSystem;
   var engine = LSystemEngine.FromText(rulesTextAsset.text);
   engine.Step();                      // avanca um passo (false se terminou)
   engine.Finished;                    // evolucao terminada?
   engine.history[i];                  // List<Symbol> da palavra do passo i
   foreach (Symbol s in engine.history[i]) { s.id, s.args[...] }
   engine.Reset();                     // volta ao axioma

   Na interpretacao grafica: percorrer a palavra com uma Stack para [ e ]
   (ao ver "[" guardar o corpo atual; ao ver "]" recuperar).

4. Alterar a evolucao = editar o .txt (sem tocar no codigo). rules_parametric.txt
   mostra parametros e condicoes: d(x) : x > 1 -> D d(x - 1)

Nota: simbolos devem ser separados por espaco (ex.: "P [ l ] [ l ]").
