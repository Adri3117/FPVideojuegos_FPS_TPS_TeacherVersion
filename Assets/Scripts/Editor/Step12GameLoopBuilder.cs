using StarterAssets;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

/// <summary>
/// Sets up Step 12 in Level1: ammo per weapon, ammo and health power-ups, the enemy spawn gate and the win screen.
/// It replaces the robots placed by hand with the gate. It can be run again.
/// Needs Step 10 (GameOverPanel). Menu: Tools > FPS TPS > Step 12 - Add Ammo, Power-ups, Spawn Gate and Win
/// </summary>
public static class Step12GameLoopBuilder
{
    private const string ScenePath = "Assets/Scenes/Level1.unity";
    private const string RootName = "Step12";

    [MenuItem("Tools/FPS TPS/Step 12 - Add Ammo, Power-ups, Spawn Gate and Win")]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        SetAmmo("Pistol", 30, 12);
        SetAmmo("MachineGun", 100, 40);
        SetAmmo("Sniper", 10, 4);

        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        Transform player = Object.FindAnyObjectByType<ThirdPersonController>().transform;
        if (!player.TryGetComponent(out PlayerAmmo ammo))
        {
            ammo = player.gameObject.AddComponent<PlayerAmmo>();
        }

        // Remove what a previous run created, and the robots placed by hand: the gate creates all 10.
        GameObject oldRoot = GameObject.Find(RootName);
        if (oldRoot != null)
        {
            Object.DestroyImmediate(oldRoot);
        }
        foreach (EnemyAI enemy in Object.FindObjectsByType<EnemyAI>(FindObjectsInactive.Include))
        {
            Object.DestroyImmediate(enemy.gameObject);
        }

        Transform root = new GameObject(RootName).transform;

        CreatePickup<AmmoPickup>(root, "AmmoPickup", OnNavMesh(player.position + player.right * 4f),
            CreateMaterial("AmmoPickup", new Color(1f, 0.8f, 0.1f)), false);
        CreatePickup<HealthPickup>(root, "HealthPickup", OnNavMesh(player.position - player.right * 4f),
            CreateMaterial("HealthPickup", new Color(0.1f, 0.9f, 0.3f)), true);

