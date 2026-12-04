using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MonumentSystemBootstrap : MonoBehaviour
{
        [Header("Monument 3D Models")]
    public GameObject tajMahalModel;
    public GameObject indiaGateModel;
    public GameObject gatewayOfIndiaModel;
    public GameObject charminarModel;
    public GameObject qutubMinarModel;

    [Header("Model Rotation (degrees)")]
    public Vector3 tajMahalRotation = Vector3.zero;
    public Vector3 indiaGateRotation = new Vector3(0f, 90f, 0f);
    public Vector3 gatewayOfIndiaRotation = Vector3.zero;
    public Vector3 charminarRotation = Vector3.zero;
    public Vector3 qutubMinarRotation = Vector3.zero;

    [Header("Target Model Height (Unity units)")]
    public float tajMahalHeight = 8f;
    public float indiaGateHeight = 9f;
    public float gatewayOfIndiaHeight = 8f;
    public float charminarHeight = 9f;
    public float qutubMinarHeight = 16f;

    private GameObject GetMonumentModel(MonumentData d)
{
    switch (d.id)
    {
        case "taj":
            return tajMahalModel;

        case "india-gate":
            return indiaGateModel;

        case "gateway-india":
            return gatewayOfIndiaModel;

        case "charminar":
            return charminarModel;

        case "qutub":
            return qutubMinarModel;

        default:
            return null;
    }
}
    private Vector3 GetMonumentRotation(MonumentData d)
    {
        switch (d.id)
        {
            case "taj": return tajMahalRotation;
            case "india-gate": return indiaGateRotation;
            case "gateway-india": return gatewayOfIndiaRotation;
            case "charminar": return charminarRotation;
            case "qutub": return qutubMinarRotation;
            default: return Vector3.zero;
        }
    }

    private float GetMonumentTargetHeight(MonumentData d)
    {
        switch (d.id)
        {
            case "taj": return tajMahalHeight;
            case "india-gate": return indiaGateHeight;
            case "gateway-india": return gatewayOfIndiaHeight;
            case "charminar": return charminarHeight;
            case "qutub": return qutubMinarHeight;
            default: return 8f;
        }
    }

    private bool TryGetModelBounds(GameObject model, out Bounds bounds)
    {
        Renderer[] renderers = model.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
        {
            bounds = new Bounds(model.transform.position, Vector3.zero);
            return false;
        }

        bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        return true;
    }

    private MonumentData[] catalog;
    private readonly List<GameObject> world = new List<GameObject>();
    private Canvas canvas;
    private Font font;
    private GameObject player, infoPanel;
    private Color ink = new Color(0.035f, 0.055f, 0.085f);
    private Color panel = new Color(0.075f, 0.105f, 0.15f);
    private Color muted = new Color(0.72f, 0.78f, 0.85f);
    private Color gold = new Color(0.95f, 0.63f, 0.25f);

    void Start()
    {
        catalog = MonumentCatalog.All();
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (FindObjectOfType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        BuildCanvas();
        ShowHome();
    }

    void BuildCanvas()
    {
        GameObject go = new GameObject("Monument UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
    }

    GameObject Panel(Transform parent, string name, Color color, Vector2 amin, Vector2 amax, Vector2 omin, Vector2 omax)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = amin; rt.anchorMax = amax; rt.offsetMin = omin; rt.offsetMax = omax;
        go.GetComponent<Image>().color = color;
        return go;
    }

    Text Label(Transform parent, string name, string value, int size, Color color, TextAnchor align,
        Vector2 amin, Vector2 amax, Vector2 omin, Vector2 omax)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = amin; rt.anchorMax = amax; rt.offsetMin = omin; rt.offsetMax = omax;
        Text t = go.GetComponent<Text>();
        t.font = font; t.text = value; t.fontSize = size; t.color = color; t.alignment = align;
        t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }

    Button ButtonUI(Transform parent, string text, Vector2 amin, Vector2 amax, UnityEngine.Events.UnityAction action, Color color)
    {
        GameObject go = new GameObject(text + " Button", typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = amin; rt.anchorMax = amax; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        Image image = go.GetComponent<Image>(); image.color = color;
        Button b = go.GetComponent<Button>(); b.targetGraphic = image; b.onClick.AddListener(action);
        ColorBlock cb = b.colors; cb.highlightedColor = new Color(0.24f, 0.32f, 0.42f); cb.pressedColor = gold; b.colors = cb;
        Label(go.transform, "Button Label", text, 20, Color.white, TextAnchor.MiddleCenter,
            Vector2.zero, Vector2.one, new Vector2(8, 4), new Vector2(-8, -4));
        return b;
    }

    void ClearUI()
    {
        for (int i = canvas.transform.childCount - 1; i >= 0; i--)
            Destroy(canvas.transform.GetChild(i).gameObject);
    }

    void ShowHome()
    {
        Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
        if (player != null) Destroy(player);
        ClearWorld(); ClearUI();
        GameObject bg = Panel(canvas.transform, "Home Background", ink, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        Panel(bg.transform, "Top Accent", gold, new Vector2(0, .985f), Vector2.one, Vector2.zero, Vector2.zero);
        Label(bg.transform, "Eyebrow", "INTERACTIVE HERITAGE • INDIA", 18, gold, TextAnchor.MiddleCenter,
            new Vector2(.1f,.88f), new Vector2(.9f,.94f), Vector2.zero, Vector2.zero);
        Label(bg.transform, "Title", "EXPLORE INDIA'S MONUMENTS", 42, Color.white, TextAnchor.MiddleCenter,
            new Vector2(.05f,.78f), new Vector2(.95f,.89f), Vector2.zero, Vector2.zero);
        Label(bg.transform, "Subtitle", "Walk through history. Discover the stories behind five iconic landmarks.", 20, muted,
            TextAnchor.MiddleCenter, new Vector2(.05f,.72f), new Vector2(.95f,.78f), Vector2.zero, Vector2.zero);

        for (int i = 0; i < catalog.Length; i++)
        {
            int row = i < 3 ? 0 : 1;
            int col = row == 0 ? i : i - 3;
            int count = row == 0 ? 3 : 2;
            float w = .27f, gap = .025f, total = count*w + (count-1)*gap, start = (1f-total)*.5f;
            float x = start + col*(w+gap);
            float y0 = row == 0 ? .40f : .14f;
            float y1 = row == 0 ? .67f : .38f;
            MonumentData d = catalog[i];
            GameObject card = Panel(bg.transform, d.title + " Card", panel,
                new Vector2(x,y0), new Vector2(x+w,y1), Vector2.zero, Vector2.zero);
            Panel(card.transform, "Card Accent", d.accentColor, new Vector2(0,.97f), Vector2.one, Vector2.zero, Vector2.zero);
            Label(card.transform, "Number", "0" + (i+1).ToString(), 16, d.accentColor, TextAnchor.MiddleLeft,
                new Vector2(.07f,.78f), new Vector2(.93f,.92f), Vector2.zero, Vector2.zero);
            Label(card.transform, "Monument Title", d.title.ToUpper(), 23, Color.white, TextAnchor.MiddleLeft,
                new Vector2(.07f,.49f), new Vector2(.93f,.77f), Vector2.zero, Vector2.zero);
            Label(card.transform, "Location", d.location, 16, muted, TextAnchor.MiddleLeft,
                new Vector2(.07f,.34f), new Vector2(.93f,.48f), Vector2.zero, Vector2.zero);
            Label(card.transform, "Explore hint", "EXPLORE  →", 16, gold, TextAnchor.MiddleLeft,
                new Vector2(.07f,.08f), new Vector2(.93f,.25f), Vector2.zero, Vector2.zero);
            Button hit = card.AddComponent<Button>();
            Image img = card.GetComponent<Image>(); hit.targetGraphic = img;
            MonumentData captured = d;
            hit.onClick.AddListener(() => EnterMonument(captured));
            ColorBlock cb = hit.colors; cb.highlightedColor = new Color(.14f,.20f,.28f); cb.pressedColor = new Color(.22f,.27f,.32f); hit.colors=cb;
        }
        Label(bg.transform, "Footer", "WASD MOVE   •   HOLD RIGHT MOUSE TO LOOK   •   SELECT A CARD TO BEGIN",
            15, muted, TextAnchor.MiddleCenter, new Vector2(.05f,.035f), new Vector2(.95f,.09f), Vector2.zero, Vector2.zero);
    }

    void EnterMonument(MonumentData d)
    {
        ClearWorld(); ClearUI();
        BuildEnvironment(d);
        CreatePlayer();
        BuildHUD(d);
    }

    void BuildHUD(MonumentData d)
    {
        GameObject hud = Panel(canvas.transform, "Exploration Header", new Color(.025f,.04f,.065f,.92f),
            new Vector2(0,.86f), Vector2.one, Vector2.zero, Vector2.zero);
        Panel(hud.transform, "Accent", d.accentColor, new Vector2(0,.97f), Vector2.one, Vector2.zero, Vector2.zero);
        Label(hud.transform, "Name", d.title, 30, Color.white, TextAnchor.MiddleLeft,
            new Vector2(.025f,.40f), new Vector2(.48f,.86f), Vector2.zero, Vector2.zero);
        Label(hud.transform, "Location", d.location + "  •  " + d.period, 16, muted, TextAnchor.MiddleLeft,
            new Vector2(.025f,.08f), new Vector2(.55f,.42f), Vector2.zero, Vector2.zero);
        ButtonUI(hud.transform, "MONUMENT GUIDE", new Vector2(.64f,.22f), new Vector2(.83f,.78f), ToggleInfo, gold);
        ButtonUI(hud.transform, "HOME", new Vector2(.86f,.22f), new Vector2(.97f,.78f), ShowHome, panel);

        infoPanel = Panel(canvas.transform, "Monument Guide Panel", new Color(.025f,.04f,.065f,.97f),
            new Vector2(.12f,.10f), new Vector2(.88f,.82f), Vector2.zero, Vector2.zero);
        Panel(infoPanel.transform, "Guide Accent", d.accentColor, new Vector2(0,.985f), Vector2.one, Vector2.zero, Vector2.zero);
        Label(infoPanel.transform, "Guide Eyebrow", "MONUMENT FIELD GUIDE  /  " + d.location.ToUpper(), 15, d.accentColor,
            TextAnchor.MiddleLeft, new Vector2(.055f,.88f), new Vector2(.94f,.96f), Vector2.zero, Vector2.zero);
        Label(infoPanel.transform, "Guide Title", d.title, 36, Color.white, TextAnchor.MiddleLeft,
            new Vector2(.055f,.78f), new Vector2(.94f,.89f), Vector2.zero, Vector2.zero);
        Label(infoPanel.transform, "Overview Heading", "HISTORY & OVERVIEW", 17, gold, TextAnchor.MiddleLeft,
            new Vector2(.055f,.68f), new Vector2(.94f,.75f), Vector2.zero, Vector2.zero);
        Label(infoPanel.transform, "Overview", d.description, 20, new Color(.88f,.91f,.95f),
            TextAnchor.UpperLeft, new Vector2(.055f,.48f), new Vector2(.94f,.68f), Vector2.zero, Vector2.zero);
        Label(infoPanel.transform, "Architecture Heading", "ARCHITECTURE", 17, gold, TextAnchor.MiddleLeft,
            new Vector2(.055f,.39f), new Vector2(.48f,.46f), Vector2.zero, Vector2.zero);
        Label(infoPanel.transform, "Architecture", d.architecture, 17, muted, TextAnchor.UpperLeft,
            new Vector2(.055f,.20f), new Vector2(.48f,.39f), Vector2.zero, Vector2.zero);
        Label(infoPanel.transform, "Significance Heading", "WHY IT MATTERS", 17, gold, TextAnchor.MiddleLeft,
            new Vector2(.53f,.39f), new Vector2(.94f,.46f), Vector2.zero, Vector2.zero);
        Label(infoPanel.transform, "Significance", d.significance + "\n\n" + d.facts, 17, muted, TextAnchor.UpperLeft,
            new Vector2(.53f,.20f), new Vector2(.94f,.39f), Vector2.zero, Vector2.zero);
        ButtonUI(infoPanel.transform, "BACK TO EXPLORATION", new Vector2(.62f,.055f), new Vector2(.94f,.15f), ToggleInfo, gold);
        infoPanel.SetActive(false);
        Label(canvas.transform, "Controls Hint", "W A S D  MOVE     •     HOLD RIGHT MOUSE  LOOK     •     ESC  RELEASE CURSOR",
            14, Color.white, TextAnchor.MiddleCenter, new Vector2(.15f,.015f), new Vector2(.85f,.055f), Vector2.zero, Vector2.zero);
    }

    void ToggleInfo() { if (infoPanel != null) infoPanel.SetActive(!infoPanel.activeSelf); }

    void CreatePlayer()
    {
        player = new GameObject("First Person Player", typeof(CharacterController), typeof(FirstPersonExplorer));
        player.transform.position = new Vector3(0,1.1f,-12f);
        CharacterController cc = player.GetComponent<CharacterController>();
        cc.height=1.8f; cc.radius=.32f; cc.center=new Vector3(0,.9f,0);
        GameObject pivot = new GameObject("Camera Pivot");
        pivot.transform.SetParent(player.transform,false); pivot.transform.localPosition=new Vector3(0,1.55f,0);
        GameObject cam = new GameObject("Player Camera", typeof(Camera), typeof(AudioListener));
        cam.transform.SetParent(pivot.transform,false); cam.GetComponent<Camera>().fieldOfView=75;
        player.GetComponent<FirstPersonExplorer>().cameraPivot=pivot.transform;
    }

    void BuildEnvironment(MonumentData d)
{
    // Ground, walkway and monument platform
    world.Add(Primitive(
        "Ground",
        PrimitiveType.Cube,
        new Vector3(0, -0.35f, 0),
        new Vector3(90, 0.5f, 90),
        new Color(0.22f, 0.31f, 0.25f)
    ));

    world.Add(Primitive(
        "Ceremonial Walkway",
        PrimitiveType.Cube,
        new Vector3(0, -0.04f, -2),
        new Vector3(6, 0.12f, 55),
        new Color(0.57f, 0.48f, 0.38f)
    ));

    world.Add(Primitive(
        "Monument Plinth",
        PrimitiveType.Cube,
        new Vector3(0, 0.35f, 8),
        new Vector3(18, 0.7f, 10),
        d.accentColor
    ));

    // Get the model assigned in the Inspector.
    GameObject modelPrefab = GetMonumentModel(d);

    if (modelPrefab != null)
    {
        GameObject model = Instantiate(modelPrefab);
        model.name = d.title + " 3D Model";
        model.transform.position = Vector3.zero;
        model.transform.rotation = Quaternion.Euler(GetMonumentRotation(d));
        model.transform.localScale = Vector3.one;

        // Measure the model after applying its orientation, then scale it uniformly.
        if (TryGetModelBounds(model, out Bounds bounds))
        {
            float targetHeight = Mathf.Max(0.1f, GetMonumentTargetHeight(d));
            if (bounds.size.y > 0.001f)
            {
                float scaleFactor = targetHeight / bounds.size.y;
                model.transform.localScale *= scaleFactor;
            }

            // Recalculate bounds after scaling and place the model on the plinth.
            if (TryGetModelBounds(model, out bounds))
            {
                Vector3 correction = new Vector3(
                    -bounds.center.x,
                    0.7f - bounds.min.y,
                    8f - bounds.center.z
                );
                model.transform.position += correction;
            }
        }
        else
        {
            Debug.LogWarning("No Renderer found in model: " + d.title + ". Check the assigned model asset.");
        }

        world.Add(model);
    }
    else
    {
        // Fallback shapes are used only when the Inspector model field is empty.
        Debug.LogWarning("No 3D model assigned for " + d.title + ". Using placeholder shapes.");

        if (d.id == "qutub")
        {
            world.Add(Primitive(
                "Minar Tower", PrimitiveType.Cylinder,
                new Vector3(0, 7, 8), new Vector3(2.4f, 6.5f, 2.4f), d.accentColor));

            for (int i = 0; i < 4; i++)
            {
                world.Add(Primitive(
                    "Tower Balcony", PrimitiveType.Cylinder,
                    new Vector3(0, 3 + i * 2.3f, 8),
                    new Vector3(2.8f - i * 0.3f, 0.18f, 2.8f - i * 0.3f),
                    new Color(0.45f, 0.24f, 0.18f)));
            }
        }
        else if (d.id == "india-gate" || d.id == "gateway-india")
        {
            float pierX = d.id == "india-gate" ? 3.2f : 3.3f;
            float height = d.id == "india-gate" ? 6.6f : 6.4f;

            world.Add(Primitive("Arch Left Pier", PrimitiveType.Cube,
                new Vector3(-pierX, height / 2, 8), new Vector3(1.8f, height, 1.8f), d.accentColor));
            world.Add(Primitive("Arch Right Pier", PrimitiveType.Cube,
                new Vector3(pierX, height / 2, 8), new Vector3(1.8f, height, 1.8f), d.accentColor));
            world.Add(Primitive("Arch Lintel", PrimitiveType.Cube,
                new Vector3(0, height - 0.3f, 8), new Vector3(8.5f, 1.6f, 1.8f), d.accentColor));
            world.Add(Primitive("Arch Crown", PrimitiveType.Cube,
                new Vector3(0, height + 0.9f, 8), new Vector3(5.5f, 0.8f, 2f), d.accentColor));

            if (d.id == "gateway-india")
            {
                world.Add(Primitive("Harbour Water", PrimitiveType.Cube,
                    new Vector3(0, -0.01f, 18), new Vector3(42, 0.08f, 18),
                    new Color(0.10f, 0.36f, 0.52f)));
            }
        }
        else if (d.id == "charminar")
        {
            world.Add(Primitive("Charminar Body", PrimitiveType.Cube,
                new Vector3(0, 3.2f, 8), new Vector3(7, 6.2f, 6), d.accentColor));

            for (int sx = -1; sx <= 1; sx += 2)
            {
                for (int sz = -1; sz <= 1; sz += 2)
                {
                    world.Add(Primitive("Minaret", PrimitiveType.Cylinder,
                        new Vector3(sx * 3.1f, 6.4f, 8 + sz * 2.3f),
                        new Vector3(0.55f, 3.5f, 0.55f), d.accentColor));
                    world.Add(Primitive("Minaret Cap", PrimitiveType.Sphere,
                        new Vector3(sx * 3.1f, 10f, 8 + sz * 2.3f), Vector3.one * 0.8f,
                        Color.Lerp(d.accentColor, Color.white, 0.25f)));
                }
            }
        }
        else
        {
            world.Add(Primitive("Main Mausoleum", PrimitiveType.Cube,
                new Vector3(0, 3.2f, 8), new Vector3(12, 5.5f, 7), d.accentColor));
            world.Add(Primitive("Roof", PrimitiveType.Cube,
                new Vector3(0, 6.2f, 8), new Vector3(14, 0.8f, 8),
                Color.Lerp(d.accentColor, Color.white, 0.25f)));
            world.Add(Primitive("Central Dome", PrimitiveType.Sphere,
                new Vector3(0, 8.1f, 8), new Vector3(4.2f, 3.2f, 4.2f), Color.white));

            for (int sx = -1; sx <= 1; sx += 2)
            {
                for (int sz = 0; sz < 2; sz++)
                {
                    world.Add(Primitive("Corner Minaret", PrimitiveType.Cylinder,
                        new Vector3(sx * 6.3f, 4.2f, 5.5f + sz * 5),
                        new Vector3(0.45f, 4.5f, 0.45f), Color.white));
                }
            }
        }
    }

    // Garden borders
    world.Add(Primitive(
        "Left Garden Border",
        PrimitiveType.Cube,
        new Vector3(-22, 0.5f, 5),
        new Vector3(0.5f, 1.5f, 50),
        new Color(0.34f, 0.39f, 0.31f)
    ));

    world.Add(Primitive(
        "Right Garden Border",
        PrimitiveType.Cube,
        new Vector3(22, 0.5f, 5),
        new Vector3(0.5f, 1.5f, 50),
        new Color(0.34f, 0.39f, 0.31f)
    ));

    // Directional sunlight
    GameObject lightObj =
        new GameObject("Sun Light", typeof(Light));

    Light sun = lightObj.GetComponent<Light>();
    sun.type = LightType.Directional;
    sun.intensity = 1.2f;

    lightObj.transform.rotation =
        Quaternion.Euler(48, -32, 0);

    world.Add(lightObj);

    RenderSettings.ambientLight =
        new Color(0.65f, 0.65f, 0.68f);
}

    GameObject Primitive(string name, PrimitiveType type, Vector3 pos, Vector3 scale, Color color)
    {
        GameObject go=GameObject.CreatePrimitive(type); go.name=name; go.transform.position=pos; go.transform.localScale=scale;
        Renderer r=go.GetComponent<Renderer>();
        if(r!=null){ Material m=new Material(Shader.Find("Standard")); m.color=color; r.material=m; }
        return go;
    }
    GameObject LoadMonumentModel(string monumentId)
{
    string resourcePath = "";

    switch (monumentId)
    {
        case "taj":
            resourcePath = "MonumentModels/TajMahal";
            break;

        case "india-gate":
            resourcePath = "MonumentModels/IndiaGate";
            break;

        case "gateway-india":
            resourcePath = "MonumentModels/GatewayOfIndia";
            break;

        case "charminar":
            resourcePath = "MonumentModels/Charminar";
            break;

        case "qutub":
            resourcePath = "MonumentModels/QutubMinar";
            break;
    }

    GameObject prefab = Resources.Load<GameObject>(resourcePath);

    if (prefab == null)
    {
        Debug.LogWarning("Monument model not found: " + resourcePath);
        return null;
    }

    return Instantiate(prefab);
}

    void ClearWorld(){ foreach(GameObject go in world) if(go!=null) Destroy(go); world.Clear(); }
}
