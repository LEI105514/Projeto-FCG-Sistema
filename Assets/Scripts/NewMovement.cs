using UnityEngine;

public class NewMovement : MonoBehaviour
{
public float speed = 10f;
    public float boost = 4f;          // multiplicador com Shift
    public float sensitivity = 2f;

    float yaw, pitch;

    void OnEnable()
    {
        // esconde e prende o cursor, como num FPS
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        yaw = transform.eulerAngles.y;
        pitch = transform.eulerAngles.x;
    }

    void Update()
    {
        // rato -> orientação
        yaw += Input.GetAxis("Mouse X") * sensitivity;
        pitch -= Input.GetAxis("Mouse Y") * sensitivity;
        pitch = Mathf.Clamp(pitch, -89f, 89f);
        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);

        // WASD -> movimento na direção para onde olhas
        Vector3 dir = Vector3.zero;
        if (Input.GetKey(KeyCode.W)) dir += transform.forward;
        if (Input.GetKey(KeyCode.S)) dir -= transform.forward;
        if (Input.GetKey(KeyCode.D)) dir += transform.right;
        if (Input.GetKey(KeyCode.A)) dir -= transform.right;
        if (Input.GetKey(KeyCode.E)) dir += Vector3.up;
        if (Input.GetKey(KeyCode.Q)) dir -= Vector3.up;

        float s = speed * (Input.GetKey(KeyCode.LeftShift) ? boost : 1f);
        transform.position += dir.normalized * s * Time.deltaTime;
    }
}
