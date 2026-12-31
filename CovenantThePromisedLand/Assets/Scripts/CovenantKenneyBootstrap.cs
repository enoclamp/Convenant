using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class CovenantKenneyBootstrap : MonoBehaviour
{
    private Transform kenneyCharacter;
    private Animation legacyAnimation;
    private AnimationClip idleClip;
    private AnimationClip walkClip;
    private AnimationClip runClip;
    private AnimationClip jumpClip;
    private AnimationClip attackClip;
    private float centralFireDistance;
    private float trainingDistance;

    private void Start()
    {
        ValidateResources();
        StartCoroutine(SpawnCharactersWhenPlayerExists());
        SpawnNature();
        SpawnProps();
        BuildAtmosphere();
    }

    private IEnumerator SpawnCharactersWhenPlayerExists()
    {
        Transform player = null;
        float timeout = 5f;
        while (player == null && timeout > 0f)
        {
            player = GameObject.Find("Azriel - Low-poly Action Figure")?.transform;
            timeout -= Time.unscaledDeltaTime;
            yield return null;
        }
        if (player != null) SpawnCharacters(player);
    }

    private void Update()
    {
        UpdateObjectiveDistances();

        if (kenneyCharacter == null) return;

        if (Keyboard.current != null)
        {
            bool moving = Keyboard.current.wKey.isPressed || Keyboard.current.sKey.isPressed ||
                          Keyboard.current.aKey.isPressed || Keyboard.current.dKey.isPressed ||
                          Keyboard.current.upArrowKey.isPressed || Keyboard.current.downArrowKey.isPressed ||
                          Keyboard.current.leftArrowKey.isPressed || Keyboard.current.rightArrowKey.isPressed;
            bool running = moving && Keyboard.current.leftShiftKey.isPressed;

            if (Keyboard.current.spaceKey.wasPressedThisFrame && jumpClip != null)
                legacyAnimation.CrossFade("jump", 0.12f);
            else if (moving && running && runClip != null)
                legacyAnimation.CrossFade("run", 0.12f);
            else if (moving && walkClip != null)
                legacyAnimation.CrossFade("walk", 0.12f);
            else if (idleClip != null)
                legacyAnimation.CrossFade("idle", 0.12f);
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && attackClip != null)
            legacyAnimation.CrossFade("attack", 0.08f);
    }

    private void UpdateObjectiveDistances()
    {
        Transform player = GameObject.Find("Azriel - Low-poly Action Figure")?.transform;
        if (player == null) return;
        Transform fire = GameObject.Find("Sinai Camp / Central Fire")?.transform;
        Transform training = GameObject.Find("Sinai Camp / Training Clearing")?.transform;
        if (fire != null) centralFireDistance = Vector3.Distance(player.position, fire.position);
        if (training != null) trainingDistance = Vector3.Distance(player.position, training.position);
    }

    private void OnGUI()
    {
        float width = 410f;
        GUIStyle title = new GUIStyle(GUI.skin.label);
        title.fontSize = 15;
        title.fontStyle = FontStyle.Bold;
        title.normal.textColor = new Color(1f, 0.76f, 0.42f);

        GUIStyle objective = new GUIStyle(GUI.skin.label);
        objective.fontSize = 18;
        objective.fontStyle = FontStyle.Bold;
        objective.normal.textColor = Color.white;
        objective.wordWrap = true;

        GUI.Box(new Rect(24f, 24f, width, 86f), "");
        GUI.Label(new Rect(42f, 36f, width - 36f, 24f), "CURRENT OBJECTIVE", title);

        string objectiveText = centralFireDistance > 5f
            ? "Walk to the central campfire"
            : trainingDistance > 8f
                ? "Travel to the training clearing"
                : "Practice sword strikes on the training dummies";
        GUI.Label(new Rect(42f, 66f, width - 52f, 38f), objectiveText, objective);

        GUI.Box(new Rect(Screen.width - 310f, Screen.height - 96f, 286f, 72f), "");
        GUI.Label(new Rect(Screen.width - 292f, Screen.height - 82f, 250f, 48f),
            "WASD Move   SHIFT Run\nSPACE Jump   MOUSE Look\nLMB Strike   RMB Block   ESC Unlock", objective);
    }

    private void ValidateResources()
    {
        string[] required =
        {
            "Kenney/Characters/character-medium",
            "Kenney/Nature/tent_detailedOpen",
            "Kenney/Nature/tent_detailedClosed",
            "Kenney/Nature/tent_smallOpen",
            "Kenney/Nature/tent_smallClosed",
            "Kenney/Props/barrels",
            "Kenney/Props/detail-crate",
            "Kenney/Props/fence-wood",
            "Kenney/Props/tableRound",
            "Kenney/Props/chair"
        };

        foreach (string path in required)
        {
            if (Resources.Load<Object>(path) == null)
                Debug.LogWarning("Missing Kenney resource: " + path);
        }
    }

    private void BuildAtmosphere()
    {
        GameObject atmosphere = new GameObject("Sinai / Camp Atmosphere");
        Light sun = atmosphere.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.color = new Color(1f, 0.68f, 0.44f);
        sun.intensity = 1.25f;
        sun.transform.rotation = Quaternion.Euler(38f, -28f, 0f);
        RenderSettings.sun = sun;
        RenderSettings.ambientLight = new Color(0.46f, 0.40f, 0.36f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.34f, 0.24f, 0.28f);
        RenderSettings.fogDensity = 0.006f;
    }

    private void SpawnCharacters(Transform player)
    {
        GameObject model = Resources.Load<GameObject>("Kenney/Characters/character-medium");
        if (model == null) return;

        Vector3[] positions =
        {
            new Vector3(0f, 0.1f, -2f),
            new Vector3(-3f, 0.1f, -1f),
            new Vector3(3f, 0.1f, 1f),
            new Vector3(6f, 0.1f, -3f)
        };

        for (int i = 0; i < positions.Length; i++)
        {
            GameObject character = Instantiate(model, positions[i], Quaternion.Euler(0f, i == 0 ? 180f : Random.Range(-35f, 35f), 0f));
            character.name = i == 0 ? "Azriel / Kenney Character" : "Sinai Villager " + i;
            character.transform.localScale = Vector3.one * (i == 0 ? 1.25f : 1.05f);

            if (i == 0)
            {
                kenneyCharacter = character.transform;
                kenneyCharacter.SetParent(player, false);
                kenneyCharacter.localPosition = Vector3.zero;
                kenneyCharacter.localRotation = Quaternion.Euler(0f, 180f, 0f);
                foreach (string primitiveName in new[]
                {
                    "Azriel Ink Silhouette", "Azriel Tunic", "Azriel Head", "Azriel Hair",
                    "Left Arm", "Right Arm", "Left Leg", "Right Leg", "Covenant Sword", "Leather Shield"
                })
                {
                    Transform part = player.Find(primitiveName);
                    if (part != null) part.gameObject.SetActive(false);
                }

                legacyAnimation = character.AddComponent<Animation>();
                legacyAnimation.playAutomatically = false;
                AddClips(character);
            }
        }
    }

    private void AddClips(GameObject character)
    {
        idleClip = LoadClip("idle");
        walkClip = LoadClip("walk");
        runClip = LoadClip("run");
        jumpClip = LoadClip("jump");
        attackClip = LoadClip("attack");

        foreach (var entry in new[]
        {
            ("idle", idleClip), ("walk", walkClip), ("run", runClip),
            ("jump", jumpClip), ("attack", attackClip)
        })
        {
            if (entry.Item2 == null) continue;
            legacyAnimation.AddClip(entry.Item2, entry.Item1);
            AnimationState state = legacyAnimation[entry.Item1];
            state.wrapMode = entry.Item1 == "idle" || entry.Item1 == "walk" || entry.Item1 == "run"
                ? WrapMode.Loop : WrapMode.Once;
        }

        if (idleClip != null) legacyAnimation.Play("idle");
    }

    private AnimationClip LoadClip(string name)
    {
        foreach (AnimationClip clip in Resources.LoadAll<AnimationClip>("Kenney/Animations"))
        {
            if (clip.name.ToLowerInvariant().Contains(name)) return clip;
        }
        return null;
    }

    private void SpawnNature()
    {
        string[] names =
        {
            "rock_smallA", "rock_smallFlatB", "rock_largeA", "cliff_large_rock",
            "plant_bush", "plant_bushSmall", "plant_bushLarge", "grass_large",
            "flower_purpleA", "flower_yellowC", "log", "campfire_logs"
        };

        Random.InitState(31415);
        foreach (string name in names)
        {
            GameObject model = Resources.Load<GameObject>("Kenney/Nature/" + name);
            if (model == null) continue;

            int count = name.StartsWith("rock") || name.StartsWith("cliff") ? 5 :
                        name.StartsWith("plant") || name.StartsWith("grass") ? 7 :
                        name.StartsWith("flower") ? 4 : 2;

            for (int i = 0; i < count; i++)
            {
                Vector3 position = new Vector3(Random.Range(-22f, 22f), 0f, Random.Range(-18f, 22f));
                if (position.magnitude < 7f) position += position.normalized * 9f;
                GameObject instance = Instantiate(model, position, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
                instance.name = "Kenney / " + name;
                foreach (Renderer renderer in instance.GetComponentsInChildren<Renderer>(true))
                {
                    renderer.receiveShadows = false;
                    renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                }
                float scale = name.StartsWith("cliff") ? Random.Range(0.8f, 1.4f) : Random.Range(0.6f, 1.35f);
                instance.transform.localScale = Vector3.one * scale;
                instance.isStatic = true;
            }
        }
    }

    private void SpawnProps()
    {
        foreach (GameObject tent in GameObject.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
        {
            if (tent.name == "Low-poly Canvas Tent") tent.SetActive(false);
        }

        Vector3[] detailedPositions =
        {
            new Vector3(-7f, 0f, 3f), new Vector3(7f, 0f, 4f),
            new Vector3(-9f, 0f, -8f), new Vector3(10f, 0f, -7f)
        };

        for (int i = 0; i < detailedPositions.Length; i++)
        {
            string resource = i % 2 == 0 ? "Kenney/Nature/tent_detailedOpen" : "Kenney/Nature/tent_detailedClosed";
            GameObject tent = Spawn(resource, detailedPositions[i], i == 1 ? 1.25f : 1.1f, Quaternion.Euler(0f, i * 37f, 0f));
            if (tent != null) tent.name = "Sinai Camp Tent / " + (i + 1);
        }

        Vector3[] familyPositions =
        {
            new Vector3(-15f, 0f, -1f), new Vector3(-14f, 0f, 8f),
            new Vector3(15f, 0f, 1f), new Vector3(14f, 0f, 10f)
        };

        for (int i = 0; i < familyPositions.Length; i++)
        {
            GameObject tent = Spawn(i % 2 == 0
                ? "Kenney/Nature/tent_smallOpen" : "Kenney/Nature/tent_smallClosed",
                familyPositions[i], 0.9f, Quaternion.Euler(0f, i * 51f - 12f, 0f));
            if (tent != null) tent.name = "Sinai Family Tent / " + (i + 1);
        }

        GameObject centralFire = Spawn("Kenney/Nature/campfire_logs", new Vector3(-2f, 0f, -4f), 1.25f, Quaternion.identity);
        if (centralFire != null)
        {
            centralFire.name = "Sinai Camp / Central Fire";
            Light fireLight = centralFire.AddComponent<Light>();
            fireLight.type = LightType.Point;
            fireLight.color = new Color(1f, 0.36f, 0.12f);
            fireLight.intensity = 3.5f;
            fireLight.range = 12f;
            fireLight.transform.localPosition = Vector3.up * 1.2f;
        }

        GameObject training = new GameObject("Sinai Camp / Training Clearing");
        training.transform.position = new Vector3(4f, 0f, 8f);
        Spawn("Kenney/Nature/rock_smallFlatB", new Vector3(3f, 0.02f, 8f), 1f, Quaternion.identity)?.SetActive(false);

        for (int i = -2; i <= 2; i++)
        {
            Vector3 fencePosition = new Vector3(i * 2.2f, 0f, 15f);
            GameObject fence = Spawn("Kenney/Props/fence-wood", fencePosition, 1f, Quaternion.identity);
            if (fence != null) fence.name = "Sinai Camp / Boundary Fence " + i;
        }

        for (int i = -2; i <= 2; i++)
        {
            Vector3 fencePosition = new Vector3(18f, 0f, i * 2.2f);
            GameObject fence = Spawn("Kenney/Props/fence-wood", fencePosition, 1f, Quaternion.Euler(0f, 90f, 0f));
            if (fence != null) fence.name = "Sinai East / Boundary Fence " + i;
        }

        Spawn("Kenney/Props/barrels", new Vector3(-11f, 0f, -5f), 1.2f);
        Spawn("Kenney/Props/detail-crate", new Vector3(-9f, 0f, -4f), 1f);
        Spawn("Kenney/Props/detail-crate", new Vector3(11f, 0f, -6f), 1f);

        Spawn("Kenney/Props/tableRound", new Vector3(-8f, 0f, 3f), 1f);
        Spawn("Kenney/Props/chair", new Vector3(-7f, 0f, 4f), 1f);

        foreach (string name in new[] { "apple", "banana", "bread" })
            Spawn("Kenney/Food/" + name, new Vector3(Random.Range(-9f, 9f), 0.7f, Random.Range(-7f, 7f)), 1.5f);
    }

    private GameObject Spawn(string resourcePath, Vector3 position, float scale, Quaternion? rotation = null)
    {
        GameObject model = Resources.Load<GameObject>(resourcePath);
        if (model == null) return null;
        Quaternion modelRotation = rotation ?? Quaternion.identity;
        GameObject instance = Instantiate(model, position, modelRotation);
        instance.transform.localScale = Vector3.one * scale;
        instance.name = "Kenney / " + model.name;
        return instance;
    }

    private void Spawn(string resourcePath, Vector3 position, float scale)
    {
        Spawn(resourcePath, position, scale, null);
    }
}
