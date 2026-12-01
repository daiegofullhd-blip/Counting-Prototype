using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Mission06CountingBuilder
{
    private const string Root = "Assets/Pachinko";
    private const string MaterialRoot = Root + "/Materials";
    private const string FontRoot = Root + "/Fonts";
    private const string PrefabRoot = "Assets/Resources";
    private const string SceneRoot = Root + "/Scenes";
    private static TMP_FontAsset missionFont;

    public static void BuildProject()
    {
        EnsureFolders();
        missionFont = CreateMissionFont();
        Material navy = CreateMaterial("Navy", new Color(0.025f, 0.055f, 0.11f));
        Material charcoal = CreateMaterial("Charcoal", new Color(0.06f, 0.075f, 0.105f));
        Material white = CreateMaterial("White", new Color(0.92f, 0.96f, 1f));
        Material gold = CreateMaterial("Gold", new Color(1f, 0.62f, 0.08f), 0.65f, 0.35f);
        Material cyan = CreateMaterial("Cyan", new Color(0.05f, 0.72f, 0.92f));
        Material blue = CreateMaterial("Blue", new Color(0.12f, 0.34f, 0.82f));
        Material magenta = CreateMaterial("Magenta", new Color(0.82f, 0.15f, 0.48f));

        PachinkoBall ballPrefab = CreateBallPrefab(gold);
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Camera camera = CreateCamera();
        CreateLighting();
        CreateBoard(navy, charcoal, white, cyan, blue, magenta);

        PachinkoGameManager manager = new GameObject("Pachinko Game Manager").AddComponent<PachinkoGameManager>();
        manager.gameObject.AddComponent<PachinkoEvidenceCapture>();
        PachinkoLauncher launcher = CreateLauncher(manager, ballPrefab, gold, white);
        Canvas canvas = CreateCanvas();
        TMP_Text title = CreateText(canvas.transform, "Title", "PACHINKO GRAVITY DROP", 44, FontStyles.Bold,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -38f), new Vector2(900f, 70f), TextAlignmentOptions.Center);
        title.color = new Color(1f, 0.72f, 0.15f);

        TMP_Text count = CreateText(canvas.transform, "Count Text", "COUNT  0", 28, FontStyles.Bold,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(170f, -40f), new Vector2(300f, 55f), TextAlignmentOptions.Left);
        TMP_Text score = CreateText(canvas.transform, "Score Text", "SCORE  0", 28, FontStyles.Bold,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-170f, -40f), new Vector2(300f, 55f), TextAlignmentOptions.Right);
        TMP_Text left = CreateText(canvas.transform, "Balls Left Text", "BALLS LEFT  20", 25, FontStyles.Bold,
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-170f, 42f), new Vector2(340f, 55f), TextAlignmentOptions.Right);
        TMP_Text help = CreateText(canvas.transform, "Controls Text", "A / D  or  ← / →   MOVE     SPACE   DROP     R   RESTART", 22, FontStyles.Normal,
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(330f, 42f), new Vector2(650f, 55f), TextAlignmentOptions.Left);
        help.color = new Color(0.75f, 0.86f, 1f);

        GameObject completionPanel;
        TMP_Text finalText;
        CreateCompletionPanel(canvas.transform, manager, out completionPanel, out finalText);

        SetReference(manager, "countText", count);
        SetReference(manager, "scoreText", score);
        SetReference(manager, "ballsLeftText", left);
        SetReference(manager, "finalText", finalText);
        SetReference(manager, "completionPanel", completionPanel);
        SetReference(manager, "launcher", launcher);
        SetReference(launcher, "gameManager", manager);
        completionPanel.SetActive(false);

        PlayerSettings.productName = "Pachinko Gravity Drop";
        PlayerSettings.companyName = "Create with Code";
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        camera.tag = "MainCamera";

        string scenePath = SceneRoot + "/PachinkoGravityDrop.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("MISSION06_COUNTING_BUILD_COMPLETE: " + scenePath);
    }

    public static void BuildWindows()
    {
        string output = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath,
            "../../Builds/Counting Prototype/Windows/Pachinko Gravity Drop.exe"));
        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(output));
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Pachinko/Scenes/PachinkoGravityDrop.unity" },
            locationPathName = output,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log($"MISSION06_COUNTING_WINDOWS_BUILD: {report.summary.result} | {report.summary.totalSize} bytes | {output}");
        if (report.summary.result != BuildResult.Succeeded)
        {
            throw new System.Exception("Counting Prototype Windows build failed: " + report.summary.result);
        }
    }

    private static void EnsureFolders()
    {
        EnsureFolder("Assets", "Pachinko");
        EnsureFolder(Root, "Materials");
        EnsureFolder(Root, "Fonts");
        EnsureFolder("Assets", "Resources");
        EnsureFolder(Root, "Scenes");
    }

    private static TMP_FontAsset CreateMissionFont()
    {
        TMP_FontAsset essentialFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        if (essentialFont != null) return essentialFont;

        string assetPath = FontRoot + "/Lato SDF.asset";
        TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
        if (fontAsset != null) return fontAsset;
        Font source = AssetDatabase.LoadAssetAtPath<Font>(FontRoot + "/Lato-Regular.ttf");
        if (source == null) throw new System.Exception("Missing Lato-Regular.ttf in " + FontRoot);
        fontAsset = TMP_FontAsset.CreateFontAsset(source);
        fontAsset.name = "Lato SDF";
        fontAsset.atlasPopulationMode = AtlasPopulationMode.Dynamic;
        AssetDatabase.CreateAsset(fontAsset, assetPath);
        AssetDatabase.SaveAssets();
        return fontAsset;
    }

    private static void EnsureFolder(string parent, string child)
    {
        string path = parent + "/" + child;
        if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder(parent, child);
    }

    private static Material CreateMaterial(string name, Color color, float metallic = 0f, float smoothness = 0.15f)
    {
        string path = MaterialRoot + "/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            material = new Material(shader) { name = name };
            AssetDatabase.CreateAsset(material, path);
        }
        material.color = color;
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static PachinkoBall CreateBallPrefab(Material gold)
    {
        GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "Pachinko Ball";
        ball.transform.localScale = Vector3.one * 0.52f;
        ball.GetComponent<Renderer>().sharedMaterial = gold;
        Rigidbody body = ball.AddComponent<Rigidbody>();
        body.mass = 0.35f;
        body.linearDamping = 0.05f;
        body.angularDamping = 0.05f;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY;
        PachinkoBall component = ball.AddComponent<PachinkoBall>();
        string path = PrefabRoot + "/PachinkoBall.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(ball, path);
        Object.DestroyImmediate(ball);
        return prefab.GetComponent<PachinkoBall>();
    }

    private static Camera CreateCamera()
    {
        Camera camera = new GameObject("Main Camera").AddComponent<Camera>();
        camera.transform.position = new Vector3(0f, 0f, -25f);
        camera.transform.rotation = Quaternion.identity;
        camera.orthographic = true;
        camera.orthographicSize = 11.2f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.008f, 0.018f, 0.04f);
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 60f;
        camera.gameObject.AddComponent<AudioListener>();
        return camera;
    }

    private static void CreateLighting()
    {
        Light light = new GameObject("Key Light").AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.25f;
        light.color = new Color(1f, 0.9f, 0.72f);
        light.transform.rotation = Quaternion.Euler(25f, -30f, 0f);
        RenderSettings.ambientLight = new Color(0.28f, 0.32f, 0.42f);
    }

    private static void CreateBoard(Material navy, Material charcoal, Material white, Material cyan, Material blue, Material magenta)
    {
        GameObject root = new GameObject("Pachinko Board");
        CreateSolid("Backboard", root.transform, new Vector3(0f, 0f, 1.15f), new Vector3(15f, 21f, 0.25f), navy);
        CreateSolid("Left Wall", root.transform, new Vector3(-7.15f, 0f, 0f), new Vector3(0.35f, 20.5f, 1f), charcoal);
        CreateSolid("Right Wall", root.transform, new Vector3(7.15f, 0f, 0f), new Vector3(0.35f, 20.5f, 1f), charcoal);
        CreateSolid("Top Wall", root.transform, new Vector3(0f, 10.05f, 0f), new Vector3(14.6f, 0.3f, 1f), charcoal);
        CreateSolid("Bottom Wall", root.transform, new Vector3(0f, -10.05f, 0f), new Vector3(14.6f, 0.3f, 1f), charcoal);

        GameObject pegs = new GameObject("Peg Field");
        pegs.transform.SetParent(root.transform);
        for (int row = 0; row < 8; row++)
        {
            int columns = row % 2 == 0 ? 9 : 8;
            float startX = row % 2 == 0 ? -5.6f : -4.9f;
            float y = 6.7f - row * 1.55f;
            for (int column = 0; column < columns; column++)
            {
                GameObject peg = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                peg.name = $"Peg {row + 1}-{column + 1}";
                peg.transform.SetParent(pegs.transform);
                peg.transform.position = new Vector3(startX + column * 1.4f, y, 0f);
                peg.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                peg.transform.localScale = new Vector3(0.22f, 0.45f, 0.22f);
                peg.GetComponent<Renderer>().sharedMaterial = white;
            }
        }

        float[] dividerX = { -7f, -4.2f, -1.4f, 1.4f, 4.2f, 7f };
        for (int i = 0; i < dividerX.Length; i++)
        {
            CreateSolid("Pocket Divider " + i, root.transform, new Vector3(dividerX[i], -7.55f, 0f), new Vector3(0.2f, 4.6f, 1f), white);
        }

        int[] values = { 10, 25, 50, 25, 10 };
        Material[] colors = { blue, cyan, magenta, cyan, blue };
        for (int i = 0; i < values.Length; i++)
        {
            float x = -5.6f + i * 2.8f;
            GameObject pocket = CreateSolid("Pocket " + values[i] + " Points", root.transform, new Vector3(x, -9.05f, 0.35f), new Vector3(2.55f, 1.45f, 0.55f), colors[i]);
            BoxCollider trigger = pocket.GetComponent<BoxCollider>();
            trigger.isTrigger = true;
            PachinkoPocket pocketScript = pocket.AddComponent<PachinkoPocket>();
            pocketScript.Configure(values[i]);
            CreateWorldLabel(root.transform, values[i].ToString(), new Vector3(x, -9.05f, -0.45f));
        }
    }

    private static GameObject CreateSolid(string name, Transform parent, Vector3 position, Vector3 scale, Material material)
    {
        GameObject item = GameObject.CreatePrimitive(PrimitiveType.Cube);
        item.name = name;
        item.transform.SetParent(parent);
        item.transform.position = position;
        item.transform.localScale = scale;
        item.GetComponent<Renderer>().sharedMaterial = material;
        return item;
    }

    private static void CreateWorldLabel(Transform parent, string value, Vector3 position)
    {
        GameObject labelObject = new GameObject("Value " + value);
        labelObject.transform.SetParent(parent);
        labelObject.transform.position = position;
        TextMeshPro label = labelObject.AddComponent<TextMeshPro>();
        label.text = value;
        label.font = missionFont;
        label.fontSize = 5f;
        label.fontStyle = FontStyles.Bold;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        label.rectTransform.sizeDelta = new Vector2(3f, 1f);
    }

    private static PachinkoLauncher CreateLauncher(PachinkoGameManager manager, PachinkoBall ballPrefab, Material gold, Material white)
    {
        GameObject launcherObject = CreateSolid("Launcher", null, new Vector3(0f, 9.15f, 0f), new Vector3(1.5f, 0.35f, 0.8f), gold);
        Object.DestroyImmediate(launcherObject.GetComponent<BoxCollider>());
        GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        marker.name = "Drop Marker";
        marker.transform.SetParent(launcherObject.transform);
        marker.transform.localPosition = new Vector3(0f, -1.1f, 0f);
        marker.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        marker.transform.localScale = new Vector3(0.18f, 0.35f, 0.18f);
        marker.GetComponent<Renderer>().sharedMaterial = white;
        Object.DestroyImmediate(marker.GetComponent<Collider>());
        GameObject spawn = new GameObject("Ball Spawn Point");
        spawn.transform.SetParent(launcherObject.transform);
        spawn.transform.localPosition = new Vector3(0f, -1.65f, 0f);

        PachinkoLauncher launcher = launcherObject.AddComponent<PachinkoLauncher>();
        SetReference(launcher, "gameManager", manager);
        SetReference(launcher, "ballPrefab", ballPrefab);
        SetReference(launcher, "spawnPoint", spawn.transform);
        return launcher;
    }

    private static Canvas CreateCanvas()
    {
        GameObject canvasObject = new GameObject("HUD Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
        eventSystem.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
        eventSystem.AddComponent<StandaloneInputModule>();
#endif
        return canvas;
    }

    private static TMP_Text CreateText(Transform parent, string name, string text, float fontSize, FontStyles style,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size, TextAlignmentOptions alignment)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        TextMeshProUGUI tmp = textObject.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.font = missionFont;
        tmp.fontSize = fontSize;
        tmp.fontStyle = style;
        tmp.alignment = alignment;
        tmp.color = Color.white;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static void CreateCompletionPanel(Transform canvas, PachinkoGameManager manager, out GameObject panel, out TMP_Text finalText)
    {
        panel = new GameObject("Game Complete Panel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvas, false);
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(720f, 430f);
        panel.GetComponent<Image>().color = new Color(0.015f, 0.025f, 0.055f, 0.96f);

        TMP_Text heading = CreateText(panel.transform, "Complete Heading", "GAME COMPLETE", 58, FontStyles.Bold,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -85f), new Vector2(650f, 100f), TextAlignmentOptions.Center);
        heading.color = new Color(1f, 0.68f, 0.12f);
        finalText = CreateText(panel.transform, "Final Result", "FINAL SCORE  0\nBALLS COUNTED  0 / 20", 30, FontStyles.Normal,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 10f), new Vector2(620f, 130f), TextAlignmentOptions.Center);

        GameObject buttonObject = new GameObject("Restart Button", typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(panel.transform, false);
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0f);
        buttonRect.anchorMax = new Vector2(0.5f, 0f);
        buttonRect.anchoredPosition = new Vector2(0f, 70f);
        buttonRect.sizeDelta = new Vector2(280f, 75f);
        buttonObject.GetComponent<Image>().color = new Color(0.08f, 0.55f, 0.85f);
        Button button = buttonObject.GetComponent<Button>();
        UnityEventTools.AddPersistentListener(button.onClick, manager.ResetGame);
        CreateText(buttonObject.transform, "Label", "RESTART", 30, FontStyles.Bold,
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, TextAlignmentOptions.Center);
    }

    private static void SetReference(Object target, string propertyName, Object value)
    {
        SerializedObject serialized = new SerializedObject(target);
        SerializedProperty property = serialized.FindProperty(propertyName);
        if (property == null) throw new System.InvalidOperationException($"Missing property {propertyName} on {target.name}");
        property.objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
