using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class MuseumRestorerSceneSetup
{
    private const string RootName = "MuseumRestorer";
    private const string ObjectsRootName = "ScreenshotObjects";

    [MenuItem("Museum Restorer/Create Persistent Scene Objects")]
    public static void CreatePersistentSceneObjects()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog(
                "Museum Restorer",
                "Stop Play Mode before creating scene objects.",
                "OK");
            return;
        }

        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || !scene.isLoaded)
        {
            EditorUtility.DisplayDialog(
                "Museum Restorer",
                "Open the MuseumRestorer scene first.",
                "OK");
            return;
        }

        GameObject sceneRoot = GameObject.Find(RootName);
        if (sceneRoot == null)
            sceneRoot = new GameObject(RootName);

        GameObject oldRoot = GameObject.Find(ObjectsRootName);
        if (oldRoot != null)
            Undo.DestroyObjectImmediate(oldRoot);

        GameObject objectsRoot = new GameObject(ObjectsRootName);
        Undo.RegisterCreatedObjectUndo(objectsRoot, "Create Museum Restorer scene objects");
        objectsRoot.transform.SetParent(sceneRoot.transform, false);

        GameObject player = CreatePrimitive(
            "Player", PrimitiveType.Sphere, objectsRoot.transform,
            new Vector3(-3.2f, 0.6f, 0f), new Vector3(0.8f, 0.8f, 0.8f),
            new Color(0.95f, 0.72f, 0.22f));
        player.AddComponent<PlayerController>();

        GameObject board = new GameObject("MuseumBoard");
        Undo.RegisterCreatedObjectUndo(board, "Create Museum Board");
        board.transform.SetParent(objectsRoot.transform, false);
        board.transform.localPosition = Vector3.zero;
        board.AddComponent<BoardController>();

        GameObject authenticGroup = CreateGroup("AuthenticArtifacts", board.transform);
        GameObject authentic = CreatePrimitive(
            "AuthenticArtifact_Sample", PrimitiveType.Cube, authenticGroup.transform,
            new Vector3(-1.3f, 0.2f, 0f), new Vector3(0.75f, 0.75f, 0.25f),
            new Color(0.34f, 0.76f, 0.60f));
        Artifact authenticArtifact = authentic.AddComponent<Artifact>();
        authenticArtifact.SetType(ArtifactType.Authentic);

        GameObject fakeGroup = CreateGroup("FakeArtifacts", board.transform);
        GameObject fake = CreatePrimitive(
            "FakeArtifact_Sample", PrimitiveType.Cylinder, fakeGroup.transform,
            new Vector3(0.0f, 0.2f, 0f), new Vector3(0.65f, 0.65f, 0.25f),
            new Color(0.84f, 0.34f, 0.32f));
        Artifact fakeArtifact = fake.AddComponent<Artifact>();
        fakeArtifact.SetType(ArtifactType.Fake);
        fake.AddComponent<Hazard>();

        GameObject wallsGroup = CreateGroup("Walls", board.transform);
        CreatePrimitive(
            "MuseumWall_Sample", PrimitiveType.Cube, wallsGroup.transform,
            new Vector3(1.7f, 0.2f, 0f), new Vector3(0.35f, 2.2f, 0.35f),
            new Color(0.38f, 0.42f, 0.50f));

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Selection.activeGameObject = objectsRoot;
        if (SceneView.lastActiveSceneView != null)
            SceneView.lastActiveSceneView.FrameSelected();

        Debug.Log("Museum Restorer: persistent screenshot objects were created and the scene was saved.");
        EditorUtility.DisplayDialog(
            "Museum Restorer",
            "Scene objects were created and saved. They will remain in the scene after Play Mode stops.",
            "OK");
    }

    private static GameObject CreateGroup(string name, Transform parent)
    {
        GameObject group = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(group, "Create " + name);
        group.transform.SetParent(parent, false);
        return group;
    }

    private static GameObject CreatePrimitive(
        string name,
        PrimitiveType primitiveType,
        Transform parent,
        Vector3 localPosition,
        Vector3 localScale,
        Color color)
    {
        GameObject instance = GameObject.CreatePrimitive(primitiveType);
        Undo.RegisterCreatedObjectUndo(instance, "Create " + name);
        instance.name = name;
        instance.transform.SetParent(parent, false);
        instance.transform.localPosition = localPosition;
        instance.transform.localScale = localScale;

        Renderer renderer = instance.GetComponent<Renderer>();
        if (renderer != null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Standard");

            if (shader != null)
            {
                Material material = new Material(shader);
                material.name = name + "_Material";
                material.color = color;
                renderer.sharedMaterial = material;
            }
        }

        return instance;
    }
}
