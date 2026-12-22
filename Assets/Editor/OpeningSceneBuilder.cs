using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using CyberDetective.CameraSystem;
using CyberDetective.Gameplay;
using CyberDetective.Interaction;
using CyberDetective.Player;
using CyberDetective.UI;

namespace CyberDetective.EditorTools
{
    [InitializeOnLoad]
    public static class OpeningSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/OpeningScene.unity";
        private const string MaterialsPath = "Assets/Generated/Materials";

        private static Material wallMaterial;
        private static Material floorMaterial;
        private static Material metalMaterial;
        private static Material darkMetalMaterial;
        private static Material glassMaterial;
        private static Material neonMaterial;
        private static Material coatMaterial;
        private static Material furnitureMaterial;
        private static Material warmMaterial;
        private static Material evidenceMaterial;

        static OpeningSceneBuilder()
        {
            EditorApplication.delayCall += EnsureOpeningSceneExists;
        }

        [MenuItem("Cyber Detective/Build or Reset Opening Scene")]
        private static void RebuildFromMenu()
        {
            if (File.Exists(ScenePath) && !EditorUtility.DisplayDialog(
                    "Rebuild Opening Scene",
                    "This recreates the generated opening scene and replaces its current contents. Continue?",
                    "Rebuild",
                    "Cancel"))
                return;

            BuildOpeningScene();
        }

        private static void EnsureOpeningSceneExists()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
                return;

