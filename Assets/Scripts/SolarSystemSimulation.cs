using UnityEngine;

/// <summary>Builds and animates a compact, stylized Sun–Earth system at runtime.</summary>
public sealed class SolarSystemSimulation : MonoBehaviour
{
    [Min(0f)] public float timeScale = 1f;
    public bool animate = true;

    private Transform earthOrbit;
    private Transform moonOrbit;
    private Transform[] planetOrbits;
    private float[] orbitSpeeds;
    private Transform[] bodies;
    private Transform sun;
    private Transform generated;
    private Material sharedOrbitMaterial;

    private void Start() => BuildSystem();

    private void Update()
    {
        if (!animate || generated == null) return;

        float dt = Time.deltaTime * timeScale;
        for (int i = 0; i < planetOrbits.Length; i++)
            planetOrbits[i].Rotate(Vector3.up, orbitSpeeds[i] * dt, Space.Self);

        moonOrbit.Rotate(Vector3.up, orbitSpeeds[3] * dt, Space.Self);
        foreach (Transform body in bodies)
            body.Rotate(Vector3.up, 35f * dt, Space.Self);
        sun.Rotate(Vector3.up, 8f * dt, Space.Self);
    }

    private void BuildSystem()
    {
        if (generated != null) return;
        generated = new GameObject("Solar System (Runtime)").transform;
        generated.SetParent(transform, false);

        CreateCameraAndLights();
        sun = CreateBody("Sun", 1.25f, new Color(1f, 0.48f, 0.04f), Vector3.zero, true);

        string[] names = { "Mercury", "Venus", "Earth", "Moon" };
        float[] radii = { 0.22f, 0.40f, 0.43f, 0.16f };
        float[] distances = { 2.4f, 3.7f, 5.2f, 1.05f };
        float[] speeds = { 150f, 95f, 70f, 520f };
        Color[] colors =
        {
            new Color(0.58f, 0.55f, 0.51f),
            new Color(0.91f, 0.66f, 0.28f),
            new Color(0.10f, 0.45f, 0.95f),
            new Color(0.78f, 0.80f, 0.84f)
        };

        planetOrbits = new Transform[3];
        orbitSpeeds = speeds;
        bodies = new Transform[4];

        for (int i = 0; i < 3; i++)
        {
            Transform orbit = new GameObject(names[i] + " Orbit").transform;
            orbit.SetParent(generated, false);
            orbit.rotation = Quaternion.Euler(0f, i * 110f, 0f);
            planetOrbits[i] = orbit;
            CreateOrbitLine(names[i] + " Orbit Path", distances[i], new Color(colors[i].r, colors[i].g, colors[i].b, 0.42f));
            bodies[i] = CreateBody(names[i], radii[i], colors[i], new Vector3(distances[i], 0f, 0f), false, orbit);
        }

        // Keep the Earth orbit transform separately so the Moon follows the moving Earth.
        earthOrbit = planetOrbits[2];
        Transform moonAnchor = new GameObject("Moon Orbit (Earth-centered)").transform;
        moonAnchor.SetParent(earthOrbit, false);
        moonAnchor.localPosition = new Vector3(distances[2], 0f, 0f);
        moonOrbit = new GameObject("Moon Orbit Pivot").transform;
        moonOrbit.SetParent(moonAnchor, false);
        moonOrbit.localRotation = Quaternion.Euler(0f, 45f, 0f);
        CreateOrbitLine("Moon Orbit Path", distances[3], new Color(0.72f, 0.78f, 0.9f, 0.5f), moonAnchor);
        bodies[3] = CreateBody("Moon", radii[3], colors[3], new Vector3(distances[3], 0f, 0f), false, moonOrbit);

        // The Moon's distance is relative to Earth; its orbit is drawn around the Earth anchor.
        Label("Sun", generated, new Vector3(0f, 1.65f, 0f), 0.32f);
        Label("Mercury", planetOrbits[0], new Vector3(2.4f, 0.42f, 0f), 0.2f);
        Label("Venus", planetOrbits[1], new Vector3(3.7f, 0.5f, 0f), 0.2f);
        Label("Earth", planetOrbits[2], new Vector3(5.2f, 0.5f, 0f), 0.2f);
        Label("Moon", moonOrbit, new Vector3(1.05f, 0.38f, 0f), 0.18f);
    }

