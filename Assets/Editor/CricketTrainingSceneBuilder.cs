#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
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
            UniversalRenderPipelineAsset urpAsset = EnsureUniversalRenderPipeline();
            EnsureFolder("Assets/Scenes");
            MatchRulesProfile rules = CreateAsset<MatchRulesProfile>("Assets/Settings/Match/MatchRules_T20.asset");
            MatchRulesProfile odiRules = CreateAsset<MatchRulesProfile>("Assets/Settings/Match/MatchRules_ODI.asset");
            MatchRulesProfile testRules = CreateAsset<MatchRulesProfile>("Assets/Settings/Match/MatchRules_Test.asset");
            PitchProfile pitchProfile = CreateAsset<PitchProfile>("Assets/Settings/Match/Pitch_HardFlat.asset");
            BowlingDeliveryProfile bowlingProfile = CreateAsset<BowlingDeliveryProfile>("Assets/Settings/Match/Bowling_Practice.asset");
            BowlingAIProfile bowlingAIProfile = CreateAsset<BowlingAIProfile>("Assets/Settings/Match/BowlingAI_Practice.asset");
            ShotBookProfile shotBook = CreateAsset<ShotBookProfile>("Assets/Settings/Match/ShotBook_Default.asset");
            FieldingUnitProfile fieldingProfile = CreateAsset<FieldingUnitProfile>("Assets/Settings/Match/Fielders_Default.asset");
            WicketKeeperProfile keeperProfile = CreateAsset<WicketKeeperProfile>("Assets/Settings/Match/Wicketkeeper_Default.asset");
            FieldingFormationProfile formationProfile = CreateAsset<FieldingFormationProfile>("Assets/Settings/Match/FieldingFormation_T20.asset");
            ConfigureProfiles(rules, odiRules, testRules, pitchProfile, bowlingProfile, bowlingAIProfile,
                shotBook, fieldingProfile, keeperProfile, formationProfile);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "CricketTrainingGround";

            GameObject groundRoot = new GameObject("CC0 Cricket Ground and Players");
            groundRoot.AddComponent<CricketGroundSceneBootstrapper>();
            groundRoot.AddComponent<CricketStadiumPresentation>();
            groundRoot.AddComponent<CricketOutfieldMowing>();
            groundRoot.AddComponent<CricketPitchPresentation>();
            groundRoot.AddComponent<CricketStaticCharacterShowcase>();
            MobilePerformanceBootstrap performance = groundRoot.AddComponent<MobilePerformanceBootstrap>();
            SetReference(performance, "pipelineAsset", urpAsset);

            GameObject pitchRoot = new GameObject("Playable Pitch");
            pitchRoot.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            PitchWearMap wearMap = pitchRoot.AddComponent<PitchWearMap>();
            BoxCollider pitchCollider = pitchRoot.AddComponent<BoxCollider>();
            pitchCollider.size = new Vector3(3.05f, 0.12f, 12f);
            pitchCollider.center = new Vector3(0f, -0.06f, 0f);

            GameObject floor = new GameObject("Field Collision Floor");
            floor.transform.position = new Vector3(0f, -0.15f, 0f);
            BoxCollider floorCollider = floor.AddComponent<BoxCollider>();
            floorCollider.size = new Vector3(20f, 0.2f, 20f);

            GameObject matchSystems = new GameObject("Match Systems");
            MatchManager matchManager = matchSystems.AddComponent<MatchManager>();
            SetReference(matchManager, "rules", rules);
            SetReference(matchManager, "pitch", pitchProfile);
            DeliveryScoringController scoring = matchSystems.AddComponent<DeliveryScoringController>();
            SetReference(scoring, "matchManager", matchManager);
            MatchSetupController matchSetup = matchSystems.AddComponent<MatchSetupController>();
            SetReference(matchSetup, "matchManager", matchManager);
            MatchHudController matchHud = matchSystems.AddComponent<MatchHudController>();
            SetReference(matchHud, "matchManager", matchManager);
            CareerProgressionController career = matchSystems.AddComponent<CareerProgressionController>();
            SetReference(career, "matchManager", matchManager);

            GameObject batterRoot = new GameObject("Batter Gameplay Root");
            batterRoot.transform.position = new Vector3(0f, 0f, -2.5f);
            BattingController batting = batterRoot.AddComponent<BattingController>();
            CricketPlayerAnimator batterAnimator = batterRoot.AddComponent<CricketPlayerAnimator>();
            SetReference(batting, "shotBook", shotBook);
            SetFloat(batting, "confidence", 100f);
            SetFloat(batting, "startingConfidence", 100f);
            Transform contactPoint = CreateAnchor(batterRoot.transform, "Bat Contact Point", new Vector3(0f, 1f, 0.5f));

            GameObject nonStrikerRoot = new GameObject("NonStriker Gameplay Root");
            nonStrikerRoot.transform.position = new Vector3(0.8f, 0f, 8f);
            nonStrikerRoot.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            BattingController nonStrikerBatting = nonStrikerRoot.AddComponent<BattingController>();
            CricketPlayerAnimator nonStrikerAnimator = nonStrikerRoot.AddComponent<CricketPlayerAnimator>();
            SetReference(nonStrikerBatting, "shotBook", shotBook);
            SetFloat(nonStrikerBatting, "confidence", 100f);
            SetFloat(nonStrikerBatting, "startingConfidence", 100f);
            Transform nonStrikerContact = CreateAnchor(nonStrikerRoot.transform,
                "Bat Contact Point", new Vector3(0f, 1f, 0.5f));

            GameObject creaseAnchors = new GameObject("Running Crease Anchors");
            Transform strikerCrease = CreateAnchor(creaseAnchors.transform, "Striker Crease",
                batterRoot.transform.position);
            Transform nonStrikerCrease = CreateAnchor(creaseAnchors.transform, "Non-Striker Crease",
                nonStrikerRoot.transform.position);
            RunningBetweenWickets running = matchSystems.AddComponent<RunningBetweenWickets>();
            SetReference(running, "strikerCrease", strikerCrease);
            SetReference(running, "nonStrikerCrease", nonStrikerCrease);
            SerializedObject runningSerialized = new SerializedObject(running);
            SetRunner(runningSerialized.FindProperty("striker"), batterRoot.transform, batterAnimator);
            SetRunner(runningSerialized.FindProperty("nonStriker"), nonStrikerRoot.transform, nonStrikerAnimator);
            runningSerialized.ApplyModifiedPropertiesWithoutUndo();

            GameObject bowlerRoot = new GameObject("Bowler Gameplay Root");
            bowlerRoot.transform.position = new Vector3(-1.2f, 0f, 8f);
            bowlerRoot.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            CricketPlayerAnimator bowlerAnimator = bowlerRoot.AddComponent<CricketPlayerAnimator>();
            Transform releasePoint = CreateAnchor(bowlerRoot.transform, "Bowler Release Point", new Vector3(-1.2f, 1.9f, 0f));

            GameObject ballObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ballObject.name = "Match Cricket Ball";
            ballObject.transform.position = new Vector3(0f, 1.9f, 8f);
            ballObject.transform.localScale = Vector3.one * 0.073f;
            SphereCollider ballCollider = ballObject.GetComponent<SphereCollider>();
            ballCollider.radius = 0.5f;
            Material ballMaterial = CreateBallMaterial();
            Renderer ballRenderer = ballObject.GetComponent<Renderer>();
            if (ballRenderer != null) ballRenderer.sharedMaterial = ballMaterial;
            Rigidbody body = ballObject.AddComponent<Rigidbody>();
            body.mass = 0.156f;
            body.isKinematic = true;
            CricketBallController ball = ballObject.AddComponent<CricketBallController>();
            SetReference(ball, "body", body);
            SetReference(ball, "pitchProfile", pitchProfile);
            SetReference(ball, "pitchCollider", pitchCollider);
            SetReference(ball, "pitchWearMap", wearMap);
            SetReference(ball, "matchManager", matchManager);

            GameObject audioObject = new GameObject("Cricket Match Audio");
            AudioSource effectsSource = audioObject.AddComponent<AudioSource>();
            effectsSource.playOnAwake = false;
            effectsSource.spatialBlend = 0f;
            effectsSource.volume = 0.9f;
            AudioSource crowdSource = audioObject.AddComponent<AudioSource>();
            crowdSource.playOnAwake = false;
            crowdSource.spatialBlend = 0f;
            crowdSource.loop = true;
            crowdSource.volume = 0.24f;
            CricketAudioController audioController = audioObject.AddComponent<CricketAudioController>();
            SetReference(audioController, "ball", ball);
            SetReference(audioController, "effectsSource", effectsSource);
            SetReference(audioController, "crowdSource", crowdSource);

            BattingInputController battingInput = batterRoot.AddComponent<BattingInputController>();
            SetReference(battingInput, "batting", batting);
            SetReference(battingInput, "incomingBall", ball);
            SetReference(battingInput, "contactPoint", contactPoint);

            BattingInputController nonStrikerInput = nonStrikerRoot.AddComponent<BattingInputController>();
            SetReference(nonStrikerInput, "batting", nonStrikerBatting);
            SetReference(nonStrikerInput, "contactPoint", nonStrikerContact);

            BowlingController bowling = bowlerRoot.AddComponent<BowlingController>();
            SetReference(bowling, "profile", bowlingProfile);
            SetReference(bowling, "releasePoint", releasePoint);
            SetReference(bowling, "batterReference", batterRoot.transform);
            SetFloat(bowling, "pitchLengthScale", 0.5f);
            BowlingAIController bowlingAI = bowlerRoot.AddComponent<BowlingAIController>();
            SetReference(bowlingAI, "profile", bowlingAIProfile);
            SetReference(bowlingAI, "opposingBatter", batting);

            GameObject umpireRoot = new GameObject("Umpire Rules Reference");
            umpireRoot.transform.position = new Vector3(2f, 0f, 0f);
            UmpireRulesEngine umpire = umpireRoot.AddComponent<UmpireRulesEngine>();
            SetReference(umpire, "pitchReference", pitchRoot.transform);

            GameObject wicketObject = new GameObject("Bowled and Hit-Wicket Sensor");
            wicketObject.transform.position = new Vector3(0f, 0.36f, -3.2f);
            BoxCollider wicketCollider = wicketObject.AddComponent<BoxCollider>();
            wicketCollider.size = new Vector3(0.25f, 0.72f, 0.08f);
            CricketWicketSensor wicketSensor = wicketObject.AddComponent<CricketWicketSensor>();
            SetReference(wicketSensor, "scoring", scoring);
            SetReference(wicketSensor, "audioController", audioController);
            SetReference(wicketSensor, "running", running);
            SetBool(wicketSensor, "isStrikerEnd", true);

            GameObject bowlerEndWicketObject = new GameObject("Bowler-End Run-Out Sensor");
            bowlerEndWicketObject.transform.position = new Vector3(0f, 0.36f, 9f);
            BoxCollider bowlerEndWicketCollider = bowlerEndWicketObject.AddComponent<BoxCollider>();
            bowlerEndWicketCollider.size = new Vector3(0.25f, 0.72f, 0.08f);
            CricketWicketSensor bowlerEndWicketSensor =
                bowlerEndWicketObject.AddComponent<CricketWicketSensor>();
            SetReference(bowlerEndWicketSensor, "scoring", scoring);
            SetReference(bowlerEndWicketSensor, "audioController", audioController);
            SetReference(bowlerEndWicketSensor, "running", running);
            SetBool(bowlerEndWicketSensor, "isStrikerEnd", false);

            GameObject keeperRoot = new GameObject("Wicketkeeper Gameplay Root");
            keeperRoot.transform.position = new Vector3(0f, 0f, -4.2f);
            keeperRoot.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            Transform gloves = CreateAnchor(keeperRoot.transform, "Keeper Gloves", new Vector3(0f, 0.9f, 0f));
            WicketKeeperController wicketKeeper = keeperRoot.AddComponent<WicketKeeperController>();
            CricketPlayerAnimator keeperAnimator = keeperRoot.AddComponent<CricketPlayerAnimator>();
            SetReference(wicketKeeper, "profile", keeperProfile);
            SetReference(wicketKeeper, "gloves", gloves);
            SetReference(wicketKeeper, "stumps", wicketObject.transform);

            FielderController pointFielder = CreateFielder("Fielder Point Root",
                new Vector3(4f, 0f, -1f), fieldingProfile);
            FielderController midOffFielder = CreateFielder("Fielder MidOff Root",
                new Vector3(-4f, 0f, 2f), fieldingProfile);
            FielderController squareLegFielder = CreateFielder("Fielder SquareLeg Root",
                new Vector3(4f, 0f, -5f), fieldingProfile);

            GameObject boundaryObject = new GameObject("Boundary Exit Volume");
            boundaryObject.transform.position = new Vector3(0f, 40f, 0f);
            BoxCollider boundaryCollider = boundaryObject.AddComponent<BoxCollider>();
            boundaryCollider.isTrigger = true;
            boundaryCollider.size = new Vector3(18f, 100f, 18f);
            BoundaryScoringController boundary = boundaryObject.AddComponent<BoundaryScoringController>();
            SetReference(boundary, "scoring", scoring);
            SetReference(boundary, "audioController", audioController);

            GameObject cameraAnchors = new GameObject("Broadcast Camera Anchors");
            Transform broadcastAnchor = CreateAnchor(cameraAnchors.transform, "Broadcast", new Vector3(0f, 12f, -20f));
            Transform bowlerAnchor = CreateAnchor(cameraAnchors.transform, "Bowler", new Vector3(0f, 3.5f, 6f));
            Transform batterAnchor = CreateAnchor(cameraAnchors.transform, "Batter", new Vector3(0f, 3.5f, -8f));
            Transform fieldingAnchor = CreateAnchor(cameraAnchors.transform, "Fielding", new Vector3(0f, 13f, -10f));
            Transform lookTarget = CreateAnchor(cameraAnchors.transform, "Look Target", new Vector3(0f, 0.8f, 0f));

            GameObject cameraObject = new GameObject("Broadcast Gameplay Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
            camera.fieldOfView = 48f;
            camera.allowHDR = true;
            camera.allowMSAA = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.14f, 0.25f, 0.34f);
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 250f;
            cameraObject.transform.position = broadcastAnchor.position;
            cameraObject.transform.rotation = Quaternion.LookRotation(lookTarget.position - cameraObject.transform.position);

            GameObject sunObject = new GameObject("Stadium Sun Light");
            Light sun = sunObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.15f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.75f;
            sunObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
            RenderSettings.sun = sun;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.58f, 0.68f, 0.8f);
            RenderSettings.ambientEquatorColor = new Color(0.42f, 0.46f, 0.48f);
            RenderSettings.ambientGroundColor = new Color(0.22f, 0.24f, 0.2f);

            CricketCameraDirector cameraDirector = cameraObject.AddComponent<CricketCameraDirector>();
            SetReference(cameraDirector, "controlledCamera", camera);
            SetReference(cameraDirector, "broadcastAnchor", broadcastAnchor);
            SetReference(cameraDirector, "bowlerAnchor", bowlerAnchor);
            SetReference(cameraDirector, "batterAnchor", batterAnchor);
            SetReference(cameraDirector, "fieldingAnchor", fieldingAnchor);
            SetReference(cameraDirector, "lookTarget", lookTarget);
            SetReference(cameraDirector, "ball", ball);

            CricketMatchGameplayCoordinator coordinator = matchSystems.AddComponent<CricketMatchGameplayCoordinator>();
            SetReference(coordinator, "scoring", scoring);
            SetReference(coordinator, "bowling", bowling);
            SetReference(coordinator, "battingInput", battingInput);
            SetReference(coordinator, "matchBall", ball);
            SetReference(coordinator, "battingController", batting);
            SetReference(coordinator, "batterAnimator", batterAnimator);
            SetReference(coordinator, "bowlerAnimator", bowlerAnimator);
            SetReference(coordinator, "wicketKeeperAnimator", keeperAnimator);
            SetReference(coordinator, "cameraDirector", cameraDirector);
            SetReference(coordinator, "audioController", audioController);
            SetReference(coordinator, "wicketKeeper", wicketKeeper);
            SetReference(coordinator, "running", running);
            SetObjectArray(coordinator, "fielders", new UnityEngine.Object[] {
                pointFielder, midOffFielder, squareLegFielder
            });
            FieldingFormationController formationController = matchSystems.AddComponent<FieldingFormationController>();
            SetReference(formationController, "formation", formationProfile);
            SetReference(formationController, "matchManager", matchManager);
            SetReference(formationController, "pitchCentre", pitchRoot.transform);
            SetReference(formationController, "wicketKeeper", wicketKeeper);
            SetObjectArray(formationController, "fielders", new UnityEngine.Object[] {
                pointFielder, midOffFielder, squareLegFielder
            });
            SetReference(coordinator, "fieldingFormation", formationController);

            BowlingAIController aiController = bowlingAI;
            SetReference(aiController, "coordinator", coordinator);

            GameObject canvasObject = new GameObject("Training Ground UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            Text loadingLabel = CreateText(canvasObject.transform, "Ground Loading Status",
                new Vector2(0f, 78f), new Vector2(900f, 64f), 26, TextAnchor.MiddleCenter);
            Button retryButton = CreateButton(canvasObject.transform, "Retry Ground Download",
                "RETRY DOWNLOAD", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 12f), new Vector2(260f, 58f), 20);
            retryButton.gameObject.SetActive(false);
            CricketGroundLoadingUI loadingUi = canvasObject.AddComponent<CricketGroundLoadingUI>();
            SetReference(loadingUi, "statusLabel", loadingLabel);
            SetReference(loadingUi, "retryButton", retryButton);

            Text practiceStatus = CreateText(canvasObject.transform, "Practice Match Status",
                new Vector2(0f, 155f), new Vector2(1050f, 56f), 24, TextAnchor.MiddleCenter);
            Button bowlButton = CreateButton(canvasObject.transform, "Bowl Next Delivery",
                "BOWL NEXT BALL", new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-28f, 28f), new Vector2(300f, 76f), 24);
            Button runButton = CreateButton(canvasObject.transform, "Run Between Wickets",
                "RUN", new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-350f, 28f), new Vector2(150f, 76f), 24);
            runButton.interactable = false;

            CricketPracticeMatchFlow practiceFlow = matchSystems.AddComponent<CricketPracticeMatchFlow>();
            SetReference(practiceFlow, "matchManager", matchManager);
            SetReference(practiceFlow, "matchSetup", matchSetup);
            SetReference(practiceFlow, "coordinator", coordinator);
            SetReference(practiceFlow, "bowlingAI", aiController);
            SetReference(practiceFlow, "bowlingController", bowling);
            SetReference(practiceFlow, "running", running);
            SetReference(practiceFlow, "ball", ball);
            SetReference(practiceFlow, "umpire", umpire);
            SetReference(practiceFlow, "releasePoint", releasePoint);
            SetReference(practiceFlow, "batterReference", batterRoot.transform);
            SetReference(practiceFlow, "bowlButton", bowlButton);
            SetReference(practiceFlow, "runButton", runButton);
            SetReference(practiceFlow, "statusText", practiceStatus);\n            SetBool(practiceFlow, "startOnAwake", false);

            Button t20Button = CreateButton(canvasObject.transform, "T20 Mode",
                "T20", Vector2.zero, Vector2.zero, new Vector2(24f, -24f), new Vector2(120f, 58f), 22);
            Button odiButton = CreateButton(canvasObject.transform, "ODI Mode",
                "ODI", Vector2.zero, Vector2.zero, new Vector2(156f, -24f), new Vector2(120f, 58f), 22);
            Button testButton = CreateButton(canvasObject.transform, "Test Mode",
                "TEST", Vector2.zero, Vector2.zero, new Vector2(288f, -24f), new Vector2(120f, 58f), 22);
            Button declareButton = CreateButton(canvasObject.transform, "Declare Test Innings",
                "DECLARE INNINGS", Vector2.one, Vector2.one, new Vector2(-24f, -24f),
                new Vector2(230f, 58f), 18);
            declareButton.gameObject.SetActive(false);
            t20Button.GetComponent<RectTransform>().anchorMin = new Vector2(0f, 1f);
            t20Button.GetComponent<RectTransform>().anchorMax = new Vector2(0f, 1f);
            t20Button.GetComponent<RectTransform>().pivot = new Vector2(0f, 1f);
            odiButton.GetComponent<RectTransform>().anchorMin = new Vector2(0f, 1f);
            odiButton.GetComponent<RectTransform>().anchorMax = new Vector2(0f, 1f);
            odiButton.GetComponent<RectTransform>().pivot = new Vector2(0f, 1f);
            testButton.GetComponent<RectTransform>().anchorMin = new Vector2(0f, 1f);
            testButton.GetComponent<RectTransform>().anchorMax = new Vector2(0f, 1f);
            testButton.GetComponent<RectTransform>().pivot = new Vector2(0f, 1f);
            MatchModeSelectionController modeSelection = matchSystems.AddComponent<MatchModeSelectionController>();
            SetReference(modeSelection, "practiceFlow", practiceFlow);
            SetReference(modeSelection, "t20Rules", rules);
            SetReference(modeSelection, "odiRules", odiRules);
            SetReference(modeSelection, "testRules", testRules);
            SetReference(modeSelection, "t20Button", t20Button);
            SetReference(modeSelection, "odiButton", odiButton);
            SetReference(modeSelection, "testButton", testButton);
            SetReference(modeSelection, "declareButton", declareButton);\n\n            CricketFrontEndFlow frontEnd = canvasObject.AddComponent<CricketFrontEndFlow>();\n            SetReference(frontEnd, "modeSelection", modeSelection);\n            SetReference(frontEnd, "practiceFlow", practiceFlow);\n            SetReference(frontEnd, "root", canvas.GetComponent<RectTransform>());

            Button groundedButton = CreateButton(canvasObject.transform, "Grounded Shot",
                "DRIVE", Vector2.zero, Vector2.zero, new Vector2(24f, 24f), new Vector2(120f, 58f), 20);
            Button loftedButton = CreateButton(canvasObject.transform, "Lofted Shot",
                "LOFT", Vector2.zero, Vector2.zero, new Vector2(156f, 24f), new Vector2(120f, 58f), 20);
            Button advanceButton = CreateButton(canvasObject.transform, "Advance Shot",
                "ADVANCE", Vector2.zero, Vector2.zero, new Vector2(288f, 24f), new Vector2(120f, 58f), 18);
            Button defensiveButton = CreateButton(canvasObject.transform, "Defensive Shot",
                "DEFEND", Vector2.zero, Vector2.zero, new Vector2(420f, 24f), new Vector2(120f, 58f), 18);
            BattingModifierSelectionController modifierSelection =
                matchSystems.AddComponent<BattingModifierSelectionController>();
            SetReference(modifierSelection, "battingInput", battingInput);
            SetReference(modifierSelection, "groundedButton", groundedButton);
            SetReference(modifierSelection, "loftedButton", loftedButton);
            SetReference(modifierSelection, "advanceButton", advanceButton);
            SetReference(modifierSelection, "defensiveButton", defensiveButton);

            GameObject eventSystemObject = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("Generated cricket practice scene with CC0 environment, static player models, batting input, bowling AI and match scoring. Verify in Unity Play Mode.");
        }

        private static UniversalRenderPipelineAsset EnsureUniversalRenderPipeline()
        {
            const string pipelinePath = "Assets/Settings/Rendering/WorldCricket_URP.asset";
            const string rendererPath = "Assets/Settings/Rendering/WorldCricket_URP_Renderer.asset";
            string directory = Path.GetDirectoryName(pipelinePath);
            EnsureFolder(directory);

            UniversalRenderPipelineAsset pipeline =
                AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(pipelinePath);
            if (pipeline == null && GraphicsSettings.defaultRenderPipeline is UniversalRenderPipelineAsset active)
                pipeline = active;

            if (pipeline == null)
            {
                ScriptableRendererData renderer =
                    AssetDatabase.LoadAssetAtPath<ScriptableRendererData>(rendererPath);
                if (renderer == null)
                {
                    MethodInfo factory = typeof(UniversalRenderPipelineAsset)
                        .GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
                        .FirstOrDefault(method => method.Name == "CreateRendererAsset" &&
                            method.GetParameters().Length == 4 &&
                            method.GetParameters()[0].ParameterType == typeof(string));
                    if (factory == null)
                        throw new InvalidOperationException("URP 14 renderer asset factory was not found.");

                    ParameterInfo[] parameters = factory.GetParameters();
                    object rendererKind = Enum.Parse(parameters[1].ParameterType, "UniversalRenderer");
                    renderer = factory.Invoke(null, new object[] {
                        pipelinePath, rendererKind, true, "Renderer"
                    }) as ScriptableRendererData;
                    if (renderer == null)
                        throw new InvalidOperationException("Could not create the URP forward renderer asset.");
                }

                MethodInfo createPipeline = typeof(UniversalRenderPipelineAsset)
                    .GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
                    .FirstOrDefault(method => method.Name == "Create" &&
                        method.GetParameters().Length == 1 &&
                        method.GetParameters()[0].ParameterType.IsAssignableFrom(renderer.GetType()));
                if (createPipeline == null)
                    throw new InvalidOperationException("URP pipeline asset factory was not found.");
                pipeline = createPipeline.Invoke(null, new object[] { renderer }) as UniversalRenderPipelineAsset;
                if (pipeline == null)
                    throw new InvalidOperationException("Could not create the URP pipeline asset.");
                AssetDatabase.CreateAsset(pipeline, pipelinePath);
            }

            pipeline.renderScale = 0.9f;
            pipeline.msaaSampleCount = 2;
            pipeline.supportsHDR = true;
            pipeline.supportsCameraDepthTexture = true;
            pipeline.supportsCameraOpaqueTexture = false;
            pipeline.supportsDynamicBatching = true;
            pipeline.useSRPBatcher = true;
            pipeline.maxAdditionalLightsCount = 2;
            pipeline.shadowDistance = 35f;
            pipeline.shadowCascadeCount = 2;
            GraphicsSettings.defaultRenderPipeline = pipeline;

            int originalQuality = QualitySettings.GetQualityLevel();
            try
            {
                for (int i = 0; i < QualitySettings.names.Length; i++)
                {
                    QualitySettings.SetQualityLevel(i, false);
                    QualitySettings.renderPipeline = pipeline;
                }
            }
            finally
            {
                QualitySettings.SetQualityLevel(originalQuality, false);
            }

            EditorUtility.SetDirty(pipeline);
            AssetDatabase.SaveAssets();
            Debug.Log("Configured URP 14 mobile profile: 0.9 render scale, 2x MSAA, HDR, SRP Batcher.");
            return pipeline;
        }

        private static void ConfigureProfiles(MatchRulesProfile rules, MatchRulesProfile odiRules,
            MatchRulesProfile testRules, PitchProfile pitch,
            BowlingDeliveryProfile bowling, BowlingAIProfile bowlingAI, ShotBookProfile shotBook,
            FieldingUnitProfile fielding, WicketKeeperProfile keeper,
            FieldingFormationProfile formation)
        {
            rules.format = MatchFormat.T20;
            rules.displayName = "T20";
            rules.inningsPerTeam = 1;
            rules.wicketsPerInnings = 10;
            rules.oversPerInnings = 20;
            rules.usePowerplay = true;
            rules.powerplayOvers = 6;
            rules.maximumFieldersOutsideCircleDuringPowerplay = 2;
            rules.maximumFieldersOutsideCircleAfterPowerplay = 5;

            odiRules.format = MatchFormat.ODI;
            odiRules.displayName = "ODI";
            odiRules.inningsPerTeam = 1;
            odiRules.wicketsPerInnings = 10;
            odiRules.oversPerInnings = 50;
            odiRules.usePowerplay = true;
            odiRules.powerplayOvers = 10;
            odiRules.maximumFieldersOutsideCircleDuringPowerplay = 2;
            odiRules.maximumFieldersOutsideCircleAfterPowerplay = 5;

            testRules.format = MatchFormat.Test;
            testRules.displayName = "Test";
            testRules.inningsPerTeam = 2;
            testRules.wicketsPerInnings = 10;
            testRules.oversPerInnings = 0;
            testRules.usePowerplay = false;
            testRules.scheduledDays = 5;
            testRules.sessionsPerDay = 3;
            testRules.oversPerSession = 30;
            testRules.allowFollowOn = true;
            testRules.followOnLeadRuns = 200;
            testRules.allowDeclarations = true;

            pitch.pitchName = "Hard and Flat";
            pitch.condition = PitchCondition.HardFlat;
            bowling.style = BowlingStyle.FastMedium;
            bowling.baseSpeedKmh = 126f;
            bowling.accuracy = 0.78f;
            bowling.stamina = 1f;
            bowling.effort = 0.9f;
            bowling.swing = SwingMode.Conventional;
            bowling.swingAmount = 0.15f;
            bowlingAI.yorkerFrequency = 0.16f;
            bowlingAI.bouncerFrequency = 0.1f;
            bowlingAI.wideLineFrequency = 0.06f;
            bowlingAI.lineVariation = 0.2f;
            bowlingAI.lengthVariation = 0.2f;
            bowlingAI.decisionQuality = 0.8f;
            fielding.runSpeed = 6.5f;
            fielding.acceleration = 4f;
            fielding.stoppingDistance = 0.8f;
            fielding.catchRadius = 1.1f;
            fielding.maximumCatchSpeed = 18f;
            fielding.catchingSkill = 0.82f;
            fielding.pickupRadius = 0.65f;
            keeper.reactionRadius = 2.2f;
            keeper.collectionRadius = 0.8f;
            keeper.takeHeight = 1.5f;
            keeper.catchingSkill = 0.9f;
            keeper.gloveReachBonus = 0.2f;
            formation.fieldingCircleRadius = 5f;
            SerializedObject formationSerialized = new SerializedObject(formation);
            SerializedProperty positions = formationSerialized.FindProperty("positions");
            positions.arraySize = 4;
            SetFormationSlot(positions.GetArrayElementAtIndex(0), FieldingPosition.Point, -0.4f, 0.2f, false);
            SetFormationSlot(positions.GetArrayElementAtIndex(1), FieldingPosition.MidOff, 0.4f, 0.2f, false);
            SetFormationSlot(positions.GetArrayElementAtIndex(2), FieldingPosition.SquareLeg, 0.7f, -0.5f, true);
            SetFormationSlot(positions.GetArrayElementAtIndex(3), FieldingPosition.WicketKeeper, 0f, 0.47f, false);
            formationSerialized.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject serialized = new SerializedObject(shotBook);
            SerializedProperty shots = serialized.FindProperty("equippedShots");
            shots.arraySize = 12;
            for (int i = 0; i < shots.arraySize; i++)
            {
                SerializedProperty shot = shots.GetArrayElementAtIndex(i);
                shot.FindPropertyRelative("zone").enumValueIndex = i;
                shot.FindPropertyRelative("displayName").stringValue = ((ShotZone)i).ToString();
                shot.FindPropertyRelative("exitSpeedMetresPerSecond").floatValue = 24f;
                shot.FindPropertyRelative("loftAngle").floatValue = 14f;
                shot.FindPropertyRelative("minimumConfidence").floatValue = 0f;
                shot.FindPropertyRelative("confidenceCost").floatValue = 5f;
                shot.FindPropertyRelative("timingPowerMultiplier").floatValue = 1f;
                shot.FindPropertyRelative("animationState").stringValue = "Drive";
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(rules);
            EditorUtility.SetDirty(odiRules);
            EditorUtility.SetDirty(testRules);
            EditorUtility.SetDirty(pitch);
            EditorUtility.SetDirty(bowling);
            EditorUtility.SetDirty(bowlingAI);
            EditorUtility.SetDirty(shotBook);
            EditorUtility.SetDirty(fielding);
            EditorUtility.SetDirty(keeper);
            EditorUtility.SetDirty(formation);
            AssetDatabase.SaveAssets();
        }

        private static Material CreateBallMaterial()
        {
            const string path = "Assets/Settings/Materials/CricketBall.mat";
            string directory = Path.GetDirectoryName(path);
            EnsureFolder(directory);
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            material = new Material(shader);
            material.name = "Cricket Ball - Red Leather";
            material.color = new Color(0.62f, 0.035f, 0.045f, 1f);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static void EnsureFolder(string folder)
        {
            if (string.IsNullOrWhiteSpace(folder)) return;
            string[] segments = folder.Replace('\\', '/').Split('/');
            string current = segments[0];
            for (int i = 1; i < segments.Length; i++)
            {
                string next = current + "/" + segments[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, segments[i]);
                current = next;
            }
        }

        private static T CreateAsset<T>(string path) where T : ScriptableObject
        {
            string directory = Path.GetDirectoryName(path);
            EnsureFolder(directory);
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
            }
            return asset;
        }

        private static Transform CreateAnchor(Transform parent, string name, Vector3 localPosition)
        {
            GameObject anchor = new GameObject(name);
            anchor.transform.SetParent(parent, false);
            anchor.transform.localPosition = localPosition;
            return anchor.transform;
        }

        private static Text CreateText(Transform parent, string name, Vector2 position,
            Vector2 size, int fontSize, TextAnchor alignment)
        {
            GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(parent, false);
            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            Text text = textObject.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            text.raycastTarget = false;
            return text;
        }

        private static Button CreateButton(Transform parent, string name, string label,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size, int fontSize)
        {
            GameObject buttonObject = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = anchorMax;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            Image image = buttonObject.GetComponent<Image>();
            image.color = new Color(0.06f, 0.2f, 0.31f, 0.96f);
            Button button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;

            GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
            labelObject.transform.SetParent(buttonObject.transform, false);
            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
            Text text = labelObject.GetComponent<Text>();
            text.text = label;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.raycastTarget = false;
            return button;
        }

        private static void SetReference(UnityEngine.Object target, string propertyName, UnityEngine.Object value)
        {
            SerializedObject serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(propertyName);
            if (property == null)
            {
                Debug.LogError("Missing serialized field " + propertyName + " on " + target.GetType().Name);
                return;
            }
            property.objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetRunner(SerializedProperty runner, Transform player, CricketPlayerAnimator animator)
        {
            if (runner == null) return;
            runner.FindPropertyRelative("player").objectReferenceValue = player;
            runner.FindPropertyRelative("animator").objectReferenceValue = animator;
            runner.FindPropertyRelative("speed").floatValue = 5.5f;
            runner.FindPropertyRelative("acceleration").floatValue = 10f;
        }

        private static void SetFormationSlot(SerializedProperty slot, FieldingPosition position,
            float lateral, float depth, bool outsideCircle)
        {
            slot.FindPropertyRelative("position").enumValueIndex = (int)position;
            slot.FindPropertyRelative("lateral").floatValue = lateral;
            slot.FindPropertyRelative("depth").floatValue = depth;
            slot.FindPropertyRelative("outsideCircle").boolValue = outsideCircle;
        }

        private static FielderController CreateFielder(string name, Vector3 position, FieldingUnitProfile profile)
        {
            GameObject root = new GameObject(name);
            root.transform.position = position;
            FielderController fielder = root.AddComponent<FielderController>();
            CricketPlayerAnimator animator = root.AddComponent<CricketPlayerAnimator>();
            SetReference(fielder, "profile", profile);
            SetReference(fielder, "playerAnimator", animator);
            SetFloat(fielder, "groundHeight", 0f);
            SetBool(fielder, "useNavMesh", false);
            return fielder;
        }

        private static void SetObjectArray(UnityEngine.Object target, string propertyName, UnityEngine.Object[] values)
        {
            SerializedObject serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(propertyName);
            if (property == null) return;
            property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
                property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetBool(UnityEngine.Object target, string propertyName, bool value)
        {
            SerializedObject serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(propertyName);
            if (property == null) return;
            property.boolValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetFloat(UnityEngine.Object target, string propertyName, float value)
        {
            SerializedObject serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(propertyName);
            if (property == null) return;
            property.floatValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
#endif