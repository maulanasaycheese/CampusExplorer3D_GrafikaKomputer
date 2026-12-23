#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public static class CampusSceneBuilder
{
    static Material MakeMat(string name, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material mat = new Material(shader);
        mat.name = name;
        mat.color = color;
        return mat;
    }

    static GameObject Cube(string name, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.position = pos;
        obj.transform.localScale = scale;
        if (mat != null) obj.GetComponent<Renderer>().sharedMaterial = mat;
        return obj;
    }

    [MenuItem("ITS Campus Explorer/Build Demo Scene")]
    public static void Build()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var groundMat = MakeMat("Ground - Grass", new Color(0.25f, 0.52f, 0.28f));
        var roadMat = MakeMat("Road - Grey", new Color(0.22f, 0.24f, 0.27f));
        var wallMat = MakeMat("Building - Cream", new Color(0.82f, 0.78f, 0.65f));
        var blueMat = MakeMat("Building - ITS Blue", new Color(0.08f, 0.35f, 0.65f));
        var glassMat = MakeMat("Glass - Light Blue", new Color(0.35f, 0.72f, 0.85f));
        var greenMat = MakeMat("Tree - Green", new Color(0.12f, 0.42f, 0.2f));
        var brownMat = MakeMat("Tree - Brown", new Color(0.3f, 0.17f, 0.08f));
        var goldMat = MakeMat("Collectible - Gold", new Color(1f, 0.72f, 0.05f));

        // Clear existing scene objects.
        foreach (GameObject go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
            if (go.transform.parent == null) Object.DestroyImmediate(go);

        Cube("Campus Ground", new Vector3(0, -0.5f, 0), new Vector3(60, 1, 60), groundMat);
        Cube("Main Path", new Vector3(0, 0.02f, 0), new Vector3(7, 0.05f, 55), roadMat);
        Cube("Cross Path", new Vector3(0, 0.03f, 4), new Vector3(48, 0.05f, 5), roadMat);

        // Five distinct campus assets: academic buildings, trees, lamp, bench, collectible.
        GameObject buildingA = Cube("Gedung Informatika", new Vector3(-13, 3, 8), new Vector3(12, 6, 10), wallMat);
        AddBuildingDetails(buildingA.transform.position, blueMat, glassMat);
        var infoA = buildingA.AddComponent<InteractableInfo>();
        infoA.objectTitle = "Gedung Informatika";
        infoA.information = "Area akademik untuk kegiatan pembelajaran dan penelitian Teknik Informatika.";

        GameObject buildingB = Cube("Gedung Perkuliahan", new Vector3(14, 4, 12), new Vector3(13, 8, 11), blueMat);
        AddBuildingDetails(buildingB.transform.position, wallMat, glassMat);
        var infoB = buildingB.AddComponent<InteractableInfo>();
        infoB.objectTitle = "Gedung Perkuliahan";
        infoB.information = "Bangunan perkuliahan dengan ruang kelas dan fasilitas belajar.";

        GameObject library = Cube("Perpustakaan", new Vector3(14, 2.5f, -13), new Vector3(11, 5, 9), wallMat);
        AddBuildingDetails(library.transform.position, blueMat, glassMat);
        var infoC = library.AddComponent<InteractableInfo>();
        infoC.objectTitle = "Perpustakaan";
        infoC.information = "Tempat membaca, belajar mandiri, dan mencari referensi.";

        for (int i = 0; i < 8; i++)
        {
            float x = (i % 2 == 0) ? -23 : 23;
            float z = -20 + i * 5.5f;
            GameObject trunk = Cube("Tree Trunk " + i, new Vector3(x, 1, z), new Vector3(0.7f, 2, 0.7f), brownMat);
            GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            crown.name = "Tree Crown " + i;
            crown.transform.position = new Vector3(x, 2.8f, z);
            crown.transform.localScale = new Vector3(2.5f, 2.8f, 2.5f);
            crown.GetComponent<Renderer>().sharedMaterial = greenMat;
        }

        // Bench asset
        Cube("Bench Seat", new Vector3(-7, 0.65f, -5), new Vector3(3, 0.25f, 0.8f), brownMat);
        Cube("Bench Leg 1", new Vector3(-8, 0.3f, -5), new Vector3(0.2f, 0.7f, 0.6f), roadMat);
        Cube("Bench Leg 2", new Vector3(-6, 0.3f, -5), new Vector3(0.2f, 0.7f, 0.6f), roadMat);

        // Lamp with point light.
        Cube("Lamp Post", new Vector3(7, 2, -4), new Vector3(0.2f, 4, 0.2f), roadMat);
        GameObject lamp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        lamp.name = "Lamp Bulb";
        lamp.transform.position = new Vector3(7, 4.1f, -4);
        lamp.transform.localScale = Vector3.one * 0.55f;
        lamp.GetComponent<Renderer>().sharedMaterial = goldMat;
        Light point = lamp.AddComponent<Light>();
        point.type = LightType.Point;
        point.range = 12;
        point.intensity = 2;

        // Collectibles
        Vector3[] spots = { new Vector3(-5, 1.3f, 10), new Vector3(8, 1.3f, 18), new Vector3(0, 1.3f, -16) };
        foreach (Vector3 p in spots)
        {
            GameObject coin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            coin.name = "Campus Collectible";
            coin.transform.position = p;
            coin.transform.localScale = new Vector3(0.65f, 0.12f, 0.65f);
            coin.GetComponent<Renderer>().sharedMaterial = goldMat;
            Collider col = coin.GetComponent<Collider>();
            col.isTrigger = true;
            Rigidbody rb = coin.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            coin.AddComponent<Collectible>();
        }

        // Directional lighting.
        GameObject sun = new GameObject("Directional Light");
        Light directional = sun.AddComponent<Light>();
        directional.type = LightType.Directional;
        directional.intensity = 1.15f;
        sun.transform.rotation = Quaternion.Euler(50, -30, 0);

        // Player and camera.
        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(0, 1, -24);
        var cc = player.AddComponent<CharacterController>();
        cc.height = 2;
        cc.radius = 0.45f;
        GameObject pivot = new GameObject("Camera Pivot");
        pivot.transform.SetParent(player.transform);
        pivot.transform.localPosition = new Vector3(0, 0.65f, 0);
        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        camObj.transform.SetParent(pivot.transform);
        camObj.transform.localPosition = new Vector3(0, 0.2f, -4);
        camObj.transform.localRotation = Quaternion.identity;
        Camera cam = camObj.AddComponent<Camera>();
        cam.fieldOfView = 70;
        camObj.AddComponent<AudioListener>();

        PlayerController controller = player.AddComponent<PlayerController>();
        controller.cameraPivot = pivot.transform;
        PlayerInteractor interactor = player.AddComponent<PlayerInteractor>();
        interactor.playerCamera = cam;

        // UI
        GameObject canvasObj = new GameObject("Game UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        Text counter = MakeText(canvasObj.transform, "Collectible Counter", "Collectible: 0", 26, new Vector2(0, 1), new Vector2(20, -20), TextAnchor.UpperLeft);
        Text message = MakeText(canvasObj.transform, "Message", "", 24, new Vector2(0.5f, 0), new Vector2(0, 120), TextAnchor.MiddleCenter);
        Text help = MakeText(canvasObj.transform, "Help", "WASD: Bergerak | Mouse: Melihat | E: Interaksi | ESC: Bebaskan kursor", 18, new Vector2(0.5f, 0), new Vector2(0, 20), TextAnchor.MiddleCenter);

        GameObject manager = new GameObject("Game Manager");
        GameManager gm = manager.AddComponent<GameManager>();
        gm.collectibleText = counter;
        gm.messageText = message;
        gm.helpText = help;

        // Event system for UI compatibility.
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), "Assets/Scenes/ITS_Campus_Explorer.unity");
        Debug.Log("ITS Campus Explorer scene berhasil dibuat. Tekan Play untuk mencoba.");
    }

    static void AddBuildingDetails(Vector3 center, Material trim, Material glass)
    {
        for (int floor = 0; floor < 3; floor++)
        {
            for (int col = -2; col <= 2; col++)
            {
                Cube("Window", center + new Vector3(col * 1.8f, -1.5f + floor * 1.8f, -5.06f),
                    new Vector3(1.1f, 1.0f, 0.08f), glass);
            }
        }
        Cube("Building Entrance", center + new Vector3(0, -2.2f, -5.12f), new Vector3(2.2f, 2.4f, 0.12f), trim);
    }

    static Text MakeText(Transform parent, string name, string value, int size, Vector2 anchor, Vector2 position, TextAnchor alignment)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = position;
        rt.sizeDelta = new Vector2(1100, 60);
        Text text = go.GetComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.color = Color.white;
        text.alignment = alignment;
        return text;
    }
}
#endif
