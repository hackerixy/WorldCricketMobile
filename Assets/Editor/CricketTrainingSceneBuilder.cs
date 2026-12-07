#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace WorldCricket.Editor
{
    public static class CricketTrainingSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/CricketTrainingGround.unity";

        [MenuItem("World Cricket/Build Training Ground Scene")]
        public static void BuildTrainingScene()
        {
            Directory.CreateDirectory("Assets/Scenes");
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "CricketTrainingGround";

            GameObject groundRoot = new GameObject("CC0 Cricket Ground");
            groundRoot.AddComponent<CricketGroundSceneBootstrapper>();
            groundRoot.AddComponent<CricketStaticCharacterShowcase>();
            groundRoot.AddComponent<MobilePerformanceBootstrap>();

            GameObject cameraObject = new GameObject("Training Ground Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
            camera.fieldOfView = 48f;
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 250f;
            cameraObject.transform.position = new Vector3(0f, 15f, -23f);
            cameraObject.transform.rotation = Quaternion.LookRotation(new Vector3(0f, -0.42f, 0.91f));

            GameObject lightObject = new GameObject("Sun - baked style key light");
            Light sun = lightObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.15f;
            sun.shadows = LightShadows.Soft;
            lightObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

            GameObject canvasObject = new GameObject("Ground Loading UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            GameObject labelObject = new GameObject("Loading Status", typeof(RectTransform), typeof(Text));
            labelObject.transform.SetParent(canvasObject.transform, false);
            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0.5f, 0f);
            labelRect.anchorMax = new Vector2(0.5f, 0f);
            labelRect.pivot = new Vector2(0.5f, 0f);
            labelRect.anchoredPosition = new Vector2(0f, 42f);
            labelRect.sizeDelta = new Vector2(900f, 64f);
            Text label = labelObject.GetComponent<Text>();
            label.text = "Loading CC0 cricket training ground…";
            label.alignment = TextAnchor.MiddleCenter;
            label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            label.fontSize = 28;
            label.color = Color.white;

            GameObject retryObject = new GameObject("Retry Download", typeof(RectTransform), typeof(Image), typeof(Button));
            retryObject.transform.SetParent(canvasObject.transform, false);
            RectTransform retryRect = retryObject.GetComponent<RectTransform>();
            retryRect.anchorMin = new Vector2(0.5f, 0f);
            retryRect.anchorMax = new Vector2(0.5f, 0f);
            retryRect.pivot = new Vector2(0.5f, 0f);
            retryRect.anchoredPosition = new Vector2(0f, 12f);
            retryRect.sizeDelta = new Vector2(260f, 58f);
            Image retryImage = retryObject.GetComponent<Image>();
            retryImage.color = new Color(0.08f, 0.18f, 0.28f, 0.95f);
            Button retryButton = retryObject.GetComponent<Button>();
            retryButton.targetGraphic = retryImage;

            GameObject retryTextObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
            retryTextObject.transform.SetParent(retryObject.transform, false);
            RectTransform retryTextRect = retryTextObject.GetComponent<RectTransform>();
            retryTextRect.anchorMin = Vector2.zero;
            retryTextRect.anchorMax = Vector2.one;
            retryTextRect.offsetMin = Vector2.zero;
            retryTextRect.offsetMax = Vector2.zero;
            Text retryText = retryTextObject.GetComponent<Text>();
            retryText.text = "RETRY DOWNLOAD";
            retryText.alignment = TextAnchor.MiddleCenter;
            retryText.font = label.font;
            retryText.fontSize = 22;
            retryText.color = Color.white;
            retryText.raycastTarget = false;
            retryObject.SetActive(false);

            CricketGroundLoadingUI loadingUi = canvasObject.AddComponent<CricketGroundLoadingUI>();
            SerializedObject serialized = new SerializedObject(loadingUi);
            serialized.FindProperty("statusLabel").objectReferenceValue = label;
            serialized.FindProperty("retryButton").objectReferenceValue = retryButton;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("Created Cricket Training Ground scene and added it to Build Settings.");
        }
    }
}
#endif