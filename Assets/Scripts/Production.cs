using UnityEngine;
using System.Collections.Generic;

//Classe de dados, preenchida pelo ConfigReader ao ler o Ficheiro
//Cada instância representa uma regra do L-System
public class Production
{
    //Peso da Produção, que é usado para a escolha estocástica
    public int weight;
    //Símbolo que vai ser substítuido
    public string head;
    //Lista de símbolos que substituem a 'head'
    public List<LSystemSymbol> body = new List<LSystemSymbol>();    
    
}
