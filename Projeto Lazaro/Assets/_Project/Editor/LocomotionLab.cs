using System.Linq;
using Lazaro.Gameplay;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Lazaro.Editor
{
    public static class LocomotionLab
    {
        private const string Root = "Assets/_Project";
        private const string ScenePath = Root + "/Scenes/Prototype/Prototype_Locomotion.unity";
        private const string Starter = "Assets/Starter Assets/Runtime/";

        [MenuItem("Lazaro/Build Locomotion Lab")]
        public static void Build()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
                throw new System.InvalidOperationException("The laboratory already exists. Open the saved scene.");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientLight = new Color(0.46f, 0.52f, 0.60f);
            var sun = new GameObject("Directional Light").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.4f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(50f, -35f, 0f);

            var floor = Material("Floor", new Color(0.25f, 0.30f, 0.34f));
            var wall = Material("Obstacle", new Color(0.16f, 0.23f, 0.30f));
            var marker = Material("Lane", new Color(0.55f, 0.68f, 0.72f));
            Box("Floor", new Vector3(0,-0.25f,0), new Vector3(22,0.5f,18), floor);
            Box("North boundary", new Vector3(0,0.5f,9), new Vector3(22,1,0.3f), wall);
            Box("South boundary", new Vector3(0,0.5f,-9), new Vector3(22,1,0.3f), wall);
            Box("East boundary", new Vector3(11,0.5f,0), new Vector3(0.3f,1,18), wall);
            Box("West boundary", new Vector3(-11,0.5f,0), new Vector3(0.3f,1,18), wall);
            Box("Central block", new Vector3(0,0.8f,1), new Vector3(3,1.6f,3), wall);
            Box("Narrow passage A", new Vector3(5,0.65f,3), new Vector3(1.5f,1.3f,4), wall);
            Box("Narrow passage B", new Vector3(8,0.65f,3), new Vector3(1.5f,1.3f,4), wall);
            Box("Corner obstacle", new Vector3(-6,0.5f,4), new Vector3(4,1,1.2f), wall);
            for (int x = -10; x <= 10; x += 2)
                Box("Floor stripe", new Vector3(x,0.008f,-3), new Vector3(0.07f,0.016f,7), marker, false);

            var actor = new GameObject("Ethan - Kyle placeholder");
            actor.transform.position = new Vector3(0,0.05f,-5);
            var controller = actor.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.32f;
            controller.center = Vector3.up * 0.9f;
            controller.stepOffset = 0.2f;
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(Starter + "SpaceRobotKyle/Models/KyleRobot.fbx");
            if (model == null) throw new System.InvalidOperationException("Kyle model missing");
            var visual = (GameObject)PrefabUtility.InstantiatePrefab(model);
            visual.transform.SetParent(actor.transform, false);
            var animator = visual.GetComponentInChildren<Animator>();
            if (animator == null) animator = visual.AddComponent<Animator>();
            animator.applyRootMotion = false;
            var idle = Clip("Stand--Idle.anim.fbx");
            var walk = Clip("Locomotion--Walk_N.anim.fbx");
            var animation = AnimatorController.CreateAnimatorControllerAtPath(Root + "/Scenes/Prototype/Locomotion.controller");
            animation.AddParameter("Move", AnimatorControllerParameterType.Float);
            var state = animation.CreateBlendTreeInController("Locomotion", out var blend);
            blend.blendParameter = "Move";
            blend.useAutomaticThresholds = false;
            blend.AddChild(idle, 0f);
            blend.AddChild(walk, 1f);
            animation.layers[0].stateMachine.defaultState = state;
            animator.runtimeAnimatorController = animation;

            var camera = new GameObject("Main Camera").AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.orthographic = true;
            camera.orthographicSize = 8.5f;
            camera.gameObject.AddComponent<AudioListener>();
            camera.gameObject.AddComponent<PrototypeCamera>().Configure(actor.transform);
            var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/InputSystem_Actions.inputactions");
            var input = InputActionReference.Create(actions.FindAction("Player/Move", true));
            AssetDatabase.CreateAsset(input, Root + "/Scenes/Prototype/MoveReference.asset");
            actor.AddComponent<PrototypeLocomotion>().Configure(camera, input, animator);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) }
                .Concat(EditorBuildSettings.scenes.Where(s => s.path != ScenePath)).ToArray();
            AssetDatabase.SaveAssets();
            Debug.Log("LAZARO: locomotion laboratory saved.");
        }

        private static AnimationClip Clip(string name)
        {
            return AssetDatabase.LoadAllAssetsAtPath(Starter + "ThirdPersonController/Character/Animations/" + name)
                .OfType<AnimationClip>().First(c => !c.name.StartsWith("__preview__"));
        }

        private static Material Material(string name, Color color)
        {
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = color };
            AssetDatabase.CreateAsset(mat, Root + "/Scenes/Prototype/" + name + ".mat");
            return mat;
        }

        private static void Box(string name, Vector3 position, Vector3 scale, Material material, bool collision = true)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.position = position;
            box.transform.localScale = scale;
            box.GetComponent<Renderer>().sharedMaterial = material;
            if (!collision) Object.DestroyImmediate(box.GetComponent<Collider>());
        }
    }
}
