using UnityEngine;

// Estado da tartaruga: posição t e orientação (h, l, u), sempre locais ao referencial atual.
//   h = para onde esta virada   l = lado esquerdo   u = lado de cima
// Inicialmente: h = z, l = -x, u = y.
public struct Turtle
{
    public Vector3 t;
    public Vector3 h;
    public Vector3 l;
    public Vector3 u;

    public static Turtle Initial()
    {
        Turtle s = new Turtle();
        s.t = Vector3.zero;
        s.h = Vector3.forward;   
        s.l = Vector3.left;   
        s.u = Vector3.up;        
        return s;
    }

    public void Forward(float c) { t += h * c; }

    // y+ (a>0) vira à direita, y- (a<0) vira à esquerda. Roda h e l em torno de u.
    public void Yaw(float a)
    {
        float c = Mathf.Cos(a), s = Mathf.Sin(a);
        Vector3 h2 = h * c - l * s;
        Vector3 l2 = l * c + h * s;
        h = h2; l = l2;
        Fix();
    }

    // x+ (a>0) inclina para baixo, x- (a<0) para cima. Roda h e u em torno de l.
    public void Pitch(float a)
    {
        float c = Mathf.Cos(a), s = Mathf.Sin(a);
        Vector3 h2 = h * c - u * s;
        Vector3 u2 = u * c + h * s;
        h = h2; u = u2;
        Fix();
    }

    // z+ (a>0) rola para a esquerda, z- (a<0) para a direita. Roda l e u em torno de h.
    public void Roll(float a)
    {
        float c = Mathf.Cos(a), s = Mathf.Sin(a);
        Vector3 l2 = l * c - u * s;
        Vector3 u2 = u * c + l * s;
        l = l2; u = u2;
        Fix();
    }

    // serve para corrigir o erro de arredondamento: mantém h, l, u unitarios e perpendiculares.
    void Fix()
    {
        h = h.normalized;
        u = (u - h * Vector3.Dot(u, h)).normalized;
        l = -Vector3.Cross(u, h);
    }

    // Rotação Unity com z = h e y = u (então x = -l). e o referencial novo criado por [_
    public Quaternion Orientation
    {
        get { return Quaternion.LookRotation(h, u); }
    }
}
