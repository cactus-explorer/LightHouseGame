using System;
using UnityEngine;

/// <summary>
/// Makes objects in the keeper's study clickable menu items, found by name at start
/// (so it works on the imported Bedroom model without editing it). Each one gets a
/// MeshCollider and a MenuInteractable. MainMenu does the hover highlight and the click.
/// </summary>
public class StudyMenuHotspots : MonoBehaviour
{
    [Serializable]
    public class Hotspot
    {
        [Tooltip("Exact object name in the model, e.g. 'Map' or 'Bedframe'.")]
        public string objectName;
        public MenuInteractable.MenuAction action;
        public string hoverText;
        [Tooltip("Hotspots with the same group light up together.")]
        public string group;
    }

    [Header("Marching ants outline")]
    [Tooltip("Lighthouse/MarchingAntsMask material. Leave both empty for no outline.")]
    [SerializeField] private Material antsMask;
    [Tooltip("Lighthouse/MarchingAnts material (colours and dash length are set on it).")]
    [SerializeField] private Material antsOutline;
    [SerializeField] private bool antsWhenIdle = true;

    [Tooltip("Only search under this object (the Bedroom model). Empty = the whole scene.")]
    [SerializeField] private Transform searchRoot;

    [SerializeField] private Hotspot[] hotspots =
    {
        new Hotspot { objectName = "Map",        action = MenuInteractable.MenuAction.Play,      hoverText = "Start Your Shift",          group = "map" },
        new Hotspot { objectName = "Letter",     action = MenuInteractable.MenuAction.HowToPlay, hoverText = "Read the old keeper's letter", group = "letter" },
        new Hotspot { objectName = "Stamp",      action = MenuInteractable.MenuAction.HowToPlay, hoverText = "Read the old keeper's letter", group = "letter" },
        new Hotspot { objectName = "Candle.001", action = MenuInteractable.MenuAction.Quit,      hoverText = "Blow out the candle (quit)", group = "candle" },
        new Hotspot { objectName = "Fireplace",  action = MenuInteractable.MenuAction.Credits,   hoverText = "Sit by the fire (credits)", group = "fireplace" },
        new Hotspot { objectName = "Logs",       action = MenuInteractable.MenuAction.Credits,   hoverText = "Sit by the fire (credits)", group = "fireplace" },
        new Hotspot { objectName = "Bedframe",   action = MenuInteractable.MenuAction.Quit,      hoverText = "Turn in for the night (quit)", group = "bed" },
        new Hotspot { objectName = "Mattress",   action = MenuInteractable.MenuAction.Quit,      hoverText = "Turn in for the night (quit)", group = "bed" },
        new Hotspot { objectName = "Pillow",     action = MenuInteractable.MenuAction.Quit,      hoverText = "Turn in for the night (quit)", group = "bed" },
        new Hotspot { objectName = "Pillow.001", action = MenuInteractable.MenuAction.Quit,      hoverText = "Turn in for the night (quit)", group = "bed" },
    };

    void Awake()
    {
        foreach (var h in hotspots)
        {
            Transform t = Find(h.objectName);
            if (t == null)
            {
                Debug.LogWarning($"StudyMenuHotspots: no object named '{h.objectName}' found.");
                continue;
            }

            if (t.GetComponent<Collider>() == null)
            {
                var filter = t.GetComponent<MeshFilter>();
                var collider = t.gameObject.AddComponent<MeshCollider>();
                if (filter != null) collider.sharedMesh = filter.sharedMesh;
            }

            var item = t.GetComponent<MenuInteractable>();
            if (item == null) item = t.gameObject.AddComponent<MenuInteractable>();
            item.action = h.action;
            item.hoverText = h.hoverText;
            item.group = h.group;

            if (antsMask != null && antsOutline != null && t.GetComponent<MeshFilter>() != null &&
                t.GetComponent<MarchingAntsOutline>() == null)
            {
                var ants = t.gameObject.AddComponent<MarchingAntsOutline>();
                ants.maskMaterial = antsMask;
                ants.antsMaterial = antsOutline;
                ants.showWhenIdle = antsWhenIdle;
            }
        }
    }

    private Transform Find(string name)
    {
        if (searchRoot != null) return FindIn(searchRoot, name);
        foreach (var root in gameObject.scene.GetRootGameObjects())
        {
            Transform t = FindIn(root.transform, name);
            if (t != null) return t;
        }
        return null;
    }

    private static Transform FindIn(Transform parent, string name)
    {
        if (parent.name == name) return parent;
        foreach (Transform child in parent)
        {
            Transform t = FindIn(child, name);
            if (t != null) return t;
        }
        return null;
    }
}
