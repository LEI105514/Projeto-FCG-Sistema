using UnityEngine;


public class OrbitCamera : MonoBehaviour
{
    public Vector3 focus = Vector3.zero;   // ponto para onde a câmera olha
    public float rotateSpeed = 4f;         // graus por unidade de movimento do rato
    public float panSpeed = 0.05f;         // proporcional à distância
    public float zoomSpeed = 0.12f;        // fração da distância por clique da roda
    public float minDistance = 2f;
    public float maxDistance = 500f;

    private float yaw, pitch, distance;    // estado atual da câmera
    private Vector3 startFocus;            // vista inicial
    private float startYaw, startPitch, startDistance;

    private void Start()
    {
        // Calcula a vista a partir da posição atual da câmera na cena
        Vector3 offset = transform.position - focus;
        distance = offset.magnitude;
        if (distance < 0.01f)
        {
            distance = 30f;
            offset = new Vector3(0f, 0.6f, -1f).normalized * distance;
        }

        Vector3 angles = Quaternion.LookRotation(-offset).eulerAngles;
        pitch = angles.x > 180f ? angles.x - 360f : angles.x;
        yaw = angles.y;

        startFocus = focus; startYaw = yaw; startPitch = pitch; startDistance = distance;
        ApplyTransform();
    }

    
    private void LateUpdate()
    {
        float mx = Input.GetAxis("Mouse X");
        float my = Input.GetAxis("Mouse Y");

        // Rodar (botão direito)
        if (Input.GetMouseButton(1))
        {
            yaw += mx * rotateSpeed;
            pitch -= my * rotateSpeed;
            pitch = Mathf.Clamp(pitch, -89f, 89f);
        }

        // Deslocar (botão do meio)
        if (Input.GetMouseButton(2))
            focus -= (transform.right * mx + transform.up * my) * panSpeed * distance * 0.1f;

        // Zoom (roda do rato)
        float scroll = Input.mouseScrollDelta.y;
        if (scroll != 0f)
            distance = Mathf.Clamp(distance * (1f - scroll * zoomSpeed), minDistance, maxDistance);

        // Repôr a vista inicial (F)
        if (Input.GetKeyDown(KeyCode.F))
        {
            focus = startFocus; yaw = startYaw; pitch = startPitch; distance = startDistance;
        }

        ApplyTransform();
    }

    private void ApplyTransform()
    {
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        transform.position = focus - rotation * Vector3.forward * distance;
        transform.rotation = rotation;
    }

    public static void AttachToMainCamera()
    {
        Camera cam = Camera.main;
        if (cam != null && cam.GetComponent<OrbitCamera>() == null)
            cam.gameObject.AddComponent<OrbitCamera>();
    }
}
