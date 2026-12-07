using System.Collections.Generic;
using UnityEngine;

// Interpreta uma palavra do L-System com a tartaruga e constrói o grafo de referenciais.
//
// Cada referencial é um GameObject "Frame". Os objetos e os sub-referenciais são filhos
// do Frame onde estão. Assim a hierarquia do Unity É o grafo de sistemas de referência.
//
//   Frame (referencial)
//     Orbit_Pa (pivot que gira em Y: é a órbita)  └─ esfera do planeta em t
//     Ring (anel centrado na origem do referencial)
//     FramePivot (segue a órbita do objeto que precede "[_") └─ Frame (novo)
public class SystemBuilder
{
    class FrameCtx
    {
        public Transform frame;           // referencial onde a tartaruga esta
        public LSystemSymbol lastObject;  // ultimo objeto estelar visto neste referencial
    }

    readonly ConfigReader cfg;
    readonly float c;      
    static Material baseMaterial;

    public SystemBuilder(ConfigReader cfg, float effectiveC)
    {
        this.cfg = cfg;
        this.c = effectiveC;
    }

    public void Build(List<LSystemSymbol> word, Transform root)
    {
        float a = cfg.angle;
        Turtle turtle = Turtle.Initial();
        FrameCtx ctx = new FrameCtx { frame = root, lastObject = null };
        Stack<KeyValuePair<Turtle, FrameCtx>> stack = new Stack<KeyValuePair<Turtle, FrameCtx>>();

        foreach (LSystemSymbol s in word)
        {
            switch (s.name)
            {
                case "ff": turtle.Forward(c); break;
                case "y+": turtle.Yaw(a); break;
                case "y-": turtle.Yaw(-a); break;
                case "x+": turtle.Pitch(a); break;
                case "x-": turtle.Pitch(-a); break;
                case "z+": turtle.Roll(a); break;
                case "z-": turtle.Roll(-a); break;

                case "[_":
                    // guarda estado da tartaruga + referencial atual
                    stack.Push(new KeyValuePair<Turtle, FrameCtx>(turtle, ctx));
                    ctx = OpenFrame(turtle, ctx);
                    turtle = Turtle.Initial();
                    break;

                case "_]":
                    if (stack.Count > 0)
                    {
                        KeyValuePair<Turtle, FrameCtx> saved = stack.Pop();
                        turtle = saved.Key;
                        ctx = saved.Value;
                    }
                    break;

                default:
                    PlaceObject(s, turtle, ctx);
                    break;
            }
        }
    }

    // Cria o novo referencial Fn centrado na tartaruga, com z = h, x = -l, y = u.
    FrameCtx OpenFrame(Turtle turtle, FrameCtx parent)
    {
        GameObject pivot = new GameObject("FramePivot");
        pivot.transform.SetParent(parent.frame, false);

        // acompanha a orbita do objeto estelar que precede "[_"
        if (parent.lastObject != null && parent.lastObject.IsOrbital)
        {
            MotionFollower f = pivot.AddComponent<MotionFollower>();
            f.symbol = parent.lastObject;
            f.orbit = true;
        }

        GameObject frame = new GameObject("Frame");
        frame.transform.SetParent(pivot.transform, false);
        frame.transform.localPosition = turtle.t;
        frame.transform.localRotation = turtle.Orientation;

        return new FrameCtx { frame = frame.transform, lastObject = null };
    }

    void PlaceObject(LSystemSymbol s, Turtle turtle, FrameCtx ctx)
    {
        switch (s.name)
        {
            case "Nv": Sphere(s, turtle, ctx, cfg.radiusStar * 3f, 0f, Color.gray); break;
            case "Eb": Sphere(s, turtle, ctx, cfg.radiusStar, cfg.massStar, new Color(1f, 0.5f, 0f)); break;
            case "Ea": Sphere(s, turtle, ctx, cfg.radiusStar, cfg.massStar, Color.yellow); break;
            case "Pc": Sphere(s, turtle, ctx, cfg.radiusPlanet, cfg.massPlanet, Color.gray); break;
            case "Pb": Sphere(s, turtle, ctx, cfg.radiusPlanet, cfg.massPlanet, new Color(0.6f, 0.4f, 0.2f)); break;
            case "Pa": Sphere(s, turtle, ctx, cfg.radiusPlanet, cfg.massPlanet, Color.cyan); break;
            case "La": Sphere(s, turtle, ctx, cfg.radiusMoon, cfg.massMoon, Color.white); break;
            case "G1": Ring(turtle, ctx, cfg.ringWidthG, new Color(0.8f, 0.7f, 0.5f)); ctx.lastObject = s; break;
            case "R1": Ring(turtle, ctx, cfg.ringWidthR, new Color(0.6f, 0.6f, 0.65f)); ctx.lastObject = s; break;
        }
    }

