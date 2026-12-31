using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CovenantGame : MonoBehaviour
{
    private readonly List<Transform> herbs = new List<Transform>();
    private readonly List<NpcTarget> npcs = new List<NpcTarget>();
    private readonly bool[] patrolMarkers = new bool[3];
    private CharacterController controller;
    private Transform player;
    private Transform cameraPivot;
    private Transform childMarker;
    private Material sandMaterial;
    private Material tentMaterial;
    private Material darkMaterial;
    private Material skinMaterial;
    private Material clothMaterial;
    private Material leafMaterial;
    private string objective = "Report to Joshua at the center of camp";
    private string message = "A PEOPLE WITHOUT A HOME   /   SINAI, NIGHTFALL";
    private string nearbyName = "";
    private float messageTimer = 5f;
    private float yaw;
    private float pitch = 12f;
    private float walkTime;
    private int herbsCollected;
    private int questStage;
    private int markersVisited;
    private int trainingRounds;
    private bool childFound;
    private bool patrolComplete;
    private bool guardReady;
    private bool cursorLocked;
    private bool trainingMode;
    private bool dialogueOpen;
    private int dialogueChoice;

    private void Start()
    {
        Application.targetFrameRate = 60;
        Cursor.lockState = CursorLockMode.None;
        BuildMaterials();
        BuildWorld();
        BuildPlayer();
        RenderSettings.ambientLight = new Color(0.49f, 0.43f, 0.38f);
        ShowMessage("A PEOPLE WITHOUT A HOME   /   SINAI, NIGHTFALL", 5f);
    }

    private void BuildMaterials()
    {
        sandMaterial = MakeMaterial("Dune / sun-baked ochre", new Color(0.68f, 0.40f, 0.20f));
        tentMaterial = MakeMaterial("Canvas / pale clay", new Color(0.89f, 0.70f, 0.48f));
        darkMaterial = MakeMaterial("Ink / deep plum", new Color(0.13f, 0.10f, 0.15f));
        skinMaterial = MakeMaterial("Skin / warm umber", new Color(0.50f, 0.29f, 0.19f));
        clothMaterial = MakeMaterial("Cloak / pomegranate", new Color(0.63f, 0.18f, 0.20f));
        leafMaterial = MakeMaterial("Herbs / desert teal", new Color(0.28f, 0.53f, 0.39f));
        Texture2D dots = MakeHalftoneTexture();
        sandMaterial.mainTexture = dots;
        sandMaterial.mainTextureScale = new Vector2(28f, 28f);
        tentMaterial.mainTexture = dots;
        tentMaterial.mainTextureScale = new Vector2(2f, 2f);
    }

    private Material MakeMaterial(string materialName, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Simple Lit");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader) { name = materialName, color = color };
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0f);
        return material;
    }

    private Texture2D MakeHalftoneTexture()
    {
        const int size = 32;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.name = "Printed halftone dots";
        texture.wrapMode = TextureWrapMode.Repeat;
        texture.filterMode = FilterMode.Point;
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float dx = (x - 15.5f) / 15.5f;
            float dy = (y - 15.5f) / 15.5f;
            float dot = dx * dx + dy * dy < 0.11f ? 0.14f : 1f;
            texture.SetPixel(x, y, new Color(dot, dot, dot, 1f));
        }
        texture.Apply();
        return texture;
    }

    private void BuildWorld()
    {
        RenderSettings.skybox = null;
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.23f, 0.17f, 0.25f);
        RenderSettings.fogDensity = 0.008f;
        GameObject ground = CreatePrimitive("The wilderness", PrimitiveType.Plane, new Vector3(0f, -0.15f, 0f), new Vector3(16f, 1f, 16f), sandMaterial);
        ground.isStatic = true;
        CreatePrimitive("Distant ridge / west", PrimitiveType.Cube, new Vector3(-42f, 8f, 4f), new Vector3(22f, 18f, 60f), darkMaterial).transform.rotation = Quaternion.Euler(0f, 0f, -12f);
        CreatePrimitive("Distant ridge / east", PrimitiveType.Cube, new Vector3(44f, 10f, -12f), new Vector3(24f, 21f, 65f), darkMaterial).transform.rotation = Quaternion.Euler(0f, 0f, 10f);
        CreatePrimitive("Mount Sinai", PrimitiveType.Cube, new Vector3(2f, 18f, 92f), new Vector3(70f, 40f, 30f), new Material(sandMaterial) { color = new Color(0.42f, 0.28f, 0.31f) }).transform.rotation = Quaternion.Euler(0f, 0f, -5f);

        Light sun = new GameObject("Last light").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.color = new Color(1f, 0.65f, 0.42f);
        sun.intensity = 1.25f;
        sun.transform.rotation = Quaternion.Euler(35f, -28f, 0f);
        RenderSettings.sun = sun;

        BuildTent("Joshua's tent", new Vector3(0f, 0f, 5f), new Color(0.83f, 0.62f, 0.42f));
        BuildTent("Neria's healing tent", new Vector3(-8f, 0f, 1f), new Color(0.80f, 0.71f, 0.56f));
        BuildTent("Joram's tent", new Vector3(8f, 0f, -1f), new Color(0.70f, 0.47f, 0.36f));
        BuildTent("Malachi's tent", new Vector3(-6f, 0f, -8f), new Color(0.87f, 0.76f, 0.60f));
        BuildTent("Caleb's tent", new Vector3(7f, 0f, -9f), new Color(0.80f, 0.61f, 0.44f));
        BuildTent("Family tent", new Vector3(-16f, 0f, -9f), new Color(0.75f, 0.56f, 0.43f));
        BuildTent("Weaver's tent", new Vector3(17f, 0f, 8f), new Color(0.83f, 0.68f, 0.51f));
        BuildTent("Cook's tent", new Vector3(16f, 0f, -16f), new Color(0.78f, 0.63f, 0.52f));

        BuildNpc("Joshua", new Vector3(0f, 0f, 1.7f), darkMaterial, "The trumpet sounded. We patrol the edge of camp before the night is through.");
        BuildNpc("Neria", new Vector3(-8f, 0f, -1.5f), leafMaterial, "Three sprigs of desert hyssop will help the families who are ill.");
        BuildNpc("Caleb", new Vector3(3f, 0f, 7f), clothMaterial, "A steady guard is worth more than a fierce swing. Come, let us train.");
        BuildNpc("Malachi", new Vector3(-5f, 0f, -10f), new Material(clothMaterial) { color = new Color(0.24f, 0.37f, 0.48f) }, "I was looking for the child. Small footprints lead toward the eastern ridge.");
        BuildNpc("Joram", new Vector3(8f, 0f, -3.5f), new Material(clothMaterial) { color = new Color(0.46f, 0.29f, 0.22f) }, "A shield is only useful when the arm behind it stays calm.");

        CreateCampfire(new Vector3(1.8f, 0f, -3.5f));
        CreateCampfire(new Vector3(-14f, 0f, 6f));
        CreateCampfire(new Vector3(14f, 0f, 2f));
        CreateWaterJars(new Vector3(-11f, 0f, -5f));
        CreateWaterJars(new Vector3(11f, 0f, 9f));
        CreateRockScatter();
        CreateHerb(new Vector3(-12f, 0f, 0f));
        CreateHerb(new Vector3(-15f, 0f, 4f));
        CreateHerb(new Vector3(-10f, 0f, 7f));
        BuildMissingChild();
        BuildBoundaryMarkers();
    }

    private void BuildTent(string tentName, Vector3 position, Color color)
    {
        Material canvas = new Material(tentMaterial) { color = color, name = tentName + " canvas" };
        GameObject tent = new GameObject(tentName);
        tent.transform.position = position;
        GameObject body = CreatePrimitive("Ink silhouette", PrimitiveType.Cube, position + new Vector3(0f, 1.05f, 0f), new Vector3(3.65f, 2.25f, 3f), darkMaterial);
        body.transform.SetParent(tent.transform, true);
        GameObject canvasBody = CreatePrimitive("Canvas", PrimitiveType.Cube, position + new Vector3(0f, 1.08f, 0f), new Vector3(3.35f, 2.15f, 2.8f), canvas);
        canvasBody.transform.SetParent(tent.transform, true);
        GameObject roof = CreatePrimitive("Roof ink", PrimitiveType.Cube, position + new Vector3(0f, 2.05f, 0f), new Vector3(3.95f, 0.2f, 3.25f), darkMaterial);
        roof.transform.SetParent(tent.transform, true);
        GameObject roofColor = CreatePrimitive("Folded canvas roof", PrimitiveType.Cube, position + new Vector3(0f, 2.16f, 0f), new Vector3(3.7f, 0.18f, 3f), canvas);
        roofColor.transform.SetParent(tent.transform, true);
        CreatePrimitive("Doorway", PrimitiveType.Cube, position + new Vector3(0f, 0.8f, -1.43f), new Vector3(0.9f, 1.55f, 0.06f), darkMaterial).transform.SetParent(tent.transform, true);
        CreatePrimitive("Tent pole", PrimitiveType.Cylinder, position + new Vector3(0f, 1.45f, 0f), new Vector3(0.1f, 1.5f, 0.1f), darkMaterial).transform.SetParent(tent.transform, true);
    }

    private void BuildNpc(string name, Vector3 position, Material tunic, string line)
    {
        GameObject npc = new GameObject(name);
        npc.transform.position = position;
        GameObject shadow = CreatePrimitive("Ink silhouette", PrimitiveType.Capsule, position + Vector3.up * 0.95f, new Vector3(0.78f, 1.1f, 0.78f), darkMaterial);
        shadow.transform.SetParent(npc.transform, true);
        GameObject body = CreatePrimitive("Tunic", PrimitiveType.Capsule, position + Vector3.up, new Vector3(0.66f, 1.04f, 0.66f), tunic);
        body.transform.SetParent(npc.transform, true);
        GameObject head = CreatePrimitive("Head", PrimitiveType.Sphere, position + Vector3.up * 2.14f, new Vector3(0.58f, 0.62f, 0.56f), skinMaterial);
        head.transform.SetParent(npc.transform, true);
        GameObject wrap = CreatePrimitive("Head wrap", PrimitiveType.Sphere, position + Vector3.up * 2.38f, new Vector3(0.65f, 0.25f, 0.62f), tentMaterial);
        wrap.transform.SetParent(npc.transform, true);
        GameObject marker = CreatePrimitive("Nameplate", PrimitiveType.Cube, position + Vector3.up * 2.95f, new Vector3(0.08f, 0.08f, 0.08f), tunic);
        marker.transform.SetParent(npc.transform, true);
        NpcTarget target = npc.AddComponent<NpcTarget>();
        target.npcName = name;
        target.dialogue = line;
        npcs.Add(target);
    }

    private void CreateCampfire(Vector3 position)
    {
        GameObject fire = new GameObject("Campfire");
        fire.transform.position = position;
        for (int i = 0; i < 3; i++)
        {
            GameObject log = CreatePrimitive("Ink-dark log", PrimitiveType.Cylinder, position + Vector3.up * 0.14f, new Vector3(0.14f, 0.72f, 0.14f), darkMaterial);
            log.transform.rotation = Quaternion.Euler(0f, i * 60f, 82f);
        }
        CreatePrimitive("Ember glow", PrimitiveType.Sphere, position + Vector3.up * 0.48f, new Vector3(0.5f, 0.7f, 0.5f), MakeMaterial("Ember / vermilion", new Color(1f, 0.30f, 0.07f)));
        Light glow = new GameObject("Firelight").AddComponent<Light>();
        glow.transform.SetParent(fire.transform, false);
        glow.transform.localPosition = Vector3.up * 0.8f;
        glow.color = new Color(1f, 0.32f, 0.09f);
        glow.intensity = 3f;
        glow.range = 11f;
    }

    private void CreateWaterJars(Vector3 position)
    {
        for (int i = 0; i < 3; i++)
        {
            Vector3 spot = position + new Vector3(i * 0.65f, 0.48f, (i % 2) * 0.45f);
            CreatePrimitive("Water jar / ink", PrimitiveType.Cylinder, spot, new Vector3(0.62f, 0.53f, 0.62f), darkMaterial);
            CreatePrimitive("Water jar / glaze", PrimitiveType.Cylinder, spot + Vector3.up * 0.02f, new Vector3(0.5f, 0.51f, 0.5f), new Material(tentMaterial) { color = new Color(0.24f, 0.48f, 0.57f) });
        }
    }

    private void CreateRockScatter()
    {
        Random.InitState(22);
        for (int i = 0; i < 62; i++)
        {
            Vector3 point = new Vector3(Random.Range(-48f, 48f), 0f, Random.Range(-42f, 42f));
            if (Mathf.Abs(point.x) < 20f && Mathf.Abs(point.z) < 17f) continue;
            float scale = Random.Range(0.4f, 1.6f);
            GameObject rock = CreatePrimitive("Ink-edged sandstone", PrimitiveType.Sphere, point + Vector3.up * scale * 0.3f, new Vector3(scale, scale * 0.55f, scale * 0.7f), darkMaterial);
            rock.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), Random.Range(-15f, 15f));
            GameObject face = CreatePrimitive("Sunlit rock face", PrimitiveType.Sphere, rock.transform.position + Vector3.up * 0.07f, new Vector3(scale * 0.84f, scale * 0.48f, scale * 0.64f), sandMaterial);
            face.transform.rotation = rock.transform.rotation;
        }
    }

    private void CreateHerb(Vector3 position)
    {
        GameObject herb = new GameObject("Desert hyssop");
        herb.transform.position = position;
        CreatePrimitive("Ink base", PrimitiveType.Sphere, position + Vector3.up * 0.3f, new Vector3(0.65f, 0.55f, 0.65f), darkMaterial).transform.SetParent(herb.transform, true);
        for (int i = 0; i < 5; i++)
        {
            GameObject leaf = CreatePrimitive("Hyssop leaf", PrimitiveType.Sphere, position + Vector3.up * (0.24f + i % 2 * 0.12f), new Vector3(0.22f, 0.5f, 0.18f), leafMaterial);
            leaf.transform.SetParent(herb.transform, true);
            leaf.transform.localRotation = Quaternion.Euler(0f, i * 72f, (i - 2) * 18f);
        }
        herbs.Add(herb.transform);
    }

    private void BuildMissingChild()
    {
        Vector3 position = new Vector3(28f, 0f, 9f);
        GameObject child = new GameObject("Lost child / eastern ridge");
        child.transform.position = position;
        CreatePrimitive("Child silhouette", PrimitiveType.Capsule, position + Vector3.up * 0.6f, new Vector3(0.5f, 0.62f, 0.5f), darkMaterial).transform.SetParent(child.transform, true);
        CreatePrimitive("Child's blue tunic", PrimitiveType.Capsule, position + Vector3.up * 0.61f, new Vector3(0.41f, 0.56f, 0.41f), new Material(clothMaterial) { color = new Color(0.25f, 0.55f, 0.74f) }).transform.SetParent(child.transform, true);
        CreatePrimitive("Child's head", PrimitiveType.Sphere, position + Vector3.up * 1.48f, new Vector3(0.39f, 0.43f, 0.39f), skinMaterial).transform.SetParent(child.transform, true);
        childMarker = child.transform;
        child.AddComponent<LostChildTarget>();
    }

    private void BuildBoundaryMarkers()
    {
        Material markerMaterial = MakeMaterial("Trail marker / turquoise", new Color(0.20f, 0.66f, 0.66f));
        Vector3[] points = { new Vector3(21f, 0f, 1f), new Vector3(30f, 0f, 0f), new Vector3(35f, 0f, 8f) };
        for (int i = 0; i < points.Length; i++)
        {
            CreatePrimitive("Trail marker / dark", PrimitiveType.Cylinder, points[i] + Vector3.up * 0.8f, new Vector3(0.42f, 0.85f, 0.42f), darkMaterial);
            CreatePrimitive("Trail marker / painted", PrimitiveType.Cylinder, points[i] + Vector3.up * 0.83f, new Vector3(0.30f, 0.77f, 0.30f), markerMaterial);
        }
    }

    private GameObject CreatePrimitive(string objectName, PrimitiveType type, Vector3 position, Vector3 scale, Material material)
    {
        GameObject item = GameObject.CreatePrimitive(type);
        item.name = objectName;
        item.transform.position = position;
        item.transform.localScale = scale;
        Renderer renderer = item.GetComponent<Renderer>();
        if (renderer != null) renderer.sharedMaterial = material;
        return item;
    }

    private void BuildPlayer()
    {
        player = new GameObject("Azriel / player").transform;
        player.position = new Vector3(0f, 0.15f, -4f);
        controller = player.gameObject.AddComponent<CharacterController>();
        controller.height = 2.2f;
        controller.radius = 0.4f;
        controller.center = new Vector3(0f, 1.1f, 0f);
        GameObject silhouette = CreatePrimitive("Ink silhouette / Azriel", PrimitiveType.Capsule, player.position + Vector3.up * 1.08f, new Vector3(0.78f, 1.12f, 0.78f), darkMaterial);
        silhouette.transform.SetParent(player, true);
        GameObject tunic = CreatePrimitive("Azriel's pomegranate tunic", PrimitiveType.Capsule, player.position + Vector3.up * 1.12f, new Vector3(0.66f, 1.05f, 0.66f), clothMaterial);
        tunic.transform.SetParent(player, true);
        GameObject head = CreatePrimitive("Azriel's head", PrimitiveType.Sphere, player.position + Vector3.up * 2.27f, new Vector3(0.55f, 0.61f, 0.55f), skinMaterial);
        head.transform.SetParent(player, true);
        GameObject hair = CreatePrimitive("Azriel's hair", PrimitiveType.Sphere, player.position + Vector3.up * 2.49f, new Vector3(0.58f, 0.36f, 0.58f), darkMaterial);
        hair.transform.SetParent(player, true);

        cameraPivot = new GameObject("Follow camera pivot").transform;
        cameraPivot.position = player.position + Vector3.up * 1.6f;
        Camera camera = new GameObject("Main Camera").AddComponent<Camera>();
        camera.tag = "MainCamera";
        camera.fieldOfView = 60f;
        camera.transform.SetParent(cameraPivot, false);
        camera.transform.localPosition = new Vector3(0f, 1.4f, -7.2f);
        camera.transform.localRotation = Quaternion.Euler(5f, 0f, 0f);
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 240f;
        cameraPivot.rotation = Quaternion.Euler(pitch, yaw, 0f);
        camera.gameObject.AddComponent<AudioListener>();
    }

    private void Update()
    {
        if (Keyboard.current == null) return;
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            cursorLocked = !cursorLocked;
            Cursor.lockState = cursorLocked ? CursorLockMode.Locked : CursorLockMode.None;
        }
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && !cursorLocked && !dialogueOpen)
        {
            cursorLocked = true;
            Cursor.lockState = CursorLockMode.Locked;
        }
        if (dialogueOpen)
        {
            UpdateDialogueInput();
            UpdateCamera();
            return;
        }
        MovePlayer();
        UpdateCamera();
        FindNearbyTarget();
        UpdatePatrol();
        UpdateTrainingInput();
        if (Keyboard.current.eKey.wasPressedThisFrame) Interact();
        if (messageTimer > 0f) messageTimer -= Time.deltaTime;
    }

    private void MovePlayer()
    {
        Vector2 input = Vector2.zero;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) input.y += 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) input.y -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) input.x += 1f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) input.x -= 1f;
        input = Vector2.ClampMagnitude(input, 1f);
        Vector3 direction = Quaternion.Euler(0f, yaw, 0f) * new Vector3(input.x, 0f, input.y);
        float speed = Keyboard.current.leftShiftKey.isPressed ? 7.2f : 4.2f;
        if (controller.isGrounded && Keyboard.current.spaceKey.wasPressedThisFrame) controller.Move(Vector3.up * 5.8f * Time.deltaTime);
        controller.Move((direction * speed + Vector3.down * 9f) * Time.deltaTime);
        if (direction.sqrMagnitude > 0.01f)
        {
            player.rotation = Quaternion.Slerp(player.rotation, Quaternion.LookRotation(direction), 12f * Time.deltaTime);
            walkTime += Time.deltaTime * (speed > 5f ? 12f : 8f);
        }
        Transform body = player.Find("Azriel's pomegranate tunic");
        if (body != null) body.localPosition = new Vector3(0f, 1.12f + Mathf.Sin(walkTime) * 0.035f, 0f);
    }

    private void UpdateCamera()
    {
        if (cursorLocked && Mouse.current != null)
        {
            Vector2 delta = Mouse.current.delta.ReadValue();
            yaw += delta.x * 0.12f;
            pitch = Mathf.Clamp(pitch - delta.y * 0.10f, -4f, 42f);
        }
        cameraPivot.position = Vector3.Lerp(cameraPivot.position, player.position + Vector3.up * 1.6f, 12f * Time.deltaTime);
        cameraPivot.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }

    private void FindNearbyTarget()
    {
        nearbyName = "";
        float closest = 3f;
        foreach (NpcTarget npc in npcs)
        {
            float distance = Vector3.Distance(player.position, npc.transform.position);
            if (distance < closest)
            {
                closest = distance;
                nearbyName = npc.npcName;
            }
        }
        if (!childFound && Vector3.Distance(player.position, childMarker.position) < closest)
        {
            closest = Vector3.Distance(player.position, childMarker.position);
            nearbyName = "The lost child";
        }
        for (int i = herbs.Count - 1; i >= 0; i--)
        {
            if (herbs[i] == null) { herbs.RemoveAt(i); continue; }
            float distance = Vector3.Distance(player.position, herbs[i].position);
            if (distance < closest)
            {
                closest = distance;
                nearbyName = "Desert hyssop";
            }
        }
    }

    private void Interact()
    {
        if (nearbyName == "") return;
        if (nearbyName == "Joshua")
        {
            if (questStage == 0)
            {
                questStage = 1;
                objective = "Find Neria and gather 3 sprigs of desert hyssop";
                ShowMessage("JOSHUA  /  " + GetNpcLine("Joshua"), 5f);
            }
            else if (questStage >= 3)
            {
                dialogueOpen = true;
                dialogueChoice = 0;
            }
            else ShowMessage("JOSHUA  /  " + GetNpcLine("Joshua"), 4f);
            return;
        }
        if (nearbyName == "Neria")
        {
            if (herbsCollected < 3) ShowMessage("NERIA  /  " + GetNpcLine("Neria"), 4f);
            else
            {
                questStage = Mathf.Max(questStage, 2);
                objective = "Find the missing child beyond the eastern trail markers";
                ShowMessage("NERIA  /  These will help. Malachi saw the child near the ridge.", 5f);
            }
            return;
        }
        if (nearbyName == "Caleb")
        {
            trainingMode = !trainingMode;
            trainingRounds = 0;
            guardReady = false;
            ShowMessage(trainingMode ? "CALEB  /  Hold right mouse to guard, then left mouse to strike." : "Training ended. Keep your eyes on the horizon.", 4f);
            return;
        }
        if (nearbyName == "The lost child")
        {
            childFound = true;
            childMarker.gameObject.SetActive(false);
            questStage = Mathf.Max(questStage, 3);
            objective = "Return to Joshua and report that the child is safe";
            ShowMessage("CHILD  /  I followed the lights and then I could not find the tents.", 5f);
            return;
        }
        if (nearbyName == "Desert hyssop")
        {
            Transform herb = herbs.Find(item => item != null && Vector3.Distance(player.position, item.position) < 3f);
            if (herb != null)
            {
                herb.gameObject.SetActive(false);
                herbsCollected++;
                if (herbsCollected >= 3)
                {
                    questStage = Mathf.Max(questStage, 1);
                    objective = "Bring the hyssop to Neria at the healing tent";
                    ShowMessage("HERBS  /  3 of 3 gathered. Neria is waiting at her tent.", 4f);
                }
                else ShowMessage("HERBS  /  " + herbsCollected + " of 3 gathered", 3f);
            }
            return;
        }
        ShowMessage(nearbyName.ToUpperInvariant() + "  /  " + GetNpcLine(nearbyName), 4f);
    }

    private void UpdatePatrol()
    {
        if (questStage < 4 || patrolComplete) return;
        Vector3[] points = { new Vector3(21f, 0f, 1f), new Vector3(30f, 0f, 0f), new Vector3(35f, 0f, 8f) };
        for (int i = 0; i < points.Length; i++)
        {
            if (!patrolMarkers[i] && Vector3.Distance(player.position, points[i]) < 3.2f)
            {
                patrolMarkers[i] = true;
                markersVisited++;
                ShowMessage("NIGHT WATCH  /  Boundary marker " + markersVisited + " of 3 checked", 3f);
            }
        }
        if (markersVisited >= 3)
        {
            patrolComplete = true;
            objective = "Night patrol complete. Return to Joshua.";
            questStage = 5;
            ShowMessage("NIGHT WATCH  /  The eastern boundary is secure. Return to Joshua.", 5f);
        }
    }

    private string GetNpcLine(string name)
    {
        foreach (NpcTarget npc in npcs) if (npc.npcName == name) return npc.dialogue;
        return "The night wind moves across the camp.";
    }

    private void UpdateTrainingInput()
    {
        if (!trainingMode || Mouse.current == null) return;
        if (!guardReady && Mouse.current.rightButton.wasPressedThisFrame)
        {
            guardReady = true;
            ShowMessage("CALEB  /  Good guard. Now strike with the left mouse button.", 3f);
        }
        else if (guardReady && Mouse.current.leftButton.wasPressedThisFrame)
        {
            trainingRounds++;
            guardReady = false;
            if (trainingRounds >= 3)
            {
                trainingMode = false;
                objective = "Training complete. Speak with Joshua to begin the night patrol";
                ShowMessage("CALEB  /  Three clean counters. You are ready for the night watch.", 5f);
            }
            else ShowMessage("CALEB  /  Counter " + trainingRounds + " of 3. Guard the next swing.", 3f);
        }
    }

    private void UpdateDialogueInput()
    {
        if (Keyboard.current.leftArrowKey.wasPressedThisFrame || Keyboard.current.aKey.wasPressedThisFrame) dialogueChoice = 0;
        if (Keyboard.current.rightArrowKey.wasPressedThisFrame || Keyboard.current.dKey.wasPressedThisFrame) dialogueChoice = 1;
        if (Keyboard.current.escapeKey.wasPressedThisFrame) dialogueOpen = false;
        if (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.eKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            dialogueOpen = false;
            questStage = 4;
            objective = "Walk the eastern boundary and visit all 3 trail markers";
            ShowMessage(dialogueChoice == 0 ? "JOSHUA  /  Stay close to the families. Your courage steadies them." : "JOSHUA  /  Good. Walk the boundary, and return when the night watch is done.", 5f);
        }
    }

    private void ShowMessage(string text, float duration)
    {
        message = text;
        messageTimer = duration;
    }

    private void OnGUI()
    {
        GUI.skin.label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        GUI.skin.label.fontSize = 15;
        GUI.skin.label.normal.textColor = new Color(0.97f, 0.91f, 0.80f);
        float scale = Mathf.Clamp(Screen.width / 1280f, 0.75f, 1.35f);
        Matrix4x4 oldMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));
        float width = Screen.width / scale;
        float height = Screen.height / scale;
        DrawPanel(new Rect(28f, 24f, 395f, 88f), new Color(0.075f, 0.055f, 0.08f, 0.88f));
        Label(new Rect(48f, 35f, 350f, 22f), "COVENANT   /   THE PROMISED LAND", 13, new Color(0.93f, 0.60f, 0.34f));
        Label(new Rect(48f, 61f, 350f, 26f), "SINAI   /   NIGHTFALL", 18, Color.white);

        DrawPanel(new Rect(28f, height - 130f, Mathf.Min(600f, width - 56f), 98f), new Color(0.075f, 0.055f, 0.08f, 0.86f));
        Label(new Rect(48f, height - 119f, 510f, 18f), "CURRENT CHARGE   /   WILDERNESS", 12, new Color(0.88f, 0.65f, 0.42f));
        Label(new Rect(48f, height - 94f, Mathf.Min(550f, width - 90f), 48f), objective, 17, Color.white);

        DrawPanel(new Rect(width - 294f, 24f, 266f, 110f), new Color(0.075f, 0.055f, 0.08f, 0.78f));
        Label(new Rect(width - 273f, 39f, 234f, 20f), "FIELD NOTES", 12, new Color(0.93f, 0.60f, 0.34f));
        Label(new Rect(width - 273f, 64f, 234f, 48f), "HYSSOP   " + herbsCollected + " / 3\nWATCH   " + (patrolComplete ? "COMPLETE" : markersVisited + " / 3") + (trainingRounds > 0 ? "\nDRILL   " + trainingRounds + " / 3" : ""), 14, Color.white);

        if (messageTimer > 0f)
        {
            float boxWidth = Mathf.Min(720f, width - 72f);
            DrawPanel(new Rect((width - boxWidth) / 2f, height - 226f, boxWidth, 58f), new Color(0.075f, 0.055f, 0.08f, 0.94f));
            Label(new Rect((width - boxWidth) / 2f + 20f, height - 214f, boxWidth - 40f, 40f), message, 14, Color.white);
        }
        if (!cursorLocked) Label(new Rect(width - 278f, height - 126f, 250f, 70f), "CLICK TO LOOK\nWASD MOVE  /  E INTERACT\nSPACE JUMP  /  SHIFT RUN", 12, new Color(0.92f, 0.83f, 0.69f));
        else Label(new Rect(width - 278f, height - 72f, 250f, 30f), "WASD MOVE   /   E INTERACT   /   ESC FREE MOUSE", 11, new Color(0.92f, 0.83f, 0.69f));
        if (nearbyName != "")
        {
            string action = nearbyName == "Desert hyssop" ? "GATHER" : nearbyName == "The lost child" ? "HELP" : "SPEAK";
            DrawPanel(new Rect(width * 0.5f - 96f, height * 0.54f, 192f, 38f), new Color(0.075f, 0.055f, 0.08f, 0.91f));
            Label(new Rect(width * 0.5f - 84f, height * 0.54f + 7f, 172f, 25f), "E   " + action + "  /  " + nearbyName.ToUpperInvariant(), 12, Color.white);
        }
        if (dialogueOpen)
        {
            DrawPanel(new Rect(width * 0.5f - 270f, height * 0.5f - 128f, 540f, 250f), new Color(0.075f, 0.055f, 0.08f, 0.98f));
            Label(new Rect(width * 0.5f - 240f, height * 0.5f - 105f, 480f, 34f), "JOSHUA   /   THE NIGHT PATROL", 15, new Color(0.93f, 0.60f, 0.34f));
            Label(new Rect(width * 0.5f - 240f, height * 0.5f - 54f, 480f, 75f), "The child is safe. The camp needs a steady watch now. How will you answer?", 20, Color.white);
            GUI.color = dialogueChoice == 0 ? new Color(1f, 0.76f, 0.40f) : Color.white;
            Label(new Rect(width * 0.5f - 235f, height * 0.5f + 36f, 470f, 26f), "[ 1 ]  I will stay close to the families.", 15, GUI.color);
            GUI.color = dialogueChoice == 1 ? new Color(1f, 0.76f, 0.40f) : Color.white;
            Label(new Rect(width * 0.5f - 235f, height * 0.5f + 67f, 470f, 26f), "[ 2 ]  I will walk the boundary.", 15, GUI.color);
            GUI.color = Color.white;
            Label(new Rect(width * 0.5f - 235f, height * 0.5f + 101f, 470f, 25f), "LEFT / RIGHT SELECT   /   ENTER CONTINUE", 11, new Color(0.82f, 0.74f, 0.64f));
        }
        GUI.matrix = oldMatrix;
    }

    private void DrawPanel(Rect rect, Color color)
    {
        Color old = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = old;
    }

    private void Label(Rect rect, string text, int size, Color color)
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = size;
        style.fontStyle = FontStyle.Bold;
        style.wordWrap = true;
        style.normal.textColor = color;
        GUI.Label(rect, text, style);
    }
}

public class NpcTarget : MonoBehaviour
{
    public string npcName;
    [TextArea] public string dialogue;
}

public class LostChildTarget : MonoBehaviour
{
}