using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CovenantLowPolyKit : MonoBehaviour
{
    private CharacterController playerController;
    private Transform player;
    private Transform leftArm;
    private Transform rightArm;
    private Transform leftLeg;
    private Transform rightLeg;
    private Transform sword;
    private Transform shield;
    private Transform cameraPivot;
    private readonly List<CombatDummy> dummies = new List<CombatDummy>();
    private Material sand;
    private Material ink;
    private Material canvas;
    private Material wood;
    private Material leaf;
    private Material skin;
    private float yaw;
    private float pitch = 12f;
    private float verticalVelocity;
    private float walkPhase;
    private float attackTimer;
    private float blockTimer;
    private bool blocking;

    private void Start()
    {
        Application.targetFrameRate = 60;
        Cursor.lockState = CursorLockMode.Locked;
        BuildMaterials();
        BuildCamp();
        BuildPlayer();
        RenderSettings.ambientLight = new Color(0.46f, 0.42f, 0.38f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.30f, 0.20f, 0.25f);
        RenderSettings.fogDensity = 0.006f;
    }

    private void BuildMaterials()
    {
        sand = Mat("Sunbaked Sand", new Color(0.72f, 0.48f, 0.27f));
        ink = Mat("Ink Outline", new Color(0.10f, 0.07f, 0.10f));
        canvas = Mat("Tent Canvas", new Color(0.78f, 0.63f, 0.46f));
        wood = Mat("Dark Wood", new Color(0.29f, 0.16f, 0.09f));
        leaf = Mat("Desert Leaf", new Color(0.24f, 0.43f, 0.27f));
        skin = Mat("Warm Skin", new Color(0.54f, 0.34f, 0.22f));
    }

    private Material Mat(string name, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard") ?? Shader.Find("Sprites/Default");
        return new Material(shader) { name = name, color = color };
    }

    private void BuildCamp()
    {
        Primitive("Ground", PrimitiveType.Plane, Vector3.zero, new Vector3(12f, 1f, 12f), sand);

        DirectionalLight("Sunrise", new Color(1f, 0.70f, 0.45f), Quaternion.Euler(38f, -25f, 0f));

        BuildTent(new Vector3(-7f, 0f, 3f), 5.5f, 0f, new Color(0.82f, 0.67f, 0.48f));
        BuildTent(new Vector3(7f, 0f, 4f), 5f, 10f, new Color(0.72f, 0.58f, 0.43f));
        BuildTent(new Vector3(-9f, 0f, -8f), 4.5f, -8f, new Color(0.68f, 0.49f, 0.35f));
        BuildTent(new Vector3(10f, 0f, -7f), 5.2f, 5f, new Color(0.86f, 0.71f, 0.51f));

        for (int i = 0; i < 15; i++)
        {
            float angle = i * 137.5f * Mathf.Deg2Rad;
            float radius = 18f + (i % 4) * 5f;
            BuildAcacia(new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius), 0.75f + (i % 3) * 0.18f);
        }

        for (int i = 0; i < 34; i++)
        {
            Vector3 position = new Vector3(Random.Range(-38f, 38f), 0f, Random.Range(-38f, 38f));
            if (position.magnitude < 12f) continue;
            float size = Random.Range(0.25f, 1.25f);
            Primitive("Low-poly Rock", PrimitiveType.Cube, position + Vector3.up * size * 0.25f,
                new Vector3(size, size * 0.5f, size * 0.7f), ink).transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), Random.Range(-12f, 12f));
        }

        BuildCampfire(new Vector3(-2f, 0f, -4f));
        BuildWaterJars(new Vector3(-4f, 0f, 1f));
        BuildBasket(new Vector3(4f, 0f, -2f));
        BuildHerbs();

        BuildDummy(new Vector3(4f, 0f, 8f), "Combat Dummy A");
        BuildDummy(new Vector3(-4f, 0f, 9f), "Combat Dummy B");

        Vector3[] ridges = { new Vector3(-48f, 8f, 30f), new Vector3(48f, 10f, 25f), new Vector3(0f, 14f, 58f) };
        foreach (Vector3 ridge in ridges)
            Primitive("Distant Ridge", PrimitiveType.Cube, ridge, new Vector3(25f, 22f, 38f), ink).transform.rotation = Quaternion.Euler(0f, 20f, 8f);
    }

    private void BuildMaterialsWorld() { }

    private void BuildTent(Vector3 position, float width, float yawAngle, Color color)
    {
        GameObject tent = new GameObject("Low-poly Canvas Tent");
        tent.transform.position = position;
        tent.transform.rotation = Quaternion.Euler(0f, yawAngle, 0f);

        Material tentMat = new Material(canvas) { color = color };
        Transform body = Primitive("Canvas", PrimitiveType.Cube, position + Vector3.up * 1.35f,
            new Vector3(width, 2.7f, width * 0.75f), tentMat).transform;
        body.SetParent(tent.transform, true);

        Transform roof = Primitive("Tent Roof", PrimitiveType.Cube, position + Vector3.up * 2.75f,
            new Vector3(width * 1.05f, 0.22f, width * 0.78f), tentMat).transform;
        roof.SetParent(tent.transform, true);
        roof.rotation = Quaternion.Euler(0f, yawAngle, 0f);

        Primitive("Tent Opening", PrimitiveType.Cube, position + Vector3.forward * (width * 0.39f) + Vector3.up * 1.1f,
            new Vector3(width * 0.30f, 2f, 0.05f), ink).transform.SetParent(tent.transform, true);

        for (int i = -1; i <= 1; i += 2)
        {
            Vector3 polePosition = position + tent.transform.right * i * width * 0.42f + Vector3.up * 1.35f;
            Primitive("Tent Pole", PrimitiveType.Cylinder, polePosition, new Vector3(0.06f, 1.4f, 0.06f), wood).transform.SetParent(tent.transform, true);
        }
    }

    private void BuildAcacia(Vector3 position, float size)
    {
        GameObject tree = new GameObject("Low-poly Desert Acacia");
        tree.transform.position = position;
        Primitive("Trunk", PrimitiveType.Cylinder, position + Vector3.up * size * 1.4f,
            new Vector3(size * 0.16f, size * 1.4f, size * 0.16f), wood).transform.SetParent(tree.transform, true);
        for (int i = 0; i < 5; i++)
        {
            float angle = i * 72f * Mathf.Deg2Rad;
            Vector3 crownPosition = position + Vector3.up * size * (2.7f + (i % 2) * 0.25f)
                + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * size * 0.65f;
            Primitive("Leaf Canopy", PrimitiveType.Sphere, crownPosition,
                Vector3.one * size * 0.72f, leaf).transform.SetParent(tree.transform, true);
        }
    }

    private void BuildCampfire(Vector3 position)
    {
        for (int i = 0; i < 6; i++)
        {
            float angle = i * 60f * Mathf.Deg2Rad;
            Primitive("Stone Ring", PrimitiveType.Sphere, position + new Vector3(Mathf.Cos(angle), 0.15f, Mathf.Sin(angle)) * 0.8f,
                Vector3.one * 0.28f, ink);
        }
        Primitive("Ember", PrimitiveType.Capsule, position + Vector3.up * 0.45f,
            new Vector3(0.42f, 0.55f, 0.42f), Mat("Ember", new Color(1f, 0.28f, 0.04f)));
        Light light = new GameObject("Campfire Light").AddComponent<Light>();
        light.type = LightType.Point;
        light.transform.position = position + Vector3.up * 1.2f;
        light.color = new Color(1f, 0.38f, 0.12f);
        light.intensity = 3f;
        light.range = 12f;
    }

    private void BuildWaterJars(Vector3 position)
    {
        for (int i = 0; i < 3; i++)
            Primitive("Clay Water Jar", PrimitiveType.Cylinder,
                position + new Vector3(i * 0.7f, 0.55f, (i % 2) * 0.35f),
                new Vector3(0.55f, 0.55f, 0.55f), Mat("Glazed Clay", new Color(0.30f, 0.46f, 0.48f)));
    }

    private void BuildBasket(Vector3 position)
    {
        Primitive("Woven Basket", PrimitiveType.Cylinder, position + Vector3.up * 0.35f,
            new Vector3(0.75f, 0.35f, 0.75f), Mat("Woven Reed", new Color(0.58f, 0.39f, 0.18f)));
        Primitive("Basket Rim", PrimitiveType.Cylinder, position + Vector3.up * 0.72f,
            new Vector3(0.82f, 0.05f, 0.82f), wood);
    }

    private void BuildHerbs()
    {
        Vector3[] positions = { new Vector3(-12f, 0f, 1f), new Vector3(-13f, 0f, 5f), new Vector3(-9f, 0f, 7f) };
        foreach (Vector3 position in positions)
        {
            for (int i = 0; i < 4; i++)
            {
                float angle = i * 90f * Mathf.Deg2Rad;
                Transform stem = Primitive("Medicinal Herb", PrimitiveType.Capsule,
                    position + new Vector3(Mathf.Cos(angle) * 0.25f, 0.35f, Mathf.Sin(angle) * 0.25f),
                    new Vector3(0.12f, 0.35f, 0.12f), leaf).transform;
                stem.localRotation = Quaternion.Euler(0f, i * 90f, 18f);
            }
        }
    }

    private void BuildDummy(Vector3 position, string name)
    {
        GameObject dummy = new GameObject(name);
        dummy.transform.position = position;
        Primitive("Dummy Head", PrimitiveType.Sphere, position + Vector3.up * 2.4f, Vector3.one * 0.55f, leaf).transform.SetParent(dummy.transform, true);
        Primitive("Dummy Body", PrimitiveType.Capsule, position + Vector3.up * 1.25f, new Vector3(0.75f, 1.2f, 0.75f), ink).transform.SetParent(dummy.transform, true);
        Primitive("Dummy Crossbar", PrimitiveType.Cylinder, position + Vector3.up * 1.7f, new Vector3(0.08f, 1.25f, 0.08f), wood).transform.SetParent(dummy.transform, true);
        dummies.Add(dummy.AddComponent<CombatDummy>());
    }

    private void BuildPlayer()
    {
        player = new GameObject("Azriel - Low-poly Action Figure").transform;
        player.position = new Vector3(0f, 0.1f, -5f);
        playerController = player.gameObject.AddComponent<CharacterController>();
        playerController.height = 2.8f;
        playerController.radius = 0.55f;
        playerController.center = new Vector3(0f, 1.4f, 0f);

        Primitive("Azriel Ink Silhouette", PrimitiveType.Capsule, player.position + Vector3.up * 1.45f,
            new Vector3(0.86f, 1.3f, 0.86f), ink).transform.SetParent(player, true);

        Transform torso = Primitive("Azriel Tunic", PrimitiveType.Capsule, player.position + Vector3.up * 1.42f,
            new Vector3(0.72f, 1.18f, 0.72f), Mat("Pomegranate Tunic", new Color(0.62f, 0.16f, 0.18f))).transform;
        torso.SetParent(player, true);

        Transform head = Primitive("Azriel Head", PrimitiveType.Sphere, player.position + Vector3.up * 2.75f,
            Vector3.one * 0.62f, skin).transform;
        head.SetParent(player, true);
        Primitive("Azriel Hair", PrimitiveType.Sphere, player.position + Vector3.up * 2.98f,
            new Vector3(0.66f, 0.30f, 0.66f), ink).transform.SetParent(player, true);

        leftArm = Limb("Left Arm", player.position + new Vector3(-0.78f, 1.55f, 0f), skin, true);
        rightArm = Limb("Right Arm", player.position + new Vector3(0.78f, 1.55f, 0f), Mat("Sleeve", new Color(0.62f, 0.16f, 0.18f)), true);
        leftLeg = Limb("Left Leg", player.position + new Vector3(-0.32f, 0.55f, 0f), ink, false);
        rightLeg = Limb("Right Leg", player.position + new Vector3(0.32f, 0.55f, 0f), ink, false);

        sword = Primitive("Covenant Sword", PrimitiveType.Cube, player.position + new Vector3(0.95f, 1.25f, 0f),
            new Vector3(0.09f, 1.2f, 0.18f), Mat("Polished Bronze", new Color(0.65f, 0.48f, 0.25f))).transform;
        sword.SetParent(rightArm, false);
        sword.localPosition = new Vector3(0f, -0.85f, 0.2f);

        shield = Primitive("Leather Shield", PrimitiveType.Cylinder, player.position + new Vector3(-1.05f, 1.35f, 0.15f),
            new Vector3(0.75f, 0.09f, 0.75f), wood).transform;
        shield.SetParent(leftArm, false);
        shield.localPosition = new Vector3(0f, -0.15f, 0.45f);

        cameraPivot = new GameObject("Third-person Camera Pivot").transform;
        Camera camera = new GameObject("Main Camera").AddComponent<Camera>();
        camera.tag = "MainCamera";
        camera.fieldOfView = 58f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 250f;
        camera.transform.SetParent(cameraPivot, false);
        camera.transform.localPosition = new Vector3(0f, 1.2f, -7.5f);
        cameraPivot.position = player.position + Vector3.up * 1.8f;
        camera.gameObject.AddComponent<AudioListener>();
    }

    private Transform Limb(string name, Vector3 position, Material material, bool arm)
    {
        Transform limb = Primitive(name, PrimitiveType.Capsule, position,
            arm ? new Vector3(0.22f, 0.65f, 0.22f) : new Vector3(0.25f, 0.7f, 0.25f), material).transform;
        limb.SetParent(player, true);
        return limb;
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Mouse.current != null)
        {
            Vector2 mouse = Mouse.current.delta.ReadValue();
            yaw += mouse.x * 0.10f;
            pitch = Mathf.Clamp(pitch - mouse.y * 0.09f, -5f, 38f);
        }

        Vector2 input = Vector2.zero;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) input.y += 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) input.y -= 1f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) input.x -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) input.x += 1f;
        input = Vector2.ClampMagnitude(input, 1f);

        Vector3 move = Quaternion.Euler(0f, yaw, 0f) * new Vector3(input.x, 0f, input.y);
        bool running = Keyboard.current.leftShiftKey.isPressed;
        float speed = running ? 7.5f : 4.2f;

        if (playerController.isGrounded)
        {
            verticalVelocity = -2f;
            if (Keyboard.current.spaceKey.wasPressedThisFrame) verticalVelocity = 7.5f;
        }
        else verticalVelocity -= 18f * Time.deltaTime;

        playerController.Move((move * speed + Vector3.up * verticalVelocity) * Time.deltaTime);

        if (move.sqrMagnitude > 0.01f)
        {
            player.rotation = Quaternion.Slerp(player.rotation, Quaternion.LookRotation(move), 10f * Time.deltaTime);
            walkPhase += Time.deltaTime * (running ? 13f : 8f);
            float swing = Mathf.Sin(walkPhase) * (running ? 42f : 28f);
            leftLeg.localRotation = Quaternion.Euler(swing, 0f, 0f);
            rightLeg.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            leftArm.localRotation = Quaternion.Euler(-swing * 0.55f, 0f, 0f);
        }
        else
        {
            leftLeg.localRotation = Quaternion.Lerp(leftLeg.localRotation, Quaternion.identity, 8f * Time.deltaTime);
            rightLeg.localRotation = Quaternion.Lerp(rightLeg.localRotation, Quaternion.identity, 8f * Time.deltaTime);
        }

        if (Mouse.current != null)
        {
            blocking = Mouse.current.rightButton.isPressed;
            if (Mouse.current.leftButton.wasPressedThisFrame && !blocking)
                Attack();
        }

        AnimateCombat();
        cameraPivot.position = Vector3.Lerp(cameraPivot.position, player.position + Vector3.up * 1.8f, 12f * Time.deltaTime);
        cameraPivot.rotation = Quaternion.Euler(pitch, yaw, 0f);

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
            Cursor.lockState = Cursor.lockState == CursorLockMode.Locked ? CursorLockMode.None : CursorLockMode.Locked;
    }

    private void Attack()
    {
        attackTimer = 0.34f;
        foreach (CombatDummy dummy in dummies)
        {
            if (dummy == null) continue;
            float distance = Vector3.Distance(player.position, dummy.transform.position);
            Vector3 toward = (dummy.transform.position - player.position).normalized;
            if (distance < 2.4f && Vector3.Dot(player.forward, toward) > 0.15f)
                dummy.Hit();
        }
    }

    private void AnimateCombat()
    {
        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;
            rightArm.localRotation = Quaternion.Lerp(rightArm.localRotation,
                Quaternion.Euler(-85f, 0f, -35f), 18f * Time.deltaTime);
        }
        else if (blocking)
        {
            leftArm.localRotation = Quaternion.Lerp(leftArm.localRotation,
                Quaternion.Euler(-55f, 0f, 20f), 12f * Time.deltaTime);
        }
        else
        {
            rightArm.localRotation = Quaternion.Lerp(rightArm.localRotation, Quaternion.identity, 12f * Time.deltaTime);
            leftArm.localRotation = Quaternion.Lerp(leftArm.localRotation, Quaternion.identity, 12f * Time.deltaTime);
        }
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(24f, 24f, 500f, 28f), "COVENANT / LOW-POLY SINAI TRAINING CAMP", UnityGUIStyle());
        GUI.Label(new Rect(24f, 58f, 500f, 60f), "WASD Move   Shift Run   Space Jump\nLeft Mouse Strike   Right Mouse Block   Esc Free Mouse", UnityGUIStyle());
    }

    private GUIStyle UnityGUIStyle()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 16;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = new Color(0.95f, 0.88f, 0.73f);
        return style;
    }

    private GameObject Primitive(string name, PrimitiveType type, Vector3 position, Vector3 scale, Material material)
    {
        GameObject item = GameObject.CreatePrimitive(type);
        item.name = name;
        item.transform.position = position;
        item.transform.localScale = scale;
        item.GetComponent<Renderer>().sharedMaterial = material;
        return item;
    }

    private void DirectionalLight(string name, Color color, Quaternion rotation)
    {
        Light light = new GameObject(name).AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = color;
        light.intensity = 1.15f;
        light.transform.rotation = rotation;
    }
}

public class CombatDummy : MonoBehaviour
{
    private int hits;

    public void Hit()
    {
        hits++;
        transform.localScale *= 0.98f;
        transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, (hits % 2 == 0 ? -12f : 12f));
        Debug.Log("Combat dummy hit: " + hits);
    }
}
