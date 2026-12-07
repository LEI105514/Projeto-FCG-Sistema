using UnityEngine;

//Esta classe trata da transição entre a parte de observar o sistema, enquanto este é gerado, e a parte de explorar
//É importante lembrar que estas duas partes são na mesma cena e que simplesmente fazemos algumas mudanças
//Afeta a UI, a câmara e o jogador (o Alien)
public class ExploreMode : MonoBehaviour
{

    //Tudo variáveis públicas que podem ser alterardas no unity
    //Quando a geração acaba, aparece o botão de explorar
    public GameObject exploreButton;
    //A UI, que basicamente é o botão
    public GameObject simulationUI;
    //A câmara
    public Camera observerCamera;
    //O Alien ou jogador
    public GameObject alien;
    //A posição onde este começa
    public Vector3 alienStartPosition = new Vector3(0, 20, -40);
    // booleana que ajuda na lógica de se estamos na parte de explorar ou não, algo que afeta certos comportamentos
    public bool isExploring = false;   


    //Simplesmente as funções que ativam ou desativam o botão da exploração, este é só suposto aparecer no final da geração
    public void ShowExploreButton()
    {
        exploreButton.SetActive(true);
    }

    public void HideExploreButton()
    {
        exploreButton.SetActive(false);
    }

    //Conjunto de comandos que se ativam quando se passa para a parte de exploração
    public void StartExploring()
    {
        //muda a booleana (estamos agora a explorar)
        isExploring = true;
        //Esconde o exploreButton          
        exploreButton.SetActive(false);
        //desativa a câmara, isto faz com que a do alien passe a ser a câmara principal
        if (simulationUI != null) simulationUI.SetActive(false);
        observerCamera.gameObject.SetActive(false);
        //põe o alien na posição inicial e ativa este objeto
        alien.transform.position = alienStartPosition;
        alien.SetActive(true);
    }
}
