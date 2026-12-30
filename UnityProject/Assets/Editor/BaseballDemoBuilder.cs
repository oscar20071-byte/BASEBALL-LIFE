using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using BaseballLife3D;
using System.IO;

public static class BaseballDemoBuilder
{
    [MenuItem("Tools/Baseball Life/Create Demo Stadium")]
    public static void CreateDemoStadium()
    {
        if (!EditorUtility.DisplayDialog("Create Baseball Life demo",
            "This creates a new demo scene at Assets/Scenes/BaseballLifeDemo.unity. Continue?",
            "Create Scene", "Cancel")) return;

        GameObject root = new GameObject("BASEBALL LIFE 3D");
        Material grass = Mat("Grass", new Color(0.12f, 0.34f, 0.19f));
        Material dirt = Mat("Infield Dirt", new Color(0.48f, 0.29f, 0.16f));
        Material white = Mat("Lines", Color.white);
        Material dark = Mat("Stadium", new Color(0.07f, 0.10f, 0.14f));
        Material ballMat = Mat("Baseball", Color.white);
        Material blue = Mat("Uniform Blue", new Color(0.12f, 0.28f, 0.62f));
        Material red = Mat("Uniform Red", new Color(0.65f, 0.12f, 0.12f));

        MakeCube("Outfield Grass", new Vector3(0, -0.25f, 4), new Vector3(58, 0.5f, 62), grass, root.transform);
        MakeCube("Infield", new Vector3(0, 0.02f, 1.4f), new Vector3(28, 0.12f, 28), dirt, root.transform);

        MakeBase("Home Plate", new Vector3(0, 0.12f, 0), white, root.transform);
        MakeBase("First Base", new Vector3(9, 0.12f, 9), white, root.transform);
        MakeBase("Second Base", new Vector3(0, 0.12f, 18), white, root.transform);
        MakeBase("Third Base", new Vector3(-9, 0.12f, 9), white, root.transform);
        MakeCube("Pitcher's Mound", new Vector3(0, 0.28f, 12), new Vector3(3.4f, 0.45f, 3.4f), dirt, root.transform);

        for (int i = -1; i <= 1; i += 2)
        {
            MakeCube("Foul Line", new Vector3(i * 14, 0.02f, 14), new Vector3(0.08f, 0.04f, 42), white, root.transform);
            MakeCube("Dugout", new Vector3(i * 23, 1.2f, 1), new Vector3(8, 2.4f, 3), dark, root.transform);
            MakeCube("Stands", new Vector3(i * 25, 3.5f, 17), new Vector3(7, 7, 40), dark, root.transform);
        }

        GameObject pitcher = MakeCapsule("Pitcher", new Vector3(0, 1f, 13f), blue, root.transform);
        GameObject batter = MakeCapsule("Batter", new Vector3(-1.1f, 1f, -1.1f), red, root.transform);
        GameObject bat = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        bat.name = "Bat";
        bat.transform.SetParent(batter.transform);
        bat.transform.localPosition = new Vector3(0.48f, 0.48f, 0.15f);
        bat.transform.localRotation = Quaternion.Euler(0, 0, 72);
        bat.transform.localScale = new Vector3(0.075f, 0.68f, 0.075f);
        bat.GetComponent<Renderer>().sharedMaterial = Mat("Bat Wood", new Color(0.48f, 0.25f, 0.1f));

        GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "Baseball";
        ball.transform.localScale = Vector3.one * 0.24f;
        ball.GetComponent<Renderer>().sharedMaterial = ballMat;
        ball.SetActive(false);

        GameObject zone = GameObject.CreatePrimitive(PrimitiveType.Cube);
        zone.name = "ABS Strike Zone";
        zone.transform.position = new Vector3(0, 1.48f, 0.1f);
        zone.transform.localScale = new Vector3(0.84f, 1.15f, 0.05f);
        zone.GetComponent<Renderer>().sharedMaterial = Mat("ABS Overlay", new Color(0.1f, 0.8f, 0.95f, 0.18f));
        Object.DestroyImmediate(zone.GetComponent<Collider>());

        GameObject cam = new GameObject("Broadcast Camera");
        cam.tag = "MainCamera";
        Camera camera = cam.AddComponent<Camera>();
        cam.AddComponent<AudioListener>();
        cam.transform.position = new Vector3(0, 5.5f, -12f);
        cam.transform.rotation = Quaternion.Euler(12f, 0f, 0f);
        camera.fieldOfView = 62f;

        GameObject controllerObject = new GameObject("Game Controller");
        BaseballDemoController controller = controllerObject.AddComponent<BaseballDemoController>();
        controller.ball = ball.transform;
        controller.plate = GameObject.Find("Home Plate").transform;
        controller.strikeZone = zone.transform;
        controller.bat = bat.transform;
        controller.gameCamera = camera;

        GameObject lights = new GameObject("Stadium Lights");
        Light sun = lights.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.1f;
        lights.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.64f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.48f, 0.55f, 0.62f);
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.006f;

        string folder = "Assets/Scenes";
        if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder("Assets", "Scenes");
        string scenePath = folder + "/BaseballLifeDemo.unity";
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), scenePath);
        Selection.activeGameObject = controllerObject;
        EditorUtility.DisplayDialog("Scene created", "Demo stadium created. Press Play, then P to pitch and Space to swing.", "OK");
    }

    private static Material Mat(string name, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.name = name;
        material.color = color;
        return material;
    }

    private static GameObject MakeCube(string name, Vector3 pos, Vector3 scale, Material material, Transform parent)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.position = pos;
        obj.transform.localScale = scale;
        obj.transform.SetParent(parent);
        obj.GetComponent<Renderer>().sharedMaterial = material;
        return obj;
    }

    private static GameObject MakeCapsule(string name, Vector3 pos, Material material, Transform parent)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        obj.name = name;
        obj.transform.position = pos;
        obj.transform.SetParent(parent);
        obj.GetComponent<Renderer>().sharedMaterial = material;
        return obj;
    }

    private static void MakeBase(string name, Vector3 pos, Material material, Transform parent)
    {
        GameObject obj = MakeCube(name, pos, new Vector3(0.85f, 0.16f, 0.85f), material, parent);
        obj.transform.rotation = Quaternion.Euler(0, 45, 0);
    }
}
