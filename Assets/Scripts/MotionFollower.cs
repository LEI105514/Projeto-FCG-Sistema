using UnityEngine;

// Aplica ao Transform o movimento guardado no simbolo L-System.
//  orbit = true : gira em torno do eixo Y do pai (origem do referencial) -> orbita (beta)
//  spin  = true : roda em torno do proprio eixo u -> rotacao própria (alpha)
public class MotionFollower : MonoBehaviour
{
    public LSystemSymbol symbol;
    public bool orbit;
    public bool spin;
    public Quaternion baseRotation = Quaternion.identity;

    void LateUpdate()
    {
        if (symbol == null) return;
        if (orbit)
            transform.localRotation = Quaternion.AngleAxis(symbol.angle * Mathf.Rad2Deg, Vector3.up);
        if (spin)
            transform.localRotation = baseRotation * Quaternion.AngleAxis(symbol.spin * Mathf.Rad2Deg, Vector3.up);
    }
}