    void Sphere(LSystemSymbol s, Turtle turtle, FrameCtx ctx, float radius, float mass, Color color)
    {
        Transform parent = ctx.frame;

        // objetos com orbita: pivot na origem do referencial que gira em torno de Y
        if (s.IsOrbital)
        {
            GameObject pivot = new GameObject("Orbit_" + s.name);
            pivot.transform.SetParent(ctx.frame, false);
            MotionFollower orbit = pivot.AddComponent<MotionFollower>();
            orbit.symbol = s;
            orbit.orbit = true;
            parent = pivot.transform;
        }

        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Object.Destroy(body.GetComponent<Collider>());
        body.name = s.name;
        body.transform.SetParent(parent, false);
        body.transform.localPosition = turtle.t;
        body.transform.localRotation = turtle.Orientation;
        body.transform.localScale = Vector3.one * radius * 2f;
        CelestialMaterials.Apply(body, MaterialFor(s.name), color);

        if (s.IsOrbital)
        {
            MotionFollower spin = body.AddComponent<MotionFollower>();
            spin.symbol = s;
            spin.spin = true;
            spin.baseRotation = turtle.Orientation;
        }

        ctx.lastObject = s;
    }

    // Anel com raio interior |t| e exterior |t| + largura, no plano definido por h e l.
    void Ring(Turtle turtle, FrameCtx ctx, float width, Color color)
    {
        float inner = turtle.t.magnitude;

        GameObject go = new GameObject("Ring");
        go.transform.SetParent(ctx.frame, false);
        go.transform.localPosition = Vector3.zero;      
        go.transform.localRotation = turtle.Orientation;     
        go.AddComponent<MeshFilter>().mesh = RingMesh(inner, inner + width, 96);
        Material ringMat = CelestialMaterials.Get(width == cfg.ringWidthG ? "M_GasRing" : "M_RockRing");
        go.AddComponent<MeshRenderer>().sharedMaterial = ringMat != null ? ringMat : NewMaterial(color);
    }
    
    static string MaterialFor(string symbol)
    {
        switch (symbol)
        {
            case "Nv": return "M_Nebula";
            case "Eb": return "M_ProtoStar";
            case "Ea": return "M_Star";
            case "Pc": return "M_Planetesimal";
            case "Pb": return "M_Protoplanet";
            case "Pa": return "M_Planet";
            case "La": return "M_Moon";
            default:   return "";
        }   
    }

    static Mesh RingMesh(float ri, float ro, int seg)
    {
        int n = seg * 2;
        Vector3[] v = new Vector3[n * 2];
        Vector3[] nm = new Vector3[n * 2];
        for (int i = 0; i < seg; i++)
        {
            float ang = 2f * Mathf.PI * i / seg;
            Vector3 d = new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang));
            v[2 * i] = d * ri; v[2 * i + 1] = d * ro;                 // face de cima
            v[n + 2 * i] = d * ri; v[n + 2 * i + 1] = d * ro;         // face de baixo
            nm[2 * i] = nm[2 * i + 1] = Vector3.up;
            nm[n + 2 * i] = nm[n + 2 * i + 1] = Vector3.down;
        }

        int[] tri = new int[seg * 12];
        int k = 0;
        for (int i = 0; i < seg; i++)
        {
            int i0 = 2 * i, i1 = 2 * i + 1;
            int i2 = 2 * ((i + 1) % seg), i3 = i2 + 1;
            tri[k++] = i0; tri[k++] = i2; tri[k++] = i1;
            tri[k++] = i1; tri[k++] = i2; tri[k++] = i3;
            tri[k++] = n + i0; tri[k++] = n + i1; tri[k++] = n + i2;
            tri[k++] = n + i1; tri[k++] = n + i3; tri[k++] = n + i2;
        }

        Mesh m = new Mesh();
        m.vertices = v;
        m.normals = nm;
        m.triangles = tri;
        return m;
    }

    static Material NewMaterial(Color color)
    {
        if (baseMaterial == null)
        {
            GameObject tmp = GameObject.CreatePrimitive(PrimitiveType.Quad);
            baseMaterial = tmp.GetComponent<Renderer>().sharedMaterial;
            Object.Destroy(tmp);
        }
        Material m = new Material(baseMaterial);
        m.color = color;
        return m;
    }
}
