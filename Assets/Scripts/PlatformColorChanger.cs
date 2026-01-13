using UnityEngine;

public class PlatformColorChanger : MonoBehaviour
{
    // Top surfaces (good)
    public Renderer polySurface1A;
    public Renderer polySurface1B;

    // Bottom surfaces (bad)
    public Renderer polySurface2A;
    public Renderer polySurface2B;

    // Reference your Orange and Red materials here
    public Material orangeMaterial;
    public Material redMaterial;

    void Start()
    {
        AssignColors();
    }

    void AssignColors()
    {
        // Good surfaces → Orange
        polySurface1A.material = orangeMaterial;
        polySurface1B.material = orangeMaterial;

        // Bad surfaces → Red
        polySurface2A.material = redMaterial;
        polySurface2B.material = redMaterial;
    }
}
