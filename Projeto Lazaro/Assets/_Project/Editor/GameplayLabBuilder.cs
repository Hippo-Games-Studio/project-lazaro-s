using System;
using System.Linq;
using Lazaro.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Lazaro.Editor
{
    /// <summary>Creates the editable, roofless greybox used for progressive gameplay testing.</summary>
    public static class GameplayLabBuilder
    {
        private const string PrototypeFolder = "Assets/_Project/Scenes/Prototype";
        private const string ScenePath = PrototypeFolder + "/Prototype_GameplayLab.unity";
        private const string MaterialsFolder = PrototypeFolder + "/GameplayLabMaterials";
        private const string KylePath = "Assets/Starter Assets/Runtime/SpaceRobotKyle/Models/KyleRobot.fbx";
        private const float WallHeight = 2.4f;
        private const float WallThickness = 0.22f;
        private static readonly Quaternion FloorLabelRotation = Quaternion.Euler(90f, -45f, 0f);

        [MenuItem("Lazaro/Build Gameplay Lab")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Exit Play Mode before opening or creating the lab.");

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
            {
                EditorSceneManager.OpenScene(ScenePath);
                return;
            }

            var model = LoadRequired<GameObject>(KylePath);
            var locomotion = LoadRequired<RuntimeAnimatorController>(PrototypeFolder + "/Locomotion.controller");
            var movement = LoadRequired<InputActionReference>(PrototypeFolder + "/MoveReference.asset");
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                throw new InvalidOperationException("URP Lit shader not found.");

            if (!AssetDatabase.IsValidFolder(MaterialsFolder))
                AssetDatabase.CreateFolder(PrototypeFolder, "GameplayLabMaterials");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var palette = new Palette(shader);
            AddLighting();

            var layout = Group("Training Complex", null);
            var grounds = Group("00 - Site and circulation", layout);
            Box(grounds, "Foundation", new Vector3(0f, -0.25f, 0f), new Vector3(44f, 0.5f, 34f), palette.Concrete);
            Box(grounds, "North perimeter", new Vector3(0f, 0.45f, 17f), new Vector3(44f, 0.9f, 0.3f), palette.Wall);
            Box(grounds, "South perimeter", new Vector3(0f, 0.45f, -17f), new Vector3(44f, 0.9f, 0.3f), palette.Wall);
            Box(grounds, "East perimeter", new Vector3(22f, 0.45f, 0f), new Vector3(0.3f, 0.9f, 34f), palette.Wall);
            Box(grounds, "West perimeter", new Vector3(-22f, 0.45f, 0f), new Vector3(0.3f, 0.9f, 34f), palette.Wall);
            FloorPatch(grounds, "Main east-west circulation", 0f, 0f, 43.5f, 4f, palette.Circulation);
            FloorLabel(grounds, "Central aisle sign", "CIRCULACAO", new Vector3(0f, 0.03f, 0f), 0.22f);
            for (var x = -19f; x <= 19f; x += 4f)
                Box(grounds, "Circulation stripe", new Vector3(x, 0.012f, 0f), new Vector3(1.7f, 0.006f, 0.1f), palette.Line, false);

            BuildMovement(Group("01 - Movement and open yard", layout), palette);
            BuildInteractions(Group("02 - Interaction rooms", layout), palette);
            BuildEquipment(Group("03 - Equipment mockup", layout), palette);
            BuildTraversal(Group("04 - Advanced traversal", layout), palette);
            BuildSquad(Group("05 - Reserved squad training", layout), palette);
            AddCharacter(model, locomotion, movement);

            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene, ScenePath))
                throw new InvalidOperationException("Gameplay lab scene could not be saved.");

            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) }
                .Concat(EditorBuildSettings.scenes.Where(existing => existing.path != ScenePath)).ToArray();
            AssetDatabase.SaveAssets();
            Debug.Log("LAZARO: Prototype_GameplayLab saved.");
        }

        private static void BuildMovement(Transform parent, Palette p)
        {
            FloorPatch(parent, "Open training yard", -12f, -9f, 18f, 13f, p.Movement);
            FloorLabel(parent, "Area identification", "01  MOVIMENTO", new Vector3(-12f, 0.03f, -3f), 0.26f);

            for (var i = 0; i < 5; i++)
            {
                float x = -19f + i * 1.5f;
                Box(parent, "Open run lane " + (i + 1), new Vector3(x, 0.013f, -10f), new Vector3(0.08f, 0.006f, 9f), p.Line, false);
            }

            var slalom = Group("Slalom and height variations", parent);
            for (var i = 0; i < 4; i++)
            {
                var height = 0.45f + i * 0.35f;
                var x = i % 2 == 0 ? -10f : -7.8f;
                Box(slalom, "Obstacle " + (i + 1), new Vector3(x, height / 2f, -14f + i * 2.2f),
                    new Vector3(1.4f, height, 1.3f), p.Obstacle);
            }

            var corridors = Group("Collision corridors", parent);
            Box(corridors, "Narrow passage west side", new Vector3(-4.8f, 0.75f, -9.5f), new Vector3(0.25f, 1.5f, 5f), p.Wall);
            Box(corridors, "Narrow passage east side", new Vector3(-3.4f, 0.75f, -9.5f), new Vector3(0.25f, 1.5f, 5f), p.Wall);
            Box(corridors, "Wide passage first side", new Vector3(-10f, 0.5f, -4.8f), new Vector3(5f, 1f, 0.24f), p.Wall);
            Box(corridors, "Wide passage second side", new Vector3(-10f, 0.5f, -7.7f), new Vector3(5f, 1f, 0.24f), p.Wall);
        }

        private static void BuildInteractions(Transform parent, Palette p)
        {
            FloorPatch(parent, "Roofless indoor area", -13f, 9.5f, 16f, 13f, p.Interactions);
            FloorLabel(parent, "Area identification", "02  INTERACOES", new Vector3(-13f, 0.03f, 2.5f), 0.24f);
            FloorPatch(parent, "Internal central corridor", -12.5f, 9.5f, 4.6f, 12f, p.Circulation, 0.01f);

            var walls = Group("Modular walls and openings", parent);
            var openings = Group("Door and window placeholders", parent);

            // The south entrance is a double open door. The roof stays open for isometric visibility.
            Wall(walls, "South west bay", new Vector3(-17.6f, 0f, 3.2f), 6.8f, 0f, p.Wall);
            Wall(walls, "South east bay", new Vector3(-8.4f, 0f, 3.2f), 6.8f, 0f, p.Wall);
            Header(walls, "Double entrance lintel", new Vector3(-13f, 0f, 3.2f), 2.4f, 0f, p.Wall, 2.15f);
            Door(openings, "Double entrance - left open leaf", new Vector3(-14.2f, 0f, 3.2f), 1.2f, 85f, p, "Open");
            Door(openings, "Double entrance - right open leaf", new Vector3(-11.8f, 0f, 3.2f), 1.2f, 95f, p, "Open");

            // Open and closed window bays in the north facade.
            Wall(walls, "North end west", new Vector3(-19.6f, 0f, 15.8f), 2.8f, 0f, p.Wall);
            Window(walls, openings, "Window A - open", new Vector3(-17f, 0f, 15.8f), 2.4f, 0f, true, p);
            Wall(walls, "North middle", new Vector3(-14.1f, 0f, 15.8f), 3.4f, 0f, p.Wall);
            Window(walls, openings, "Window B - closed", new Vector3(-11.2f, 0f, 15.8f), 2.4f, 0f, false, p);
            Wall(walls, "North end east", new Vector3(-7.5f, 0f, 15.8f), 5f, 0f, p.Wall);

            Wall(walls, "West facade", new Vector3(-21f, 0f, 9.5f), 12.6f, 90f, p.Wall);
            Wall(walls, "East facade", new Vector3(-5f, 0f, 9.5f), 12.6f, 90f, p.Wall);

            // Three rooms branch from the wide corridor. The east room has an open alternative
            // entrance so its closed leaf can remain a collision target until interaction work.
            Partition(walls, openings, "West room south", -15f, 3.2f, 10f, 6.5f, true, p);
            Partition(walls, openings, "West room north", -15f, 10f, 15.8f, 12.8f, true, p);
            Wall(walls, "West rooms dividing wall", new Vector3(-18f, 0f, 10f), 6f, 0f, p.Wall);
            Partition(walls, openings, "East room south", -10f, 3.2f, 10f, 6.6f, false, p);
            Partition(walls, openings, "East room north", -10f, 10f, 15.8f, 12.8f, true, p);

            var roomA = Group("Room A - object handling", parent);
            Table(roomA, "Work table", -19f, 6.6f, 2.2f, 1.1f, p);
            Box(roomA, "Crate by wall", new Vector3(-17.2f, 0.45f, 8.8f), new Vector3(0.9f, 0.9f, 0.9f), p.Obstacle);
            FloorLabel(roomA, "Room sign", "A", new Vector3(-18f, 0.03f, 4.5f), 0.22f);

            var roomB = Group("Room B - open window", parent);
            Table(roomB, "Interaction bench", -19f, 13.6f, 1.8f, 0.85f, p);
            Box(roomB, "Low object", new Vector3(-17f, 0.225f, 11.4f), new Vector3(0.65f, 0.45f, 0.65f), p.Obstacle);
            FloorLabel(roomB, "Room sign", "B", new Vector3(-18f, 0.03f, 10.9f), 0.22f);

            var roomC = Group("Room C - closed door and alternate entry", parent);
            Table(roomC, "Furniture", -7.2f, 8.6f, 1.75f, 0.8f, p);
            Box(roomC, "Interaction block", new Vector3(-7.2f, 0.5f, 13.6f), new Vector3(0.8f, 1f, 0.8f), p.Marker);
            FloorLabel(roomC, "Room sign", "C", new Vector3(-7.5f, 0.03f, 5.1f), 0.22f);
        }

        private static void BuildEquipment(Transform parent, Palette p)
        {
            FloorPatch(parent, "Equipment handling pad", 0.2f, 10f, 8.5f, 12f, p.Equipment);
            FloorLabel(parent, "Area identification", "03  EQUIPAMENTOS", new Vector3(0.2f, 0.03f, 3.6f), 0.20f);

            var counter = Group("Equipment counter", parent);
            Box(counter, "Counter cabinet", new Vector3(0.1f, 0.45f, 13.8f), new Vector3(6f, 0.9f, 1.25f), p.Furniture);
            Box(counter, "Counter top", new Vector3(0.1f, 0.98f, 13.8f), new Vector3(6.3f, 0.16f, 1.4f), p.Wall);

            Item(counter, "Item A - long mockup", new Vector3(-1.7f, 1.17f, 13.8f), new Vector3(1.1f, 0.22f, 0.26f), p.ItemYellow);
            Item(counter, "Item B - compact mockup", new Vector3(0.15f, 1.2f, 13.8f), new Vector3(0.48f, 0.28f, 0.42f), p.ItemBlue);
            Item(counter, "Item C - supply mockup", new Vector3(1.8f, 1.2f, 13.8f), new Vector3(0.58f, 0.28f, 0.45f), p.ItemGreen);

            var testPad = Group("Pickup, drop and exchange placeholders", parent);
            FloorPatch(testPad, "Pickup pad", -1.9f, 8.1f, 2.7f, 3.1f, p.ItemYellow, 0.01f);
            FloorPatch(testPad, "Drop pad", 2.1f, 8.1f, 2.7f, 3.1f, p.ItemBlue, 0.01f);
            FloorLabel(testPad, "Pickup zone", "COLETAR", new Vector3(-1.9f, 0.035f, 6.9f), 0.15f);
            FloorLabel(testPad, "Drop zone", "SOLTAR", new Vector3(2.1f, 0.035f, 6.9f), 0.15f);
            Item(testPad, "Ground item A", new Vector3(-2.1f, 0.13f, 8.5f), new Vector3(0.72f, 0.26f, 0.28f), p.ItemYellow);
            Item(testPad, "Ground item B", new Vector3(-1.3f, 0.13f, 9.15f), new Vector3(0.4f, 0.26f, 0.48f), p.ItemBlue);
            Item(testPad, "Ground item C", new Vector3(2.1f, 0.13f, 8.65f), new Vector3(0.42f, 0.26f, 0.42f), p.ItemGreen);
            Table(parent, "Exchange station", 0.2f, 11f, 2.8f, 0.85f, p);
        }

        private static void BuildTraversal(Transform parent, Palette p)
        {
            FloorPatch(parent, "Traversal pad", 12.3f, -9f, 18f, 13f, p.Traversal);
            FloorLabel(parent, "Area identification", "04  LOCOMOCAO", new Vector3(12.3f, 0.03f, -15.4f), 0.22f);

            const float stepRise = 0.15f;
            const float tread = 0.36f;
            const int stepCount = 16;
            const float stairStart = -14f;
            const float stairX = 8f;
            const float stairWidth = 3f;
            const float height = stepRise * stepCount;
            const float deckFront = stairStart + tread * stepCount;
            const float deckBack = -3.2f;

            var upper = Group("Mezzanine level 02", parent);
            Box(upper, "Deck", new Vector3(13f, height - 0.15f, (deckFront + deckBack) / 2f),
                new Vector3(13f, 0.3f, deckBack - deckFront), p.Furniture);
            Box(upper, "North guardrail", new Vector3(13f, height + 0.45f, deckBack), new Vector3(13f, 0.9f, 0.2f), p.Wall);
            Box(upper, "West guardrail", new Vector3(6.5f, height + 0.45f, (deckFront + deckBack) / 2f),
                new Vector3(0.2f, 0.9f, deckBack - deckFront), p.Wall);
            Box(upper, "East guardrail", new Vector3(19.5f, height + 0.45f, (deckFront + deckBack) / 2f),
                new Vector3(0.2f, 0.9f, deckBack - deckFront), p.Wall);

            Box(upper, "Front middle guardrail", new Vector3(12.5f, height + 0.45f, deckFront),
                new Vector3(6f, 0.9f, 0.2f), p.Wall);
            Box(upper, "Front east end guardrail", new Vector3(19f, height + 0.45f, deckFront),
                new Vector3(1f, 0.9f, 0.2f), p.Wall);
            FloorLabel(upper, "Elevated floor sign", "NIVEL 02", new Vector3(13f, height + 0.03f, -5.5f), 0.25f);

            // Each riser is lower than the 0.2 m step offset of the existing CharacterController.
            var stairs = Group("Staircase - 16 risers of 0.15 m", parent);
            for (var i = 0; i < stepCount; i++)
            {
                float rise = (i + 1) * stepRise;
                float z = stairStart + (i + 0.5f) * tread;
                Box(stairs, "Step " + (i + 1).ToString("00"), new Vector3(stairX, rise / 2f, z),
                    new Vector3(stairWidth, rise, tread), p.Obstacle);
                Box(stairs, "Step nosing " + (i + 1).ToString("00"), new Vector3(stairX, rise + 0.005f, z - tread * 0.4f),
                    new Vector3(stairWidth - 0.1f, 0.008f, 0.04f), p.Line, false);
            }
            SlopedRail(stairs, "West stair edge", stairX - stairWidth / 2f, stairStart, deckFront, height, p.Wall);
            SlopedRail(stairs, "East stair edge", stairX + stairWidth / 2f, stairStart, deckFront, height, p.Wall);

            // The ramp is one physical surface with a slope of approximately 23 degrees.
            var ramp = Group("Ramp - alternative access to level 02", parent);
            const float rampX = 17f;
            const float rampWidth = 3f;
            float run = deckFront - stairStart;
            float angle = Mathf.Atan2(height, run) * Mathf.Rad2Deg;
            float length = Mathf.Sqrt(run * run + height * height);
            var rotation = Quaternion.Euler(-angle, 0f, 0f);
            var rampCenter = new Vector3(rampX, height / 2f, (stairStart + deckFront) / 2f) - rotation * Vector3.up * 0.13f;
            Cube(ramp, "Inclined walkable surface", rampCenter, new Vector3(rampWidth, 0.26f, length), rotation, p.Obstacle);
            SlopedRail(ramp, "West ramp edge", rampX - rampWidth / 2f, stairStart, deckFront, height, p.Wall);
            SlopedRail(ramp, "East ramp edge", rampX + rampWidth / 2f, stairStart, deckFront, height, p.Wall);

            var low = Group("Crouch clearance and low obstacles", parent);
            // A clear route around this station remains at ground level.
            Box(low, "Low gate west support", new Vector3(3.35f, 0.65f, -9.9f), new Vector3(0.25f, 1.3f, 2.8f), p.Wall);
            Box(low, "Low gate east support", new Vector3(5.1f, 0.65f, -9.9f), new Vector3(0.25f, 1.3f, 2.8f), p.Wall);
            Box(low, "Crouch gate - 1.30 m clearance", new Vector3(4.225f, 1.42f, -9.9f),
                new Vector3(2f, 0.24f, 2.8f), p.Marker);
            FloorLabel(low, "Low passage sign", "1,30 m", new Vector3(4.225f, 0.03f, -12f), 0.14f);
            Box(low, "Step-height obstacle", new Vector3(10.5f, 0.075f, -15.2f), new Vector3(1.3f, 0.15f, 0.6f), p.Obstacle);
            Box(low, "Low block", new Vector3(12.5f, 0.225f, -12.8f), new Vector3(1.5f, 0.45f, 0.8f), p.Obstacle);
            Box(low, "Medium block", new Vector3(13.5f, 0.45f, -14.5f), new Vector3(1.1f, 0.9f, 1.2f), p.Obstacle);
        }

        private static void BuildSquad(Transform parent, Palette p)
        {
            FloorPatch(parent, "Squad training yard", 13.4f, 9.7f, 16.8f, 12.7f, p.Squad);
            FloorLabel(parent, "Area identification", "05  ESQUADRAO", new Vector3(13.4f, 0.03f, 3.8f), 0.24f);

            var formation = Group("Reserved spawn and formation markers", parent);
            for (var i = 0; i < 5; i++)
            {
                var marker = new Vector3(8f + i * 2.3f, 0.02f, 6f);
                var cylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                cylinder.name = "Reserved position " + (i + 1);
                cylinder.transform.SetParent(formation, false);
                cylinder.transform.position = marker;
                cylinder.transform.localScale = new Vector3(0.9f, 0.008f, 0.9f);
                cylinder.GetComponent<Renderer>().sharedMaterial = p.Line;
                Object.DestroyImmediate(cylinder.GetComponent<Collider>());
            }

            var cover = Group("Cover and pathfinding obstacles", parent);
            Box(cover, "Cover low", new Vector3(9.2f, 0.45f, 10.2f), new Vector3(3.1f, 0.9f, 0.6f), p.Obstacle);
            Box(cover, "Cover high", new Vector3(17.5f, 0.8f, 10.3f), new Vector3(0.65f, 1.6f, 3f), p.Obstacle);
            Box(cover, "Central crate", new Vector3(13.7f, 0.65f, 12f), new Vector3(1.8f, 1.3f, 1.8f), p.Obstacle);
            Box(cover, "Secondary crate", new Vector3(10.1f, 0.5f, 14.3f), new Vector3(1.2f, 1f, 1.2f), p.Obstacle);
            var points = Group("Future order targets", parent);
            Box(points, "Interaction target A", new Vector3(19.5f, 0.6f, 14.7f), new Vector3(0.8f, 1.2f, 0.8f), p.Marker);
            Box(points, "Interaction target B", new Vector3(6.5f, 0.6f, 14.7f), new Vector3(0.8f, 1.2f, 0.8f), p.Marker);
            FloorLabel(points, "Target A sign", "A", new Vector3(19.5f, 0.03f, 13.6f), 0.18f);
            FloorLabel(points, "Target B sign", "B", new Vector3(6.5f, 0.03f, 13.6f), 0.18f);
        }

        private static void AddCharacter(GameObject model, RuntimeAnimatorController locomotion, InputActionReference movement)
        {
            var actor = new GameObject("Ethan - Kyle placeholder");
            actor.transform.position = new Vector3(-12f, 0.05f, -12f);
            var controller = actor.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.32f;
            controller.center = Vector3.up * 0.9f;
            controller.stepOffset = 0.2f;

            var visual = (GameObject)PrefabUtility.InstantiatePrefab(model);
            visual.transform.SetParent(actor.transform, false);
            var animator = visual.GetComponentInChildren<Animator>();
            if (animator == null)
                animator = visual.AddComponent<Animator>();
            animator.applyRootMotion = false;
            animator.runtimeAnimatorController = locomotion;

            var camera = new GameObject("Main Camera").AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.orthographic = true;
            camera.orthographicSize = 7.2f;
            camera.gameObject.AddComponent<AudioListener>();
            camera.gameObject.AddComponent<PrototypeCamera>().Configure(actor.transform);
            actor.AddComponent<PrototypeLocomotion>().Configure(camera, movement, animator);
        }

        private static void AddLighting()
        {
            RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.63f);
            var sun = new GameObject("Directional Light").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.35f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
        }

        private static void Partition(Transform walls, Transform openings, string name, float x, float start,
            float end, float doorCenter, bool open, Palette p)
        {
            const float width = 1.2f;
            float lower = doorCenter - width / 2f;
            float upper = doorCenter + width / 2f;
            Wall(walls, name + " lower section", new Vector3(x, 0f, (start + lower) / 2f), lower - start, 90f, p.Wall);
            Wall(walls, name + " upper section", new Vector3(x, 0f, (upper + end) / 2f), end - upper, 90f, p.Wall);
            Header(walls, name + " lintel", new Vector3(x, 0f, doorCenter), width, 90f, p.Wall, 2.15f);
            Door(openings, name + (open ? " - open single door" : " - closed single door"),
                new Vector3(x, 0f, upper), width, open ? 0f : 90f, p, open ? "Open" : "Closed");
        }

        private static void Wall(Transform parent, string name, Vector3 baseCenter, float width, float yaw, Material material)
        {
            Cube(parent, name, baseCenter + Vector3.up * (WallHeight / 2f),
                new Vector3(width, WallHeight, WallThickness), Quaternion.Euler(0f, yaw, 0f), material);
        }

        private static void Header(Transform parent, string name, Vector3 baseCenter, float width, float yaw,
            Material material, float openingHeight)
        {
            Cube(parent, name, baseCenter + Vector3.up * ((WallHeight + openingHeight) / 2f),
                new Vector3(width, WallHeight - openingHeight, WallThickness), Quaternion.Euler(0f, yaw, 0f), material);
        }

        private static void Door(Transform parent, string name, Vector3 hinge, float width, float yaw, Palette p, string state)
        {
            var root = Group(name, parent);
            root.position = hinge;
            root.rotation = Quaternion.Euler(0f, yaw, 0f);
            Transform leaf = Box(root, "Door leaf (" + state + ")", Vector3.zero,
                new Vector3(width - 0.04f, 2.05f, 0.11f), p.Door).transform;
            leaf.localPosition = new Vector3(width / 2f, 1.045f, 0f);
            leaf.localRotation = Quaternion.identity;
            Transform handle = Box(root, "Handle placeholder", Vector3.zero, new Vector3(0.13f, 0.1f, 0.18f), p.Marker, false).transform;
            handle.localPosition = new Vector3(width - 0.15f, 1.04f, 0.1f);
            handle.localRotation = Quaternion.identity;
        }

        private static void Window(Transform walls, Transform openings, string name, Vector3 baseCenter,
            float width, float yaw, bool open, Palette p)
        {
            const float sill = 0.85f;
            const float head = 2.12f;
            var rotation = Quaternion.Euler(0f, yaw, 0f);
            Cube(walls, name + " sill", baseCenter + Vector3.up * (sill / 2f),
                new Vector3(width, sill, WallThickness), rotation, p.Wall);
            Header(walls, name + " lintel", baseCenter, width, yaw, p.Wall, head);

            var root = Group(name, openings);
            root.position = baseCenter + Vector3.up * ((head + sill) / 2f);
            root.rotation = rotation;
            WindowPiece(root, "Frame top", new Vector3(0f, (head - sill) / 2f - 0.05f, 0f), new Vector3(width, 0.1f, 0.2f), p.Furniture);
            WindowPiece(root, "Frame bottom", new Vector3(0f, -(head - sill) / 2f + 0.05f, 0f), new Vector3(width, 0.1f, 0.2f), p.Furniture);
            WindowPiece(root, "Frame left", new Vector3(-width / 2f + 0.05f, 0f, 0f), new Vector3(0.1f, head - sill, 0.2f), p.Furniture);
            WindowPiece(root, "Frame right", new Vector3(width / 2f - 0.05f, 0f, 0f), new Vector3(0.1f, head - sill, 0.2f), p.Furniture);

            var sash = Group("Sash pivot", root);
            sash.localPosition = new Vector3(-width / 2f + 0.12f, 0f, 0f);
            sash.localRotation = Quaternion.Euler(0f, open ? 85f : 0f, 0f);
            WindowPiece(sash, "Window sash placeholder", new Vector3((width - 0.24f) / 2f, 0f, 0f),
                new Vector3(width - 0.24f, head - sill - 0.24f, 0.08f), p.Window);
        }

        private static void WindowPiece(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
        {
            var piece = Box(parent, name, Vector3.zero, scale, material).transform;
            piece.localPosition = position;
            piece.localRotation = Quaternion.identity;
        }

        private static void SlopedRail(Transform parent, string name, float x, float start, float end,
            float rise, Material material)
        {
            float run = end - start;
            var rotation = Quaternion.Euler(-Mathf.Atan2(rise, run) * Mathf.Rad2Deg, 0f, 0f);
            Cube(parent, name, new Vector3(x, rise / 2f + 0.68f, (start + end) / 2f),
                new Vector3(0.14f, 0.36f, Mathf.Sqrt(run * run + rise * rise)), rotation, material);
        }

        private static void Table(Transform parent, string name, float x, float z, float width, float depth, Palette p)
        {
            var table = Group(name, parent);
            table.position = new Vector3(x, 0f, z);
            Box(table, "Top", new Vector3(x, 0.82f, z), new Vector3(width, 0.16f, depth), p.Furniture);
            foreach (float dx in new[] { -1f, 1f })
            foreach (float dz in new[] { -1f, 1f })
                Box(table, "Leg", new Vector3(x + dx * (width / 2f - 0.12f), 0.38f, z + dz * (depth / 2f - 0.12f)),
                    new Vector3(0.15f, 0.76f, 0.15f), p.Wall);
        }

        private static void Item(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
        {
            var item = Box(parent, name, position, scale, material);
            item.GetComponent<BoxCollider>().isTrigger = true;
        }

        private static void FloorPatch(Transform parent, string name, float x, float z, float width, float length,
            Material material, float surfaceOffset = 0f)
        {
            Box(parent, name, new Vector3(x, 0.004f + surfaceOffset, z), new Vector3(width, 0.008f, length), material, false);
        }

        private static void FloorLabel(Transform parent, string name, string label, Vector3 position, float size)
        {
            var labelObject = new GameObject(name);
            labelObject.transform.SetParent(parent, false);
            labelObject.transform.SetPositionAndRotation(position, FloorLabelRotation);
            var text = labelObject.AddComponent<TextMesh>();
            text.text = label;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.characterSize = size * 0.5f;
            text.fontSize = 64;
            text.color = new Color(0.95f, 0.96f, 0.98f);
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            labelObject.GetComponent<MeshRenderer>().sharedMaterial = text.font.material;
        }

        private static Transform Group(string name, Transform parent)
        {
            var group = new GameObject(name).transform;
            group.SetParent(parent, false);
            return group;
        }

        private static GameObject Box(Transform parent, string name, Vector3 position, Vector3 scale,
            Material material, bool collision = true)
        {
            return Cube(parent, name, position, scale, Quaternion.identity, material, collision);
        }

        private static GameObject Cube(Transform parent, string name, Vector3 position, Vector3 scale,
            Quaternion rotation, Material material, bool collision = true)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            cube.transform.SetParent(parent, false);
            cube.transform.SetPositionAndRotation(position, rotation);
            cube.transform.localScale = scale;
            cube.GetComponent<Renderer>().sharedMaterial = material;
            if (!collision)
                Object.DestroyImmediate(cube.GetComponent<BoxCollider>());
            return cube;
        }

        private static T LoadRequired<T>(string path) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
                throw new InvalidOperationException("Required asset missing: " + path);
            return asset;
        }

        private sealed class Palette
        {
            public readonly Material Concrete, Circulation, Wall, Obstacle, Furniture, Line, Marker, Door, Window;
            public readonly Material Movement, Interactions, Equipment, Traversal, Squad;
            public readonly Material ItemYellow, ItemBlue, ItemGreen;

            public Palette(Shader shader)
            {
                Concrete = Make(shader, "Concrete", 0.32f, 0.34f, 0.37f);
                Circulation = Make(shader, "Circulation", 0.38f, 0.40f, 0.43f);
                Wall = Make(shader, "Wall", 0.50f, 0.53f, 0.57f);
                Obstacle = Make(shader, "Obstacle", 0.26f, 0.29f, 0.34f);
                Furniture = Make(shader, "Furniture", 0.34f, 0.37f, 0.41f);
                Line = Make(shader, "Marking", 0.75f, 0.79f, 0.82f);
                Marker = Make(shader, "Interaction", 0.90f, 0.61f, 0.20f);
                Door = Make(shader, "Door", 0.65f, 0.47f, 0.24f);
                Window = Make(shader, "Window", 0.29f, 0.59f, 0.69f);
                Movement = Make(shader, "Area_Movement", 0.41f, 0.45f, 0.50f);
                Interactions = Make(shader, "Area_Interactions", 0.40f, 0.46f, 0.49f);
                Equipment = Make(shader, "Area_Equipment", 0.45f, 0.44f, 0.38f);
                Traversal = Make(shader, "Area_Traversal", 0.46f, 0.43f, 0.41f);
                Squad = Make(shader, "Area_Squad", 0.39f, 0.46f, 0.43f);
                ItemYellow = Make(shader, "Item_Yellow", 0.96f, 0.72f, 0.22f);
                ItemBlue = Make(shader, "Item_Blue", 0.22f, 0.51f, 0.75f);
                ItemGreen = Make(shader, "Item_Green", 0.33f, 0.66f, 0.41f);
            }

            private static Material Make(Shader shader, string name, float red, float green, float blue)
            {
                string path = MaterialsFolder + "/" + name + ".mat";
                var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (existing != null)
                    return existing;
                var material = new Material(shader) { color = new Color(red, green, blue) };
                material.SetFloat("_Smoothness", 0.18f);
                AssetDatabase.CreateAsset(material, path);
                return material;
            }
        }
    }
}