    private void CreateCameraAndLights()
    {
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.transform.SetParent(generated, false);
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 13f, -16f);
        cameraObject.transform.LookAt(new Vector3(0f, 0f, 0f));
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 48f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 100f;
        camera.backgroundColor = new Color(0.008f, 0.012f, 0.035f);
        camera.clearFlags = CameraClearFlags.SolidColor;
        cameraObject.AddComponent<AudioListener>();

        GameObject keyObject = new GameObject("Sun Light");
        keyObject.transform.SetParent(generated, false);
        keyObject.transform.position = Vector3.zero;
        Light key = keyObject.AddComponent<Light>();
        key.type = LightType.Point;
        key.color = new Color(1f, 0.82f, 0.58f);
        key.intensity = 3.5f;
        key.range = 24f;
        key.shadows = LightShadows.Soft;

        GameObject fillObject = new GameObject("Ambient Directional Light");
        fillObject.transform.SetParent(generated, false);
        fillObject.transform.rotation = Quaternion.Euler(35f, -25f, 0f);
        Light fill = fillObject.AddComponent<Light>();
        fill.type = LightType.Directional;
        fill.intensity = 0.28f;
        fill.color = new Color(0.35f, 0.46f, 0.8f);
    }

    private Transform CreateBody(string name, float radius, Color color, Vector3 localPosition, bool emissive, Transform parent = null)
    {
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        body.name = name;
        body.transform.SetParent(parent != null ? parent : generated, false);
        body.transform.localPosition = localPosition;
        body.transform.localScale = Vector3.one * radius * 2f;
        Collider collider = body.GetComponent<Collider>();
        if (collider != null) Destroy(collider);

        Renderer renderer = body.GetComponent<Renderer>();
        Material material = new Material(PlanetShader());
        SetMaterialColor(material, color);
        if (emissive)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * 2.2f);
        }
        renderer.material = material;
        return body.transform;
    }

    private void CreateOrbitLine(string name, float radius, Color color, Transform parent = null)
    {
        GameObject lineObject = new GameObject(name);
        lineObject.transform.SetParent(parent != null ? parent : generated, false);
        LineRenderer line = lineObject.AddComponent<LineRenderer>();
        line.useWorldSpace = false;
        line.loop = true;
        line.positionCount = 160;
        line.startWidth = line.endWidth = 0.018f;
        line.material = new Material(PlanetShader());
        SetMaterialColor(line.material, color);
        line.startColor = line.endColor = color;
        for (int i = 0; i < line.positionCount; i++)
        {
            float angle = i * Mathf.PI * 2f / line.positionCount;
            line.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius));
        }
    }

    private void Label(string text, Transform parent, Vector3 localPosition, float size)
    {
        GameObject labelObject = new GameObject(text + " Label");
        labelObject.transform.SetParent(parent, false);
        labelObject.transform.localPosition = localPosition;
        TextMesh label = labelObject.AddComponent<TextMesh>();
        label.text = text;
        label.characterSize = size * 0.58f;
        label.fontSize = 48;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.color = new Color(0.82f, 0.88f, 1f);
        Camera sceneCamera = Camera.main;
        if (sceneCamera != null)
            labelObject.transform.rotation = Quaternion.LookRotation(labelObject.transform.position - sceneCamera.transform.position, sceneCamera.transform.up);
    }

    private static Shader PlanetShader() => Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

    private static void SetMaterialColor(Material material, Color color)
    {
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color")) material.SetColor("_Color", color);
    }

    private void OnDestroy()
    {
        if (generated != null) Destroy(generated.gameObject);
    }
}
