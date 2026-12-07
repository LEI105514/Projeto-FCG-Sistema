using System.Collections.Generic;
using UnityEngine;

public static class CelestialMaterials
{
    private const string Folder = "CelestialMaterials/";

    // Guarda os materiais carregados
    private static readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();

    // Devolve o material com este nome
    public static Material Get(string name)
    {
        if (!cache.TryGetValue(name, out Material material))
        {
            material = Resources.Load<Material>(Folder + name);
            cache[name] = material;
        }
        return material;
    }

    // Aplica o material ao objeto e se não existir, usa a cor de reserva
    public static void Apply(GameObject obj, string materialName, Color fallbackColor)
    {
        Renderer renderer = obj.GetComponent<Renderer>();
        Material material = Get(materialName);

        if (material != null)
            renderer.sharedMaterial = material;
        else
            renderer.material.color = fallbackColor;
    }
}
