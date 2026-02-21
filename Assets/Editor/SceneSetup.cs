using UnityEngine;
using UnityEditor;

/// <summary>
/// Editor menu to set up the Rolling Ball game scene: ground, player, walls, camera, and obstacles.
/// Run from menu: Tools > VibeRolling > Setup Rolling Ball Scene
/// </summary>
public static class SceneSetup
{
    private const string MenuPath = "Tools/VibeRolling/Setup Rolling Ball Scene";
    private const string BuildSettingsMenuPath = "Tools/VibeRolling/Configure Build (Landscape + Bundle ID)";
    private const string PhysicsFolder = "Assets/Physics";
    private const string BallMaterialPath = "Assets/Physics/BallPhysicMaterial.asset";

    [MenuItem(MenuPath)]
    public static void SetupScene()
    {
        // 1. Ground plane
        GameObject ground = GameObject.Find("Ground");
        if (ground == null)
        {
            ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = new Vector3(2f, 1f, 2f); // 20x20 unit plane
            Undo.RegisterCreatedObjectUndo(ground, "Create Ground");
        }

        // 2. PhysicMaterial for ball
        PhysicsMaterial ballMaterial = EnsureBallPhysicMaterial();

        // 3. Player (Sphere with Rigidbody + PlayerController)
        GameObject player = GameObject.Find("Player");
        if (player == null)
        {
            player = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            player.name = "Player";
            player.transform.position = new Vector3(0f, 0.5f, 0f);
            player.transform.localScale = Vector3.one;

            var rb = player.AddComponent<Rigidbody>();
            rb.mass = 1f;
            rb.linearDamping = 0.5f;
            rb.angularDamping = 0.5f;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

            var col = player.GetComponent<Collider>();
            if (col != null && ballMaterial != null)
                col.material = ballMaterial;

            player.AddComponent<PlayerController>();
            Undo.RegisterCreatedObjectUndo(player, "Create Player");
        }

        // 4. Main Camera + FollowCamera
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            cam = camObj.AddComponent<Camera>();
            camObj.AddComponent<AudioListener>();
            cam.clearFlags = CameraClearFlags.Skybox;
            Undo.RegisterCreatedObjectUndo(camObj, "Create Main Camera");
        }

        var follow = cam.GetComponent<FollowCamera>();
        if (follow == null)
            follow = cam.gameObject.AddComponent<FollowCamera>();
        SerializedObject so = new SerializedObject(follow);
        so.FindProperty("target").objectReferenceValue = player.transform;
        so.ApplyModifiedPropertiesWithoutUndo();

        // Position camera above and behind player
        cam.transform.position = new Vector3(0f, 12f, 8f);
        cam.transform.LookAt(new Vector3(0f, 1f, 0f));

        // 5. Walls container and 4 walls
        GameObject wallsRoot = GameObject.Find("Walls");
        if (wallsRoot == null)
        {
            wallsRoot = new GameObject("Walls");
            Undo.RegisterCreatedObjectUndo(wallsRoot, "Create Walls");
        }

        float halfPlane = 10f;  // plane scale 2 => half size 10
        float wallHeight = 3f;
        float wallThickness = 1f;
        string[] wallNames = { "WallNorth", "WallSouth", "WallEast", "WallWest" };
        Vector3[] positions = {
            new Vector3(0f, wallHeight * 0.5f, halfPlane + wallThickness * 0.5f),
            new Vector3(0f, wallHeight * 0.5f, -halfPlane - wallThickness * 0.5f),
            new Vector3(halfPlane + wallThickness * 0.5f, wallHeight * 0.5f, 0f),
            new Vector3(-halfPlane - wallThickness * 0.5f, wallHeight * 0.5f, 0f)
        };
        Vector3[] scales = {
            new Vector3(halfPlane * 2f + wallThickness * 2f, wallHeight, wallThickness),
            new Vector3(halfPlane * 2f + wallThickness * 2f, wallHeight, wallThickness),
            new Vector3(wallThickness, wallHeight, halfPlane * 2f + wallThickness * 2f),
            new Vector3(wallThickness, wallHeight, halfPlane * 2f + wallThickness * 2f)
        };

        for (int i = 0; i < 4; i++)
        {
            Transform t = wallsRoot.transform.Find(wallNames[i]);
            if (t != null) continue;
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = wallNames[i];
            wall.transform.SetParent(wallsRoot.transform);
            wall.transform.position = positions[i];
            wall.transform.localScale = scales[i];
            Object.DestroyImmediate(wall.GetComponent<Collider>());
            wall.AddComponent<BoxCollider>();
            Undo.RegisterCreatedObjectUndo(wall, "Create Wall");
        }

        // 6. Obstacle spawner
        GameObject spawnerObj = GameObject.Find("ObstacleSpawner");
        if (spawnerObj == null)
        {
            spawnerObj = new GameObject("ObstacleSpawner");
            var spawner = spawnerObj.AddComponent<ObstacleSpawner>();
            SerializedObject spawnerSo = new SerializedObject(spawner);
            spawnerSo.FindProperty("areaCenter").objectReferenceValue = ground.transform;
            spawnerSo.FindProperty("areaSize").vector2Value = new Vector2(8f, 8f);
            spawnerSo.FindProperty("obstacleCount").intValue = 8;
            spawnerSo.ApplyModifiedPropertiesWithoutUndo();
            Undo.RegisterCreatedObjectUndo(spawnerObj, "Create ObstacleSpawner");
        }

        // 7. Mobile settings (frame rate, etc.)
        GameObject bootstrap = GameObject.Find("GameBootstrap");
        if (bootstrap == null)
        {
            bootstrap = new GameObject("GameBootstrap");
            bootstrap.AddComponent<MobileSettings>();
            Undo.RegisterCreatedObjectUndo(bootstrap, "Create GameBootstrap");
        }

        Debug.Log("VibeRolling scene setup complete. Use Play to test. On device, tilt to move; in Editor use WASD.");
        Selection.activeGameObject = player;
    }

    private static void EnsurePhysicsFolder()
    {
        if (AssetDatabase.IsValidFolder("Assets/Physics"))
            return;
        if (!AssetDatabase.IsValidFolder("Assets"))
            return;
        AssetDatabase.CreateFolder("Assets", "Physics");
    }

    private static PhysicsMaterial EnsureBallPhysicMaterial()
    {
        var existing = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(BallMaterialPath);
        if (existing != null)
            return existing;

        EnsurePhysicsFolder();
        var mat = new PhysicsMaterial("BallPhysicMaterial")
        {
            dynamicFriction = 0.4f,
            staticFriction = 0.4f,
            bounciness = 0.2f,
            frictionCombine = PhysicsMaterialCombine.Average,
            bounceCombine = PhysicsMaterialCombine.Average
        };
        AssetDatabase.CreateAsset(mat, BallMaterialPath);
        AssetDatabase.SaveAssets();
        return mat;
    }

    /// <summary>
    /// Locks orientation to Landscape and sets a default Bundle Identifier for iOS/Android.
    /// Edit the bundleId constant below for your app, then run: Tools > VibeRolling > Configure Build
    /// </summary>
    [MenuItem(BuildSettingsMenuPath)]
    public static void ConfigureBuildSettings()
    {
        // Edit this for your app
        const string bundleId = "com.yourcompany.viberolling";

        // Lock to landscape
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;

        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, bundleId);
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, bundleId);

        Debug.Log($"Build settings updated: Orientation = Landscape, Bundle ID = {bundleId}. You can change Bundle ID in Edit > Project Settings > Player.");
    }
}