            if (!File.Exists(ScenePath))
                BuildOpeningScene();
        }

        private static void BuildOpeningScene()
        {
            EnsureFolder("Assets/Scenes");
            EnsureFolder("Assets/Generated");
            EnsureFolder(MaterialsPath);
            CreateMaterials();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "OpeningScene";
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.12f, 0.19f, 0.25f);
            RenderSettings.ambientEquatorColor = new Color(0.055f, 0.08f, 0.11f);
            RenderSettings.ambientGroundColor = new Color(0.018f, 0.024f, 0.032f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.025f, 0.045f, 0.065f);
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.012f;

            GameObject environment = new GameObject("ENVIRONMENT · New Mumbai Apartment 14B");
            BuildApartment(environment.transform);
            BuildLighting();

            GameObject playerObject = BuildDetective();
            GameObject cameraObject = BuildCamera(playerObject.transform);
            ThirdPersonCamera cameraRig = cameraObject.GetComponent<ThirdPersonCamera>();
            DetectiveController playerController = playerObject.GetComponent<DetectiveController>();
            playerController.Configure(cameraObject.transform);

            DetectiveHUD hud = BuildHud();
            PlayerInteractor interactor = playerObject.AddComponent<PlayerInteractor>();
            interactor.Configure(cameraObject.GetComponent<Camera>(), hud);

            GameObject managerObject = new GameObject("GAME SYSTEMS");
            GameManager manager = managerObject.AddComponent<GameManager>();
            manager.Configure(playerController, cameraRig, hud);

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Cyber Detective: opening scene generated at " + ScenePath);
        }

        private static void CreateMaterials()
        {
            wallMaterial = CreateMaterial("Apartment_WarmComposite", new Color(.21f, .25f, .29f), .12f, .42f);
            floorMaterial = CreateMaterial("Apartment_DarkStone", new Color(.095f, .13f, .16f), .24f, .52f);
            metalMaterial = CreateMaterial("Brushed_Titanium", new Color(.22f, .31f, .36f), .76f, .68f);
            darkMetalMaterial = CreateMaterial("Carbon_Black", new Color(.035f, .052f, .065f), .56f, .45f);
            glassMaterial = CreateMaterial("Smart_Glass_Blue", new Color(.035f, .19f, .25f), .32f, .72f, new Color(.03f, .16f, .21f));
            neonMaterial = CreateMaterial("Cyan_Hologram_Emission", new Color(.03f, .6f, .78f), .18f, .45f, new Color(.02f, .85f, 1f));
            coatMaterial = CreateMaterial("Detective_Coat", new Color(.025f, .045f, .07f), .04f, .31f);
            furnitureMaterial = CreateMaterial("Apartment_Furniture", new Color(.12f, .16f, .18f), .08f, .34f);
            warmMaterial = CreateMaterial("Warm_Practical_Light", new Color(.75f, .36f, .12f), .1f, .38f, new Color(1f, .24f, .045f));
            evidenceMaterial = CreateMaterial("Evidence_Amber", new Color(.8f, .43f, .12f), .38f, .72f, new Color(.75f, .19f, .025f));
        }

        private static Material CreateMaterial(string name, Color color, float metallic, float smoothness, Color? emission = null)
        {
            string path = MaterialsPath + "/" + name + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                Shader shader = Shader.Find("Standard");
                if (shader == null)
                    shader = Shader.Find("Legacy Shaders/Diffuse");
                material = new Material(shader) { name = name };
                AssetDatabase.CreateAsset(material, path);
            }

            material.color = color;
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
            if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", smoothness);
            if (emission.HasValue && material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", emission.Value);
            }
            EditorUtility.SetDirty(material);
            return material;
        }

        private static void BuildApartment(Transform root)
        {
            CreateCube("Apartment Floor", root, new Vector3(0f, -.16f, 0f), new Vector3(16f, .32f, 14f), floorMaterial);
            CreateCube("Back Wall", root, new Vector3(0f, 1.8f, -7f), new Vector3(16f, 3.6f, .3f), wallMaterial);
            CreateCube("Left Wall", root, new Vector3(-8f, 1.8f, 0f), new Vector3(.3f, 3.6f, 14f), wallMaterial);
            CreateCube("Right Wall", root, new Vector3(8f, 1.8f, 0f), new Vector3(.3f, 3.6f, 14f), wallMaterial);
            // Keep a wide entry opening so the detective and camera can enter freely.
            CreateCube("Entry Wall · Left", root, new Vector3(-4.7f, 1.8f, 7f), new Vector3(6.6f, 3.6f, .3f), wallMaterial);
            CreateCube("Entry Wall · Right", root, new Vector3(4.7f, 1.8f, 7f), new Vector3(6.6f, 3.6f, .3f), wallMaterial);
            CreateCube("Entry Header", root, new Vector3(0f, 3.47f, 7f), new Vector3(2.8f, .26f, .32f), metalMaterial);
            CreateCube("Floor Inlay · Cyan", root, new Vector3(0f, .012f, -2.6f), new Vector3(13.8f, .018f, .035f), neonMaterial, false);

            // Architectural ribs and a luminous apartment number panel.
            for (int x = -6; x <= 6; x += 2)
                CreateCube("Wall Rib", root, new Vector3(x, 1.8f, -6.78f), new Vector3(.07f, 3.25f, .08f), metalMaterial, false);
            CreateCube("Apartment ID Panel", root, new Vector3(-6.8f, 2.85f, -6.77f), new Vector3(1.65f, .48f, .08f), darkMetalMaterial, false);
            CreateTextMesh("14B", root, new Vector3(-6.8f, 2.86f, -6.71f), .28f, new Color(.24f, .88f, 1f));

            // Smart-glass city window and skyline silhouettes.
            CreateCube("Panoramic Smart Glass", root, new Vector3(0f, 2.18f, -6.79f), new Vector3(5.7f, 1.55f, .06f), glassMaterial, false);
            CreateCube("Window Mullion", root, new Vector3(0f, 2.18f, -6.72f), new Vector3(.055f, 1.55f, .06f), metalMaterial, false);
            CreateCube("Window Sill", root, new Vector3(0f, 1.37f, -6.7f), new Vector3(5.95f, .1f, .24f), metalMaterial, false);
            for (int i = 0; i < 9; i++)
            {
                float x = -2.55f + i * .63f;
                float height = .32f + (i % 4) * .16f;
                CreateCube("Distant Skyline Light", root, new Vector3(x, 1.48f + height, -6.735f), new Vector3(.035f, height, .025f), i % 2 == 0 ? neonMaterial : warmMaterial, false);
            }

            // Built-in furnishings establish a compact, readable crime-scene space.
            CreateSofa(root, new Vector3(-4.4f, 0f, -.4f));
            CreateTable(root, new Vector3(-.8f, 0f, .15f));
            CreateDeskAndTerminal(root, new Vector3(5.1f, 0f, -4.6f));
            CreatePlanter(root, new Vector3(6.7f, 0f, 4.9f));
            CreatePracticalLamp(root, new Vector3(-5.9f, 0f, -3.7f));

            // A scatter of rain-damp glass fragments hints at an interrupted recording, without gore.
            for (int i = 0; i < 7; i++)
            {
                GameObject fragment = GameObject.CreatePrimitive(PrimitiveType.Cube);
                fragment.name = "Scattered Data-Glass Fragment";
                fragment.transform.SetParent(root, false);
                fragment.transform.position = new Vector3(1.6f + (i % 4) * .36f, .035f, -1.35f + (i / 4) * .42f);
                fragment.transform.localScale = new Vector3(.19f, .035f, .1f);
                fragment.transform.rotation = Quaternion.Euler(0f, i * 23f, i % 2 == 0 ? 8f : -7f);
                fragment.GetComponent<Renderer>().sharedMaterial = glassMaterial;
                Object.DestroyImmediate(fragment.GetComponent<Collider>());
            }

            CreateEvidenceRecorder(root, new Vector3(-.65f, .83f, -.25f));
            CreateInteractableTerminal(root, new Vector3(5.1f, 1.12f, -4.92f));
        }

        private static void CreateSofa(Transform root, Vector3 position)
        {
            CreateCube("Sofa Base", root, position + new Vector3(0f, .35f, 0f), new Vector3(3.2f, .55f, 1.25f), furnitureMaterial);
            CreateCube("Sofa Back", root, position + new Vector3(0f, .95f, -.48f), new Vector3(3.2f, .9f, .3f), darkMetalMaterial);
            for (int x = -1; x <= 1; x += 2)
            {
                CreateCube("Sofa Arm", root, position + new Vector3(x * 1.47f, .62f, .02f), new Vector3(.28f, .55f, 1.2f), metalMaterial);
                CreateCube("Sofa Foot", root, position + new Vector3(x * 1.25f, .12f, .4f), new Vector3(.13f, .24f, .13f), darkMetalMaterial, false);
            }
            CreateCube("Sofa Cushion", root, position + new Vector3(0f, .67f, .1f), new Vector3(2.75f, .18f, .78f), coatMaterial, false);
        }

        private static void CreateTable(Transform root, Vector3 position)
        {
            CreateCube("Investigation Tabletop", root, position + new Vector3(0f, .68f, 0f), new Vector3(2.65f, .14f, 1.55f), metalMaterial);
            for (int x = -1; x <= 1; x += 2)
                for (int z = -1; z <= 1; z += 2)
                    CreateCube("Table Leg", root, position + new Vector3(x * 1.12f, .33f, z * .57f), new Vector3(.12f, .66f, .12f), darkMetalMaterial, false);
        }

        private static void CreateDeskAndTerminal(Transform root, Vector3 position)
        {
            CreateCube("Terminal Desk", root, position + new Vector3(0f, .74f, 0f), new Vector3(2.45f, .16f, .86f), darkMetalMaterial);
            for (int x = -1; x <= 1; x += 2)
                CreateCube("Desk Support", root, position + new Vector3(x * 1.02f, .37f, 0f), new Vector3(.12f, .74f, .7f), metalMaterial, false);
            CreateCube("Dormant Holo Display", root, position + new Vector3(0f, 1.55f, -.32f), new Vector3(1.55f, 1.05f, .12f), glassMaterial);
            CreateCube("Display Status Bar", root, position + new Vector3(0f, 1.23f, -.235f), new Vector3(1.12f, .035f, .025f), neonMaterial, false);
            CreateCube("Terminal Foot", root, position + new Vector3(0f, .95f, -.3f), new Vector3(.14f, .35f, .13f), metalMaterial, false);
        }

        private static void CreatePlanter(Transform root, Vector3 position)
        {
            GameObject pot = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pot.name = "Apartment Planter";
            pot.transform.SetParent(root, false);
            pot.transform.position = position + new Vector3(0f, .28f, 0f);
            pot.transform.localScale = new Vector3(.72f, .35f, .72f);
            pot.GetComponent<Renderer>().sharedMaterial = darkMetalMaterial;
            GameObject plant = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            plant.name = "Artificial Greenery";
            plant.transform.SetParent(root, false);
            plant.transform.position = position + new Vector3(0f, 1.0f, 0f);
            plant.transform.localScale = new Vector3(.86f, 1.15f, .82f);
            plant.GetComponent<Renderer>().sharedMaterial = neonMaterial;
            Object.DestroyImmediate(plant.GetComponent<Collider>());
        }

        private static void CreatePracticalLamp(Transform root, Vector3 position)
        {
            CreateCube("Lamp Column", root, position + new Vector3(0f, 1.25f, 0f), new Vector3(.09f, 2.5f, .09f), metalMaterial, false);
            CreateCube("Lamp Head", root, position + new Vector3(.22f, 2.48f, 0f), new Vector3(.55f, .12f, .36f), warmMaterial, false);
            GameObject lightObject = new GameObject("Warm Pool Light");
            lightObject.transform.SetParent(root, false);
            lightObject.transform.position = position + new Vector3(.2f, 2.28f, 0f);
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, .43f, .18f);
            light.intensity = 5.5f;
            light.range = 5.5f;
            light.shadows = LightShadows.Soft;
        }

        private static void CreateEvidenceRecorder(Transform root, Vector3 position)
        {
            GameObject recorder = GameObject.CreatePrimitive(PrimitiveType.Cube);
            recorder.name = "INTERACTABLE · Witness Recorder";
            recorder.transform.SetParent(root, false);
            recorder.transform.position = position;
            recorder.transform.localScale = new Vector3(.46f, .12f, .28f);
            recorder.GetComponent<Renderer>().sharedMaterial = evidenceMaterial;
            recorder.AddComponent<InteractableObject>().Configure(
                "WITNESS RECORDER · Fragment 01",
                "Investigate recorder",
                "A cracked memory wafer still holds a partial voice trace. The final words are addressed to someone called 'Morrow'.");
            CreateCube("Recorder Indicator", root, position + new Vector3(0f, .067f, -.095f), new Vector3(.09f, .018f, .025f), neonMaterial, false);
        }

        private static void CreateInteractableTerminal(Transform root, Vector3 position)
        {
            GameObject terminal = GameObject.CreatePrimitive(PrimitiveType.Cube);
            terminal.name = "INTERACTABLE · Apartment Terminal";
            terminal.transform.SetParent(root, false);
            terminal.transform.position = position + new Vector3(0f, .28f, .115f);
            terminal.transform.localScale = new Vector3(.62f, .26f, .16f);
            terminal.GetComponent<Renderer>().sharedMaterial = neonMaterial;
            terminal.AddComponent<InteractableObject>().Configure(
                "APARTMENT TERMINAL · Offline",
                "Check terminal",
                "The apartment's local network was deliberately disconnected at 23:17. Its last external handshake came from a maintenance lift.",
                false);
        }

        private static GameObject BuildDetective()
        {
            GameObject player = new GameObject("PLAYER · Detective Mara Venn");
            player.transform.position = new Vector3(0f, .05f, 4.15f);
            player.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            SetLayerRecursively(player, LayerMask.NameToLayer("Ignore Raycast"));

            CharacterController controller = player.AddComponent<CharacterController>();
            controller.height = 1.82f;
            controller.radius = .32f;
            controller.center = new Vector3(0f, .91f, 0f);
            controller.stepOffset = .28f;
            controller.slopeLimit = 48f;
            player.AddComponent<DetectiveController>();

            Transform visual = new GameObject("Placeholder Detective Model").transform;
            visual.SetParent(player.transform, false);
            CreatePrimitiveChild("Coat", visual, PrimitiveType.Capsule, new Vector3(0f, .94f, 0f), new Vector3(.52f, .68f, .36f), coatMaterial);
            CreatePrimitiveChild("Head", visual, PrimitiveType.Sphere, new Vector3(0f, 1.77f, 0f), new Vector3(.31f, .34f, .3f), warmMaterial);
            CreatePrimitiveChild("Shoulder Mantle", visual, PrimitiveType.Cube, new Vector3(0f, 1.27f, .015f), new Vector3(.74f, .19f, .4f), darkMetalMaterial);
            CreatePrimitiveChild("Utility Belt", visual, PrimitiveType.Cube, new Vector3(0f, .53f, .015f), new Vector3(.53f, .105f, .37f), metalMaterial);
            CreatePrimitiveChild("Left Boot", visual, PrimitiveType.Cube, new Vector3(-.17f, .13f, .08f), new Vector3(.22f, .25f, .35f), darkMetalMaterial);
            CreatePrimitiveChild("Right Boot", visual, PrimitiveType.Cube, new Vector3(.17f, .13f, .08f), new Vector3(.22f, .25f, .35f), darkMetalMaterial);
            return player;
        }

        private static GameObject BuildCamera(Transform target)
        {
            GameObject cameraObject = new GameObject("Main Camera · Cinematic Follow");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 2.8f, 8.2f);
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 52f;
            camera.nearClipPlane = .08f;
            camera.farClipPlane = 130f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.018f, .028f, .042f);
            cameraObject.AddComponent<AudioListener>();
            ThirdPersonCamera follow = cameraObject.AddComponent<ThirdPersonCamera>();
            follow.Configure(target);
            return cameraObject;
        }

        private static void BuildLighting()
        {
            GameObject keyObject = new GameObject("KEY LIGHT · Rainy skyline bounce");
            Light key = keyObject.AddComponent<Light>();
            key.type = LightType.Directional;
            key.color = new Color(.32f, .62f, .82f);
            key.intensity = .75f;
            key.shadows = LightShadows.Soft;
            key.shadowStrength = .82f;
            keyObject.transform.rotation = Quaternion.Euler(42f, -34f, 0f);

            GameObject fillObject = new GameObject("FILL LIGHT · Apartment practicals");
            fillObject.transform.position = new Vector3(-1.2f, 3.0f, .8f);
            Light fill = fillObject.AddComponent<Light>();
            fill.type = LightType.Point;
            fill.color = new Color(.28f, .68f, .83f);
            fill.intensity = 11f;
            fill.range = 12f;
            fill.shadows = LightShadows.Soft;

            GameObject evidenceLightObject = new GameObject("EVIDENCE LIGHT · Amber pool");
            evidenceLightObject.transform.position = new Vector3(-.5f, 2.4f, -.25f);
            Light evidenceLight = evidenceLightObject.AddComponent<Light>();
            evidenceLight.type = LightType.Spot;
            evidenceLight.color = new Color(1f, .53f, .21f);
            evidenceLight.intensity = 9f;
            evidenceLight.range = 5.5f;
            evidenceLight.spotAngle = 58f;
            evidenceLight.shadows = LightShadows.Soft;
            evidenceLightObject.transform.rotation = Quaternion.Euler(62f, 0f, 0f);
        }

        private static DetectiveHUD BuildHud()
        {
            GameObject canvasObject = new GameObject("HUD · Cinematic Interface", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = .5f;

            GameObject eventSystemObject = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            eventSystemObject.transform.SetAsLastSibling();

            DetectiveHUD hud = canvasObject.AddComponent<DetectiveHUD>();
            hud.objectiveText = CreateText(canvasObject.transform, "Objective · Header", "CASE 01  ·  NEW MUMBAI, 2095\nEnter Apartment 14B and recover the witness's final transmission.", 22, new Color(.84f, .92f, .94f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(48f, -48f), new Vector2(610f, 92f), TextAnchor.UpperLeft, FontStyle.Normal);
            hud.objectiveText.color = new Color(.78f, .89f, .92f);

            hud.interactionPromptRoot = CreatePanel(canvasObject.transform, "Interaction Prompt", new Color(.015f, .03f, .04f, .88f), new Vector2(.5f, .16f), new Vector2(.5f, .16f), new Vector2(0f, 0f), new Vector2(300f, 52f));
            hud.interactionText = CreateText(hud.interactionPromptRoot.transform, "Prompt Text", "E  ·  Investigate", 20, new Color(.34f, .91f, 1f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, TextAnchor.MiddleCenter, FontStyle.Bold);
            StretchRect(hud.interactionText.rectTransform);
            hud.interactionPromptRoot.SetActive(false);

            hud.evidenceCardRoot = CreatePanel(canvasObject.transform, "Evidence Readout", new Color(.02f, .035f, .048f, .94f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-35f, 42f), new Vector2(510f, 165f));
            hud.evidenceTitleText = CreateText(hud.evidenceCardRoot.transform, "Evidence Title", "EVIDENCE", 19, new Color(1f, .68f, .32f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(22f, -18f), new Vector2(-42f, 34f), TextAnchor.MiddleLeft, FontStyle.Bold);
            hud.evidenceBodyText = CreateText(hud.evidenceCardRoot.transform, "Evidence Description", string.Empty, 16, new Color(.8f, .86f, .88f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(22f, -58f), new Vector2(-42f, 83f), TextAnchor.UpperLeft, FontStyle.Normal);
            hud.evidenceCardRoot.SetActive(false);

            BuildPauseMenu(canvasObject.transform, hud);
            BuildSettingsMenu(canvasObject.transform, hud);
            BuildMainMenu(canvasObject.transform, hud);
            return hud;
        }

        private static void BuildPauseMenu(Transform parent, DetectiveHUD hud)
        {
            GameObject overlay = CreatePanel(parent, "Pause Menu", new Color(.005f, .012f, .02f, .82f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            StretchRect(overlay.GetComponent<RectTransform>());
            CreateText(overlay.transform, "Pause Title", "CASE PAUSED", 31, Color.white, new Vector2(.5f, .72f), new Vector2(.5f, .72f), Vector2.zero, new Vector2(500f, 52f), TextAnchor.MiddleCenter, FontStyle.Bold);
            CreateText(overlay.transform, "Pause Subtitle", "NEW MUMBAI  ·  2095", 15, new Color(.36f, .84f, .91f), new Vector2(.5f, .66f), new Vector2(.5f, .66f), Vector2.zero, new Vector2(500f, 30f), TextAnchor.MiddleCenter, FontStyle.Normal);
            hud.resumeButton = CreateButton(overlay.transform, "Resume", "RESUME INVESTIGATION", new Vector2(.5f, .56f), 330f);
            hud.settingsButton = CreateButton(overlay.transform, "Settings", "SETTINGS", new Vector2(.5f, .47f), 330f);
            hud.mainMenuButton = CreateButton(overlay.transform, "Main Menu", "RETURN TO TITLE", new Vector2(.5f, .38f), 330f);
            overlay.SetActive(false);
            hud.pauseMenuRoot = overlay;
        }

        private static void BuildSettingsMenu(Transform parent, DetectiveHUD hud)
        {
            GameObject overlay = CreatePanel(parent, "Settings Menu", new Color(.005f, .012f, .02f, .84f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            StretchRect(overlay.GetComponent<RectTransform>());
            CreateText(overlay.transform, "Settings Title", "SETTINGS", 31, Color.white, new Vector2(.5f, .7f), new Vector2(.5f, .7f), Vector2.zero, new Vector2(500f, 52f), TextAnchor.MiddleCenter, FontStyle.Bold);
            CreateText(overlay.transform, "Sensitivity Label", "MOUSE LOOK SENSITIVITY", 16, new Color(.78f, .87f, .89f), new Vector2(.5f, .59f), new Vector2(.5f, .59f), Vector2.zero, new Vector2(400f, 30f), TextAnchor.MiddleCenter, FontStyle.Normal);
            hud.sensitivitySlider = CreateSlider(overlay.transform);
            hud.settingsBackButton = CreateButton(overlay.transform, "Back", "BACK TO PAUSE MENU", new Vector2(.5f, .42f), 330f);
            CreateText(overlay.transform, "Settings Note", "Audio and display options can be added in a later stage.", 13, new Color(.52f, .61f, .65f), new Vector2(.5f, .34f), new Vector2(.5f, .34f), Vector2.zero, new Vector2(550f, 30f), TextAnchor.MiddleCenter, FontStyle.Normal);
            overlay.SetActive(false);
            hud.settingsMenuRoot = overlay;
        }

        private static void BuildMainMenu(Transform parent, DetectiveHUD hud)
        {
            GameObject overlay = CreatePanel(parent, "Main Menu", new Color(.005f, .012f, .02f, .88f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            StretchRect(overlay.GetComponent<RectTransform>());
            CreateText(overlay.transform, "Game Title", "CYBER DETECTIVE", 36, Color.white, new Vector2(.5f, .68f), new Vector2(.5f, .68f), Vector2.zero, new Vector2(650f, 60f), TextAnchor.MiddleCenter, FontStyle.Bold);
            CreateText(overlay.transform, "Game Subtitle", "THE LAST WITNESS  ·  NEW MUMBAI, 2095", 17, new Color(.34f, .84f, .91f), new Vector2(.5f, .61f), new Vector2(.5f, .61f), Vector2.zero, new Vector2(700f, 34f), TextAnchor.MiddleCenter, FontStyle.Normal);
            CreateText(overlay.transform, "Main Menu Note", "Your investigation is paused. Continue when you are ready.", 15, new Color(.74f, .81f, .83f), new Vector2(.5f, .53f), new Vector2(.5f, .53f), Vector2.zero, new Vector2(650f, 32f), TextAnchor.MiddleCenter, FontStyle.Normal);
            hud.continueButton = CreateButton(overlay.transform, "Continue Case", "CONTINUE CASE", new Vector2(.5f, .43f), 330f);
            overlay.SetActive(false);
            hud.mainMenuRoot = overlay;
        }

        private static Slider CreateSlider(Transform parent)
        {
            GameObject sliderObject = new GameObject("Mouse Sensitivity Slider", typeof(RectTransform), typeof(Slider));
            RectTransform sliderRect = sliderObject.GetComponent<RectTransform>();
            sliderRect.SetParent(parent, false);
            sliderRect.anchorMin = new Vector2(.5f, .5f);
            sliderRect.anchorMax = new Vector2(.5f, .5f);
            sliderRect.anchoredPosition = new Vector2(0f, -5f);
            sliderRect.sizeDelta = new Vector2(360f, 26f);

            Image background = CreateImageChild(sliderObject.transform, "Track", new Color(.09f, .17f, .2f, 1f));
            StretchRect(background.rectTransform);
            Image fill = CreateImageChild(sliderObject.transform, "Fill", new Color(.12f, .72f, .82f, 1f));
            fill.rectTransform.anchorMin = new Vector2(0f, .25f);
            fill.rectTransform.anchorMax = new Vector2(.52f, .75f);
            fill.rectTransform.offsetMin = Vector2.zero;
            fill.rectTransform.offsetMax = Vector2.zero;
            Image handle = CreateImageChild(sliderObject.transform, "Handle", new Color(.86f, .94f, .94f, 1f));
            handle.rectTransform.sizeDelta = new Vector2(20f, 32f);

            Slider slider = sliderObject.GetComponent<Slider>();
            slider.fillRect = fill.rectTransform;
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = .2f;
            slider.maxValue = 5f;
            slider.value = 2.2f;
            return slider;
        }

        private static Button CreateButton(Transform parent, string objectName, string label, Vector2 anchor, float width)
        {
            GameObject buttonObject = new GameObject(objectName, typeof(RectTransform), typeof(Image), typeof(Button));
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(width, 58f);
            Image image = buttonObject.GetComponent<Image>();
            image.color = new Color(.035f, .105f, .13f, .98f);
            Button button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colors = button.colors;
            colors.normalColor = new Color(.11f, .34f, .39f, 1f);
            colors.highlightedColor = new Color(.18f, .56f, .62f, 1f);
            colors.pressedColor = new Color(.06f, .22f, .27f, 1f);
            colors.selectedColor = colors.highlightedColor;
            button.colors = colors;
            Text text = CreateText(buttonObject.transform, objectName + " Label", label, 17, Color.white, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, TextAnchor.MiddleCenter, FontStyle.Bold);
            StretchRect(text.rectTransform);
            return button;
        }

        private static GameObject CreatePanel(Transform parent, string objectName, Color color, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
        {
            GameObject panel = new GameObject(objectName, typeof(RectTransform), typeof(Image));
            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            panel.GetComponent<Image>().color = color;
            return panel;
        }

        private static Text CreateText(Transform parent, string objectName, string content, int fontSize, Color color, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size, TextAnchor alignment, FontStyle style)
        {
            GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(Text));
            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            Text text = textObject.GetComponent<Text>();
            Font font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            if (font == null)
                font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.font = font;
            text.text = content;
            text.fontSize = fontSize;
            text.fontStyle = style;
            text.color = color;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
        }

        private static Image CreateImageChild(Transform parent, string objectName, Color color)
        {
            GameObject imageObject = new GameObject(objectName, typeof(RectTransform), typeof(Image));
            imageObject.transform.SetParent(parent, false);
            Image image = imageObject.GetComponent<Image>();
            image.color = color;
            return image;
        }

        private static void StretchRect(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void CreateTextMesh(string label, Transform parent, Vector3 position, float characterSize, Color color)
        {
            GameObject textObject = new GameObject("World Text · " + label, typeof(TextMesh));
            textObject.transform.SetParent(parent, false);
            textObject.transform.position = position;
            TextMesh text = textObject.GetComponent<TextMesh>();
            text.text = label;
            text.characterSize = characterSize;
            text.fontSize = 64;
            text.anchor = TextAnchor.MiddleCenter;
            text.color = color;
            text.alignment = TextAlignment.Center;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }

        private static GameObject CreateCube(string objectName, Transform parent, Vector3 position, Vector3 scale, Material material, bool keepCollider = true)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = objectName;
            cube.transform.SetParent(parent, false);
            cube.transform.localPosition = position;
            cube.transform.localScale = scale;
            cube.GetComponent<Renderer>().sharedMaterial = material;
            if (!keepCollider)
                Object.DestroyImmediate(cube.GetComponent<Collider>());
            return cube;
        }

        private static void CreatePrimitiveChild(string objectName, Transform parent, PrimitiveType type, Vector3 localPosition, Vector3 localScale, Material material)
        {
            GameObject child = GameObject.CreatePrimitive(type);
            child.name = objectName;
            child.transform.SetParent(parent, false);
            child.transform.localPosition = localPosition;
            child.transform.localScale = localScale;
            child.GetComponent<Renderer>().sharedMaterial = material;
            Object.DestroyImmediate(child.GetComponent<Collider>());
        }

        private static void SetLayerRecursively(GameObject target, int layer)
        {
            if (layer < 0)
                return;
            target.layer = layer;
            for (int i = 0; i < target.transform.childCount; i++)
                SetLayerRecursively(target.transform.GetChild(i).gameObject, layer);
        }

        private static void EnsureFolder(string assetPath)
        {
            if (AssetDatabase.IsValidFolder(assetPath))
                return;

            string parent = Path.GetDirectoryName(assetPath)?.Replace('\\', '/');
            string folderName = Path.GetFileName(assetPath);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
                EnsureFolder(parent);
            if (!string.IsNullOrEmpty(parent))
                AssetDatabase.CreateFolder(parent, folderName);
        }
    }
}
