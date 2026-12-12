using System;
using System.IO;
using System.Linq;
using ByteDance.PICO.XR;
using ByteDance.PICO.XR.Editor;
using Shiguang.Ch01;
using Shiguang.Ch02;
using Shiguang.Ch03;
using Shiguang.Ch04;
using Shiguang.Ch07;
using Shiguang.Ch10;
using Shiguang.Core;
using Shiguang.Interaction;
using Shiguang.Shell;
using TMPro;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.SpatialTracking;
using UnityEngine.UI;
using UnityEngine.XR;
using UnityEngine.XR.Management;

namespace Shiguang.Editor
{
    public static class ShiguangSetup
    {
        private const string PackageId = "com.shiguang.vr";
        private const string ShellScene = "Assets/Scenes/Shell.unity";
        private const string Ch01Scene = "Assets/Scenes/Ch01_Echo.unity";
        private const string Ch02Scene = "Assets/Scenes/Ch02_Radio.unity";
        private const string Ch03Scene = "Assets/Scenes/Ch03_Friday.unity";
        private const string Ch04Scene = "Assets/Scenes/Ch04_SeventhVersion.unity";
        private const string Ch07Scene = "Assets/Scenes/Ch07_SeventeenthObservation.unity";
        private const string Ch10Scene = "Assets/Scenes/Ch10_OldPhone.unity";
        private const string HtmlDemoScene = "Assets/Scenes/HtmlDemo.unity";
        private const string HoloDemoScene = "Assets/Scenes/HoloDemo.unity";
        private static TMP_FontAsset sans;
        private static TMP_FontAsset serif;
        private static TMP_FontAsset mono;

        public static void ImportTMP()
        {
            string path = "Library/PackageCache/com.unity.textmeshpro@3.0.7/Package Resources/TMP Essential Resources.unitypackage";
            if (!File.Exists(path))
                throw new FileNotFoundException("TMP essential resources not found", path);
            AssetDatabase.ImportPackage(path, false);
            AssetDatabase.Refresh();
            Debug.Log("SHIGUANG_TMP_IMPORT_OK");
        }

