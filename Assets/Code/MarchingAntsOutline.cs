using UnityEngine;

/// <summary>
/// Draws an animated dashed "marching ants" border around this object's mesh.
/// Adds two hidden child renderers that reuse the same mesh: one marks the object's shape
/// (MarchingAntsMask material), one draws the rim around it (MarchingAnts material).
/// MenuInteractable calls SetHovered so the ants get bolder and faster on hover.
/// </summary>
[RequireComponent(typeof(MeshFilter))]
public class MarchingAntsOutline : MonoBehaviour
{
    public Material maskMaterial;
    public Material antsMaterial;

    [Header("Idle")]
    public bool showWhenIdle = true;
    public float idleWidth = 2.5f;
    public float idleSpeed = 1f;
    [Range(0f, 1f)] public float idleOpacity = 0.55f;

    [Header("Hovered")]
    public float hoverWidth = 4f;
    public float hoverSpeed = 3f;
    [Range(0f, 1f)] public float hoverOpacity = 1f;

    private Renderer antsRenderer;
    private MaterialPropertyBlock block;
    private bool hovered;

    private static readonly int WidthId = Shader.PropertyToID("_Width");
    private static readonly int SpeedId = Shader.PropertyToID("_Speed");
    private static readonly int AlphaId = Shader.PropertyToID("_Alpha");
    private static readonly int CenterId = Shader.PropertyToID("_Center");

    void Start()
    {
        var filter = GetComponent<MeshFilter>();
        if (filter.sharedMesh == null || maskMaterial == null || antsMaterial == null)
        {
            Debug.LogWarning($"MarchingAntsOutline on {name}: missing mesh or materials.");
            enabled = false;
            return;
        }

        Mesh mesh = filter.sharedMesh;
        CreateLayer("AntsMask", mesh, maskMaterial);
        antsRenderer = CreateLayer("Ants", mesh, antsMaterial);

        block = new MaterialPropertyBlock();
        block.SetVector(CenterId, mesh.bounds.center);
        Apply();
    }

    public void SetHovered(bool value)
    {
        hovered = value;
        Apply();
    }

    private void Apply()
    {
        if (antsRenderer == null) return;
        bool show = hovered || showWhenIdle;
        antsRenderer.enabled = show;
        block.SetFloat(WidthId, hovered ? hoverWidth : idleWidth);
        block.SetFloat(SpeedId, hovered ? hoverSpeed : idleSpeed);
        block.SetFloat(AlphaId, hovered ? hoverOpacity : idleOpacity);
        antsRenderer.SetPropertyBlock(block);
    }

    /// <summary>A child that draws this mesh again with one material on every submesh.</summary>
    private Renderer CreateLayer(string layerName, Mesh mesh, Material material)
    {
        var obj = new GameObject(layerName);
        obj.transform.SetParent(transform, false); // same position, rotation and scale as the object
        obj.AddComponent<MeshFilter>().sharedMesh = mesh;
        var rend = obj.AddComponent<MeshRenderer>();
        var mats = new Material[Mathf.Max(1, mesh.subMeshCount)];
        for (int i = 0; i < mats.Length; i++) mats[i] = material;
        rend.sharedMaterials = mats;
        rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        rend.receiveShadows = false;
        rend.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
        rend.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
        return rend;
    }
}
