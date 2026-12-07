using UnityEngine;

//Classe responsável pelo movimento do Alien
//O tipo de movimento é inspirado pelo 'noclip' de alguns jogos da Source engine
//A ideia é que a direção é controlada pelo rato, onde a direção para onde se olha, a câmara segue
//O wasd serve então para controlar o Alien, onde 'w' é frente, 'a' é esquerda, 's' é trás, 'd' é direita
//O 'q' desce, o 'e' sobe
//Além disso, incluímos o 'shift' como forma de acelerar
public class FlyController : MonoBehaviour
{
    //Variáveis públicas, ou seja podem ser alteradas diretamente no unity
    //Velocidade da nave em si
    public float speed = 10f;
    //Velocidade extra que o 'shift' dá
    public float boost = 4f;
    //Sensibilidade do rato
    public float sensitivity = 2f;

    //Este representa o menu do 'esc' onde é preciso desativar o movimento
    PauseMenu pauseMenu;
    //Ângulos da orientação, yaw -> ângulo horizontal, pitch -> ângulo vertical
    float yaw, pitch;

    void Start()
    {
        //Encontra o menu do 'esc', que é o único, logo no início
        pauseMenu = FindFirstObjectByType<PauseMenu>();
    }

    void OnEnable()
    {
        //Ativa quando o Alien é ativo, ou seja, quando se passa para a exploração

        //o rato no ecrã fica bloqueado, ou seja, mexer o rato não o mexe no ecrã
        Cursor.lockState = CursorLockMode.Locked;
        //o rato fica invisível
        Cursor.visible = false;

        //para a câmara não saltar
        yaw = transform.eulerAngles.y;
        pitch = transform.eulerAngles.x;
    }

    void Update()
    {
        if (!gameObject.activeInHierarchy) return;
        // pausa aberta: solta o rato e não mexe a câmara
        if (pauseMenu != null && pauseMenu.IsPaused)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }

        // pausa fechou: prende o rato outra vez
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        //A câmara
        yaw += Input.GetAxis("Mouse X") * sensitivity;
        pitch -= Input.GetAxis("Mouse Y") * sensitivity;
        pitch = Mathf.Clamp(pitch, -89f, 89f);
        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);

        //As diferentes direções
        Vector3 dir = Vector3.zero;
        if (Input.GetKey(KeyCode.W)) dir += transform.forward;
        if (Input.GetKey(KeyCode.S)) dir -= transform.forward;
        if (Input.GetKey(KeyCode.D)) dir += transform.right;
        if (Input.GetKey(KeyCode.A)) dir -= transform.right;
        if (Input.GetKey(KeyCode.E)) dir += Vector3.up;
        if (Input.GetKey(KeyCode.Q)) dir -= Vector3.up;

        //O boost
        float s = speed * (Input.GetKey(KeyCode.LeftShift) ? boost : 1f);
        transform.position += dir.normalized * s * Time.deltaTime;
    }

    //Quando o Alien é desativo (ou seja reiniciarmos a simulação ou irmos para o Menu Inicial), o rato volta e já não está locked
    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