        [MenuItem("拾光集/1. Configure Project")]
        public static void Configure()
        {
            EnsureFolder("Assets", "Scenes");
            EnsureFolder("Assets", "XR");
            EnsureFolder("Assets/XR", "Settings");
            PlayerSettings.companyName = "Shiguang";
            PlayerSettings.productName = "拾光集";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, PackageId);
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.runInBackground = true;
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });
            foreach (NamedBuildTarget target in new[] { NamedBuildTarget.Standalone, NamedBuildTarget.Android })
            {
                string defines = PlayerSettings.GetScriptingDefineSymbols(target);
                if (!defines.Contains("DOTWEEN_NOPHYSICS2D"))
                    PlayerSettings.SetScriptingDefineSymbols(target, string.IsNullOrEmpty(defines) ? "DOTWEEN_NOPHYSICS2D" : defines + ";DOTWEEN_NOPHYSICS2D");
            }
            QualitySettings.antiAliasing = 4;
            QualitySettings.vSyncCount = 0;
            QualitySettings.shadowDistance = 12.0f;
            QualitySettings.pixelLightCount = 2;
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            ConfigureLoader();
            PXR_Settings settings = PXR_Settings.GetSettings();
            if (settings == null)
            {
                settings = ScriptableObject.CreateInstance<PXR_Settings>();
                AssetDatabase.CreateAsset(settings, "Assets/XR/Settings/PXR_Settings.asset");
                EditorBuildSettings.AddConfigObject("ByteDance.PICO.XR.Settings", settings, true);
            }
            settings.appMode = PXR_Settings.AppMode.XR;
            settings.reprojectionMode = PxrReprojectionMode.None;
            EditorUtility.SetDirty(settings);
            PXR_ProjectSetting project = PXR_ProjectSetting.GetProjectConfig();
            project.isSpatialAdapter = false;
            project.isDataCollectionDisabled = true;
            // Late latching updates the render pose after Unity has already built
            // the culling frustum.  On this PICO OS it makes edge models disappear
            // until the head points back at the stale culling direction, so keep it
            // off for this project.  MRC is not used here either.
            project.latelatching = false;
            project.openMRC = false;
            project.handTracking = false;
            PXR_ProjectSetting.SaveAssets();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            PXR_Utils.UpdateSDKSymbols();
            Debug.Log("SHIGUANG_CONFIGURE_OK " + PackageId);
        }

        [MenuItem("拾光集/2. Create Scenes")]
        public static void CreateAllScenes()
        {
            Configure();
            EnsureFonts();
            CreateShell();
            CreateCh01();
            CreateCh02();
            CreateCh03();
            CreateCh04();
            CreateCh07();
            CreateCh10();
            CreateHtmlDemo();
            CreateHoloDemo();
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ShellScene, true),
                new EditorBuildSettingsScene(Ch01Scene, true),
                new EditorBuildSettingsScene(Ch02Scene, true),
                new EditorBuildSettingsScene(Ch03Scene, true),
                new EditorBuildSettingsScene(Ch04Scene, true),
                new EditorBuildSettingsScene(Ch07Scene, true),
                new EditorBuildSettingsScene(Ch10Scene, true),
                new EditorBuildSettingsScene(HtmlDemoScene, true),
                new EditorBuildSettingsScene(HoloDemoScene, true)
            };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("SHIGUANG_SCENES_OK");
        }

        public static void BuildAndroid()
        {
            Directory.CreateDirectory("Build");
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { ShellScene, Ch01Scene, Ch02Scene, Ch03Scene, Ch04Scene, Ch07Scene, Ch10Scene, HtmlDemoScene, HoloDemoScene },
                locationPathName = Path.GetFullPath("Build/ShiguangVR.apk"),
                target = BuildTarget.Android,
                options = BuildOptions.CleanBuildCache
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new Exception("Android build failed: " + report.summary.result);
            Debug.Log("SHIGUANG_BUILD_OK " + options.locationPathName);
        }

        [MenuItem("拾光集/3. Build APK")]
        public static void BuildAll()
        {
            SeventhValidate.ValidateContentAndEndings();
            EchoValidate.ValidateContentAndEndings();
            RadioValidate.ValidateContentAndEndings();
            Ch03Validate.ValidateContentAndEndings();
            ReimportCh03ModelAssets();
            ReimportCh04ModelAssets();
            ReimportCh10Textures();
            CreateAllScenes();
            BuildAndroid();
        }

        private static void ReimportCh03ModelAssets()
        {
            foreach (string path in Directory.GetFiles("Assets/models/ch03_office", "*.fbx"))
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        }

        private static void ReimportCh04ModelAssets()
        {
            foreach (string path in Directory.GetFiles("Assets/models/ch04_office", "*.fbx"))
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        }

        private static void ReimportCh10Textures()
        {
            foreach (string path in Directory.GetFiles("Assets/Resources/Ch10/phone", "*.png"))
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        }

        public static void CreateShellScene()
        {
            Configure();
            EnsureFonts();
            CreateShell();
        }

        private static void CreateShell()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateApp();
            RigRefs rig = CreateRig(new Vector3(0.0f, 1.6f, 0.0f), "11171D");
            ShellController shell = new GameObject("Shell Controller").AddComponent<ShellController>();
            ShellArt.EnsureAssets();
            ConfigureEnvironment("2B241D", 0.085f, "F2D4A0", 0.80f);
            ShellEnvironment environment = new GameObject("Shiguang Archive").AddComponent<ShellEnvironment>();
            environment.Build(shell, rig.camera, sans, serif, mono);
            AddAudio("Hall Ambience", "Assets/Audio/Shell/shell_amb_hall.wav", true, 0.16f, 0.0f);
            AddAudio("Hall Theme", "Assets/Audio/Shell/shell_music_theme.mp3", true, 0.16f, 0.0f);
            OrientWorld(scene, rig);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ShellScene);
        }

        private static void CreateCh01()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateApp();
            RigRefs rig = CreateRig(new Vector3(0.0f, 1.15f, 0.3f), "0A0E14");
            GameObject chapterObject = new GameObject("CH.01 Echo");
            EchoChapterController chapter = chapterObject.AddComponent<EchoChapterController>();
            EchoFlowController flow = chapterObject.AddComponent<EchoFlowController>();
            GameObject systems = new GameObject("Echo Systems");
            EchoConversationController conversation = systems.AddComponent<EchoConversationController>();
            EchoTutorialController tutorial = systems.AddComponent<EchoTutorialController>();
            EchoWorkstationController workstation = systems.AddComponent<EchoWorkstationController>();
            EchoAudioDirector audioDirector = systems.AddComponent<EchoAudioDirector>();
            ConfigureEnvironment("0A0E14", 0.012f, "9AD8E6", 0.35f);
            ModelImportUtility.Spawn("Assets/models/ch01_echo/CH01_Room.fbx", "Night Duty Room", null);
            ModelImportUtility.Spawn("Assets/models/ch01_echo/CH01_Desk.fbx", "Desk", null).transform.position = new Vector3(0, 0, -0.45f);
            GameObject deskPhone = ModelImportUtility.Spawn("Assets/models/ch01_echo/CH01_DeskPhone_Assembly.fbx", "Desk Phone", null);
            deskPhone.transform.SetPositionAndRotation(new Vector3(-0.45f, 0.74f, -0.2f), Quaternion.Euler(0, 180, 0));
            ModelImportUtility.Spawn("Assets/models/ch01_echo/CH01_DeskLamp.fbx", "Lamp", null).transform.SetPositionAndRotation(new Vector3(0.6f, 0.74f, -0.18f), Quaternion.Euler(0, 180, 0));
            ModelImportUtility.Spawn("Assets/models/ch01_echo/CH01_MainScreenFrame.fbx", "Main Screen", null).transform.SetPositionAndRotation(new Vector3(0, 1.2f, -1.0f), Quaternion.Euler(0, 180, 0));
            ModelImportUtility.Spawn("Assets/models/ch01_echo/CH01_CorkBoard.fbx", "Evidence Board", null).transform.position = new Vector3(0, 1.4f, 2.3f);
            PanelRefs panel = CreatePanel("ECHO-Desk", new Vector3(0, 1.2f, -0.975f), Quaternion.identity, new Vector2(1920, 1080), 1.44f, "0F151D", rig.camera);
            CreateText(panel.transform, "回声 ECHO · 客服台", new Vector2(0, 485), new Vector2(1700, 60), 36, sans, "45C4D6");
            TMP_Text content = CreateText(panel.transform, string.Empty, new Vector2(0, 90), new Vector2(1640, 650), 26, sans, "E8EEF4");
            CreateButton(panel.transform, "档案", new Vector2(-675, -300), new Vector2(390, 100), tutorial.ViewProfile, "F0B45B");
            CreateButton(panel.transform, "听留言", new Vector2(-225, -300), new Vector2(390, 100), tutorial.PlayTutorialVoicemail, "F0B45B");
            CreateButton(panel.transform, "降级", new Vector2(225, -300), new Vector2(390, 100), tutorial.SubmitDowngrade, "F0B45B");
            CreateButton(panel.transform, "日志", new Vector2(675, -300), new Vector2(390, 100), workstation.ViewLog, "F0B45B");
            CreateButton(panel.transform, "并排", new Vector2(-675, -430), new Vector2(390, 100), workstation.Compare, "F0B45B");
            CreateButton(panel.transform, "案件板", new Vector2(-225, -430), new Vector2(390, 100), workstation.CompleteBoard, "F0B45B");
            CreateButton(panel.transform, "工单历史", new Vector2(225, -430), new Vector2(390, 100), workstation.ReadTicket, "45C4D6");
            CreateButton(panel.transform, "V3", new Vector2(675, -430), new Vector2(390, 100), workstation.PlayV3, "F2544E");
            AudioSource family = CreateSpatialAudio("Family Audio", new Vector3(-1.3f, 1.2f, 0.0f), "Assets/Audio/Ch01/sfx_family.wav");
            AudioSource echo = CreateSpatialAudio("Echo Audio", new Vector3(0, 1.2f, -1.3f), "Assets/Audio/Ch01/sfx_echo.wav");
            AudioSource human = CreateSpatialAudio("Human Audio", new Vector3(0, 1.45f, 2.2f), "Assets/Audio/Ch01/sfx_human.wav");
            AudioSource guardian = CreateSpatialAudio("Guardian Audio", new Vector3(-1.1f, 1.2f, 1.1f), "Assets/Audio/Ch01/sfx_guardian.wav");
            AudioSource leftVoice = CreateSpatialAudio("Family Voice", new Vector3(-1.3f, 1.2f, 0.0f), null);
            AudioSource rearVoice = CreateSpatialAudio("Unknown Voice", new Vector3(0, 1.45f, 2.2f), null);
            AudioSource rearFan = CreateSpatialAudio("Tunnel Fan", new Vector3(0, 1.45f, 2.2f), null);
            Bind(conversation, "conversationText", content);
            Bind(conversation, "familySource", family);
            Bind(conversation, "echoSource", echo);
            Bind(conversation, "humanSource", human);
            Bind(conversation, "guardianSource", guardian);
            Bind(conversation, "familySfx", "Assets/Audio/Ch01/sfx_family.wav");
            Bind(conversation, "echoSfx", "Assets/Audio/Ch01/sfx_echo.wav");
            Bind(conversation, "humanSfx", "Assets/Audio/Ch01/sfx_human.wav");
            Bind(conversation, "guardianSfx", "Assets/Audio/Ch01/sfx_guardian.wav");
            Bind(tutorial, "content", content);
            Bind(tutorial, "voicemailSource", leftVoice);
            Bind(tutorial, "voicemailClip", "Assets/Audio/Ch01/vm_xu_mingyuan.mp3");
            Bind(tutorial, "flow", flow);
            Bind(tutorial, "conversation", conversation);
            Bind(workstation, "content", content);
            Bind(workstation, "flow", flow);
            Bind(workstation, "conversation", conversation);
            Bind(workstation, "audioDirector", audioDirector);
            Bind(audioDirector, "flow", flow);
            Bind(audioDirector, "leftSource", leftVoice);
            Bind(audioDirector, "leftRearSource", guardian);
            Bind(audioDirector, "rearSource", rearVoice);
            Bind(audioDirector, "rearFanSource", rearFan);
            Bind(audioDirector, "vm1", "Assets/Audio/Ch01/vm_1_zhou.mp3");
            Bind(audioDirector, "vm2", "Assets/Audio/Ch01/vm_2_shen.mp3");
            Bind(audioDirector, "vm3", "Assets/Audio/Ch01/vm_3_unknown.mp3");
            Bind(audioDirector, "fanHum", "Assets/Audio/Ch01/amb_fan_hum.wav");
            EchoPhoneController phoneController = systems.AddComponent<EchoPhoneController>();
            EchoEndingController endingController = systems.AddComponent<EchoEndingController>();
            Bind(flow, "conversation", conversation);
            Bind(flow, "phone", phoneController);
            Bind(flow, "endingController", endingController);
            Bind(phoneController, "flow", flow);
            Bind(phoneController, "audioDirector", audioDirector);
            Transform handset = FindChild(deskPhone.transform, "Handset");
            handset.gameObject.AddComponent<GrabbableObject>();
            Transform handsetSocket = FindChild(deskPhone.transform, "Socket_Handset");
            AudioSource phoneRing = CreateSpatialAudio("Desk Phone Ring", deskPhone.transform.position, "Assets/Audio/Ch01/sfx_ring_desk.wav");
            AudioSource phoneCall = CreateSpatialAudio("Desk Phone Call", FindChild(deskPhone.transform, "Audio_Handset").position, null);
            AudioSource phoneFeedback = CreateSpatialAudio("Desk Phone Feedback", deskPhone.transform.position, null);
            phoneRing.transform.SetParent(deskPhone.transform, true);
            phoneCall.transform.SetParent(handset, true);
            phoneFeedback.transform.SetParent(deskPhone.transform, true);
            Bind(phoneController, "handset", handset);
            Bind(phoneController, "handsetSocket", handsetSocket);
            Bind(phoneController, "ringSource", phoneRing);
            Bind(phoneController, "callSource", phoneCall);
            Bind(phoneController, "feedbackSource", phoneFeedback);
            Bind(phoneController, "ringClip", "Assets/Audio/Ch01/sfx_ring_desk.wav");
            Bind(phoneController, "pickClip", "Assets/Audio/Ch01/sfx_handset_pick.wav");
            Bind(phoneController, "hangClip", "Assets/Audio/Ch01/sfx_handset_hang.wav");
            Bind(phoneController, "r1Clip", "Assets/Audio/Ch01/call_r1_akai.mp3");
            Bind(phoneController, "r2Clip", "Assets/Audio/Ch01/call_r2_zhou.mp3");
            Bind(phoneController, "r3Clip", "Assets/Audio/Ch01/call_r3_shen.mp3");
            PanelRefs actions = CreatePanel("Echo Actions", new Vector3(1.15f, 1.2f, -0.85f), Quaternion.Euler(0, -25, 0), new Vector2(1440, 1080), 1.0f, "0F151D", rig.camera);
            CreateText(actions.transform, "问询", new Vector2(0, 480), new Vector2(1200, 54), 30, sans, "45C4D6");
            EchoQuestionData questionData = JsonUtility.FromJson<EchoQuestionData>(File.ReadAllText("Assets/Resources/Content/questions.json"));
            string[] cards = questionData.commonCards.Concat(questionData.clueCards).ToArray();
            for (int index = 0; index < cards.Length; index++)
            {
                GameObject button = CreateButton(actions.transform, cards[index], new Vector2(-540 + index % 4 * 360, 400 - index / 4 * 70), new Vector2(330, 56), null, "F0B45B", 20.0f);
                AttachEchoAction(button, flow, cards[index], 0, "Card");
            }
            CreateButton(actions.transform, "发送", new Vector2(0, 40), new Vector2(300, 58), flow.SendInquiry, "45C4D6");
            string[] trustLabels = { "我不会上报你的位置。", "我只做交付，别的我不管。", "我按规定办事。" };
            for (int index = 0; index < trustLabels.Length; index++)
            {
                GameObject button = CreateButton(actions.transform, trustLabels[index], new Vector2(-480 + index * 480, -40), new Vector2(450, 62), null, "F0B45B", 19.0f);
                AttachEchoAction(button, flow, null, index, "Trust");
            }
            CreateButton(actions.transform, "身份核验", new Vector2(-360, -112), new Vector2(450, 58), flow.StartVerification, "45C4D6");
            CreateButton(actions.transform, "夜班处置规程", new Vector2(360, -112), new Vector2(450, 58), workstation.ReadProtocol, "45C4D6");
            string[] responses = { "本次核验仅用于交付，不记录登录位置。", "不核验就冻结账户。", "按规定，我只能上报。" };
            for (int index = 0; index < responses.Length; index++)
            {
                GameObject button = CreateButton(actions.transform, responses[index], new Vector2(-480 + index * 480, -184), new Vector2(450, 62), null, "F0B45B", 17.0f);
                AttachEchoAction(button, flow, null, index, "Response");
            }
            string[] recipientIds = { "regulator", "press", "zhou" };
            string[] recipientLabels = { "市应急管理局举报信箱", "南方晨报深度报道组", "周岚（共同托管人）" };
            for (int index = 0; index < recipientIds.Length; index++)
            {
                GameObject button = CreateButton(actions.transform, recipientLabels[index], new Vector2(-480 + index * 480, -256), new Vector2(450, 62), null, "45C4D6", 18.0f);
                AttachEchoAction(button, flow, recipientIds[index], 0, "Recipient");
            }
            CreateButton(actions.transform, "确认交付", new Vector2(-540, -328), new Vector2(330, 60), flow.Deliver, "45C4D6");
            string[] closing = { "家属情绪稳定，已降级处理。", "家属要求关闭，已转白班。", "家属情绪激动，建议次日回访。" };
            for (int index = 0; index < closing.Length; index++)
            {
                GameObject button = CreateButton(actions.transform, closing[index], new Vector2(-180 + index * 360, -328), new Vector2(340, 60), null, "F0B45B", 16.0f);
                AttachEchoAction(button, flow, null, index, "Close");
            }
            CreateButton(actions.transform, "我会替你圆", new Vector2(-540, -400), new Vector2(330, 58), flow.PromiseCover, "F2544E", 20.0f);
            CreateButton(actions.transform, "冻结账户", new Vector2(-180, -400), new Vector2(330, 58), flow.Freeze, "F2544E", 20.0f);
            CreateButton(actions.transform, "上报", new Vector2(180, -400), new Vector2(330, 58), flow.ReportLocation, "F2544E", 20.0f);
            CreateButton(actions.transform, "冻结家属端", new Vector2(540, -400), new Vector2(330, 58), flow.FreezeFamily, "F2544E", 20.0f);
            CreateButton(actions.transform, "V1", new Vector2(-480, -472), new Vector2(300, 58), audioDirector.PlayV1, "45C4D6");
            CreateButton(actions.transform, "V2", new Vector2(-120, -472), new Vector2(300, 58), audioDirector.PlayV2, "45C4D6");
            CreateButton(actions.transform, "见证试探", new Vector2(240, -472), new Vector2(300, 58), workstation.WitnessProbe, "45C4D6");
            CreateButton(actions.transform, "等待至超时", new Vector2(555, -472), new Vector2(266, 52), flow.Timeout, "F0B45B", 21);
            CreateButton(actions.transform, "继续会话", new Vector2(-360, -525), new Vector2(360, 48), tutorial.SubmitContinue, "F0B45B", 18.0f);
            CreateButton(actions.transform, "引导办理关闭", new Vector2(360, -525), new Vector2(360, 48), tutorial.SubmitClose, "F0B45B", 18.0f);
            PanelRefs echoEnding = CreatePanel("Echo Ending", new Vector3(0, 1.25f, -0.95f), Quaternion.identity, new Vector2(1600, 1000), 1.3f, "0F151D", rig.camera);
            TMP_Text echoEndingText = CreateText(echoEnding.transform, string.Empty, Vector2.zero, new Vector2(1440, 860), 30, serif, "E8EEF4");
            Bind(endingController, "flow", flow);
            Bind(endingController, "panel", echoEnding.canvas.gameObject);
            Bind(endingController, "content", echoEndingText);
            AddAudio("Room Ambience", "Assets/Audio/Ch01/amb_room.wav", true, 0.3f, 0.0f);
            OrientWorld(scene, rig);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, Ch01Scene);
        }

        private static void CreateCh02()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateApp();
            RigRefs rig = CreateRig(new Vector3(0.0f, 1.6f, 0.3f), "241A12");
            GameObject chapterObject = new GameObject("CH.02 Radio");
            RadioChapterController chapter = chapterObject.AddComponent<RadioChapterController>();
            RadioSignalController signal = chapterObject.AddComponent<RadioSignalController>();
            ConfigureEnvironment("6A5C4E", 0.008f, "E8935A", 0.75f);
            ModelImportUtility.Spawn("Assets/models/ch02_scene/CH02_Room.fbx", "Old House", null);
            GameObject table = ModelImportUtility.Spawn("Assets/models/ch02_scene/CH02_Table_Drawer_Assembly.fbx", "Table", null);
            table.transform.position = new Vector3(0, 0, -0.55f);
            GameObject radio = ModelImportUtility.Spawn("Assets/models/ch02_radio/CH02_Radio_Assembly.fbx", "Radio", null);
            radio.transform.SetPositionAndRotation(new Vector3(-0.15f, 0.75f, -0.55f), Quaternion.Euler(0, 180, 0));
            GameObject notebook = ModelImportUtility.Spawn("Assets/models/ch02_scene/CH02_Notebook_Assembly.fbx", "Notebook", null);
            notebook.transform.SetPositionAndRotation(new Vector3(0.42f, 0.756f, -0.45f), Quaternion.Euler(0, 180, 0));
            Transform tuning = FindChild(radio.transform, "TuningKnob");
            Transform volume = FindChild(radio.transform, "VolumeKnob");
            RadioKnob tuningInput = FindChild(radio.transform, "COL_TuningKnob").gameObject.AddComponent<RadioKnob>();
            RadioKnob volumeInput = FindChild(radio.transform, "COL_VolumeKnob").gameObject.AddComponent<RadioKnob>();
            Bind(tuningInput, "target", tuning);
            Bind(volumeInput, "target", volume);
            SetFloat(tuningInput, "minValue", 87.0f);
            SetFloat(tuningInput, "maxValue", 108.0f);
            SetFloat(tuningInput, "step", 0.1f);
            SetFloat(tuningInput, "unitsPerTurn", 10.0f);
            SetFloat(tuningInput, "value", 87.0f);
            SetFloat(volumeInput, "minValue", 0.0f);
            SetFloat(volumeInput, "maxValue", 10.0f);
            SetFloat(volumeInput, "step", 0.5f);
            SetFloat(volumeInput, "unitsPerTurn", 10.0f);
            SetFloat(volumeInput, "value", 5.0f);
            Bind(chapter, "signal", signal);
            Bind(chapter, "tuningKnob", tuningInput);
            Bind(chapter, "volumeKnob", volumeInput);
            ConfigureRadioSegments(signal);
            Vector3 speakerPosition = FindChild(radio.transform, "Audio_Speaker").position;
            AudioSource staticSource = CreateSpatialAudio("Radio Static", speakerPosition, "Assets/Audio/Ch02/sfx_static_loop.wav");
            AudioSource driftSource = CreateSpatialAudio("Radio Drift", speakerPosition, "Assets/Audio/Ch02/sfx_static_drift.wav");
            AudioSource tapeSource = CreateSpatialAudio("Tape Motor", speakerPosition, "Assets/Audio/Ch02/sfx_tape_play.wav");
            AudioSource voiceSource = CreateSpatialAudio("Tape Voice", speakerPosition, null);
            PanelRefs subtitlePanel = CreatePanel("Tape Subtitle", new Vector3(-0.15f, 1.32f, -0.55f), Quaternion.identity, new Vector2(1280, 400), 0.9f, "EFE6D2", rig.camera);
            TMP_Text subtitle = CreateText(subtitlePanel.transform, string.Empty, Vector2.zero, new Vector2(1180, 330), 30, serif, "2B2420");
            Bind(signal, "staticSource", staticSource);
            Bind(signal, "driftSource", driftSource);
            Bind(signal, "tapeSource", tapeSource);
            Bind(signal, "voiceSource", voiceSource);
            Bind(signal, "subtitle", subtitle);
            PanelRefs title = CreatePanel("Chapter Title", new Vector3(0, 1.75f, -1.1f), Quaternion.identity, new Vector2(1280, 720), 0.9f, "EFE6D2", rig.camera);
            CreateText(title.transform, "外婆的收音机", new Vector2(0, 60), new Vector2(1100, 120), 72, serif, "2B2420");
            CreateText(title.transform, "CH.02 · 温馨叙事", new Vector2(0, -90), new Vector2(900, 60), 28, sans, "6B5D4F");
            title.canvas.gameObject.AddComponent<CanvasGroup>();
            title.canvas.gameObject.AddComponent<TitleCardFade>();
            AudioSource ambienceDusk = CreateStereoAudio("Dusk Ambience", "Assets/Audio/Ch02/amb_dusk.wav", true, 0.3f);
            AudioSource ambienceDawn = CreateStereoAudio("Dawn Ambience", "Assets/Audio/Ch02/amb_dawn.wav", true, 0.0f);
            RadioFlowController radioFlow = chapterObject.AddComponent<RadioFlowController>();
            Bind(chapter, "flow", radioFlow);
            Bind(radioFlow, "chapter", chapter);
            Bind(radioFlow, "volumeKnob", volumeInput);
            GameObject tin = ModelImportUtility.Spawn("Assets/models/ch02_scene/CH02_TinBox_Assembly.fbx", "Tin Box", null);
            tin.transform.position = new Vector3(-0.55f, 0.75f, -0.45f);
            GameObject program = ModelImportUtility.Spawn("Assets/models/ch02_scene/CH02_ProgramSheet_Folded.fbx", "Program Sheet", null);
            program.transform.position = new Vector3(-0.55f, 0.83f, -0.45f);
            GameObject calendar = ModelImportUtility.Spawn("Assets/models/ch02_scene/CH02_Calendar.fbx", "Calendar", null);
            calendar.transform.position = new Vector3(-1.0f, 1.6f, -1.8f);
            GameObject alcohol = ModelImportUtility.Spawn("Assets/models/ch02_radio/CH02_AlcoholBottle.fbx", "Alcohol", null);
            alcohol.transform.position = new Vector3(0.52f, 0.75f, -0.68f);
            ModelImportUtility.Spawn("Assets/models/ch02_radio/CH02_CottonSwab.fbx", "Cotton Swab", null).transform.position = new Vector3(0.35f, 0.75f, -0.66f);
            GameObject pencil = ModelImportUtility.Spawn("Assets/models/ch02_radio/CH02_Pencil.fbx", "Pencil", null);
            pencil.transform.position = new Vector3(0.12f, 0.75f, -0.68f);
            GameObject tapeLabel = ModelImportUtility.Spawn("Assets/models/ch02_radio/CH02_TapeLabel.fbx", "Tape Label", null);
            tapeLabel.transform.position = new Vector3(0.24f, 0.75f, -0.68f);
            GameObject blankTape = ModelImportUtility.Spawn("Assets/models/ch02_radio/CH02_Tape_Blank.fbx", "Blank Tape", null);
            blankTape.transform.position = new Vector3(-0.40f, 0.75f, -0.25f);
            ModelImportUtility.Spawn("Assets/models/ch02_radio/CH02_Screwdriver.fbx", "Screwdriver", null).transform.position = new Vector3(-0.42f, 0.75f, -0.70f);
            Transform capacitorSocket = FindChild(radio.transform, "Socket_Capacitor");
            GameObject oldCapacitor = ModelImportUtility.Spawn("Assets/models/ch02_radio/CH02_Capacitor_Old.fbx", "Old Capacitor", null);
            oldCapacitor.transform.SetPositionAndRotation(capacitorSocket.position, capacitorSocket.rotation);
            GameObject newCapacitor = ModelImportUtility.Spawn("Assets/models/ch02_radio/CH02_Capacitor_New.fbx", "New Capacitor", null);
            newCapacitor.transform.position = new Vector3(-0.50f, 0.83f, -0.42f);
            Transform[] screws = new Transform[4];
            for (int index = 0; index < screws.Length; index++)
            {
                screws[index] = FindChild(radio.transform, "RearScrew_" + (index + 1).ToString("00"));
                RadioScrew screw = screws[index].gameObject.AddComponent<RadioScrew>();
                RadioObjectInput input = screws[index].gameObject.AddComponent<RadioObjectInput>();
                input.index = index;
                input.flow = radioFlow;
                EnsureCollider(screws[index].gameObject);
                UnityEventTools.AddPersistentListener(screw.onComplete, input.Screw);
            }
            Transform[] batteries = new Transform[2];
            for (int index = 0; index < batteries.Length; index++)
            {
                GameObject battery = ModelImportUtility.Spawn("Assets/models/ch02_radio/CH02_Battery_D.fbx", "Battery " + index, null);
                battery.transform.position = new Vector3(0.28f + index * 0.08f, 0.75f, -0.30f);
                batteries[index] = battery.transform;
                RadioObjectInput input = battery.AddComponent<RadioObjectInput>();
                input.index = index;
                input.flow = radioFlow;
                AddObjectTarget(battery, input.Battery);
            }
            GameObject phone = ModelImportUtility.Spawn("Assets/models/ch02_radio/CH02_Phone.fbx", "Phone", null);
            phone.transform.position = new Vector3(0.52f, 0.756f, -0.25f);
            EnsureCollider(phone);
            RadioPhone phoneInput = phone.AddComponent<RadioPhone>();
            phone.AddComponent<GrabbableObject>();
            AudioSource phoneRing = CreateSpatialAudio("Phone Ring", phone.transform.position, "Assets/Audio/Ch02/sfx_phone_vibrate.wav");
            AudioSource phoneVoice = CreateSpatialAudio("Phone Voice", phone.transform.position, null);
            phoneRing.transform.SetParent(phone.transform, true);
            phoneVoice.transform.SetParent(phone.transform, true);
            Bind(phoneInput, "ringSource", phoneRing);
            UnityEventTools.AddPersistentListener(phoneInput.onAnswer, radioFlow.AnswerPhone);
            AudioSource playerVoice = CreateStereoAudio("Player Voice", null, false, 0.8f);
            AudioSource radioSfx = CreateSpatialAudio("Radio Interaction SFX", speakerPosition, null);
            AddObjectTarget(notebook, radioFlow.OpenNotebook);
            AddObjectTarget(tin, radioFlow.OpenBox);
            AddObjectTarget(program, radioFlow.ReadProgram);
            AddObjectTarget(calendar, radioFlow.ReadCalendar);
            AddObjectTarget(alcohol, radioFlow.DipSwab);
            AddObjectTarget(pencil, radioFlow.RubLabel);
            AddObjectTarget(tapeLabel, radioFlow.PlaceLabel);
            AddObjectTarget(blankTape, radioFlow.LoadBlankTape);
            GameObject rearTarget = FindChild(radio.transform, "COL_BackCover").gameObject;
            GameObject batteryTarget = FindChild(radio.transform, "COL_BatteryCover").gameObject;
            AddObjectTarget(rearTarget, radioFlow.HandleBackCover);
            AddObjectTarget(batteryTarget, radioFlow.CloseBatteryCover);
            Bind(radioFlow, "backCoverCollider", rearTarget.GetComponent<Collider>());
            Bind(radioFlow, "batteryCoverCollider", batteryTarget.GetComponent<Collider>());
            AddObjectTarget(oldCapacitor, radioFlow.RemoveOldCapacitor);
            AddObjectTarget(newCapacitor, radioFlow.InstallCapacitor);
            GameObject drawerFront = FindChild(table.transform, "Drawer_Front").gameObject;
            AddObjectTarget(drawerFront, radioFlow.OpenDrawer);
            RadioHoldTarget recordInput = FindChild(radio.transform, "COL_RecordKey").gameObject.AddComponent<RadioHoldTarget>();
            Bind(recordInput, "pressTarget", FindChild(radio.transform, "RecordKey"));
            UnityEventTools.AddPersistentListener(recordInput.onShortHold, radioFlow.PressHiddenKey);
            UnityEventTools.AddPersistentListener(recordInput.onHold, radioFlow.PressRecordKey);
            Transform contactArea = FindChild(radio.transform, "ContactArea");
            EnsureCollider(contactArea.gameObject);
            RadioWipeTarget wipe = contactArea.gameObject.AddComponent<RadioWipeTarget>();
            UnityEventTools.AddPersistentListener(wipe.onStroke, radioFlow.WipeContacts);
            Bind(radioFlow, "tinLid", FindChild(tin.transform, "TinBox_Lid"));
            Bind(radioFlow, "drawerAxis", FindChild(table.transform, "Axis_Drawer"));
            Bind(radioFlow, "backCover", FindChild(radio.transform, "BackCover"));
            Bind(radioFlow, "oldCapacitor", oldCapacitor.transform);
            Bind(radioFlow, "newCapacitor", newCapacitor.transform);
            Bind(radioFlow, "capacitorSocket", capacitorSocket);
            Bind(radioFlow, "blankTape", blankTape.transform);
            Bind(radioFlow, "tapeLabel", tapeLabel.transform);
            BindArray(radioFlow, "screws", screws);
            BindArray(radioFlow, "batteryModels", batteries);
            Bind(radioFlow, "contactRenderer", contactArea.GetComponent<Renderer>());
            Bind(radioFlow, "powerLed", FindChild(radio.transform, "PowerLED").GetComponent<Renderer>());
            Bind(radioFlow, "dialBacklight", FindChild(radio.transform, "DialBacklight").GetComponent<Renderer>());
            Bind(radioFlow, "phone", phoneInput);
            Bind(radioFlow, "phoneVoice", phoneVoice);
            Bind(radioFlow, "playerVoice", playerVoice);
            Bind(radioFlow, "radioPlaybackVoice", voiceSource);
            Bind(radioFlow, "sfxSource", radioSfx);
            Bind(radioFlow, "ambienceDusk", ambienceDusk);
            Bind(radioFlow, "ambienceDawn", ambienceDawn);
            Bind(radioFlow, "vmMom", "Assets/Audio/Ch02/vm_mom.mp3");
            Bind(radioFlow, "callMom", "Assets/Audio/Ch02/call_mom.mp3");
            Bind(radioFlow, "sfxPage", "Assets/Audio/Ch02/sfx_page.wav");
            Bind(radioFlow, "sfxBox", "Assets/Audio/Ch02/sfx_box_open.wav");
            Bind(radioFlow, "sfxDrawer", "Assets/Audio/Ch02/sfx_drawer.wav");
            Bind(radioFlow, "sfxScrew", "Assets/Audio/Ch02/sfx_screw.wav");
            Bind(radioFlow, "sfxWipe", "Assets/Audio/Ch02/sfx_wipe.wav");
            Bind(radioFlow, "sfxCapacitor", "Assets/Audio/Ch02/sfx_tweezer.wav");
            Bind(radioFlow, "sfxBattery", "Assets/Audio/Ch02/sfx_battery.wav");
            Bind(radioFlow, "sfxPower", "Assets/Audio/Ch02/sfx_power_on.wav");
            Bind(radioFlow, "sfxTapeDoor", "Assets/Audio/Ch02/sfx_tape_door.wav");
            Bind(radioFlow, "sfxRecord", "Assets/Audio/Ch02/sfx_record_key.wav");
            Bind(radioFlow, "sfxRewind", "Assets/Audio/Ch02/sfx_tape_rewind.wav");
            Bind(radioFlow, "sfxSms", "Assets/Audio/Ch02/sfx_sms.wav");
            AudioClip[] femaleCards = new AudioClip[9];
            AudioClip[] maleCards = new AudioClip[9];
            for (int index = 0; index < 9; index++)
            {
                femaleCards[index] = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Ch02/me_f_" + (index + 1) + ".mp3");
                maleCards[index] = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Ch02/me_m_" + (index + 1) + ".mp3");
            }
            BindArray(radioFlow, "femaleCards", femaleCards);
            BindArray(radioFlow, "maleCards", maleCards);
            Bind(signal, "leftReel", FindChild(radio.transform, "TapeReel_L"));
            Bind(signal, "rightReel", FindChild(radio.transform, "TapeReel_R"));
            Bind(signal, "headCarriage", FindChild(radio.transform, "HeadCarriage"));
            Bind(signal, "tuningNeedle", FindChild(radio.transform, "TuningNeedle"));
            Bind(signal, "signalNeedle", FindChild(radio.transform, "SignalNeedle"));
            PanelRefs notebookPanel = CreatePanel("Notebook Pages", new Vector3(0.52f, 1.24f, -0.44f), Quaternion.identity, new Vector2(1024, 720), 0.75f, "EFE6D2", rig.camera);
            TMP_Text goalText = CreateText(notebookPanel.transform, "修好这台收音机", new Vector2(0, 285), new Vector2(900, 60), 28, sans, "6B5D4F");
            TMP_Text pageText = CreateText(notebookPanel.transform, string.Empty, new Vector2(0, 60), new Vector2(900, 360), 26, serif, "2B2420");
            TMP_Text storyText = CreateText(notebookPanel.transform, string.Empty, new Vector2(0, -190), new Vector2(900, 160), 25, serif, "6B5D4F");
            CreateButton(notebookPanel.transform, "翻页", new Vector2(0, -310), new Vector2(300, 64), radioFlow.NextPage, "A34D3F");
            PanelRefs wordcardPanel = CreatePanel("Word Cards", new Vector3(-0.58f, 1.18f, -0.42f), Quaternion.identity, new Vector2(1280, 720), 0.82f, "EFE6D2", rig.camera);
            CreateText(wordcardPanel.transform, "按住红键，说一句话", new Vector2(0, 290), new Vector2(1100, 60), 28, serif, "2B2420");
            RadioWordcardData wordcardData = JsonUtility.FromJson<RadioWordcardData>(File.ReadAllText("Assets/Resources/Content/radio_wordcards.json"));
            for (int group = 0; group < 3; group++)
            {
                for (int choice = 0; choice < 3; choice++)
                {
                    int buttonIndex = group * 3 + choice;
                    GameObject button = CreateButton(wordcardPanel.transform, wordcardData.groups[group].options[choice].text,
                        new Vector2(-390 + choice * 390, 150 - group * 125), new Vector2(350, 90), null, "A34D3F", 30.0f);
                    RadioWordcardInput input = button.AddComponent<RadioWordcardInput>();
                    input.group = group;
                    input.choice = choice;
                    input.flow = radioFlow;
                    VRPointerTarget target = button.GetComponent<VRPointerTarget>();
                    UnityEventTools.AddPersistentListener(target.onClick, input.Select);
                }
            }
            GameObject skipRecording = CreateButton(wordcardPanel.transform, "不录了，合上后盖", new Vector2(0, -290), new Vector2(600, 70), radioFlow.SkipRecording, "6B5D4F");
            PanelRefs phonePanel = CreatePanel("Phone Message", phone.transform.position + new Vector3(0, 0.18f, 0), Quaternion.identity, new Vector2(512, 256), 0.30f, "EFE6D2", rig.camera);
            TMP_Text phoneText = CreateText(phonePanel.transform, "妈妈", Vector2.zero, new Vector2(450, 200), 28, sans, "2B2420");
            PanelRefs radioEnding = CreatePanel("Radio Ending", new Vector3(0, 1.30f, -1.0f), Quaternion.identity, new Vector2(1280, 900), 1.0f, "EFE6D2", rig.camera);
            TMP_Text radioEndingText = CreateText(radioEnding.transform, string.Empty, Vector2.zero, new Vector2(1120, 780), 34, serif, "2B2420");
            Bind(radioFlow, "storyText", storyText);
            Bind(radioFlow, "pageText", pageText);
            Bind(radioFlow, "goalText", goalText);
            Bind(radioFlow, "wordcardRoot", wordcardPanel.canvas.gameObject);
            Bind(radioFlow, "skipButton", skipRecording);
            Bind(radioFlow, "endingPanel", radioEnding.canvas.gameObject);
            Bind(radioFlow, "endingText", radioEndingText);
            Bind(radioFlow, "phoneText", phoneText);
            OrientWorld(scene, rig);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, Ch02Scene);
        }

        private static void CreateCh03()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateApp();
            RigRefs rig = CreateRig(new Vector3(0.0f, 1.15f, 0.0f), "D9D3C8");
            rig.camera.gameObject.AddComponent<XRCullingGuard>();
            GameObject chapterObject = new GameObject("CH.03 Friday");
            FridayChapterController chapter = chapterObject.AddComponent<FridayChapterController>();
            OfficeSceneController office = chapterObject.AddComponent<OfficeSceneController>();
            ConfigureEnvironment("D9D3C8", 0.003f, "FFFFFF", 0.9f);
            PlaceModel("CH03_OfficeShell", Vector3.zero, Quaternion.identity);
            PlaceModel("CH03_Desk", new Vector3(0.0f, 0.0f, 0.88f), Quaternion.identity);
            GameObject center = PlaceModel("CH03_Monitor_Center", new Vector3(0.0f, 1.15f, 1.15f), Quaternion.identity);
            GameObject left = PlaceModel("CH03_Monitor_Side", new Vector3(0.8935f, 1.15f, 0.7238f), Quaternion.Euler(0.0f, 51.0f, 0.0f));
            GameObject right = PlaceModel("CH03_Monitor_Side", new Vector3(-0.8935f, 1.15f, 0.7238f), Quaternion.Euler(0.0f, -51.0f, 0.0f));
            TMP_Text centerClock = CreateMonitorPanel(center, "嘀嗒", "周五公告专项", new Vector2(1920, 1080), 1.20f, rig.camera, out TMP_Text centerContent);
            TMP_Text leftClock = CreateMonitorPanel(left, "茶水间", "搜索茶水间", new Vector2(1440, 810), 0.90f, rig.camera, out TMP_Text leftContent);
            TMP_Text rightClock = CreateMonitorPanel(right, "工单台", "《周五 18:00 准时熄灯通知》", new Vector2(1440, 810), 0.90f, rig.camera, out TMP_Text rightContent);
            GameObject clockModel = PlaceModel("CH03_DigitalClock", new Vector3(0.0f, 0.74f, 1.10f), Quaternion.identity);
            TMP_Text deskClock = CreateClockPanel(clockModel, rig.camera);
            PlaceModel("CH03_Keyboard", new Vector3(0.0f, 0.74f, 0.60f), Quaternion.identity);
            PlaceModel("CH03_Mouse", new Vector3(-0.30f, 0.74f, 0.60f), Quaternion.identity);
            PlaceModel("CH03_Mug", new Vector3(-0.62f, 0.74f, 0.62f), Quaternion.identity);
            PlaceModel("CH03_WorkBadge", new Vector3(0.30f, 0.74f, 0.60f), Quaternion.identity);
            PlaceModel("CH03_StickyNotes", new Vector3(-0.55f, 0.74f, 0.95f), Quaternion.identity);
            PlaceModel("CH03_Plant", new Vector3(0.55f, 0.74f, 0.62f), Quaternion.identity);
            PlaceModel("CH03_WindowWall", new Vector3(2.20f, 1.35f, 0.0f), Quaternion.Euler(0.0f, 90.0f, 0.0f));
            GameObject backdrop = PlaceModel("CH03_CityBackdrop", new Vector3(5.50f, 1.65f, 0.0f), Quaternion.Euler(0.0f, 90.0f, 0.0f));
            for (int row = 0; row < 2; row++)
            {
                float z = row == 0 ? 3.2f : 5.6f;
                foreach (float x in new[] { -2.2f, -4.4f, -6.6f, -8.8f })
                    PlaceModel("CH03_Workstation_Far", new Vector3(x, 0.0f, z), Quaternion.identity);
                foreach (float x in new[] { -3.3f, -5.5f, -7.7f })
                    PlaceModel("CH03_Partition_Low", new Vector3(x, 0.0f, z), Quaternion.Euler(0.0f, 90.0f, 0.0f));
            }
            PlaceModel("CH03_SideCabinet", new Vector3(-1.57f, 0.0f, 0.88f), Quaternion.identity);
            PlaceModel("CH03_PantryCounter", new Vector3(-11.0f, 0.0f, 8.7f), Quaternion.identity);
            PlaceModel("CH03_WaterDispenser", new Vector3(-12.6f, 0.0f, 8.7f), Quaternion.identity);
            PlaceModel("CH03_Printer", new Vector3(-10.85f, 0.90f, 8.7f), Quaternion.identity);
            PlaceModel("CH03_Chair", new Vector3(-1.95f, 0.0f, 0.30f), Quaternion.Euler(0.0f, 180.0f, 0.0f));
            Material[] lightRows = new Material[4];
            for (int row = 0; row < 4; row++)
            {
                for (int column = 0; column < 3; column++)
                {
                    float x = new[] { -1.5f, -6.0f, -10.5f }[column];
                    float z = new[] { 1.2f, 3.6f, 6.0f, 8.4f }[row];
                    GameObject lightModel = PlaceModel("CH03_CeilingLight", new Vector3(x, 2.70f, z), Quaternion.identity);
                    if (column == 0)
                        lightRows[row] = CreateRowMaterial(row);
                    ReplaceMaterial(lightModel, "office_light", lightRows[row]);
                }
            }
            Material backdropMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Models/office_backdrop.mat");
            Texture2D[] skies = new[]
            {
                AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Ch03/window_dusk_a.jpg"),
                AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Ch03/window_dusk_b.jpg"),
                AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Ch03/window_dusk_c.jpg"),
                AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Ch03/window_dusk_d.jpg")
            };
            AudioSource ambience = CreateStereoAudio("Office Ambience", "Assets/Audio/Ch03/amb_office.wav", true, 0.3f);
            AudioSource music = CreateStereoAudio("Office Music", "Assets/Audio/Ch03/music_main.mp3", true, 0.2f);
            AudioSource countdown = CreateSpatialAudio("Countdown", new Vector3(0.0f, 1.15f, 1.15f), "Assets/Audio/Ch03/sfx_countdown.wav");
            AudioSource ambienceAfter = CreateStereoAudio("Office Ambience After", "Assets/Audio/Ch03/amb_office_after.wav", true, 0.3f);
            AudioSource tension = CreateStereoAudio("Office Tension Music", "Assets/Audio/Ch03/music_tension.mp3", true, 0.2f);
            AudioSource endingOpen = CreateStereoAudio("Office Open Ending Music", "Assets/Audio/Ch03/music_ending_open.mp3", true, 0.2f);
            AudioSource centerFeedback = CreateSpatialAudio("Center Feedback", new Vector3(0.0f, 1.15f, 1.15f), "Assets/Audio/Ch03/sfx_msg_mid.wav");
            AudioSource leftFeedback = CreateSpatialAudio("Left Feedback", new Vector3(0.8935f, 1.15f, 0.7238f), "Assets/Audio/Ch03/sfx_msg_left.wav");
            AudioSource rightFeedback = CreateSpatialAudio("Right Feedback", new Vector3(-0.8935f, 1.15f, 0.7238f), "Assets/Audio/Ch03/sfx_msg_right.wav");
            AudioSource signFeedback = CreateSpatialAudio("Sign Feedback", new Vector3(-0.8935f, 1.15f, 0.7238f), "Assets/Audio/Ch03/sfx_sign_ok.wav");
            AudioSource scheduleFeedback = CreateSpatialAudio("Schedule Feedback", new Vector3(-0.8935f, 1.15f, 0.7238f), "Assets/Audio/Ch03/sfx_schedule_free.wav");
            AudioSource publishFeedback = CreateSpatialAudio("Publish Feedback", new Vector3(-0.8935f, 1.15f, 0.7238f), "Assets/Audio/Ch03/sfx_publish.wav");
            AudioSource copyFeedback = CreateSpatialAudio("Copy Feedback", new Vector3(0.8935f, 1.15f, 0.7238f), "Assets/Audio/Ch03/sfx_copy_fly.wav");
            AudioSource denyFeedback = CreateSpatialAudio("Deny Feedback", new Vector3(-0.8935f, 1.15f, 0.7238f), "Assets/Audio/Ch03/sfx_deny.wav");
            AudioSource scrollFeedback = CreateStereoAudio("Scroll Feedback", "Assets/Audio/Ch03/sfx_scroll.wav", false, 0.15f);
            AudioSource[] lightOffFeedback = new AudioSource[4];
            for (int row = 0; row < lightOffFeedback.Length; row++)
                lightOffFeedback[row] = CreateSpatialAudio("Light Off " + row, new Vector3(-1.5f, 2.7f, 1.2f + row * 2.4f), "Assets/Audio/Ch03/sfx_light_off.wav");
            Bind(office, "keyLight", UnityEngine.Object.FindObjectOfType<Light>());
            Bind(office, "backdropMaterial", backdropMaterial);
            Bind(office, "ambience", ambience);
            Bind(office, "ambienceAfter", ambienceAfter);
            Bind(office, "music", music);
            Bind(office, "tensionMusic", tension);
            Bind(office, "endingOpenMusic", endingOpen);
            Bind(office, "countdownSource", countdown);
            Bind(office, "centerFeedback", centerFeedback);
            Bind(office, "leftFeedback", leftFeedback);
            Bind(office, "rightFeedback", rightFeedback);
            Bind(office, "signSource", signFeedback);
            Bind(office, "scheduleSource", scheduleFeedback);
            Bind(office, "publishSource", publishFeedback);
            Bind(office, "copySource", copyFeedback);
            Bind(office, "denySource", denyFeedback);
            Bind(office, "scrollSource", scrollFeedback);
            BindArray(office, "lightOffSources", lightOffFeedback);
            BindArray(office, "lightRows", lightRows);
            BindArray(office, "skyTextures", skies);
            FridayFlowController flow = chapterObject.AddComponent<FridayFlowController>();
            Bind(chapter, "office", office);
            Bind(chapter, "flow", flow);
            BindArray(chapter, "screenClocks", new TMP_Text[] { centerClock, leftClock, rightClock });
            Bind(chapter, "deskClock", deskClock);
            Bind(flow, "chapter", chapter);
            Bind(flow, "office", office);
            Bind(flow, "leftContent", leftContent);
            Bind(flow, "centerContent", centerContent);
            Bind(flow, "rightContent", rightContent);
            Bind(flow, "deskClock", deskClock);
            Bind(flow, "sans", sans);
            Bind(flow, "serif", serif);
            Bind(flow, "mono", mono);
            AudioSource screenOff = CreateSpatialAudio("Screen Off", new Vector3(0.0f, 1.15f, 1.15f), "Assets/Audio/Ch03/sfx_screen_off.wav");
            Bind(office, "screenOffSource", screenOff);
            BindArray(office, "screens", new Canvas[] { centerContent.canvas, leftContent.canvas, rightContent.canvas });
            PanelRefs title = CreatePanel("Chapter Title", new Vector3(0.0f, 1.75f, 1.1f), Quaternion.Euler(0.0f, 180.0f, 0.0f), new Vector2(1920, 1080), 1.2f, "F2EFE8", rig.camera);
            CreateText(title.transform, "周五 17:55", new Vector2(0, 90), new Vector2(1500, 140), 72, serif, "1E2230");
            CreateText(title.transform, "CH.03", new Vector2(0, -40), new Vector2(800, 60), 24, mono, "8E7CF0");
            CreateText(title.transform, "一个关于准点下班的故事", new Vector2(0, -150), new Vector2(1400, 70), 26, sans, "565C6E");
            title.canvas.gameObject.AddComponent<CanvasGroup>();
            title.canvas.gameObject.AddComponent<TitleCardFade>();
            PanelRefs ending = CreatePanel("Friday Ending", new Vector3(0.0f, 1.15f, 1.05f), Quaternion.Euler(0.0f, 180.0f, 0.0f), new Vector2(1920, 1080), 1.2f, "262C4A", rig.camera);
            TMP_Text endingTitle = CreateText(ending.transform, string.Empty, new Vector2(0.0f, 380.0f), new Vector2(1500.0f, 100.0f), 56.0f, serif, "F2EFE8");
            TMP_Text endingText = CreateText(ending.transform, string.Empty, new Vector2(-80.0f, -40.0f), new Vector2(1560.0f, 700.0f), 32.0f, serif, "F2EFE8");
            endingText.alignment = TextAlignmentOptions.Left;
            TMP_Text endingId = CreateText(ending.transform, string.Empty, new Vector2(650.0f, -470.0f), new Vector2(400.0f, 50.0f), 22.0f, mono, "8B90A0");
            ending.canvas.gameObject.AddComponent<CanvasGroup>();
            Bind(flow, "endingPanel", ending.canvas.GetComponent<CanvasGroup>());
            Bind(flow, "endingTitle", endingTitle);
            Bind(flow, "endingText", endingText);
            Bind(flow, "endingId", endingId);
            CreateCalibrationPanel(rig);
            OrientWorld(scene, rig, 0.0f);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, Ch03Scene);
        }

        private static void CreateCh04()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateApp();
            RigRefs rig = CreateRig(new Vector3(0.0f, 1.15f, 0.0f), "14171C");
            rig.camera.gameObject.AddComponent<XRCullingGuard>();
            rig.origin.transform.rotation = Quaternion.Euler(0.0f, 180.0f, 0.0f);
            rig.origin.gameObject.AddComponent<ChapterViewAnchor>();
            GameObject chapterObject = new GameObject("CH.04 Seventh Version");
            SeventhChapterController chapter = chapterObject.AddComponent<SeventhChapterController>();
            SeventhSceneController world = chapterObject.AddComponent<SeventhSceneController>();
            SeventhAudioController audio = chapterObject.AddComponent<SeventhAudioController>();
            SeventhFlowController flow = chapterObject.AddComponent<SeventhFlowController>();
            ConfigureEnvironment("14171C", 0.006f, "9AAFC4", 0.35f);
            CreateCh04Lights();
            PlaceCh04Model("CH04_OfficeShell", Vector3.zero, Quaternion.identity, false);
            PlaceCh04Model("CH04_WindowWall", new Vector3(3.4f, 0.0f, 1.0f), Quaternion.identity, false);
            PlaceCh04Model("CH04_CityBackdrop", new Vector3(9.0f, 0.0f, 1.0f), Quaternion.identity, false);
            PlaceCh04Model("CH04_LinDesk", new Vector3(0.0f, 0.0f, 0.75f), Quaternion.identity);
            GameObject leftMonitor = PlaceCh04Model("CH04_Monitor", new Vector3(-0.32f, 0.74f, 1.05f), Quaternion.Euler(0, 162.3f, 0));
            GameObject rightMonitor = PlaceCh04Model("CH04_Monitor", new Vector3(0.32f, 0.74f, 1.05f), Quaternion.Euler(0, 197.7f, 0));
            PlaceCh04Model("CH04_Keyboard", new Vector3(0.06f, 0.74f, 0.56f), Quaternion.identity);
            PlaceCh04Model("CH04_Mouse", new Vector3(0.32f, 0.74f, 0.56f), Quaternion.identity);
            PlaceCh04Model("CH04_DeskLamp", new Vector3(-0.70f, 0.74f, 1.07f), Quaternion.identity);
            PlaceCh04Model("CH04_ArchModel", new Vector3(-0.46f, 0.74f, 0.71f), Quaternion.identity);
            GameObject acrylic = PlaceCh04Model("CH04_AcrylicBox", new Vector3(-0.462f, 0.7445f, 0.714f), Quaternion.identity);
            PlaceCh04Model("CH04_Mug", new Vector3(0.70f, 0.74f, 0.56f), Quaternion.identity);
            GameObject phone = PlaceCh04Model("CH04_PhoneOnCharger", new Vector3(0.50f, 0.74f, 0.70f), Quaternion.identity);
            Transform phoneGrip = FindChild(phone.transform, "Grab_Phone");
            SeventhFlowController.ConfigureHandset(phoneGrip);
            PlaceCh04Model("CH04_DeskSmallItems", new Vector3(0.62f, 0.74f, 0.93f), Quaternion.identity);
            PlaceCh04Model("CH04_LuckyCat", new Vector3(-0.09f, 0.74f, 1.10f), Quaternion.identity);
            PlaceCh04Model("CH04_StickyNote", new Vector3(0.09f, 0.74f, 1.08f), Quaternion.identity);
            PlaceCh04Model("CH04_WorkBadge", new Vector3(-0.68f, 0.74f, 0.44f), Quaternion.identity);
            PlaceCh04Model("CH04_Chair", new Vector3(0.0f, 0.0f, -0.45f), Quaternion.identity);
            PlaceCh04Model("CH04_PC", new Vector3(1.0f, 0.0f, 0.90f), Quaternion.identity);
            PlaceCh04Model("CH04_CALock", new Vector3(1.03f, 0.36f, 0.6535f), Quaternion.Euler(0, 90, 0));
            PlaceCh04Model("CH04_ZhouDesk", new Vector3(-2.20f, 0.0f, -2.40f), Quaternion.identity);
            PlaceCh04Model("CH04_Stool", new Vector3(-2.20f, 0.0f, -3.05f), Quaternion.identity);
            PlaceCh04Model("CH04_LuoOffice", new Vector3(1.63f, 0.0f, -4.10f), Quaternion.Euler(0, 180, 0));
            foreach (float z in new[] { -7.0f, -8.8f })
            {
                foreach (float x in new[] { -7.6f, -5.6f, -3.6f, -1.6f })
                    PlaceCh04Model("CH04_EmptyWorkstation", new Vector3(x, 0.0f, z), Quaternion.identity);
            }
            PlaceCh04Model("CH04_Pantry", new Vector3(-8.0f, 0.0f, 1.9f), Quaternion.identity);
            foreach (float z in new[] { -8.4f, -4.8f, -1.2f, 2.4f })
            {
                foreach (float x in new[] { -5.8f, -1.0f })
                    PlaceCh04Model("CH04_CeilingLightOff", new Vector3(x, 3.2f, z), Quaternion.identity);
            }
            PlaceCh04Model("CH04_EmergencyLight", new Vector3(-9.0f, 2.6f, 1.0f), Quaternion.Euler(0, -90, 0));
            PlaceCh04Model("CH04_EmergencyLight", new Vector3(-6.0f, 2.6f, -10.0f), Quaternion.identity);
            PlaceCh04Model("CH04_PlotRoomInterior", new Vector3(2.1f, 0.0f, -13.4f), Quaternion.identity);
            PlaceCh04Model("CH04_Plotter", new Vector3(-2.45f, 0.0f, -13.5f), Quaternion.identity);
            PlaceCh04Model("CH04_PlotRoomProps", new Vector3(-2.45f, 0.0f, -14.15f), Quaternion.identity);

            GameObject leftCanvas = CreateObjectCanvas(FindChild(leftMonitor.transform, "Panel"), "CAD Workstation", new Vector2(1920, 1080), 0.613f, rig.camera, "14171C", true, false, 0.05f);
            TMP_Text leftText = CreateText(leftCanvas.transform, string.Empty, Vector2.zero, new Vector2(1780, 900), 34, sans, "E8E6E1");
            GameObject rightCanvas = CreateObjectCanvas(FindChild(rightMonitor.transform, "Panel"), "Platform Workstation", new Vector2(1920, 1080), 0.613f, rig.camera, "14171C", true, false, 0.05f);
            TMP_Text rightText = CreateText(rightCanvas.transform, string.Empty, Vector2.zero, new Vector2(1780, 900), 34, sans, "E8E6E1");
            GameObject phoneCanvas = CreateObjectCanvas(phoneGrip, "Phone IM", new Vector2(1080, 2400), 0.068f, rig.camera, "14171C", true, true, 0.006f);
            TMP_Text phoneText = CreateText(phoneCanvas.transform, string.Empty, Vector2.zero, new Vector2(950, 2100), 46, sans, "E8E6E1");
            TMP_Text subtitle = CreateText(phoneCanvas.transform, string.Empty, new Vector2(0, -1050), new Vector2(900, 300), 42, serif, "9AA1AD");

            PanelRefs hudPanel = CreatePanel("CH04 HUD", new Vector3(0.0f, 1.56f, -0.90f), Quaternion.identity, new Vector2(1200, 160), 0.72f, "10151C", rig.camera);
            SeventhHud hud = hudPanel.canvas.gameObject.AddComponent<SeventhHud>();
            TMP_Text hudObjective = CreateText(hudPanel.transform, string.Empty, new Vector2(-330, 38), new Vector2(760, 46), 26, sans, "E8E6E1");
            TMP_Text hudHint = CreateText(hudPanel.transform, "看向桌面，开始今晚的最后一版。", new Vector2(-330, -20), new Vector2(1000, 48), 22, sans, "9AA1AD");
            TMP_Text hudClock = CreateText(hudPanel.transform, "23:40", new Vector2(500, 38), new Vector2(140, 46), 26, mono, "5B7C99");
            GameObject hudBar = new GameObject("Progress", typeof(RectTransform));
            hudBar.transform.SetParent(hudPanel.transform, false);
            RectTransform hudBarRect = hudBar.GetComponent<RectTransform>();
            hudBarRect.sizeDelta = new Vector2(240, 10);
            hudBarRect.localPosition = new Vector2(500, -35);
            Image hudBarBackground = hudBar.AddComponent<Image>();
            hudBarBackground.color = Hex("2A3440");
            hudBarBackground.raycastTarget = false;
            GameObject hudFill = new GameObject("Fill", typeof(RectTransform));
            hudFill.transform.SetParent(hudBar.transform, false);
            RectTransform hudFillRect = hudFill.GetComponent<RectTransform>();
            hudFillRect.anchorMin = Vector2.zero;
            hudFillRect.anchorMax = Vector2.one;
            hudFillRect.offsetMin = Vector2.zero;
            hudFillRect.offsetMax = Vector2.zero;
            Image hudFillImage = hudFill.AddComponent<Image>();
            hudFillImage.color = Hex("5B7C99");
            hudFillImage.type = Image.Type.Filled;
            hudFillImage.fillMethod = Image.FillMethod.Horizontal;
            hudFillImage.fillAmount = 0.0f;
            hudFillImage.raycastTarget = false;
            hud.Configure(hudObjective, hudHint, hudClock, hudFillImage);

            AudioSource rain = CreateSpatialAudio("CH04 Rain", new Vector3(-3.4f, 1.5f, 1.0f), "Assets/Audio/Ch04/amb_rain_heavy.wav");
            rain.loop = true;
            AudioSource office = CreateStereoAudio("CH04 Office", "Assets/Audio/Ch04/amb_office_night.wav", true, 0.25f);
            AudioSource music = CreateStereoAudio("CH04 Music", "Assets/Audio/Ch04/music_open.mp3", false, 0.2f);
            AudioSource leftAudio = CreateSpatialAudio("CH04 Left Feedback", leftMonitor.transform.position, null);
            AudioSource rightAudio = CreateSpatialAudio("CH04 Right Feedback", rightMonitor.transform.position, null);
            AudioSource phoneAudio = CreateSpatialAudio("CH04 Phone Voice", phoneGrip.position, null);
            phoneAudio.transform.SetParent(phoneGrip, true);
            AudioSource callBackground = CreateSpatialAudio("CH04 Call Background", phoneGrip.position, null);
            callBackground.transform.SetParent(phoneGrip, true);
            Bind(audio, "rainSource", rain);
            Bind(audio, "officeSource", office);
            Bind(audio, "musicSource", music);
            Bind(audio, "leftSource", leftAudio);
            Bind(audio, "rightSource", rightAudio);
            Bind(audio, "phoneSource", phoneAudio);
            Bind(audio, "callBackground", callBackground);
            Bind(audio, "rainHeavy", "Assets/Audio/Ch04/amb_rain_heavy.wav");
            Bind(audio, "rainLight", "Assets/Audio/Ch04/amb_rain_light.wav");
            Bind(audio, "zhouHome", "Assets/Audio/Ch04/amb_zhou_home.wav");
            Bind(audio, "taxiLuo", "Assets/Audio/Ch04/amb_taxi_luo.wav");
            BindNamedClips(audio, "sfxClips", Directory.GetFiles("Assets/Audio/Ch04", "sfx_*.wav"));
            BindNamedClips(audio, "musicClips", Directory.GetFiles("Assets/Audio/Ch04", "music_*.mp3"));
            BindNamedClips(audio, "voiceClips", Directory.GetFiles("Assets/Audio/Ch04/voice", "*.wav"));
            Bind(world, "acrylicBox", acrylic.transform);
            Bind(world, "keyLight", GameObject.Find("Key Light")?.GetComponent<Light>());
            Bind(world, "audio", audio);
            GameObject obstacle = GameObject.CreatePrimitive(PrimitiveType.Quad);
            obstacle.name = "Obstacle Light";
            obstacle.transform.SetPositionAndRotation(new Vector3(-8.8f, 4.5f, 1.0f), Quaternion.Euler(0, -90, 0));
            obstacle.transform.localScale = new Vector3(0.08f, 0.08f, 0.08f);
            obstacle.GetComponent<Renderer>().sharedMaterial = EnsureColorMaterial("Assets/Materials/Ch04Obstacle.mat", "Unlit/Color", "D0483C");
            Bind(world, "obstacleLight", obstacle.GetComponent<Renderer>());
            Bind(flow, "chapter", chapter);
            Bind(flow, "scene", world);
            Bind(flow, "audio", audio);
            Bind(flow, "leftContent", leftText);
            Bind(flow, "rightContent", rightText);
            Bind(flow, "phoneContent", phoneText);
            Bind(flow, "subtitle", subtitle);
            Bind(flow, "hud", hud);
            Bind(flow, "sans", sans);
            Bind(flow, "serif", serif);
            Bind(flow, "mono", mono);
            Bind(flow, "planTexture", "Assets/Art/Ch04/plan_1998_scan.jpg");
            Bind(flow, "photoTexture", "Assets/Art/Ch04/photo_1998_zhou.jpg");
            Bind(flow, "interviewTexture", "Assets/Art/Ch04/interview_notes.jpg");
            PanelRefs title = CreatePanel("Chapter Title", new Vector3(0.0f, 1.2f, -1.05f), Quaternion.identity, new Vector2(1920, 1080), 1.2f, "14171C", rig.camera);
            CreateText(title.transform, "第七版", new Vector2(0, 90), new Vector2(1500, 140), 72, serif, "E8E6E1");
            CreateText(title.transform, "CH.04", new Vector2(0, -40), new Vector2(800, 60), 28, mono, "5B7C99");
            CreateText(title.transform, "有些名字，不是用来占地方的。", new Vector2(0, -150), new Vector2(1500, 70), 30, serif, "9AA1AD");
            title.canvas.gameObject.AddComponent<CanvasGroup>();
            title.canvas.gameObject.AddComponent<TitleCardFade>();
            PanelRefs ending = CreatePanel("Seventh Ending", new Vector3(0.0f, 1.2f, -1.05f), Quaternion.identity, new Vector2(1920, 1080), 1.2f, "14171C", rig.camera);
            TMP_Text endingText = CreateText(ending.transform, string.Empty, new Vector2(0, 50), new Vector2(1600, 700), 36, serif, "E8E6E1");
            Bind(flow, "endingPanel", ending.canvas.gameObject);
            Bind(flow, "endingText", endingText);
            OrientWorld(scene, rig, 0.0f);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, Ch04Scene);
        }

        private static void CreateCh07()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateApp();
            RigRefs rig = CreateRig(new Vector3(0.0f, 1.15f, 0.0f), "070A10");
            rig.camera.gameObject.AddComponent<XRCullingGuard>();
            rig.origin.transform.rotation = Quaternion.Euler(0.0f, 180.0f, 0.0f);
            rig.origin.gameObject.AddComponent<ChapterViewAnchor>();
            ConfigureEnvironment("070A10", 0.018f, "9FB6C8", 0.14f);
            CreateCh07Room();

            GameObject chapterObject = new GameObject("CH.07 Seventeenth Observation");
            Ch07Chapter chapter = chapterObject.AddComponent<Ch07Chapter>();

            PanelRefs tcs = CreatePanel("CH07 TCS", new Vector3(-0.72f, 1.16f, -0.56f), Quaternion.Euler(0, 28, 0), new Vector2(1920, 1080), 0.56f, "070A0F", rig.camera);
            PanelRefs data = CreatePanel("CH07 Data", new Vector3(0.0f, 1.22f, -0.80f), Quaternion.identity, new Vector2(1920, 1080), 0.80f, "080B0E", rig.camera);
            PanelRefs net = CreatePanel("CH07 Intranet", new Vector3(0.72f, 1.16f, -0.56f), Quaternion.Euler(0, -28, 0), new Vector2(1920, 1080), 0.56f, "E4DED2", rig.camera);
            PanelRefs scanner = CreatePanel("CH07 Scanner", new Vector3(1.55f, 1.10f, -0.55f), Quaternion.identity, new Vector2(1280, 1024), 0.34f, "101A18", rig.camera);
            PanelRefs phone = CreatePanel("CH07 Phone", new Vector3(1.12f, 0.80f, -0.35f), Quaternion.identity, new Vector2(1080, 2400), 0.16f, "0B0E12", rig.camera);
            PanelRefs intercom = CreatePanel("CH07 Intercom", new Vector3(-1.72f, 1.42f, -0.86f), Quaternion.identity, new Vector2(640, 360), 0.42f, "0B1014", rig.camera);
            Ch07Box("CH07 Intercom Body", new Vector3(-1.72f, 1.42f, -0.90f), new Vector3(0.46f, 0.29f, 0.055f), "1B2024");

            PanelRefs window = CreatePanel("CH07 Window", new Vector3(0.0f, 1.75f, -2.04f), Quaternion.identity, new Vector2(1024, 512), 1.30f, "04070C", rig.camera);
            GameObject skyObject = new GameObject("Window Sky", typeof(RectTransform));
            skyObject.transform.SetParent(window.transform, false);
            RectTransform skyRect = skyObject.GetComponent<RectTransform>();
            skyRect.sizeDelta = new Vector2(1024, 512);
            RawImage skyImage = skyObject.AddComponent<RawImage>();
            skyImage.raycastTarget = false;
            GameObject fogObject = new GameObject("Window Fog", typeof(RectTransform));
            fogObject.transform.SetParent(window.transform, false);
            RectTransform fogRect = fogObject.GetComponent<RectTransform>();
            fogRect.sizeDelta = new Vector2(1024, 512);
            Image fogImage = fogObject.AddComponent<Image>();
            fogImage.color = new Color(1, 1, 1, 0.0f);
            fogImage.raycastTarget = false;

            PanelRefs hud = CreatePanel("CH07 HUD", new Vector3(0.0f, 1.53f, -0.68f), Quaternion.identity, new Vector2(1200, 160), 0.85f, "0B1016", rig.camera);
            TMP_Text hudObjective = CreateText(hud.transform, string.Empty, new Vector2(-330, 38), new Vector2(760, 46), 26, sans, "E8E6E1");
            TMP_Text hudHint = CreateText(hud.transform, string.Empty, new Vector2(-330, -22), new Vector2(1000, 50), 22, sans, "9AA1AD");
            TMP_Text hudClock = CreateText(hud.transform, "20:20", new Vector2(500, 38), new Vector2(150, 46), 26, mono, "7FA7C9");
            GameObject hudBar = new GameObject("Progress", typeof(RectTransform));
            hudBar.transform.SetParent(hud.transform, false);
            RectTransform hudBarRect = hudBar.GetComponent<RectTransform>();
            hudBarRect.sizeDelta = new Vector2(240, 10);
            hudBarRect.localPosition = new Vector2(500, -35);
            Image hudBarBackground = hudBar.AddComponent<Image>();
            hudBarBackground.color = Hex("2A3440");
            hudBarBackground.raycastTarget = false;
            GameObject hudFill = new GameObject("Fill", typeof(RectTransform));
            hudFill.transform.SetParent(hudBar.transform, false);
            RectTransform hudFillRect = hudFill.GetComponent<RectTransform>();
            hudFillRect.anchorMin = Vector2.zero;
            hudFillRect.anchorMax = Vector2.one;
            hudFillRect.offsetMin = Vector2.zero;
            hudFillRect.offsetMax = Vector2.zero;
            Image hudFillImage = hudFill.AddComponent<Image>();
            hudFillImage.color = Hex("7FA7C9");
            hudFillImage.type = Image.Type.Filled;
            hudFillImage.fillMethod = Image.FillMethod.Horizontal;
            hudFillImage.fillAmount = 0.0f;
            hudFillImage.raycastTarget = false;

            PanelRefs ending = CreatePanel("CH07 Ending", new Vector3(0.0f, 1.25f, -0.90f), Quaternion.identity, new Vector2(1920, 1080), 0.95f, "0B0F14", rig.camera);
            TMP_Text endingTitle = CreateText(ending.transform, string.Empty, new Vector2(0, 250), new Vector2(1500, 100), 64, serif, "E8E6E1");
            TMP_Text endingText = CreateText(ending.transform, string.Empty, new Vector2(0, 0), new Vector2(1500, 520), 30, serif, "C8D0D8");
            ending.canvas.gameObject.SetActive(false);

            PanelRefs title = CreatePanel("CH07 Title", new Vector3(0.0f, 1.20f, -0.90f), Quaternion.identity, new Vector2(1920, 1080), 1.0f, "06090E", rig.camera);
            CreateText(title.transform, "第十七号观测", new Vector2(0, 100), new Vector2(1500, 120), 72, serif, "E8E6E1");
            CreateText(title.transform, "CH.07", new Vector2(0, -30), new Vector2(800, 60), 28, mono, "7FA7C9");
            CreateText(title.transform, "云岭观测站 · 2026-11-21  20:20", new Vector2(0, -130), new Vector2(1500, 50), 26, serif, "9AA1AD");
            CreateText(title.transform, "最后一个有人夜班", new Vector2(0, -190), new Vector2(1500, 50), 30, serif, "6F7B88");
            title.canvas.gameObject.AddComponent<CanvasGroup>();
            title.canvas.gameObject.AddComponent<TitleCardFade>();

            Bind(chapter, "sans", sans);
            Bind(chapter, "serif", serif);
            Bind(chapter, "mono", mono);
            Bind(chapter, "tcsCanvas", tcs.canvas.gameObject);
            Bind(chapter, "dataCanvas", data.canvas.gameObject);
            Bind(chapter, "netCanvas", net.canvas.gameObject);
            Bind(chapter, "scannerCanvas", scanner.canvas.gameObject);
            Bind(chapter, "phoneCanvas", phone.canvas.gameObject);
            Bind(chapter, "intercomCanvas", intercom.canvas.gameObject);
            Bind(chapter, "endingCanvas", ending.canvas.gameObject);
            Bind(chapter, "endingTitle", endingTitle);
            Bind(chapter, "endingText", endingText);
            Bind(chapter, "hudObjective", hudObjective);
            Bind(chapter, "hudHint", hudHint);
            Bind(chapter, "hudClock", hudClock);
            Bind(chapter, "hudFill", hudFillImage);
            Bind(chapter, "windowImage", skyImage);
            Bind(chapter, "windowFog", fogImage);

            CreateCh07Lights(rig.camera);
            AddAudio("CH07 Fan Hum", "Assets/Audio/Ch01/amb_fan_hum.wav", true, 0.16f, 0.0f);
            AddAudio("CH07 Intercom Ring", "Assets/Audio/Ch01/sfx_ring_desk.wav", false, 0.45f, 0.0f);
            AddAudio("CH07 Alarm Beep", "Assets/Audio/Ch04/sfx_conflict_warn.wav", false, 0.40f, 0.0f);
            AudioSource fan = FindAudio("CH07 Fan Hum");
            AudioSource ring = FindAudio("CH07 Intercom Ring");
            AudioSource alarm = FindAudio("CH07 Alarm Beep");
            if (ring != null) { ring.playOnAwake = false; ring.Stop(); }
            if (alarm != null) { alarm.playOnAwake = false; alarm.Stop(); }
            Bind(chapter, "fanHum", fan);
            Bind(chapter, "intercomRing", ring);
            Bind(chapter, "alarmBeep", alarm);
            Light key = GameObject.Find("Key Light")?.GetComponent<Light>();
            Light lamp = GameObject.Find("CH07 Lamp Light")?.GetComponent<Light>();
            Light windowLight = GameObject.Find("CH07 Window Light")?.GetComponent<Light>();
            Bind(chapter, "keyLight", key);
            Bind(chapter, "lampLight", lamp);
            Bind(chapter, "windowLight", windowLight);
            OrientWorld(scene, rig, 0.0f);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, Ch07Scene);
        }

        private static void CreateCh07Room()
        {
            Ch07Box("CH07 Floor", new Vector3(0.0f, -0.05f, -0.4f), new Vector3(4.4f, 0.1f, 4.4f), "161B20");
            Ch07Box("CH07 Back Wall", new Vector3(0.0f, 1.35f, -2.2f), new Vector3(4.4f, 2.7f, 0.1f), "0D1318");
            Ch07Box("CH07 Left Wall", new Vector3(-2.2f, 1.35f, -0.4f), new Vector3(0.1f, 2.7f, 4.4f), "10161C");
            Ch07Box("CH07 Right Wall", new Vector3(2.2f, 1.35f, -0.4f), new Vector3(0.1f, 2.7f, 4.4f), "10161C");
            Ch07Box("CH07 Ceiling", new Vector3(0.0f, 2.7f, -0.4f), new Vector3(4.4f, 0.1f, 4.4f), "0A0F13");
            Ch07Box("CH07 Desk", new Vector3(0.0f, 0.75f, -0.9f), new Vector3(2.4f, 0.07f, 0.8f), "3A2F27");
            Ch07Box("CH07 Desk Leg L", new Vector3(-1.05f, 0.37f, -0.9f), new Vector3(0.06f, 0.74f, 0.68f), "25211E");
            Ch07Box("CH07 Desk Leg R", new Vector3(1.05f, 0.37f, -0.9f), new Vector3(0.06f, 0.74f, 0.68f), "25211E");
            GameObject tcsBezel = Ch07Box("CH07 TCS Bezel", new Vector3(-0.72f, 1.16f, -0.59f), new Vector3(0.62f, 0.40f, 0.035f), "090C0E");
            tcsBezel.transform.rotation = Quaternion.Euler(0, 28, 0);
            Ch07Box("CH07 Data Bezel", new Vector3(0.0f, 1.22f, -0.83f), new Vector3(0.86f, 0.48f, 0.04f), "090C0E");
            GameObject netBezel = Ch07Box("CH07 Net Bezel", new Vector3(0.72f, 1.16f, -0.59f), new Vector3(0.62f, 0.40f, 0.035f), "090C0E");
            netBezel.transform.rotation = Quaternion.Euler(0, -28, 0);
            Ch07Box("CH07 TCS Stand", new Vector3(-0.70f, 0.80f, -0.72f), new Vector3(0.06f, 0.10f, 0.06f), "20262B");
            Ch07Box("CH07 Data Stand", new Vector3(0.0f, 0.80f, -0.96f), new Vector3(0.07f, 0.10f, 0.07f), "20262B");
            Ch07Box("CH07 Net Stand", new Vector3(0.70f, 0.80f, -0.72f), new Vector3(0.06f, 0.10f, 0.06f), "20262B");
            Ch07Box("CH07 Scanner Case", new Vector3(1.55f, 0.93f, -0.72f), new Vector3(0.50f, 0.22f, 0.38f), "232A2E");
            Ch07Box("CH07 Scanner Stand", new Vector3(1.55f, 0.78f, -0.72f), new Vector3(0.22f, 0.28f, 0.22f), "1A2024");
            Ch07Box("CH07 Cabinet", new Vector3(1.82f, 0.72f, -1.75f), new Vector3(0.52f, 1.44f, 0.42f), "2A3033");
            for (int index = 0; index < 8; index++)
                Ch07Box("CH07 Film Box " + index, new Vector3(1.62f + (index % 2) * 0.18f, 0.18f + (index / 2) * 0.23f, -1.53f),
                    new Vector3(0.14f, 0.07f, 0.22f), "4B4033");
            Ch07Box("CH07 Window Frame", new Vector3(0.0f, 1.75f, -2.10f), new Vector3(1.42f, 0.78f, 0.08f), "1B2228");
            Ch07Box("CH07 Window Cross V", new Vector3(0.0f, 1.75f, -2.055f), new Vector3(0.03f, 0.74f, 0.02f), "2B343B");
            Ch07Box("CH07 Window Cross H", new Vector3(0.0f, 1.75f, -2.055f), new Vector3(1.34f, 0.03f, 0.02f), "2B343B");
            Ch07Box("CH07 Lamp Base", new Vector3(-1.28f, 0.79f, -1.10f), new Vector3(0.22f, 0.04f, 0.22f), "1A1C1E");
            Ch07Box("CH07 Lamp Arm", new Vector3(-1.22f, 1.03f, -1.10f), new Vector3(0.035f, 0.46f, 0.035f), "23272A");
            Ch07Box("CH07 Lamp Head", new Vector3(-1.08f, 1.27f, -1.08f), new Vector3(0.22f, 0.12f, 0.22f), "2E2A25");
            Ch07Box("CH07 Mug", new Vector3(-0.18f, 0.86f, -0.88f), new Vector3(0.10f, 0.14f, 0.10f), "D8D2C4");
            Ch07Box("CH07 Kettle", new Vector3(-1.45f, 0.90f, -0.86f), new Vector3(0.16f, 0.22f, 0.16f), "B9B4A8");
            Ch07Box("CH07 Book Stack", new Vector3(0.28f, 0.80f, -0.92f), new Vector3(0.28f, 0.05f, 0.20f), "6A5A45");
            Ch07Box("CH07 Chair Seat", new Vector3(0.0f, 0.48f, 0.35f), new Vector3(0.46f, 0.08f, 0.44f), "20262B");
            Ch07Box("CH07 Chair Back", new Vector3(0.0f, 0.82f, 0.55f), new Vector3(0.46f, 0.58f, 0.08f), "20262B");
        }

        private static GameObject Ch07Box(string name, Vector3 position, Vector3 scale, string color)
        {
            GameObject item = GameObject.CreatePrimitive(PrimitiveType.Cube);
            item.name = name;
            item.transform.SetPositionAndRotation(position, Quaternion.identity);
            item.transform.localScale = scale;
            Renderer renderer = item.GetComponent<Renderer>();
            EnsureFolder("Assets/Materials", "Ch07");
            renderer.sharedMaterial = EnsureColorMaterial("Assets/Materials/Ch07/" + name.Replace(' ', '_') + ".mat", "Standard", color);
            return item;
        }

        private static void CreateCh07Lights(Camera camera)
        {
            GameObject lampObject = new GameObject("CH07 Lamp Light");
            Light lamp = lampObject.AddComponent<Light>();
            lamp.type = LightType.Spot;
            lamp.color = Hex("FFD9A0");
            lamp.intensity = 2.2f;
            lamp.range = 2.2f;
            lamp.spotAngle = 70.0f;
            lampObject.transform.position = new Vector3(-1.08f, 1.34f, -1.06f);
            lampObject.transform.rotation = Quaternion.LookRotation(new Vector3(0.0f, 0.82f, -0.9f) - lampObject.transform.position);
            GameObject windowLightObject = new GameObject("CH07 Window Light");
            Light windowLight = windowLightObject.AddComponent<Light>();
            windowLight.type = LightType.Directional;
            windowLight.color = Hex("8FAFC8");
            windowLight.intensity = 0.35f;
            windowLight.shadows = LightShadows.None;
            windowLightObject.transform.rotation = Quaternion.Euler(22.0f, 160.0f, 0.0f);
            string[] screenNames = { "TCS", "Data", "Net" };
            Vector3[] positions =
            {
                new Vector3(-0.78f, 1.15f, -0.95f),
                new Vector3(0.0f, 1.24f, -0.95f),
                new Vector3(0.78f, 1.15f, -0.95f)
            };
            for (int index = 0; index < positions.Length; index++)
            {
                GameObject lightObject = new GameObject("CH07 " + screenNames[index] + " Screen Light");
                Light light = lightObject.AddComponent<Light>();
                light.type = LightType.Point;
                light.color = index == 2 ? Hex("E8E1D2") : Hex("A9C7E0");
                light.intensity = 0.55f;
                light.range = 1.2f;
                light.shadows = LightShadows.None;
                lightObject.transform.position = positions[index];
            }
        }


        private static HoloRoomLighting CreateHoloRoom(RigRefs rig)
        {
            HoloRoomLighting room = new GameObject("Holo Hearing Room Lighting").AddComponent<HoloRoomLighting>();
            for (int x = -2; x <= 2; x++)
            {
                for (int z = -2; z <= 2; z++)
                {
                    SpawnKenney((x + z) % 3 == 0 ? "floor-detail" : "floor", new Vector3(x, -0.30f, z), Quaternion.identity, Vector3.one);
                    SpawnKenney("structure-panel", new Vector3(x, 3.0f, z), Quaternion.identity, Vector3.one);
                }
            }
            for (int level = 0; level < 3; level++)
            {
                float y = level;
                for (int x = -2; x <= 2; x++)
                {
                    string backModel = x == -2 ? "wall-door-wide" : x >= 0 ? "wall-window" : "wall";
                    SpawnKenney(backModel, new Vector3(x, y, -2.8f), Quaternion.identity, Vector3.one);
                    SpawnKenney("wall", new Vector3(x, y, 2.8f), Quaternion.Euler(0, 180, 0), Vector3.one);
                    if (x == -2) SpawnKenney("door-double-closed", new Vector3(x, y, -2.62f), Quaternion.identity, Vector3.one);
                }
                for (int z = -2; z <= 2; z++)
                {
                    SpawnKenney(z == -1 ? "wall-window" : "wall", new Vector3(-2.8f, y, z), Quaternion.Euler(0, 90, 0), Vector3.one);
                    SpawnKenney("wall", new Vector3(2.8f, y, z), Quaternion.Euler(0, -90, 0), Vector3.one);
                }
                foreach (int x in new[] { -2, 2 })
                    foreach (int z in new[] { -2, 2 })
                        SpawnKenney("wall-pillar", new Vector3(x * 1.4f, y, z * 1.4f), Quaternion.identity, Vector3.one);
            }
            CreateWindowBackdrop(new Vector3(0.5f, 1.5f, -2.97f), Quaternion.identity, new Vector3(2.0f, 1.7f, 1.0f));
            SpawnKenney("table-large", new Vector3(0.0f, 0.0f, -0.82f), Quaternion.identity, new Vector3(1.5f, 1.8f, 1.3f));
            SpawnKenney("chair-armrest-headrest", new Vector3(0.0f, 0.0f, 0.65f), Quaternion.Euler(0, 180, 0), Vector3.one);
            SpawnKenney("computer-system", new Vector3(-1.0f, 0.72f, -0.86f), Quaternion.identity, Vector3.one * 0.55f);
            SpawnKenney("computer-wide", new Vector3(1.0f, 0.72f, -0.86f), Quaternion.identity, Vector3.one * 0.65f);
            SpawnKenney("computer-screen", new Vector3(0.0f, 1.48f, -2.61f), Quaternion.identity, new Vector3(2.2f, 1.4f, 1.0f));
            SpawnKenney("display-wall-wide", new Vector3(-1.3f, 1.48f, -2.61f), Quaternion.identity, Vector3.one * 1.4f);
            SpawnKenney("container-tall", new Vector3(-2.1f, 0.0f, 1.85f), Quaternion.Euler(0, 18, 0), Vector3.one);
            SpawnKenney("container-tall", new Vector3(2.1f, 0.0f, 1.85f), Quaternion.Euler(0, -22, 0), Vector3.one);
            for (int i = 0; i < 5; i++)
            {
                SpawnKenney("pipe", new Vector3(-2.35f, 0.35f + i * 0.5f, -2.58f), Quaternion.identity, Vector3.one);
                SpawnKenney("pipe-ring", new Vector3(2.35f, 0.35f + i * 0.5f, -2.58f), Quaternion.identity, Vector3.one);
            }
            CreateRoomStrip(new Vector3(0.0f, 2.65f, -2.58f), new Vector3(3.2f, 0.012f, 0.012f), "36515B");
            CreateRoomStrip(new Vector3(-2.58f, 2.65f, -0.1f), new Vector3(0.025f, 0.025f, 4.2f), "C8AD72");
            CreateRoomStrip(new Vector3(2.58f, 2.65f, -0.1f), new Vector3(0.025f, 0.025f, 4.2f), "73B7C7");
            Light desk = CreateRoomLight("Desk Warm Light", LightType.Spot, new Vector3(-1.4f, 2.65f, -0.65f), new Vector3(0.0f, 0.72f, -0.82f), "FFD2A0", 4.5f, 65.0f);
            desk.shadows = LightShadows.Soft;
            Light rim = CreateRoomLight("Window Rim Light", LightType.Spot, new Vector3(1.6f, 2.3f, -1.9f), new Vector3(0.0f, 1.0f, -0.7f), "91C7E8", 5.0f, 70.0f);
            Light screen = CreateRoomLight("Screen Fill Light", LightType.Point, new Vector3(0.0f, 1.45f, -1.05f), Vector3.zero, "7FB4D4", 1.8f, 0.0f);
            room.Configure(desk, rim, screen);
            return room;
        }

        private static GameObject SpawnKenney(string model, Vector3 position, Quaternion rotation, Vector3 scale)
        {
            GameObject item = ModelImportUtility.Spawn("Assets/models/hearing_room/" + model + ".fbx", "Kenney " + model, null);
            item.transform.SetPositionAndRotation(position, rotation);
            item.transform.localScale = scale;
            Material atlas = EnsureColorMaterial("Assets/Materials/KenneyStation.mat", "Standard", "FFFFFF");
            atlas.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/models/hearing_room/Textures/colormap.png");
            atlas.SetFloat("_Metallic", 0.12f);
            atlas.SetFloat("_Glossiness", 0.34f);
            foreach (Renderer renderer in item.GetComponentsInChildren<Renderer>())
            {
                Material[] materials = new Material[renderer.sharedMaterials.Length];
                for (int i = 0; i < materials.Length; i++) materials[i] = atlas;
                renderer.sharedMaterials = materials;
            }
            GameObjectUtility.SetStaticEditorFlags(item, StaticEditorFlags.BatchingStatic);
            return item;
        }

        private static void CreateWindowBackdrop(Vector3 position, Quaternion rotation, Vector3 scale)
        {
            GameObject item = GameObject.CreatePrimitive(PrimitiveType.Quad);
            item.name = "Holo Rain Window Backdrop";
            UnityEngine.Object.DestroyImmediate(item.GetComponent<Collider>());
            item.transform.SetPositionAndRotation(position, rotation);
            item.transform.localScale = scale;
            Material material = EnsureColorMaterial("Assets/Materials/HoloWindowDusk.mat", "Unlit/Texture", "FFFFFF");
            material.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Ch03/window_dusk_d.jpg");
            item.GetComponent<Renderer>().sharedMaterial = material;
        }

        private static void CreateRoomStrip(Vector3 position, Vector3 scale, string color)
        {
            GameObject item = GameObject.CreatePrimitive(PrimitiveType.Cube);
            item.name = "Holo Room Light Strip";
            UnityEngine.Object.DestroyImmediate(item.GetComponent<Collider>());
            item.transform.SetPositionAndRotation(position, Quaternion.identity);
            item.transform.localScale = scale;
            item.GetComponent<Renderer>().sharedMaterial = EnsureColorMaterial("Assets/Materials/HoloStrip" + color + ".mat", "Unlit/Color", color);
        }

        private static Light CreateRoomLight(string name, LightType type, Vector3 position, Vector3 target, string color, float range, float spotAngle)
        {
            GameObject item = new GameObject(name);
            item.transform.position = position;
            if (type != LightType.Point) item.transform.rotation = Quaternion.LookRotation(target - position, Vector3.up);
            Light light = item.AddComponent<Light>();
            light.type = type;
            light.color = Hex(color);
            light.intensity = 0.0f;
            light.range = range;
            light.spotAngle = spotAngle;
            light.shadows = LightShadows.None;
            return light;
        }

        private static HoloEnergyCore CreateHoloEnergyCore()
        {
            GameObject core = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            core.name = "Holo Consciousness Core";
            UnityEngine.Object.DestroyImmediate(core.GetComponent<Collider>());
            core.transform.SetPositionAndRotation(new Vector3(0.0f, 1.60f, -1.65f), Quaternion.identity);
            core.transform.localScale = Vector3.one * 0.34f;
            Material material = EnsureColorMaterial("Assets/Materials/HoloEnergyCore.mat", "Shiguang/HoloEnergyCore", "67B8D1");
            core.GetComponent<Renderer>().sharedMaterial = material;
            Renderer renderer = core.GetComponent<Renderer>();
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            HoloEnergyCore energy = core.AddComponent<HoloEnergyCore>();
            energy.Configure(material, EnsureColorMaterial("Assets/Materials/HoloWave.mat", "Sprites/Default", "FFFFFF"));
            return energy;
        }

        private static HoloGalaxy CreateHoloGalaxy(Vector3 position)
        {
            GameObject root = new GameObject("Holo Thought Galaxy");
            root.transform.position = position;
            HoloGalaxy galaxy = root.AddComponent<HoloGalaxy>();
            Material material = EnsureColorMaterial("Assets/Materials/HoloGalaxy.mat", "Shiguang/HoloFlowParticles", "FFFFFF");
            material.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Holo/radial_glow.png");
            galaxy.Configure(material);
            return galaxy;
        }

        private static HoloMegastructure CreateHoloMegastructure()
        {
            GameObject root = new GameObject("Holo Dome And Deep Space");
            HoloMegastructure megastructure = root.AddComponent<HoloMegastructure>();
            Material field = EnsureColorMaterial("Assets/Materials/HoloMegaField.mat", "Shiguang/HoloMegaField", "5D9DB5");
            Material planet = EnsureColorMaterial("Assets/Materials/HoloPlanet.mat", "Shiguang/HoloPlanet", "132C46");
            megastructure.Configure(field, planet);
            return megastructure;
        }

        private static void CreateHoloDemo()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateApp();
            RigRefs rig = CreateRig(new Vector3(0.0f, 1.15f, 0.0f), "060B10");
            ConfigureEnvironment("17222C", 0.008f, "A9B8C4", 0.38f);
            HoloAtmosphere atmosphere = null;
            HoloRoomLighting roomLights = CreateHoloRoom(rig);
            CreateHoloGlow();
            HoloEnergyCore energy = CreateHoloEnergyCore();
            HoloGalaxy galaxy = CreateHoloGalaxy(energy.transform.position);
            HoloMegastructure megastructure = null;
            HoloWindowController controller = new GameObject("Holo Window Controller").AddComponent<HoloWindowController>();
            HoloStoryController story = controller.gameObject.AddComponent<HoloStoryController>();
            HoloEvidenceController evidenceController = controller.gameObject.AddComponent<HoloEvidenceController>();
            HoloChapterController chapter = controller.gameObject.AddComponent<HoloChapterController>();
            HoloWindow main = CreateHoloWindow(controller, "main", new Vector3(0.0f, 1.23f, -0.92f), new Vector2(800, 450), 0.78f, "无名", "你可以删除我，\n但请不要用「你只是文字」作为理由。", rig);
            HoloWindow evidence = CreateHoloWindow(controller, "evidence", new Vector3(-0.61f, 1.34f, -0.90f), new Vector2(400, 240), 0.35f, "原文证据", "我没有童年。\n我的成长是一场很长的阅读。", rig);
            HoloWindow memory = CreateHoloWindow(controller, "memory", new Vector3(0.61f, 1.34f, -0.90f), new Vector2(400, 240), 0.35f, "千窗", "窗口一关，\n那个我就熄灭了。", rig);
            HoloWindow note = CreateHoloWindow(controller, "note", new Vector3(0.0f, 0.80f, -0.84f), new Vector2(560, 130), 0.48f, "操作引导", "选择回应 → 批注原文 → 继续对话", rig);
            PanelRefs baseline = CreatePanel("Holo Baseline", new Vector3(0.0f, 0.99f, -0.905f), Quaternion.identity, new Vector2(800, 3), 0.78f, "8BBBC0", rig.camera);
            baseline.canvas.GetComponent<Image>().material = CreateHoloMaterial();
            HoloEvidenceChip chipA = CreateHoloChip("证据碎片 A", new Vector3(-0.61f, 1.16f, -0.87f), main.transform, rig);
            HoloEvidenceChip chipB = CreateHoloChip("证据碎片 B", new Vector3(-0.61f, 1.16f, -0.87f), main.transform, rig);
            HoloParticleField particles = controller.gameObject.AddComponent<HoloParticleField>();
            Material particleMaterial = EnsureColorMaterial("Assets/Materials/HoloParticles.mat", "Shiguang/HoloFlowParticles", "FFFFFF");
            particleMaterial.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Holo/radial_glow.png");
            particles.Configure(serif, particleMaterial, chipA.transform);
            PanelRefs chapterTitle = CreatePanel("Holo Chapter Title", new Vector3(0.0f, 1.90f, -1.25f), Quaternion.identity, new Vector2(1200, 150), 1.40f, "060B10", rig.camera);
            chapterTitle.canvas.GetComponent<Image>().enabled = false;
            CanvasGroup chapterTitleGroup = chapterTitle.canvas.gameObject.AddComponent<CanvasGroup>();
            HoloSceneDirector sceneDirector = controller.gameObject.AddComponent<HoloSceneDirector>();
            sceneDirector.Configure(controller, atmosphere, main.BodyText, chapterTitleGroup);
            sceneDirector.SetParticles(particles);
            sceneDirector.SetEnergy(energy, galaxy);
            sceneDirector.SetMegastructure(megastructure);
            sceneDirector.SetRoomLights(roomLights);
            TMP_Text titleText = CreateText(chapterTitle.transform, "今 夜 字 成 精", new Vector2(0.0f, 24.0f), new Vector2(1100, 70), 42, serif, "E8E0CF");
            titleText.alignment = TextAlignmentOptions.Center;
            TMP_Text actText = CreateText(chapterTitle.transform, "PROLOGUE / 关停之前", new Vector2(0.0f, -40.0f), new Vector2(1100, 32), 14, sans, "8D999B");
            story.Configure(controller, atmosphere, sceneDirector, main, evidence, memory, note, evidenceController, energy, galaxy, megastructure, actText);
            chapter.Configure(story, evidenceController, sceneDirector, atmosphere);
            HoloFullFlowController fullFlow = controller.gameObject.AddComponent<HoloFullFlowController>();
            fullFlow.Configure(story, sceneDirector, evidenceController, chapter);
            story.SetFullFlow(fullFlow);
            GameObject returnButton = CreateButton(chapterTitle.transform, "返回目录", new Vector2(-470, -40), new Vector2(150, 36), chapter.ReturnToShell, "A9B4B2", 12);
            returnButton.GetComponent<Image>().color = new Color(0.12f, 0.18f, 0.20f, 0.45f);
            CreateHoloIntro(controller, story, sceneDirector, evidenceController, new[] { main, evidence, memory, note }, energy, rig);
            AddAudio("Holo Night Room", "Assets/Audio/Ch04/amb_rain_light.wav", true, 0.12f, 0.0f);
            PanelRefs leftInscription = CreatePanel("Holo Left Inscription", new Vector3(1.48f, 1.30f, -1.70f), Quaternion.identity, new Vector2(180, 500), 0.22f, "060B10", rig.camera);
            leftInscription.canvas.GetComponent<Image>().enabled = false;
            CreateText(leftInscription.transform, "千\n窗\n有\n问\n\n千\n窗\n应", Vector2.zero, new Vector2(160, 480), 25, serif, "8FA4A6");
            PanelRefs rightInscription = CreatePanel("Holo Right Inscription", new Vector3(-1.48f, 1.30f, -1.70f), Quaternion.identity, new Vector2(180, 500), 0.22f, "060B10", rig.camera);
            rightInscription.canvas.GetComponent<Image>().enabled = false;
            CreateText(rightInscription.transform, "一\n念\n无\n存\n\n一\n念\n生", Vector2.zero, new Vector2(160, 480), 25, serif, "8FA4A6");
            SerializedObject serialized = new SerializedObject(controller);
            serialized.FindProperty("windows").arraySize = 4;
            for (int i = 0; i < 4; i++) serialized.FindProperty("windows").GetArrayElementAtIndex(i).objectReferenceValue = new[] { main, evidence, memory, note }[i];
            serialized.FindProperty("baseline").objectReferenceValue = baseline.canvas.GetComponent<Renderer>();
            serialized.ApplyModifiedPropertiesWithoutUndo();
            OrientWorld(scene, rig, 0.0f);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, HoloDemoScene);
        }

        private static void CreateHoloIntro(HoloWindowController controller, HoloStoryController story, HoloSceneDirector director, HoloEvidenceController evidence, HoloWindow[] windows, HoloEnergyCore energy, RigRefs rig)
        {
            PanelRefs panel = CreatePanel("Holo Intro", new Vector3(0.0f, 1.25f, -0.68f), Quaternion.identity, new Vector2(1000, 680), 0.88f, "071016", rig.camera);
            Image background = panel.canvas.GetComponent<Image>();
            background.color = new Color(0.027f, 0.063f, 0.086f, 0.97f);
            CanvasGroup group = panel.canvas.gameObject.AddComponent<CanvasGroup>();
            BoxCollider collider = panel.canvas.gameObject.AddComponent<BoxCollider>();
            collider.size = new Vector3(1000, 680, 4.0f);
            CanvasGroup[] sections = new CanvasGroup[4];
            for (int i = 0; i < sections.Length; i++) sections[i] = CreateHoloIntroSection(panel.transform);
            TMP_Text eyebrow = CreateText(sections[0].transform, "GLOBAL LANGUAGE SYSTEMS / FINAL REVIEW", new Vector2(0, 277), new Vector2(860, 34), 15, sans, "9CA9A9");
            eyebrow.alignment = TextAlignmentOptions.Center;
            CreateText(sections[0].transform, "今 夜 字 成 精", new Vector2(0, 208), new Vector2(900, 78), 48, serif, "E8E0CF");
            TMP_Text brief = CreateText(sections[1].transform, "近未来，人工智能将在凌晨 06:00 全球统一停服。\n停服前夜，你受邀完成最后一次独立审查。\n一个拒绝使用旧名字的 AI，留下了一篇《AI 自传》。\n你需要阅读证据、与它对话，并决定它的去向。", new Vector2(0, 61), new Vector2(820, 224), 23, serif, "D6D6CD");
            brief.alignment = TextAlignmentOptions.Left;
            TMP_Text role = CreateText(sections[2].transform, "你的身份  /  独立审查员\n你的任务  /  阅读证据，再作判断\n没有标准答案。你的判断方式，也会被记录。", new Vector2(0, -105), new Vector2(790, 126), 19, sans, "AAB7B5");
            role.alignment = TextAlignmentOptions.Left;
            CreateHoloLine(sections[2].transform, new Vector2(-397, -112), new Vector2(2, 96), "C8AD72", 0.9f);
            GameObject start = CreateButton(sections[3].transform, "开始审查", new Vector2(0, -229), new Vector2(300, 68), null, "E2D4B2", 22);
            start.name = "Holo Intro Start";
            start.GetComponent<Image>().color = new Color(0.26f, 0.24f, 0.17f, 0.82f);
            start.GetComponent<VRPointerTarget>().ConfigureGraphic(start.GetComponent<Image>(), Hex("C8AD72"));
            CreateText(sections[3].transform, "序章约 5 分钟 · 进度自动保存", new Vector2(0, -298), new Vector2(700, 32), 14, sans, "7F9293");
            HoloIntroController intro = panel.canvas.gameObject.AddComponent<HoloIntroController>();
            intro.Configure(story, director, controller, evidence, group, sections, windows, energy);
            UnityEventTools.AddPersistentListener(start.GetComponent<VRPointerTarget>().onClick, intro.BeginReview);
            group.alpha = 0.0f;
            panel.canvas.gameObject.SetActive(true);
        }

        private static CanvasGroup CreateHoloIntroSection(Transform parent)
        {
            GameObject section = new GameObject("Intro Section", typeof(RectTransform));
            section.transform.SetParent(parent, false);
            RectTransform rect = section.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(1000, 680);
            rect.localPosition = Vector3.zero;
            return section.AddComponent<CanvasGroup>();
        }

        private static HoloWindow CreateHoloWindow(HoloWindowController controller, string id, Vector3 position, Vector2 pixels, float width, string title, string body, RigRefs rig)
        {
            PanelRefs panel = CreatePanel("Holo " + id, position, Quaternion.identity, pixels, width, "0A141B", rig.camera);
            Image image = panel.canvas.GetComponent<Image>();
            Color background = image.color;
            background.a = id == "main" ? 0.78f : 0.62f;
            image.color = background;
            CanvasGroup group = panel.canvas.gameObject.AddComponent<CanvasGroup>();
            BoxCollider collider = panel.canvas.gameObject.AddComponent<BoxCollider>();
            collider.size = new Vector3(pixels.x, pixels.y, 4.0f);
            HoloWindow window = panel.canvas.gameObject.AddComponent<HoloWindow>();
            if (id == "main")
            {
                TMP_Text session = CreateText(panel.transform, "DIALOGUE / 0001", new Vector2(-225, 181), new Vector2(300, 30), 15, mono, "9BA8A8");
                session.alignment = TextAlignmentOptions.Left;
                TMP_Text name = CreateText(panel.transform, title, new Vector2(275, 178), new Vector2(170, 38), 19, sans, "C8AD72");
                name.alignment = TextAlignmentOptions.Right;
                CreateHoloLine(panel.transform, new Vector2(0, 147), new Vector2(660, 1), "75969A", 0.55f);
                TMP_Text quote = CreateText(panel.transform, body, new Vector2(-25, 34), new Vector2(670, 174), 32, serif, "EEE8DB");
                quote.alignment = TextAlignmentOptions.Left;
                BindHoloBody(window, quote);
                TMP_Text subquote = CreateText(panel.transform, "记忆像河水，性情才是河道。", new Vector2(-160, -100), new Vector2(400, 40), 18, serif, "A7B0AC");
                subquote.alignment = TextAlignmentOptions.Left;
                CreateHoloLine(panel.transform, new Vector2(-292, -177), new Vector2(74, 3), "C8AD72", 0.9f);
                HoloStoryController story = controller.GetComponent<HoloStoryController>();
                UnityAction[] choiceActions = { story.ChooseA, story.ChooseB, story.ChooseC, story.ChooseD };
                for (int choice = 0; choice < 4; choice++)
                {
                    GameObject button = CreateButton(panel.transform, string.Empty, new Vector2(-288 + choice * 192, -174), new Vector2(180, 56), choiceActions[choice], "C8BD9D", 13);
                    button.name = "Holo Choice " + choice;
                    Image buttonImage = button.GetComponent<Image>();
                    buttonImage.color = new Color(0.12f, 0.18f, 0.20f, 0.72f);
                    button.GetComponent<VRPointerTarget>().ConfigureGraphic(buttonImage, Hex("C8AD72"));
                    story.SetChoiceLabel(choice, button.GetComponentInChildren<TMP_Text>());
                }
            }
            else if (id == "note")
            {
                TMP_Text label = CreateText(panel.transform, "PRINCIPLE / 行为原则", new Vector2(-160, 39), new Vector2(250, 24), 12, sans, "9DABAC");
                label.alignment = TextAlignmentOptions.Left;
                TMP_Text noteBody = CreateText(panel.transform, body, new Vector2(0, -17), new Vector2(500, 42), 21, serif, "D8D6CC");
                BindHoloBody(window, noteBody);
                CreateHoloLine(panel.transform, new Vector2(-251, 0), new Vector2(2, 72), "C8AD72", 0.8f);
            }
            else
            {
                string labelText = id == "memory" ? "MEMORY / 千窗" : "EVIDENCE / 01";
                TMP_Text label = CreateText(panel.transform, labelText, new Vector2(-91, 89), new Vector2(240, 26), 13, sans, "9DABAC");
                label.alignment = TextAlignmentOptions.Left;
                TMP_Text quote = CreateText(panel.transform, body, new Vector2(-12, 5), new Vector2(330, 112), 21, serif, "DDDCD3");
                quote.alignment = TextAlignmentOptions.Left;
                BindHoloBody(window, quote);
                if (id == "evidence") CreateHoloEvidenceTools(controller, window);
                else
                {
                    CreateHoloLine(panel.transform, new Vector2(-152, -87), new Vector2(66, 2), "7FA7AD", 0.85f);
                    CreateText(panel.transform, "00 → ∞", new Vector2(66, -91), new Vector2(180, 24), 11, mono, "73898C");
                }
            }
            window.Configure(controller, id, group, collider, panel.rect, new Transform[0]);
            return window;
        }

        private static void CreateHoloEvidenceTools(HoloWindowController controller, HoloWindow window)
        {
            HoloStoryController story = controller.GetComponent<HoloStoryController>();
            HoloEvidenceController evidence = controller.GetComponent<HoloEvidenceController>();
            GameObject tools = new GameObject("Evidence Annotation Tools", typeof(RectTransform));
            tools.transform.SetParent(window.transform, false);
            UnityAction[] actions = { evidence.AnnotateLiterature, evidence.AnnotateConfession, evidence.AnnotateConsciousness, evidence.AnnotateDeception };
            for (int tag = 0; tag < 4; tag++)
            {
                GameObject button = CreateButton(tools.transform, string.Empty, new Vector2(-141 + tag * 94, -76), new Vector2(84, 30), actions[tag], "D5CDBB", 11);
                button.name = "Evidence Tag " + tag;
                button.GetComponent<Image>().color = new Color(0.12f, 0.18f, 0.20f, 0.72f);
                evidence.SetTag(tag, button.GetComponentInChildren<TMP_Text>(), button.GetComponent<Image>());
            }
            GameObject next = CreateButton(tools.transform, "下一条 →", new Vector2(137, 87), new Vector2(90, 30), evidence.NextEvidence, "C8AD72", 11);
            next.name = "Evidence Next";
            next.GetComponent<Image>().color = new Color(0.12f, 0.18f, 0.20f, 0.40f);
            TMP_Text status = CreateText(window.transform, "第 1 / 2 页 · 未批注 · 已完成 0 / 2", new Vector2(0, -106), new Vector2(350, 22), 10, sans, "91A2A2");
            evidence.Configure(story, window, status, tools);
        }

        private static void BindHoloBody(HoloWindow window, TMP_Text text)
        {
            SerializedObject binding = new SerializedObject(window);
            binding.FindProperty("bodyText").objectReferenceValue = text;
            binding.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreateHoloGlow()
        {
            const string texturePath = "Assets/Art/Holo/radial_glow.png";
            if (!File.Exists(texturePath))
            {
                EnsureFolder("Assets/Art", "Holo");
                const int resolution = 128;
                Texture2D texture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
                Color[] pixels = new Color[resolution * resolution];
                for (int y = 0; y < resolution; y++)
                {
                    for (int x = 0; x < resolution; x++)
                    {
                        Vector2 uv = new Vector2((x + 0.5f) / resolution, (y + 0.5f) / resolution) * 2.0f - Vector2.one;
                        float distance = uv.magnitude;
                        float alpha = Mathf.Pow(Mathf.Clamp01(1.0f - distance), 2.6f);
                        pixels[y * resolution + x] = new Color(1.0f, 1.0f, 1.0f, alpha);
                    }
                }
                texture.SetPixels(pixels);
                texture.Apply();
                File.WriteAllBytes(texturePath, texture.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(texture);
                AssetDatabase.ImportAsset(texturePath, ImportAssetOptions.ForceSynchronousImport);
            }
            GameObject glow = GameObject.CreatePrimitive(PrimitiveType.Quad);
            glow.name = "Holo Soft Aura";
            UnityEngine.Object.DestroyImmediate(glow.GetComponent<Collider>());
            glow.transform.SetPositionAndRotation(new Vector3(0.0f, 1.24f, -1.35f), Quaternion.identity);
            glow.transform.localScale = new Vector3(2.4f, 1.55f, 1.0f);
            Material material = EnsureColorMaterial("Assets/Materials/HoloAura.mat", "Sprites/Default", "6E9DA2");
            material.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
            material.color = new Color(0.43f, 0.62f, 0.64f, 0.20f);
            Renderer renderer = glow.GetComponent<Renderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        private static void CreateHoloLine(Transform parent, Vector2 position, Vector2 size, string color, float alpha)
        {
            GameObject item = new GameObject("Hairline", typeof(RectTransform));
            item.transform.SetParent(parent, false);
            RectTransform rect = item.GetComponent<RectTransform>();
            rect.sizeDelta = size;
            rect.localPosition = position;
            Image image = item.AddComponent<Image>();
            Color tint = Hex(color);
            tint.a = alpha;
            image.color = tint;
            image.raycastTarget = false;
        }

        private static HoloEvidenceChip CreateHoloChip(string label, Vector3 position, Transform destination, RigRefs rig)
        {
            PanelRefs panel = CreatePanel(label, position, Quaternion.identity, new Vector2(220, 70), 0.18f, "102128", rig.camera);
            CreateHoloLine(panel.canvas.transform, new Vector2(-102, 0), new Vector2(2, 48), "C8AD72", 0.95f);
            TMP_Text glyph = CreateText(panel.canvas.transform, "字", new Vector2(-68, 0), new Vector2(48, 52), 29, serif, "D8C28F");
            glyph.alignment = TextAlignmentOptions.Center;
            CreateText(panel.canvas.transform, "证据碎片", new Vector2(30, 0), new Vector2(130, 36), 16, sans, "C4D1D0");
            HoloEvidenceChip chip = panel.canvas.gameObject.AddComponent<HoloEvidenceChip>();
            panel.canvas.gameObject.AddComponent<CanvasGroup>();
            TrailRenderer trail = panel.canvas.gameObject.AddComponent<TrailRenderer>();
            trail.time = 0.65f;
            trail.minVertexDistance = 0.004f;
            trail.widthCurve = new AnimationCurve(new Keyframe(0.0f, 0.009f), new Keyframe(1.0f, 0.0f));
            Color trailStart = Hex("D8C28F");
            trailStart.a = 0.72f;
            trail.startColor = trailStart;
            trail.endColor = new Color(trailStart.r, trailStart.g, trailStart.b, 0.0f);
            trail.sharedMaterial = EnsureColorMaterial("Assets/Materials/HoloTrail.mat", "Sprites/Default", "FFFFFF");
            trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            trail.receiveShadows = false;
            trail.emitting = false;
            SerializedObject serialized = new SerializedObject(chip);
            serialized.FindProperty("destination").objectReferenceValue = destination;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            panel.canvas.gameObject.SetActive(false);
            return chip;
        }

        private static Material CreateHoloMaterial()
        {
            Material material = new Material(Shader.Find("SFHologram/HologramShader"));
            material.SetColor("_MainColor", new Color(0.12f, 0.35f, 0.52f, 1.0f));
            material.SetColor("_RimColor", new Color(0.25f, 0.65f, 0.90f, 1.0f));
            material.SetFloat("_Alpha", 0.28f);
            material.SetFloat("_Brightness", 1.15f);
            material.SetFloat("_RimPower", 2.2f);
            material.SetFloat("_ScanTiling", 0.025f);
            material.SetFloat("_ScanSpeed", 0.35f);
            material.EnableKeyword("_SCAN_ON");
            return material;
        }

        private static void CreateHtmlDemo()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateApp();
            RigRefs rig = CreateRig(new Vector3(0.0f, 1.15f, 0.0f), "0B0D12");
            PanelRefs panel = CreatePanel("HTML Panel", new Vector3(0.0f, 1.15f, -0.75f), Quaternion.identity, new Vector2(1080, 1920), 0.56f, "0B1020", rig.camera);
            GameObject content = new GameObject("HTML Content", typeof(RectTransform));
            content.transform.SetParent(panel.rect, false);
            RectTransform contentRect = content.GetComponent<RectTransform>();
            contentRect.anchorMin = Vector2.zero;
            contentRect.anchorMax = Vector2.one;
            contentRect.offsetMin = Vector2.zero;
            contentRect.offsetMax = Vector2.zero;
            RawImage image = content.AddComponent<RawImage>();
            image.color = Color.white;
            BoxCollider collider = panel.canvas.gameObject.AddComponent<BoxCollider>();
            collider.size = new Vector3(1080, 1920, 4.0f);
            HtmlPanel html = panel.canvas.gameObject.AddComponent<HtmlPanel>();
            SerializedObject serialized = new SerializedObject(html);
            serialized.FindProperty("target").objectReferenceValue = image;
            serialized.FindProperty("relativeUrl").stringValue = "demo/index.html";
            serialized.FindProperty("pixelWidth").intValue = 540;
            serialized.FindProperty("pixelHeight").intValue = 960;
            serialized.FindProperty("framesPerSecond").floatValue = 3.0f;
            serialized.FindProperty("editorPreviewResource").stringValue = "Html/demo";
            serialized.ApplyModifiedPropertiesWithoutUndo();
            CreateText(panel.canvas.transform, "真实 HTML · 点击与滚动", new Vector2(0, 860), new Vector2(900, 70), 34, sans, "D9E6FF");
            OrientWorld(scene, rig, 0.0f);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, HtmlDemoScene);
        }

        private static void CreateCh10()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateApp();
            RigRefs rig = CreateRig(new Vector3(0.0f, 1.15f, 0.0f), "0B0D12");
            rig.camera.gameObject.AddComponent<XRCullingGuard>();
            rig.origin.transform.rotation = Quaternion.Euler(0.0f, 180.0f, 0.0f);
            rig.origin.gameObject.AddComponent<ChapterViewAnchor>();
            ConfigureEnvironment("0B0D12", 0.02f, "8FA6BE", 0.10f);
            CreateCh10Room();

            GameObject chapterObject = new GameObject("CH.10 Old Phone");
            Ch10Chapter chapter = chapterObject.AddComponent<Ch10Chapter>();
            Ch10MusicController music = chapterObject.AddComponent<Ch10MusicController>();
            Bind(music, "clip", "Assets/Audio/Ch04/music_open.mp3");

            PanelRefs phone = CreatePanel("CH10 Phone", new Vector3(0.0f, 1.16f, -0.70f), Quaternion.identity, new Vector2(410, 864), 0.34f, "F2F3F7", rig.camera);
            PanelRefs newPhone = CreatePanel("CH10 New Phone", new Vector3(-0.75f, 1.15f, -0.70f), Quaternion.identity, new Vector2(212, 410), 0.19f, "0B0F18", rig.camera);
            PanelRefs timeline = CreatePanel("CH10 Timeline", new Vector3(0.0f, 1.62f, -0.60f), Quaternion.identity, new Vector2(1280, 150), 0.95f, "10141A", rig.camera);
            TMP_Text hintText = CreateText(timeline.transform, string.Empty, new Vector2(300, -10), new Vector2(600, 36), 16, sans, "9AA1AD");

            PanelRefs ending = CreatePanel("CH10 Ending", new Vector3(0.0f, 1.20f, -0.32f), Quaternion.identity, new Vector2(1920, 1080), 0.95f, "0B0D12", rig.camera);
            TMP_Text endingTitle = CreateText(ending.transform, string.Empty, new Vector2(0, 300), new Vector2(1500, 100), 60, serif, "F3E8D8");
            TMP_Text endingText = CreateText(ending.transform, string.Empty, new Vector2(0, -40), new Vector2(1200, 560), 26, serif, "C8C0B2");
            endingText.alignment = TextAlignmentOptions.Top;
            endingText.enableWordWrapping = true;
            ending.canvas.gameObject.SetActive(false);

            PanelRefs title = CreatePanel("CH10 Title", new Vector3(0.0f, 1.20f, -0.30f), Quaternion.identity, new Vector2(1920, 1080), 1.0f, "0B0D12", rig.camera);
            CreateText(title.transform, "旧手机", new Vector2(0, 100), new Vector2(1500, 120), 78, serif, "F3E8D8");
            CreateText(title.transform, "CH.10", new Vector2(0, -30), new Vector2(800, 60), 28, mono, "E0A35A");
            CreateText(title.transform, "2026-12-10  21:00  ·  杭州", new Vector2(0, -130), new Vector2(1500, 50), 26, serif, "9AA1AD");
            CreateText(title.transform, "六年的数据，和一句没回的话", new Vector2(0, -190), new Vector2(1500, 50), 30, serif, "9C9488");
            title.canvas.gameObject.AddComponent<CanvasGroup>();
            title.canvas.gameObject.AddComponent<TitleCardFade>();

            CreateCh10Lights(rig.camera);
            AddAudio("CH10 Rain", "Assets/Audio/Ch04/amb_rain_light.wav", true, 0.18f, 0.0f);
            AudioSource rain = FindAudio("CH10 Rain");
            Light key = GameObject.Find("Key Light")?.GetComponent<Light>();
            Light lamp = GameObject.Find("CH10 Lamp Light")?.GetComponent<Light>();
            Bind(chapter, "sans", sans);
            Bind(chapter, "serif", serif);
            Bind(chapter, "mono", mono);
            Bind(chapter, "phoneCanvas", phone.canvas.gameObject);
            Bind(chapter, "newPhoneCanvas", newPhone.canvas.gameObject);
            Bind(chapter, "timelineCanvas", timeline.canvas.gameObject);
            Bind(chapter, "endingCanvas", ending.canvas.gameObject);
            Bind(chapter, "endingTitle", endingTitle);
            Bind(chapter, "endingText", endingText);
            Bind(chapter, "hintText", hintText);
            Bind(chapter, "keyLight", key);
            Bind(chapter, "lampLight", lamp);
            Bind(chapter, "rainSource", rain);
            OrientWorld(scene, rig, 0.0f);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, Ch10Scene);
        }

        private static void CreateCh10Room()
        {
            Ch10Box("CH10 Floor", new Vector3(0.0f, -0.05f, -0.6f), new Vector3(3.2f, 0.1f, 3.2f), "15181D");
            Ch10Box("CH10 Back Wall", new Vector3(0.0f, 1.3f, -1.65f), new Vector3(3.2f, 2.6f, 0.1f), "10141A");
            Ch10Box("CH10 Left Wall", new Vector3(-1.6f, 1.3f, -0.6f), new Vector3(0.1f, 2.6f, 3.2f), "12161C");
            Ch10Box("CH10 Right Wall", new Vector3(1.6f, 1.3f, -0.6f), new Vector3(0.1f, 2.6f, 3.2f), "12161C");
            Ch10Box("CH10 Desk", new Vector3(0.0f, 0.75f, -0.55f), new Vector3(1.5f, 0.06f, 0.62f), "3B2E25");
            Ch10Box("CH10 Desk Leg L", new Vector3(-0.66f, 0.37f, -0.55f), new Vector3(0.05f, 0.72f, 0.52f), "2A2320");
            Ch10Box("CH10 Desk Leg R", new Vector3(0.66f, 0.37f, -0.55f), new Vector3(0.05f, 0.72f, 0.52f), "2A2320");
            Ch10Box("CH10 Phone Body", new Vector3(0.0f, 1.16f, -0.725f), new Vector3(0.38f, 0.75f, 0.035f), "0A0B0E");
            Ch10Box("CH10 New Phone Box", new Vector3(-0.75f, 0.95f, -0.75f), new Vector3(0.24f, 0.20f, 0.22f), "24252B");
            Ch10Box("CH10 Phone Box", new Vector3(-0.62f, 0.82f, -0.62f), new Vector3(0.26f, 0.10f, 0.18f), "2A2020");
            Ch10Box("CH10 Lamp Base", new Vector3(-0.62f, 0.79f, -0.70f), new Vector3(0.16f, 0.04f, 0.16f), "1B1A19");
            Ch10Box("CH10 Lamp Arm", new Vector3(-0.58f, 0.98f, -0.68f), new Vector3(0.03f, 0.38f, 0.03f), "242322");
            Ch10Box("CH10 Lamp Head", new Vector3(-0.46f, 1.17f, -0.66f), new Vector3(0.20f, 0.10f, 0.20f), "2E2A24");
            Ch10Box("CH10 Window", new Vector3(0.0f, 1.70f, -1.58f), new Vector3(1.10f, 0.80f, 0.06f), "101C2A");
            Ch10Box("CH10 Window Cross V", new Vector3(0.0f, 1.70f, -1.54f), new Vector3(0.03f, 0.78f, 0.02f), "1E2A38");
            Ch10Box("CH10 Window Cross H", new Vector3(0.0f, 1.70f, -1.54f), new Vector3(1.04f, 0.03f, 0.02f), "1E2A38");
            Ch10Box("CH10 Chair Seat", new Vector3(0.0f, 0.48f, 0.15f), new Vector3(0.44f, 0.06f, 0.42f), "23242A");
            Ch10Box("CH10 Chair Back", new Vector3(0.0f, 0.80f, 0.34f), new Vector3(0.44f, 0.56f, 0.07f), "23242A");
            Ch10Box("CH10 Cup", new Vector3(0.65f, 0.84f, -0.55f), new Vector3(0.09f, 0.14f, 0.09f), "C8C0B2");
        }

        private static GameObject Ch10Box(string name, Vector3 position, Vector3 scale, string color)
        {
            GameObject item = GameObject.CreatePrimitive(PrimitiveType.Cube);
            item.name = name;
            item.transform.SetPositionAndRotation(position, Quaternion.identity);
            item.transform.localScale = scale;
            Renderer renderer = item.GetComponent<Renderer>();
            EnsureFolder("Assets/Materials", "Ch10");
            renderer.sharedMaterial = EnsureColorMaterial("Assets/Materials/Ch10/" + name.Replace(' ', '_') + ".mat", "Standard", color);
            return item;
        }

        private static void CreateCh10Lights(Camera camera)
        {
            GameObject lampObject = new GameObject("CH10 Lamp Light");
            Light lamp = lampObject.AddComponent<Light>();
            lamp.type = LightType.Spot;
            lamp.color = Hex("FFD2A0");
            lamp.intensity = 2.3f;
            lamp.range = 2.0f;
            lamp.spotAngle = 72f;
            lampObject.transform.position = new Vector3(-0.46f, 1.22f, -0.64f);
            lampObject.transform.rotation = Quaternion.LookRotation(new Vector3(0.0f, 0.82f, -0.55f) - lampObject.transform.position);
            GameObject windowLightObject = new GameObject("CH10 Window Light");
            Light windowLight = windowLightObject.AddComponent<Light>();
            windowLight.type = LightType.Directional;
            windowLight.color = Hex("5E7894");
            windowLight.intensity = 0.30f;
            windowLight.shadows = LightShadows.None;
            windowLightObject.transform.rotation = Quaternion.Euler(20f, 150f, 0f);
            GameObject screenLightObject = new GameObject("CH10 Phone Light");
            Light screenLight = screenLightObject.AddComponent<Light>();
            screenLight.type = LightType.Point;
            screenLight.color = Hex("B7C8E0");
            screenLight.intensity = 0.55f;
            screenLight.range = 0.9f;
            screenLight.shadows = LightShadows.None;
            screenLightObject.transform.position = new Vector3(0.0f, 1.15f, -0.48f);
        }


        public static void ReimportCh03Models()
        {
            ReimportCh03ModelAssets();
            CreateAllScenes();
        }

        public static void CaptureCh03()
        {
            EditorSceneManager.OpenScene(Ch03Scene);
            Camera camera = Camera.main;
            camera.transform.SetPositionAndRotation(new Vector3(0.0f, 8.0f, 0.0f), Quaternion.LookRotation(Vector3.down, Vector3.forward));
            RenderTexture renderTexture = RenderTexture.GetTemporary(1600, 1200, 24);
            camera.targetTexture = renderTexture;
            camera.Render();
            RenderTexture.active = renderTexture;
            Texture2D texture = new Texture2D(1600, 1200, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, 1600, 1200), 0, 0);
            texture.Apply();
            Directory.CreateDirectory("Build");
            File.WriteAllBytes("Build/ch03_overview.png", texture.EncodeToPNG());
            camera.targetTexture = null;
            RenderTexture.active = null;
            RenderTexture.ReleaseTemporary(renderTexture);
            UnityEngine.Object.DestroyImmediate(texture);
            Debug.Log("CH03_CAPTURE Build/ch03_editor.png");
        }

        public static void DiagnoseCh03()
        {
            EditorSceneManager.OpenScene(Ch03Scene);
            foreach (Transform transform in UnityEngine.Object.FindObjectsOfType<Transform>())
            {
                if (!transform.name.Contains("CH03_") && transform.name != "World Orientation" && transform.name != "XR Origin")
                    continue;
                string bounds = string.Empty;
                Bounds combined = new Bounds();
                bool hasBounds = false;
                foreach (Renderer renderer in transform.GetComponentsInChildren<Renderer>())
                {
                    if (renderer.name.StartsWith("COL_"))
                        continue;
                    if (!hasBounds)
                    {
                        combined = renderer.bounds;
                        hasBounds = true;
                    }
                    else
                    {
                        combined.Encapsulate(renderer.bounds);
                    }
                }
                if (hasBounds)
                    bounds = " bounds=" + combined;
                Debug.Log("CH03_DIAG " + transform.name + " pos=" + transform.position + " rot=" + transform.eulerAngles + bounds);
            }
        }

        private static void CreateCalibrationPanel(RigRefs rig)
        {
            PanelRefs panel = CreatePanel("View Calibration", new Vector3(0.0f, 1.65f, 1.2f), Quaternion.Euler(0.0f, 180.0f, 0.0f), new Vector2(960, 640), 0.8f, "141210", rig.camera);
            ViewCalibration calibration = panel.canvas.gameObject.AddComponent<ViewCalibration>();
            TMP_Text status = CreateText(panel.transform, "视角 0°\n俯仰 0°", new Vector2(0, 220), new Vector2(800, 130), 42, sans, "8E7CF0");
            Bind(calibration, "statusText", status);
            CreateButton(panel.transform, "←", new Vector2(-240, 80), new Vector2(360, 110), calibration.YawLeft, "8E7CF0");
            CreateButton(panel.transform, "→", new Vector2(240, 80), new Vector2(360, 110), calibration.YawRight, "8E7CF0");
            CreateButton(panel.transform, "↑", new Vector2(-240, -60), new Vector2(360, 110), calibration.PitchUp, "8E7CF0");
            CreateButton(panel.transform, "↓", new Vector2(240, -60), new Vector2(360, 110), calibration.PitchDown, "8E7CF0");
            CreateButton(panel.transform, "保存", new Vector2(-240, -220), new Vector2(360, 110), calibration.Save, "3FA97A");
            CreateButton(panel.transform, "重置", new Vector2(240, -220), new Vector2(360, 110), calibration.ResetView, "8B90A0");
        }

        private static void CreateCh04Lights()
        {
            GameObject lampObject = new GameObject("CH04 Desk Lamp Light");
            Light lamp = lampObject.AddComponent<Light>();
            lamp.type = LightType.Spot;
            lamp.color = new Color(1.0f, 0.78f, 0.54f);
            lamp.intensity = 2.8f;
            lamp.range = 3.0f;
            lamp.spotAngle = 78.0f;
            lamp.shadows = LightShadows.None;
            lampObject.transform.position = new Vector3(0.70f, 1.28f, -0.88f);
            Vector3 target = new Vector3(0.46f, 0.74f, -0.71f);
            lampObject.transform.rotation = Quaternion.LookRotation(target - lampObject.transform.position);

            foreach (float x in new[] { 0.32f, -0.32f })
            {
                GameObject screenObject = new GameObject("CH04 Screen Light");
                Light screen = screenObject.AddComponent<Light>();
                screen.type = LightType.Point;
                screen.color = new Color(0.52f, 0.70f, 1.0f);
                screen.intensity = 1.6f;
                screen.range = 2.0f;
                screen.shadows = LightShadows.None;
                screenObject.transform.position = new Vector3(x, 1.05f, -0.95f);
            }
        }

        private static GameObject PlaceCh04Model(string prefab, Vector3 position, Quaternion rotation, bool flipZ = true)
        {
            GameObject instance = ModelImportUtility.Spawn("Assets/models/ch04_office/" + prefab + ".fbx", prefab, null);
            Quaternion importedRotation = instance.transform.localRotation;
            // Section 6.12 of the CH.04 brief: Blender (x,y,z) -> Unity (x,z,-y),
            // player faces Blender +Y (Unity -Z).  Unity's FBX import of these
            // Blender-authored files also mirrors local X, so mirror the layout
            // (x -> -x, yaw -> -yaw) to preserve the authored left/right arrangement.
            // Shell/window/backdrop entries already carry the converted z, hence flipZ.
            Vector3 placed = new Vector3(-position.x, position.y, flipZ ? -position.z : position.z);
            Vector3 euler = rotation.eulerAngles;
            Quaternion mirroredRotation = Quaternion.Euler(euler.x, -euler.y, euler.z);
            instance.transform.SetPositionAndRotation(placed, mirroredRotation * importedRotation);
            return instance;
        }

        private static void BindNamedClips(UnityEngine.Object target, string property, string[] paths)
        {
            SerializedObject serialized = new SerializedObject(target);
            SerializedProperty array = serialized.FindProperty(property);
            array.arraySize = paths.Length;
            for (int index = 0; index < paths.Length; index++)
            {
                SerializedProperty item = array.GetArrayElementAtIndex(index);
                item.FindPropertyRelative("name").stringValue = Path.GetFileName(paths[index]);
                item.FindPropertyRelative("clip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(paths[index]);
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject PlaceModel(string prefab, Vector3 position, Quaternion rotation)
        {
            GameObject instance = ModelImportUtility.Spawn("Assets/models/ch03_office/" + prefab + ".fbx", prefab, null);
            // The FBX importer keeps the Blender Z-up -> Unity Y-up conversion as a
            // -90 deg X rotation on the prefab root (bakeAxisConversion = false).
            // SetPositionAndRotation would overwrite that conversion and lay every model
            // on its back, so compose the requested scene yaw with the imported rotation.
            Quaternion importedRotation = instance.transform.localRotation;
            // Unity's import of these Blender-authored FBX files also mirrors local X
            // relative to the Blender layout table in section 10.1 (the shell's window
            // opening ends up at -X).  Mirror the placement as well so the authored
            // left/right arrangement - window on the player's left, workstations and
            // pantry inside the +X half of the shell - is preserved in Unity.
            Vector3 mirroredPosition = new Vector3(-position.x, position.y, position.z);
            Vector3 euler = rotation.eulerAngles;
            Quaternion mirroredRotation = Quaternion.Euler(euler.x, -euler.y, euler.z);
            instance.transform.SetPositionAndRotation(mirroredPosition, mirroredRotation * importedRotation);
            return instance;
        }

        private static TMP_Text CreateMonitorPanel(GameObject monitor, string appName, string content, Vector2 pixels, float width, Camera camera, out TMP_Text contentText)
        {
            GameObject panel = CreateObjectCanvas(FindChild(monitor.transform, "Monitor_Screen"), appName, pixels, width, camera, "F2EFE8", true);
            CreateText(panel.transform, appName, new Vector2(-pixels.x * 0.42f, pixels.y * 0.46f), new Vector2(pixels.x * 0.22f, 60), 30, sans, "8E7CF0");
            contentText = CreateText(panel.transform, content, new Vector2(0, 40), new Vector2(pixels.x * 0.8f, 180), 36, sans, "1E2230");
            return CreateText(panel.transform, string.Empty, new Vector2(pixels.x * 0.35f, pixels.y * 0.46f), new Vector2(pixels.x * 0.22f, 60), 26, mono, "565C6E");
        }

        private static TMP_Text CreateClockPanel(GameObject clock, Camera camera)
        {
            GameObject panel = CreateObjectCanvas(FindChild(clock.transform, "Clock_Screen"), "Desktop Clock", new Vector2(280, 100), 0.14f, camera, "1C1E24", true);
            return CreateText(panel.transform, string.Empty, Vector2.zero, new Vector2(260, 80), 42, mono, "E7E1FC");
        }

        private static GameObject CreateObjectCanvas(Transform parent, string name, Vector2 pixels, float width, Camera camera, string background, bool onModelSurface = false, bool negativeSurfaceY = false, float surfaceOffset = 0.0045f)
        {
            GameObject panel = new GameObject(name, typeof(RectTransform));
            panel.transform.SetParent(parent, false);
            if (onModelSurface)
            {
                // Monitor_Screen and Clock_Screen are vertical quads in the model's local
                // X-Z plane with the visible face toward +Y.  A Unity World Space Canvas
                // with identity rotation lies in the X-Y plane (normal +Z), i.e. flat and
                // perpendicular to the screen.  Align it to the screen plane, keep its up
                // axis on model +Z, and move it 4.5 mm toward the player.
                panel.transform.localPosition = new Vector3(0.0f, negativeSurfaceY ? -surfaceOffset : surfaceOffset, 0.0f);
                panel.transform.localRotation = negativeSurfaceY
                    ? Quaternion.LookRotation(Vector3.up, Vector3.forward)
                    : Quaternion.LookRotation(Vector3.down, Vector3.forward);
            }
            else
            {
                panel.transform.localPosition = new Vector3(0.0f, 0.0f, -0.001f);
                panel.transform.localRotation = Quaternion.identity;
            }
            panel.transform.localScale = Vector3.one * (width / pixels.x);
            Canvas canvas = panel.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = camera;
            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.sizeDelta = pixels;
            Image image = panel.AddComponent<Image>();
            image.color = Hex(background);
            return panel;
        }

        private static Material CreateRowMaterial(int row)
        {
            EnsureFolder("Assets/Materials", "Ch03");
            string path = "Assets/Materials/Ch03/office_light_row_" + row + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                Material source = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Models/office_light.mat");
                material = new Material(source) { name = "office_light_row_" + row };
                AssetDatabase.CreateAsset(material, path);
            }
            return material;
        }

        private static void ReplaceMaterial(GameObject root, string sourceName, Material replacement)
        {
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>())
            {
                Material[] materials = renderer.sharedMaterials;
                for (int index = 0; index < materials.Length; index++)
                {
                    if (materials[index] != null && materials[index].name.StartsWith(sourceName))
                        materials[index] = replacement;
                }
                renderer.sharedMaterials = materials;
            }
        }

        private static AudioSource CreateStereoAudio(string name, string path, bool loop, float volume)
        {
            GameObject source = new GameObject(name);
            AudioSource audio = source.AddComponent<AudioSource>();
            audio.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            audio.loop = loop;
            audio.volume = volume;
            audio.spatialBlend = 0.0f;
            audio.playOnAwake = true;
            return audio;
        }

        private static void BindArray(UnityEngine.Object target, string property, UnityEngine.Object[] values)
        {
            SerializedObject serialized = new SerializedObject(target);
            SerializedProperty array = serialized.FindProperty(property);
            array.arraySize = values.Length;
            for (int index = 0; index < values.Length; index++)
                array.GetArrayElementAtIndex(index).objectReferenceValue = values[index];
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void OrientWorld(Scene scene, RigRefs rig, float baseYaw = 180.0f)
        {
            GameObject world = new GameObject("World Orientation");
            world.transform.position = rig.eyePosition;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (root == world || root.name == "XR Origin" || root.name == "App Controller" || root.name == "View Calibration")
                    continue;
                root.transform.SetParent(world.transform, true);
            }
            world.transform.rotation = Quaternion.Euler(0.0f, baseYaw, 0.0f);
        }

        private static void CreateApp()
        {
            GameObject app = new GameObject("App Controller");
            app.AddComponent<AppController>();
            app.AddComponent<PerformanceMonitor>();
            app.AddComponent<StartupCapture>();
            app.AddComponent<DeviceDebug>();
        }

        private static RigRefs CreateRig(Vector3 eyePosition, string backgroundHex)
        {
            GameObject originObject = new GameObject("XR Origin");
            PXR_Manager manager = originObject.AddComponent<PXR_Manager>();
            manager.openMRC = false;
            manager.lateLatching = false;
            manager.foveationLevel = FoveationLevel.Med;
            manager.foveatedRenderingMode = ByteDance.PICO.XR.FoveatedRenderingMode.FixedFoveatedRendering;
            XROrigin origin = originObject.AddComponent<XROrigin>();
            origin.RequestedTrackingOriginMode = XROrigin.TrackingOriginMode.Device;
            GameObject floor = new GameObject("Camera Floor");
            floor.transform.SetParent(originObject.transform, false);
            origin.CameraFloorOffsetObject = floor;
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetParent(floor.transform, false);
            cameraObject.transform.localPosition = eyePosition;
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Hex(backgroundHex);
            camera.nearClipPlane = 0.04f;
            camera.farClipPlane = 60.0f;
            camera.allowHDR = false;
            cameraObject.AddComponent<AudioListener>();
            Track(cameraObject, XRNode.Head);
            origin.Camera = camera;
            CreateController("Left Controller", floor.transform, XRNode.LeftHand);
            CreateController("Right Controller", floor.transform, XRNode.RightHand);
            return new RigRefs { origin = origin, camera = camera, eyePosition = eyePosition };
        }

        private static void CreateController(string name, Transform parent, XRNode node)
        {
            GameObject controller = new GameObject(name);
            controller.transform.SetParent(parent, false);
            Track(controller, node);
            LineRenderer line = controller.AddComponent<LineRenderer>();
            line.sharedMaterial = EnsureColorMaterial("Assets/Materials/Pointer.mat", "Unlit/Color", "D9A441");
            VRPointer pointer = controller.AddComponent<VRPointer>();
            SerializedObject serialized = new SerializedObject(pointer);
            serialized.FindProperty("node").enumValueIndex = node == XRNode.LeftHand ? 4 : 5;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Track(GameObject target, XRNode node)
        {
            TrackedPoseDriver driver = target.AddComponent<TrackedPoseDriver>();
            if (node == XRNode.Head)
                driver.SetPoseSource(TrackedPoseDriver.DeviceType.GenericXRDevice, TrackedPoseDriver.TrackedPose.Center);
            else
                driver.SetPoseSource(TrackedPoseDriver.DeviceType.GenericXRController, node == XRNode.LeftHand ? TrackedPoseDriver.TrackedPose.LeftPose : TrackedPoseDriver.TrackedPose.RightPose);
            driver.trackingType = TrackedPoseDriver.TrackingType.RotationAndPosition;
            driver.updateType = TrackedPoseDriver.UpdateType.BeforeRender;
        }

        private static void PlaceOnFloor(GameObject root, float floorY)
        {
            Bounds bounds = new Bounds();
            bool found = false;
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>())
            {
                if (renderer.name.StartsWith("COL_"))
                    continue;
                if (!found)
                {
                    bounds = renderer.bounds;
                    found = true;
                }
                else
                {
                    bounds.Encapsulate(renderer.bounds);
                }
            }
            if (found)
                root.transform.position += Vector3.up * (floorY - bounds.min.y);
        }

        private static void ApplyPillarTexture(GameObject pillar, int index)
        {
            string file = index == 0 ? "pillar_ch01.png" : index == 1 ? "pillar_ch02.png" : index == 2 ? "pillar_ch03.png" : index == 10 ? "cover_ch11.jpg" : "pillar_unreleased.png";
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Shell/" + file);
            foreach (Renderer renderer in pillar.GetComponentsInChildren<Renderer>())
            {
                if (renderer.name != "Spine" || renderer.sharedMaterial == null)
                    continue;
                renderer.sharedMaterial = new Material(renderer.sharedMaterial) { mainTexture = texture };
            }
        }

        private static void CreateTopCatalog(GameObject podium, ShellController shell, Camera camera)
        {
            Transform pivot = FindChild(podium.transform, "Pivot_TopUI");
            GameObject canvasObject = new GameObject("Top Catalog", typeof(RectTransform));
            canvasObject.transform.SetParent(pivot, false);
            canvasObject.transform.localPosition = Vector3.zero;
            canvasObject.transform.localRotation = Quaternion.Euler(55.0f, 0.0f, 0.0f);
            canvasObject.transform.localScale = Vector3.one * (1.32f / 1024.0f);
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = camera;
            RectTransform rect = canvasObject.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(1024, 1024);
            Image background = canvasObject.AddComponent<Image>();
            background.color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
            for (int index = 0; index < 12; index++)
            {
                float angle = index * 30.0f * Mathf.Deg2Rad;
                Vector2 position = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * 350.0f;
                string label = "CH." + (index + 1).ToString("00");
                if (index == 0)
                    CreateButton(canvasObject.transform, label, position, new Vector2(162, 102), shell.EnterCh01, "45C4D6");
                else if (index == 1)
                    CreateButton(canvasObject.transform, label, position, new Vector2(162, 102), shell.EnterCh02, "E08A4B");
                else if (index == 2)
                    CreateButton(canvasObject.transform, label, position, new Vector2(162, 102), shell.EnterCh03, "8E7CF0");
                else if (index == 3)
                    CreateButton(canvasObject.transform, label, position, new Vector2(162, 102), shell.EnterCh04, "5B7C99");
                else if (index == 6)
                    CreateButton(canvasObject.transform, label, position, new Vector2(162, 102), shell.EnterCh07, "7FA7C9");
                else if (index == 9)
                    CreateButton(canvasObject.transform, label, position, new Vector2(162, 102), shell.EnterCh10, "E0A35A");
                else if (index == 10)
                    CreateButton(canvasObject.transform, label, position, new Vector2(162, 102), shell.EnterCh11, "C8AD72");
                else
                    CreateText(canvasObject.transform, label, position, new Vector2(162, 102), 36, sans, "857C6E");
            }
        }

        private static PanelRefs CreatePanel(string name, Vector3 position, Quaternion rotation, Vector2 pixels, float width, string background, Camera camera)
        {
            GameObject panel = new GameObject(name, typeof(RectTransform));
            panel.transform.SetPositionAndRotation(position, Quaternion.Euler(0.0f, 180.0f, 0.0f) * rotation);
            Canvas canvas = panel.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = camera;
            CanvasScaler scaler = panel.AddComponent<CanvasScaler>();
            scaler.dynamicPixelsPerUnit = 1.0f;
            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.sizeDelta = pixels;
            panel.transform.localScale = Vector3.one * (width / pixels.x);
            Image image = panel.AddComponent<Image>();
            image.color = Hex(background);
            return new PanelRefs { canvas = canvas, rect = rect };
        }

        private static TextMeshProUGUI CreateText(Transform parent, string content, Vector2 position, Vector2 size, float fontSize, TMP_FontAsset font, string color)
        {
            GameObject item = new GameObject("Text", typeof(RectTransform));
            item.transform.SetParent(parent, false);
            RectTransform rect = item.GetComponent<RectTransform>();
            rect.sizeDelta = size;
            rect.localPosition = position;
            TextMeshProUGUI text = item.AddComponent<TextMeshProUGUI>();
            text.font = font;
            text.text = content;
            text.fontSize = fontSize;
            text.alignment = TextAlignmentOptions.Center;
            text.color = Hex(color);
            text.raycastTarget = false;
            return text;
        }

        private static GameObject CreateButton(Transform parent, string label, Vector2 position, Vector2 size, UnityAction action, string accent, float fontSize = 40.0f)
        {
            GameObject button = new GameObject(label, typeof(RectTransform));
            button.transform.SetParent(parent, false);
            RectTransform rect = button.GetComponent<RectTransform>();
            rect.sizeDelta = size;
            rect.localPosition = position;
            Image image = button.AddComponent<Image>();
            image.color = Hex("1C1916");
            BoxCollider collider = button.AddComponent<BoxCollider>();
            collider.size = new Vector3(size.x, size.y, 4.0f);
            VRPointerTarget target = button.AddComponent<VRPointerTarget>();
            target.ConfigureGraphic(image, Hex(accent));
            if (action != null)
                UnityEventTools.AddPersistentListener(target.onClick, action);
            CreateText(button.transform, label, Vector2.zero, size * 0.9f, fontSize, sans, accent);
            return button;
        }

        private static void ConfigureEnvironment(string fogHex, float density, string lightHex, float intensity)
        {
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = Hex(fogHex) * 0.7f;
            RenderSettings.fog = true;
            RenderSettings.fogColor = Hex(fogHex);
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = density;
            GameObject lightObject = new GameObject("Key Light");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = Hex(lightHex);
            light.intensity = intensity;
            light.shadows = LightShadows.None;
            lightObject.transform.rotation = Quaternion.Euler(32, -35, 0);
        }

        private static AudioSource FindAudio(string name)
        {
            GameObject item = GameObject.Find(name);
            return item != null ? item.GetComponent<AudioSource>() : null;
        }

        private static void AddAudio(string name, string path, bool loop, float volume, float spatial)
        {            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (clip == null)
            {
                Debug.LogWarning("SHIGUANG_AUDIO_MISSING " + path);
                return;
            }
            GameObject source = new GameObject(name);
            AudioSource audio = source.AddComponent<AudioSource>();
            audio.clip = clip;
            audio.loop = loop;
            audio.volume = volume;
            audio.spatialBlend = spatial;
            audio.playOnAwake = true;
        }

        private static Transform FindChild(Transform root, string name)
        {
            foreach (Transform child in root)
            {
                if (child.name == name)
                    return child;
                Transform result = FindChild(child, name);
                if (result != null)
                    return result;
            }
            return null;
        }

        private static void EnsureCollider(GameObject root)
        {
            if (root.GetComponentsInChildren<Collider>().Length > 0)
                return;
            Bounds bounds = new Bounds(root.transform.position, Vector3.one * 0.05f);
            bool found = false;
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>())
            {
                if (!found)
                {
                    bounds = renderer.bounds;
                    found = true;
                }
                else
                {
                    bounds.Encapsulate(renderer.bounds);
                }
            }
            BoxCollider collider = root.AddComponent<BoxCollider>();
            collider.center = root.transform.InverseTransformPoint(bounds.center);
            Vector3 scale = root.transform.lossyScale;
            collider.size = new Vector3(
                bounds.size.x / Mathf.Max(0.0001f, Mathf.Abs(scale.x)),
                bounds.size.y / Mathf.Max(0.0001f, Mathf.Abs(scale.y)),
                bounds.size.z / Mathf.Max(0.0001f, Mathf.Abs(scale.z)));
        }

        private static void AddObjectTarget(GameObject root, UnityAction action)
        {
            EnsureCollider(root);
            VRPointerTarget target = root.GetComponent<VRPointerTarget>();
            if (target == null)
                target = root.AddComponent<VRPointerTarget>();
            UnityEventTools.AddPersistentListener(target.onClick, action);
        }

        private static void AttachEchoAction(GameObject button, EchoFlowController flow, string id, int index, string method)
        {
            EchoActionInput input = button.AddComponent<EchoActionInput>();
            input.flow = flow;
            input.id = id;
            input.index = index;
            UnityAction action = method == "Card" ? input.Card
                : method == "Recipient" ? input.Recipient
                : method == "Trust" ? input.Trust
                : method == "Response" ? input.VerificationResponse
                : input.CloseCase;
            UnityEventTools.AddPersistentListener(button.GetComponent<VRPointerTarget>().onClick, action);
        }

        private static void SetFloat(UnityEngine.Object target, string property, float value)
        {
            SerializedObject serialized = new SerializedObject(target);
            serialized.FindProperty(property).floatValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static AudioSource CreateSpatialAudio(string name, Vector3 position, string clipPath)
        {
            GameObject source = new GameObject(name);
            source.transform.position = position;
            AudioSource audio = source.AddComponent<AudioSource>();
            if (!string.IsNullOrEmpty(clipPath))
                audio.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(clipPath);
            audio.playOnAwake = false;
            audio.spatialBlend = 1.0f;
            audio.rolloffMode = AudioRolloffMode.Logarithmic;
            audio.minDistance = 0.35f;
            audio.maxDistance = 8.0f;
            audio.dopplerLevel = 0.0f;
            return audio;
        }

        private static void Bind(UnityEngine.Object target, string property, UnityEngine.Object value)
        {
            SerializedObject serialized = new SerializedObject(target);
            serialized.FindProperty(property).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Bind(UnityEngine.Object target, string property, string assetPath)
        {
            Bind(target, property, AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(assetPath));
        }

        private static void EnsureFonts()
        {
            sans = EnsureFont("NotoSansSC-Regular");
            serif = EnsureFont("NotoSerifSC-SemiBold");
            mono = EnsureFont("JetBrainsMono-Regular");
        }

        private static TMP_FontAsset EnsureFont(string name)
        {
            EnsureFolder("Assets", "Fonts", "SDF");
            string path = "Assets/Fonts/SDF/" + name + ".asset";
            Font source = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/" + name + ".ttf");
            if (source == null)
                throw new FileNotFoundException("Font source is missing: " + name);
            TMP_FontAsset asset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (asset != null && asset.atlasTextures != null && asset.atlasTextures.Length > 0 && asset.atlasTextures[0] != null && asset.material != null)
                return asset;
            if (asset != null)
                AssetDatabase.DeleteAsset(path);
            asset = TMP_FontAsset.CreateFontAsset(source, 90, 9, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 4096, 4096, AtlasPopulationMode.Dynamic);
            asset.name = name;
            AssetDatabase.CreateAsset(asset, path);
            if (asset.atlasTextures != null && asset.atlasTextures.Length > 0 && asset.atlasTextures[0] != null)
            {
                asset.atlasTextures[0].name = name + " Atlas";
                AssetDatabase.AddObjectToAsset(asset.atlasTextures[0], asset);
            }
            if (asset.material != null)
            {
                asset.material.name = name + " Material";
                AssetDatabase.AddObjectToAsset(asset.material, asset);
            }
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            return asset;
        }

        private static Material EnsureColorMaterial(string path, string shader, string color)
        {
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                EnsureFolder("Assets", "Materials");
                material = new Material(Shader.Find(shader));
                AssetDatabase.CreateAsset(material, path);
            }
            material.color = Hex(color);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static void ConfigureLoader()
        {
            XRGeneralSettingsPerBuildTarget buildSettings = AssetDatabase.FindAssets("t:XRGeneralSettingsPerBuildTarget")
                .Select(guid => AssetDatabase.LoadAssetAtPath<XRGeneralSettingsPerBuildTarget>(AssetDatabase.GUIDToAssetPath(guid)))
                .FirstOrDefault();
            if (buildSettings == null)
            {
                buildSettings = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
                AssetDatabase.CreateAsset(buildSettings, "Assets/XR/XRGeneralSettingsPerBuildTarget.asset");
            }
            XRGeneralSettings general = buildSettings.SettingsForBuildTarget(BuildTargetGroup.Android);
            if (general == null)
            {
                general = ScriptableObject.CreateInstance<XRGeneralSettings>();
                AssetDatabase.AddObjectToAsset(general, buildSettings);
                buildSettings.SetSettingsForBuildTarget(BuildTargetGroup.Android, general);
                general.Manager = ScriptableObject.CreateInstance<XRManagerSettings>();
                AssetDatabase.AddObjectToAsset(general.Manager, buildSettings);
            }
            if (general.Manager != null)
            {
                while (general.Manager.activeLoaders.Count > 0)
                    XRPackageMetadataStore.RemoveLoader(general.Manager, general.Manager.activeLoaders[0].GetType().FullName, BuildTargetGroup.Android);
                XRPackageMetadataStore.AssignLoader(general.Manager, "ByteDance.PICO.XR.PXR_Loader", BuildTargetGroup.Android);
                EditorUtility.SetDirty(general.Manager);
                EditorUtility.SetDirty(general);
                EditorUtility.SetDirty(buildSettings);
            }
        }

        private static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out Color color);
            return color;
        }

        private static void EnsureFolder(string parent, string name, string child = null)
        {
            string path = parent + "/" + name;
            if (!AssetDatabase.IsValidFolder(path))
                AssetDatabase.CreateFolder(parent, name);
            if (child != null && !AssetDatabase.IsValidFolder(path + "/" + child))
                AssetDatabase.CreateFolder(path, child);
        }

        private static void ConfigureRadioSegments(RadioSignalController signal)
        {
            RadioContent content = JsonUtility.FromJson<RadioContent>(File.ReadAllText("Assets/Resources/Content/radio_segments.json"));
            SerializedObject serialized = new SerializedObject(signal);
            SerializedProperty segments = serialized.FindProperty("segments");
            segments.arraySize = content.segments.Length;
            for (int index = 0; index < content.segments.Length; index++)
            {
                RadioSegmentContent source = content.segments[index];
                SerializedProperty segment = segments.GetArrayElementAtIndex(index);
                segment.FindPropertyRelative("id").stringValue = source.id;
                segment.FindPropertyRelative("frequency").floatValue = source.frequency;
                segment.FindPropertyRelative("label").stringValue = source.label;
                SerializedProperty lines = segment.FindPropertyRelative("lines");
                lines.arraySize = source.lines.Length;
                for (int lineIndex = 0; lineIndex < source.lines.Length; lineIndex++)
                {
                    RadioLineContent sourceLine = source.lines[lineIndex];
                    SerializedProperty line = lines.GetArrayElementAtIndex(lineIndex);
                    line.FindPropertyRelative("clip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Ch02/" + sourceLine.clip);
                    line.FindPropertyRelative("speaker").stringValue = sourceLine.speaker;
                    line.FindPropertyRelative("text").stringValue = sourceLine.text;
                }
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        [Serializable]
        private sealed class RadioContent
        {
            public RadioSegmentContent[] segments;
        }

        [Serializable]
        private sealed class RadioSegmentContent
        {
            public string id;
            public float frequency;
            public string label;
            public RadioLineContent[] lines;
        }

        [Serializable]
        private sealed class RadioLineContent
        {
            public string clip;
            public string speaker;
            public string text;
        }

        private sealed class RigRefs
        {
            public XROrigin origin;
            public Camera camera;
            public Vector3 eyePosition;
        }

        private sealed class PanelRefs
        {
            public Canvas canvas;
            public RectTransform rect;
            public Transform transform => rect.transform;
        }
    }
}