        EnemySpawnGate gate = CreateGate(root, player.position);
        CreateUI(player, ammo, gate);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Step 12 done. Move the pickups and the spawn gate if you want them somewhere else.");
    }

    private static void SetAmmo(string weapon, int max, int perPickup)
    {
        var asset = AssetDatabase.LoadAssetAtPath<WeaponSO>("Assets/ScriptableObjects/Weapons/" + weapon + ".asset");
        var serialized = new SerializedObject(asset);
        serialized.FindProperty("maxAmmo").intValue = max;
        serialized.FindProperty("ammoPerPickup").intValue = perPickup;
        serialized.ApplyModifiedProperties();
        EditorUtility.SetDirty(asset);
    }

    private static Vector3 OnNavMesh(Vector3 point)
    {
        return NavMesh.SamplePosition(point, out NavMeshHit hit, 10f, NavMesh.AllAreas) ? hit.position : point;
    }

    private static Material CreateMaterial(string materialName, Color color)
    {
        string path = "Assets/Materials/" + materialName + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, path);
        }

        material.SetColor("_BaseColor", color);
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", color * 2f);
        EditorUtility.SetDirty(material);
        return material;
    }

    // A box for ammo, a cross for health.
    private static void CreatePickup<T>(Transform root, string objectName, Vector3 position, Material material, bool cross)
        where T : PowerUpPickup
    {
        var pickup = new GameObject(objectName);
        pickup.transform.SetParent(root, false);
        pickup.transform.position = position;
        var trigger = pickup.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.center = Vector3.up * 0.8f;
        trigger.radius = 0.6f;
        pickup.AddComponent<SpinMotion>();

        var model = new GameObject("Model");
        model.transform.SetParent(pickup.transform, false);
        model.transform.localPosition = Vector3.up * 0.8f;
        model.AddComponent<HoverMotion>();

        if (cross)
        {
            CreateCube(model.transform, Vector3.zero, new Vector3(0.6f, 0.2f, 0.2f), material);
            CreateCube(model.transform, Vector3.zero, new Vector3(0.2f, 0.6f, 0.2f), material);
        }
        else
        {
            CreateCube(model.transform, Vector3.zero, new Vector3(0.5f, 0.3f, 0.35f), material);
        }

        var serialized = new SerializedObject(pickup.AddComponent<T>());
        serialized.FindProperty("model").objectReferenceValue = model;
        serialized.ApplyModifiedProperties();
    }

    // Only visual: without colliders, so it does not block the enemies.
    private static void CreateCube(Transform parent, Vector3 position, Vector3 scale, Material material)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Object.DestroyImmediate(cube.GetComponent<Collider>());
        cube.transform.SetParent(parent, false);
        cube.transform.localPosition = position;
        cube.transform.localScale = scale;
        cube.GetComponent<MeshRenderer>().sharedMaterial = material;
    }

    private static EnemySpawnGate CreateGate(Transform root, Vector3 playerPosition)
    {
        var gateObject = new GameObject("EnemySpawnGate");
        gateObject.transform.SetParent(root, false);
        gateObject.transform.position = OnNavMesh(playerPosition + Vector3.forward * 16f);
        Vector3 toPlayer = playerPosition - gateObject.transform.position;
        toPlayer.y = 0f;
        gateObject.transform.rotation = Quaternion.LookRotation(toPlayer);

        Material material = CreateMaterial("SpawnGate", new Color(0.8f, 0.1f, 0.9f));
        CreateCube(gateObject.transform, new Vector3(-1.2f, 1.25f, 0f), new Vector3(0.3f, 2.5f, 0.3f), material);
        CreateCube(gateObject.transform, new Vector3(1.2f, 1.25f, 0f), new Vector3(0.3f, 2.5f, 0.3f), material);
        CreateCube(gateObject.transform, new Vector3(0f, 2.65f, 0f), new Vector3(2.7f, 0.3f, 0.3f), material);

        var gate = gateObject.AddComponent<EnemySpawnGate>();
        var serialized = new SerializedObject(gate);
        serialized.FindProperty("enemyPrefab").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/HoveringRobot.prefab").GetComponent<EnemyHealth>();
        serialized.FindProperty("spawnPoint").objectReferenceValue = gateObject.transform;
        serialized.FindProperty("totalEnemies").intValue = 10;
        serialized.ApplyModifiedProperties();
        return gate;
    }

    private static void CreateUI(Transform player, PlayerAmmo ammo, EnemySpawnGate gate)
    {
        Transform canvas = GameObject.Find("OverlayCanvas").transform;
        foreach (string objectName in new[] { "AmmoText", "EnemyCounter", "WinPanel" })
        {
            Transform old = canvas.Find(objectName);
            if (old != null)
            {
                Object.DestroyImmediate(old.gameObject);
            }
        }

        // The You Win panel is a copy of the Game Over panel: its button already works in the copy.
        Transform gameOverPanel = canvas.Find("GameOverPanel");
        GameObject winPanel = Object.Instantiate(gameOverPanel.gameObject, canvas);
        winPanel.name = "WinPanel";
        Text title = winPanel.transform.Find("Title").GetComponent<Text>();
        title.text = "YOU WIN!";
        title.color = new Color(0.3f, 1f, 0.4f);

        var ammoDisplay = CreateText(canvas, "AmmoText", title.font, Vector2.right, new Vector2(-30f, 130f),
            TextAnchor.LowerRight).AddComponent<AmmoDisplay>();
        var serializedAmmo = new SerializedObject(ammoDisplay);
        serializedAmmo.FindProperty("inventory").objectReferenceValue = player.GetComponent<WeaponInventory>();
        serializedAmmo.FindProperty("ammo").objectReferenceValue = ammo;
        serializedAmmo.ApplyModifiedProperties();

        var counter = CreateText(canvas, "EnemyCounter", title.font, new Vector2(0.5f, 1f), new Vector2(0f, -30f),
            TextAnchor.UpperCenter).AddComponent<EnemyCounter>();
        var serializedCounter = new SerializedObject(counter);
        serializedCounter.FindProperty("gate").objectReferenceValue = gate;
        serializedCounter.FindProperty("playerHealth").objectReferenceValue = player.GetComponent<PlayerHealth>();
        serializedCounter.FindProperty("winScreen").objectReferenceValue = winPanel.GetComponent<GameOverScreen>();
        serializedCounter.ApplyModifiedProperties();

        // The final panels are drawn on top of everything.
        gameOverPanel.SetAsLastSibling();
        winPanel.transform.SetAsLastSibling();
    }

    // Anchor and pivot in the same corner (or edge) of the screen.
    private static GameObject CreateText(Transform canvas, string objectName, Font font, Vector2 anchor,
        Vector2 position, TextAnchor alignment)
    {
        var textObject = new GameObject(objectName, typeof(RectTransform));
        textObject.layer = canvas.gameObject.layer;
        textObject.transform.SetParent(canvas, false);

        var rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(500f, 50f);

        var text = textObject.AddComponent<Text>();
        text.font = font;
        text.fontSize = 36;
        text.fontStyle = FontStyle.Bold;
        text.alignment = alignment;
        text.color = Color.white;
        text.raycastTarget = false;
        return textObject;
    }
}
