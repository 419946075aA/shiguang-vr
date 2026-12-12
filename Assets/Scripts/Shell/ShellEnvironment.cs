using System;
using System.Collections.Generic;
using Shiguang.Interaction;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Shiguang.Shell
{
    public sealed class ShellEnvironment : MonoBehaviour
    {
        private const string GeneratedFolder = "Assets/Art/Shell/Generated";
        private const string DomePath = GeneratedFolder + "/shell_dome.asset";
        private const string TrimPath = GeneratedFolder + "/shell_trim.asset";
        private const string ConePath = GeneratedFolder + "/shell_cone.asset";
        private const string GalaxyPath = GeneratedFolder + "/shell_galaxy.asset";
        private const string OrbitPath = GeneratedFolder + "/shell_orbit.asset";
        private const string FloorPath = GeneratedFolder + "/shell_floor.png";
        private const string GlowPath = "Assets/Art/Holo/radial_glow.png";
        private static readonly Vector3 HallCenter = new Vector3(0, 0, -0.8f);

        private readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();
        private readonly Dictionary<string, Material> glowMaterials = new Dictionary<string, Material>();
        private readonly List<Light> hallLights = new List<Light>();
        private TMP_FontAsset sans;
        private TMP_FontAsset serif;
        private TMP_FontAsset mono;
        private Camera playerCamera;
        private Texture2D glowTexture;
        private Material starMaterial;

        public void Build(ShellController shell, Camera camera, TMP_FontAsset sansFont, TMP_FontAsset serifFont, TMP_FontAsset monoFont)
        {
            playerCamera = camera;
            sans = sansFont;
            serif = serifFont;
            mono = monoFont;
            glowTexture = LoadTexture(GlowPath);
            BuildRotunda();
            BuildDome();
            BuildPodium();
            BuildDust();
            BuildMotes();
            BuildTitle(shell);
            CreateExhibit("CH.10", "旧手机", "六年的数据，和一句没回的话。", "约 20 分钟", "E0A35A", 1.35f, true, "Assets/Resources/Ch10/phone/home.png", shell.EnterCh10);
            CreateExhibit("CH.03", "周五 17:55", "三块屏幕，二十二分钟，一条必须在 18:00 前发出去的公告。", "15–20 分钟", "8E7CF0", 0.45f, true, "Assets/Art/Shell/cover_ch03.jpg", shell.EnterCh03);
            CreateExhibit("CH.11", "今夜字成精", "你审查的究竟是 AI，还是你判断“人”的标准？", "30–60 分钟", "C8AD72", -0.45f, false, "Assets/Art/Shell/cover_ch11.jpg", shell.EnterCh11);
            CreateExhibit("CH.07", "第十七号观测", "替师傅把没交出去的那一格天区拍完。", "约 25 分钟", "7FA7C9", -1.35f, false, null, shell.EnterCh07);
            BuildSidePanels(shell);
            BuildAtmosphere();
        }

        private void BuildRotunda()
        {
            Cylinder("Archive Stone Floor", new Vector3(0, -0.10f, -0.8f), 6.5f, 0.20f, "20262B", 0.15f, 0.28f);
            BuildFloorSurface();
            Circle(transform, new Vector3(0, 0.015f, -0.8f), 5.75f, 0.018f, "756648", 96);
            Circle(transform, new Vector3(0, 0.018f, -0.8f), 3.25f, 0.012f, "514D46", 80);
            Circle(transform, new Vector3(0, 0.020f, -0.8f), 1.05f, 0.015f, "9B8355", 64);
            for (int index = 0; index < 12; index++)
            {
                float angle = index * 30.0f * Mathf.Deg2Rad;
                Vector3 radial = new Vector3(Mathf.Sin(angle), 0, -Mathf.Cos(angle));
                GameObject arch = new GameObject("Archive Arcade " + index.ToString("00"));
                arch.transform.SetParent(transform, false);
                arch.transform.position = radial * 6.15f + new Vector3(0, 0, -0.8f);
                arch.transform.rotation = Quaternion.LookRotation(-radial, Vector3.up);
                Box(arch.transform, "Recess", new Vector3(0, 1.65f, -0.18f), new Vector3(2.22f, 3.30f, 0.18f), "151D25", 0.05f, 0.18f);
                Box(arch.transform, "Stone Column L", new Vector3(-1.15f, 1.25f, 0), new Vector3(0.22f, 2.50f, 0.28f), "4B4A46", 0.10f, 0.32f);
                Box(arch.transform, "Stone Column R", new Vector3(1.15f, 1.25f, 0), new Vector3(0.22f, 2.50f, 0.28f), "4B4A46", 0.10f, 0.32f);
                // Base and capital give the columns a silhouette instead of a bare slab.
                Box(arch.transform, "Column Base L", new Vector3(-1.15f, 0.08f, 0), new Vector3(0.32f, 0.16f, 0.38f), "3A3936", 0.10f, 0.30f);
                Box(arch.transform, "Column Base R", new Vector3(1.15f, 0.08f, 0), new Vector3(0.32f, 0.16f, 0.38f), "3A3936", 0.10f, 0.30f);
                Box(arch.transform, "Column Capital L", new Vector3(-1.15f, 2.44f, 0), new Vector3(0.32f, 0.12f, 0.38f), "5A564D", 0.10f, 0.34f);
                Box(arch.transform, "Column Capital R", new Vector3(1.15f, 2.44f, 0), new Vector3(0.32f, 0.12f, 0.38f), "5A564D", 0.10f, 0.34f);
                LineRenderer crown = Line(arch.transform, "Stone Arch", 0.17f, "5B574E", false);
                for (int point = 0; point <= 32; point++)
                {
                    float a = point / 32.0f * Mathf.PI;
                    crown.positionCount = point + 1;
                    crown.SetPosition(point, new Vector3(Mathf.Cos(a) * 1.15f, 2.48f + Mathf.Sin(a) * 1.15f, 0));
                }
                Box(arch.transform, "Warm Inlay", new Vector3(-0.98f, 1.42f, 0.17f), new Vector3(0.025f, 1.85f, 0.025f), "BFA06A", 0, 0, true);
                Box(arch.transform, "Warm Inlay", new Vector3(0.98f, 1.42f, 0.17f), new Vector3(0.025f, 1.85f, 0.025f), "BFA06A", 0, 0, true);
                // A dim warm wash inside each alcove so the arcade reads as depth, not a wall.
                Glow(arch.transform, "Alcove Wash", new Vector3(0, 1.55f, -0.06f), Quaternion.identity, new Vector3(2.05f, 2.95f, 1f), "C79A5B", 0.13f);
            }
            CreateLight("Archive Central Warmth", LightType.Point, new Vector3(0, 3.15f, -0.8f), "FFD7A0", 1.35f, 7.5f);
            CreateLight("Archive Left Fill", LightType.Point, new Vector3(-3.2f, 2.35f, -1.5f), "C4D6E8", 0.70f, 5.5f);
            CreateLight("Archive Right Fill", LightType.Point, new Vector3(3.2f, 2.35f, -1.5f), "F3C891", 0.65f, 5.5f);
        }

        private void BuildFloorSurface()
        {
            Texture2D floor = LoadTexture(FloorPath);
            if (floor == null) return;
            GameObject item = GameObject.CreatePrimitive(PrimitiveType.Plane);
            item.name = "Archive Floor Inlay";
            item.transform.SetParent(transform, false);
            item.transform.localPosition = new Vector3(0, 0.004f, -0.8f);
            item.transform.localScale = new Vector3(13.6f, 1f, 13.6f);
            UnityEngine.Object.DestroyImmediate(item.GetComponent<Collider>());
            Material material = new Material(Shader.Find("Standard"));
            material.mainTexture = floor;
            material.color = Color.white;
            material.SetFloat("_Metallic", 0.18f);
            material.SetFloat("_Glossiness", 0.55f);
            item.GetComponent<Renderer>().sharedMaterial = material;
            item.isStatic = true;
        }

        private void BuildDome()
        {
            Mesh dome = LoadMesh(DomePath);
            if (dome == null) return;
            GameObject shell = new GameObject("Archive Dome");
            shell.transform.SetParent(transform, false);
            shell.transform.localPosition = HallCenter;
            shell.AddComponent<MeshFilter>().sharedMesh = dome;
            MeshRenderer domeRenderer = shell.AddComponent<MeshRenderer>();
            Material domeMaterial = new Material(Shader.Find("Shiguang/HallDome"));
            domeMaterial.SetColor("_LowColor", Hex("2B241D"));
            domeMaterial.SetColor("_MidColor", Hex("141B23"));
            domeMaterial.SetColor("_HighColor", Hex("06090E"));
            domeMaterial.SetColor("_OculusColor", Hex("FFC98A"));
            domeMaterial.SetVector("_Center", new Vector4(HallCenter.x, 0f, HallCenter.z, 0f));
            domeMaterial.SetFloat("_LowY", 0.0f);
            domeMaterial.SetFloat("_MidY", 3.4f);
            domeMaterial.SetFloat("_HighY", 6.4f);
            domeMaterial.SetFloat("_OculusRadius", 3.4f);
            domeMaterial.SetColor("_StarColor", Hex("DCE8FF"));
            domeMaterial.SetColor("_NebulaColor", Hex("3A4470"));
            domeMaterial.SetFloat("_StarDensity", 0.975f);
            domeRenderer.sharedMaterial = domeMaterial;
            domeRenderer.shadowCastingMode = ShadowCastingMode.Off;
            domeRenderer.receiveShadows = false;
            shell.isStatic = true;

            Mesh trim = LoadMesh(TrimPath);
            if (trim == null) return;
            GameObject gilt = new GameObject("Archive Dome Trim");
            gilt.transform.SetParent(transform, false);
            gilt.transform.localPosition = HallCenter;
            gilt.AddComponent<MeshFilter>().sharedMesh = trim;
            MeshRenderer trimRenderer = gilt.AddComponent<MeshRenderer>();
            trimRenderer.sharedMaterial = Material("8F7A4E", 0, 0, true);
            trimRenderer.shadowCastingMode = ShadowCastingMode.Off;
            trimRenderer.receiveShadows = false;
            gilt.isStatic = true;
        }

        private void BuildPodium()
        {
            const float z = -0.72f;
            Cylinder("Catalog Plinth Base", new Vector3(0, 0.08f, z), 0.62f, 0.16f, "34383A", 0.18f, 0.32f);
            Cylinder("Catalog Plinth Stone", new Vector3(0, 0.43f, z), 0.46f, 0.62f, "242B30", 0.12f, 0.35f);
            Cylinder("Catalog Plinth Crown", new Vector3(0, 0.77f, z), 0.64f, 0.10f, "5B5448", 0.35f, 0.42f);
            Circle(transform, new Vector3(0, 0.83f, z), 0.57f, 0.014f, "C8AD72", 72);
            // The plinth sits in a pool of light and the core carries a soft halo behind it.
            GlowFloor(transform, "Plinth Light Pool", new Vector3(0, 0.022f, z), 3.6f, 3.6f, "E8B06A", 0.26f);
            // The hologram rises out of the plinth: a cone of light, then the galaxy.
            // Everything here stays under the exhibit boards: the plinth sits 0.72 m from
            // the eye, so anything wider than about half a metre crosses the panels.
            Projection("Galaxy Projection", new Vector3(0, 0.84f, z), 0.24f, 0.50f, "FFD9A0", 0.30f);
            GameObject root = new GameObject("Memory Galaxy");
            root.transform.SetParent(transform, false);
            root.transform.position = new Vector3(0, 1.06f, z);
            GameObject pivot = new GameObject("Galaxy Tilt");
            pivot.transform.SetParent(root.transform, false);
            // Tilted towards the player so the spiral reads instead of going edge-on.
            pivot.transform.localRotation = Quaternion.Euler(24f, 0f, 0f);
            GameObject spin = new GameObject("Galaxy Spin");
            spin.transform.SetParent(pivot.transform, false);
            spin.transform.localScale = Vector3.one * 0.68f;
            BuildGalaxyStars(spin.transform);
            float[] radii = { 0.34f, 0.40f, 0.46f };
            for (int index = 0; index < radii.Length; index++)
            {
                GameObject ring = new GameObject("Memory Orbit " + index);
                ring.transform.SetParent(root.transform, false);
                ring.transform.localRotation = Quaternion.Euler(4 + index * 4, index * 40, index * 3);
                Circle(ring.transform, Vector3.zero, radii[index], 0.005f, index == 1 ? "8FA7BD" : "BFA56F", 72);
                Sphere(ring.transform, "Orbit Memory", new Vector3(radii[index], 0, 0), 0.018f + index * 0.005f, index == 1 ? "A9C4DB" : "E0C483", true);
                Glow(ring.transform, "Orbit Halo", new Vector3(radii[index], 0, 0), Quaternion.identity, new Vector3(0.13f, 0.13f, 1f), index == 1 ? "A9C4DB" : "FFC98A", 0.55f);
            }
            GameObject core = Sphere(root.transform, "Memory Core", Vector3.zero, 0.045f, "FFF0D0", true);
            Glow(transform, "Memory Core Halo", new Vector3(0, 1.06f, z - 0.05f), Quaternion.identity, new Vector3(0.62f, 0.62f, 1f), "FFC98A", 0.55f);
            Glow(transform, "Galaxy Glow", new Vector3(0, 1.06f, z - 0.09f), Quaternion.identity, new Vector3(1.35f, 1.35f, 1f), "8FA7BD", 0.26f);
            ShellAmbientMotion motion = root.AddComponent<ShellAmbientMotion>();
            motion.spin = spin.transform;
            motion.core = core.transform;
            motion.coreSize = 0.09f;
        }

        private void BuildGalaxyStars(Transform parent)
        {
            Mesh arms = LoadMesh(GalaxyPath);
            Material star = StarMaterial();
            if (arms != null)
            {
                ParticleSystem system = StarSystem(parent, "Galaxy Arms", star, 2200, new Vector2(0.008f, 0.018f));
                ParticleSystem.ShapeModule shape = system.shape;
                shape.shapeType = ParticleSystemShapeType.Mesh;
                shape.mesh = arms;
                ParticleSystem.MainModule armMain = system.main;
                armMain.startColor = new ParticleSystem.MinMaxGradient(Hex("FFE9C4"), Hex("9FC4F0"));
            }
            ParticleSystem bulge = StarSystem(parent, "Galaxy Core", star, 220, new Vector2(0.016f, 0.032f));
            ParticleSystem.ShapeModule bulgeShape = bulge.shape;
            bulgeShape.shapeType = ParticleSystemShapeType.Sphere;
            bulgeShape.radius = 0.055f;
            ParticleSystem.MainModule bulgeMain = bulge.main;
            bulgeMain.startColor = new ParticleSystem.MinMaxGradient(Hex("FFF3D6"), Hex("FFC98A"));
            ParticleSystem halo = StarSystem(parent, "Galaxy Halo", star, 200, new Vector2(0.007f, 0.013f));
            ParticleSystem.ShapeModule haloShape = halo.shape;
            haloShape.shapeType = ParticleSystemShapeType.Sphere;
            haloShape.radius = 0.47f;
            ParticleSystem.MainModule haloMain = halo.main;
            haloMain.startColor = new ParticleSystem.MinMaxGradient(Hex("BFD6F2"), Hex("7FA7C9"));
        }

        private void BuildMotes()
        {
            Mesh orbit = LoadMesh(OrbitPath);
            if (orbit == null) return;
            GameObject item = new GameObject("Archive Motes");
            item.transform.SetParent(transform, false);
            item.transform.localPosition = new Vector3(0, 3.15f, -0.8f);
            ParticleSystem system = StarSystem(item.transform, "Motes", StarMaterial(), 110, new Vector2(0.020f, 0.050f));
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Mesh;
            shape.mesh = orbit;
            ParticleSystem.MainModule moteMain = system.main;
            moteMain.startColor = new ParticleSystem.MinMaxGradient(Hex("FFD9A0"), Hex("9FC4F0"));
            ShellAmbientMotion motion = item.AddComponent<ShellAmbientMotion>();
            motion.drift = item.transform;
            motion.driftSpeed = 2.5f;
        }

        private ParticleSystem StarSystem(Transform parent, string name, Material material, int count, Vector2 size)
        {
            GameObject item = new GameObject(name);
            item.transform.SetParent(parent, false);
            ParticleSystem system = item.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = system.main;
            // One burst at load, then the stars hold their place and ride the parent.
            main.loop = false;
            main.startLifetime = 100000f;
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(size.x, size.y);
            main.maxParticles = count;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0.0f, (short)count) });
            ParticleSystemRenderer renderer = item.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            system.Play();
            return system;
        }

        private Material StarMaterial()
        {
            if (starMaterial == null)
            {
                starMaterial = new Material(Shader.Find("Shiguang/ParticleGlow"));
                starMaterial.mainTexture = glowTexture;
                starMaterial.SetColor("_Color", Color.white);
            }
            return starMaterial;
        }

        private void BuildTitle(ShellController shell)
        {
            PanelRefs panel = Panel("Archive Heading", new Vector3(0, 2.62f, -2.72f), new Vector2(1500, 280), 2.15f, "11171D");
            Text(panel, "HALL · 目录厅", new Vector2(0, 82), new Vector2(1350, 52), 30, sans, "C8AD72").alignment = TextAlignmentOptions.Center;
            Text(panel, "今晚想听哪个故事？", new Vector2(0, 8), new Vector2(1350, 86), 58, serif, "F3EDE1").alignment = TextAlignmentOptions.Center;
            TMP_Text summary = Text(panel, "选择章节继续游玩", new Vector2(0, -83), new Vector2(1380, 52), 24, sans, "A9A69E");
            summary.alignment = TextAlignmentOptions.Center;
            shell.ConfigureTexts(summary, null, null);
        }

        private void CreateExhibit(string id, string title, string blurb, string duration, string accent, float x, bool featured, string cover, UnityAction enter)
        {
            float z = featured ? -2.55f : -2.70f;
            float width = featured ? 0.90f : 0.85f;
            PanelRefs panel = Panel("Exhibit " + id, new Vector3(x, featured ? 1.48f : 1.42f, z), new Vector2(1024, 1400), width, "11171D");
            Vector3 center = panel.transform.position;
            GameObject frame = Box(transform, "Exhibit Frame " + id, center + panel.transform.forward * 0.035f, new Vector3(width + 0.06f, width * 1400 / 1024 + 0.06f, 0.06f), "3A3732", 0.28f, 0.38f);
            frame.transform.localRotation = panel.transform.rotation;
            GameObject trim = Box(transform, "Exhibit Trim " + id, center + Vector3.up * (width * 1400 / 2048), new Vector3(width + 0.065f, 0.025f, 0.065f), accent, 0, 0, true);
            trim.transform.localRotation = panel.transform.rotation;
            Box(transform, "Exhibit Foot " + id, new Vector3(x, 0.32f, z + 0.04f), new Vector3(0.78f, 0.64f, 0.52f), "303438", 0.18f, 0.36f);
            Box(transform, "Exhibit Foot Trim " + id, new Vector3(x, 0.60f, z + 0.305f), new Vector3(0.70f, 0.022f, 0.012f), accent, 0, 0, true);
            // Halo behind the board, a spotlight from the dome and a spill of accent light
            // on the floor: the exhibit reads as lit instead of floating in the dark.
            Glow(transform, "Exhibit Halo " + id, center + panel.transform.forward * 0.085f, panel.transform.rotation, new Vector3(width * 1.95f, width * 2.35f, 1f), accent, 0.30f);
            Beam("Exhibit Beam " + id, new Vector3(x, 6.15f, z), 3.95f, 1.0f, accent, 0.17f);
            GlowFloor(transform, "Exhibit Spill " + id, new Vector3(x, 0.021f, z + 0.92f), 1.75f, 1.45f, accent, 0.22f);
            Image background = panel.canvas.GetComponent<Image>();
            Texture2D texture = string.IsNullOrEmpty(cover) ? null : LoadTexture(cover);
            if (texture != null)
            {
                // The cover owns a fixed 900x610 slot. An AspectRatioFitter would fit the
                // texture to the whole 1024x1400 panel instead and slide it over the title
                // and blurb, so the fitted size is computed here and the slot stays dark.
                GameObject slot = new GameObject("Cover Slot", typeof(RectTransform));
                slot.transform.SetParent(panel.transform, false);
                RectTransform slotRect = slot.GetComponent<RectTransform>();
                slotRect.sizeDelta = new Vector2(900, 610);
                slotRect.localPosition = new Vector2(0, 292);
                Image plate = slot.AddComponent<Image>();
                plate.color = Hex("0B1015");
                plate.raycastTarget = false;
                float fit = Mathf.Min(900f / texture.width, 610f / texture.height);
                Raw(slot.transform, "Cover", Vector2.zero, new Vector2(texture.width * fit, texture.height * fit), texture);
            }
            else
            {
                Text(panel, id, new Vector2(0, 290), new Vector2(900, 220), 126, serif, accent).alignment = TextAlignmentOptions.Center;
            }
            Text(panel, id, new Vector2(15, -90), new Vector2(820, 52), 28, mono, accent);
            Text(panel, title, new Vector2(15, -175), new Vector2(830, 110), featured ? 62 : 54, serif, "F3EDE1");
            Text(panel, blurb, new Vector2(15, -310), new Vector2(830, 150), 28, sans, "B8B5AD");
            Text(panel, duration, new Vector2(15, -430), new Vector2(820, 52), 25, sans, "8F969D");
            GameObject call = new GameObject("Enter Plate", typeof(RectTransform));
            call.transform.SetParent(panel.transform, false);
            RectTransform callRect = call.GetComponent<RectTransform>();
            callRect.sizeDelta = new Vector2(830, 105);
            callRect.localPosition = new Vector2(0, -565);
            Image callImage = call.AddComponent<Image>();
            Color accentColor = Hex(accent);
            callImage.color = new Color(accentColor.r, accentColor.g, accentColor.b, 0.16f);
            callImage.raycastTarget = false;
            Text(panel, "进入故事", new Vector2(0, -565), new Vector2(830, 105), 34, sans, accent).alignment = TextAlignmentOptions.Center;
            BoxCollider collider = panel.canvas.gameObject.AddComponent<BoxCollider>();
            collider.size = new Vector3(1024, 1400, 32);
            VRPointerTarget target = panel.canvas.gameObject.AddComponent<VRPointerTarget>();
            target.ConfigureGraphic(background, Hex(accent));
#if UNITY_EDITOR
            UnityEditor.Events.UnityEventTools.AddPersistentListener(target.onClick, enter);
#endif
        }

        private void BuildSidePanels(ShellController shell)
        {
            // Both boards sit beside the exhibit row rather than far out to the side, so
            // progress and replay stay readable with a small head turn.
            PanelRefs replay = Panel("Archive Replay", new Vector3(-2.55f, 1.50f, -2.30f), new Vector2(480, 900), 0.80f, "11171D");
            Text(replay, "REPLAY · 重玩故事", new Vector2(0, 370), new Vector2(430, 62), 27, sans, "C8AD72");
            TMP_Text replayHint = Text(replay, "通关后，可在这里重玩故事。", new Vector2(0, -375), new Vector2(420, 90), 21, sans, "A9A69E");
            PanelRefs progress = Panel("Archive Progress", new Vector3(2.55f, 1.50f, -2.30f), new Vector2(720, 540), 0.95f, "11171D");
            Text(progress, "PROGRESS · 我的进度", new Vector2(0, 185), new Vector2(650, 62), 27, sans, "C8AD72");
            TMP_Text progressText = Text(progress, "正在读取进度", new Vector2(0, -25), new Vector2(580, 260), 31, sans, "F3EDE1");
            shell.ConfigureTexts(null, progressText, replayHint);
        }

        private void BuildDust()
        {
            GameObject dust = new GameObject("Archive Dust");
            dust.transform.SetParent(transform, false);
            dust.transform.position = new Vector3(0, 1.55f, -1.0f);
            ParticleSystem particles = dust.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = particles.main;
            main.startLifetime = 13.0f;
            main.startSpeed = 0.035f;
            main.startSize = 0.016f;
            main.startColor = new Color(0.92f, 0.79f, 0.56f, 0.42f);
            main.maxParticles = 130;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = 9.0f;
            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(7.5f, 3.0f, 5.0f);
            ParticleSystem.ColorOverLifetimeModule color = particles.colorOverLifetime;
            color.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, 0.18f), new GradientAlphaKey(0.8f, 0.82f), new GradientAlphaKey(0, 1) });
            color.color = gradient;
            ParticleSystemRenderer renderer = particles.GetComponent<ParticleSystemRenderer>();
            Material material = new Material(Shader.Find("Sprites/Default"));
            material.mainTexture = glowTexture;
            renderer.sharedMaterial = material;
            particles.Play();

            // Motes that rise out of the memory core and fade before they reach the eye line.
            GameObject embers = new GameObject("Memory Motes");
            embers.transform.SetParent(transform, false);
            embers.transform.position = new Vector3(0, 1.18f, -0.72f);
            ParticleSystem rising = embers.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule risingMain = rising.main;
            risingMain.startLifetime = 5.5f;
            risingMain.startSpeed = 0.09f;
            risingMain.startSize = 0.013f;
            risingMain.startColor = new Color(1.0f, 0.83f, 0.55f, 0.75f);
            risingMain.maxParticles = 48;
            risingMain.simulationSpace = ParticleSystemSimulationSpace.Local;
            ParticleSystem.EmissionModule risingEmission = rising.emission;
            risingEmission.rateOverTime = 7.0f;
            ParticleSystem.ShapeModule risingShape = rising.shape;
            risingShape.shapeType = ParticleSystemShapeType.Sphere;
            risingShape.radius = 0.42f;
            ParticleSystem.VelocityOverLifetimeModule velocity = rising.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.Local;
            // x, y and z must share one curve mode or Unity rejects the module every frame.
            velocity.y = new ParticleSystem.MinMaxCurve(0.10f);
            ParticleSystem.ColorOverLifetimeModule risingColor = rising.colorOverLifetime;
            risingColor.enabled = true;
            Gradient fading = new Gradient();
            fading.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, 0.25f), new GradientAlphaKey(0.6f, 0.7f), new GradientAlphaKey(0, 1) });
            risingColor.color = fading;
            rising.GetComponent<ParticleSystemRenderer>().sharedMaterial = material;
            rising.Play();
        }

        private void BuildAtmosphere()
        {
            if (hallLights.Count == 0) return;
            GameObject atmosphere = new GameObject("Archive Atmosphere");
            atmosphere.transform.SetParent(transform, false);
            ShellAmbientMotion motion = atmosphere.AddComponent<ShellAmbientMotion>();
            motion.breathing = hallLights.ToArray();
            motion.breathingBase = new float[hallLights.Count];
            for (int index = 0; index < hallLights.Count; index++)
                motion.breathingBase[index] = hallLights[index].intensity;
        }

        private GameObject Glow(Transform parent, string name, Vector3 position, Quaternion rotation, Vector3 scale, string color, float alpha, bool flat = false)
        {
            GameObject item = GameObject.CreatePrimitive(flat ? PrimitiveType.Plane : PrimitiveType.Quad);
            item.name = name;
            item.transform.SetParent(parent, false);
            item.transform.localPosition = position;
            item.transform.localRotation = rotation;
            item.transform.localScale = scale;
            UnityEngine.Object.DestroyImmediate(item.GetComponent<Collider>());
            // Sharing one material per colour lets static batching fold the twelve
            // alcove washes into a single draw call.
            string key = color + "/" + alpha;
            if (!glowMaterials.TryGetValue(key, out Material material))
            {
                material = new Material(Shader.Find("Shiguang/GlowAdditive"));
                material.mainTexture = glowTexture;
                Color tint = Hex(color);
                material.SetColor("_Color", new Color(tint.r, tint.g, tint.b, alpha));
                glowMaterials[key] = material;
            }
            Renderer renderer = item.GetComponent<Renderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            item.isStatic = true;
            return item;
        }

        private GameObject GlowFloor(Transform parent, string name, Vector3 position, float sizeX, float sizeZ, string color, float alpha)
        {
            // The plane primitive is ten units wide, so the requested size is scaled down.
            GameObject item = Glow(parent, name, position, Quaternion.identity, new Vector3(sizeX * 0.1f, 1f, sizeZ * 0.1f), color, alpha);
            return item;
        }

        private GameObject Projection(string name, Vector3 foot, float height, float width, string color, float alpha)
        {
            GameObject item = Beam(name, foot, height, width, color, alpha);
            if (item != null) item.transform.localRotation = Quaternion.Euler(180f, 0f, 0f);
            return item;
        }

        private GameObject Beam(string name, Vector3 apex, float length, float width, string color, float alpha)
        {
            Mesh cone = LoadMesh(ConePath);
            if (cone == null) return null;
            GameObject item = new GameObject(name);
            item.transform.SetParent(transform, false);
            item.transform.localPosition = apex;
            item.transform.localScale = new Vector3(width, length, width);
            item.AddComponent<MeshFilter>().sharedMesh = cone;
            Material material = new Material(Shader.Find("Shiguang/LightShaft"));
            Color tint = Hex(color);
            material.SetColor("_Color", new Color(tint.r, tint.g, tint.b, alpha));
            material.SetFloat("_EdgePower", 2.2f);
            MeshRenderer renderer = item.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return item;
        }

        private PanelRefs Panel(string name, Vector3 position, Vector2 pixels, float width, string background)
        {
            GameObject item = new GameObject(name, typeof(RectTransform));
            item.transform.SetParent(transform, false);
            item.transform.position = position;
            Vector3 toPlayer = playerCamera.transform.position - position;
            toPlayer.y = 0;
            item.transform.rotation = Quaternion.LookRotation(-toPlayer.normalized, Vector3.up);
            Canvas canvas = item.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = playerCamera;
            CanvasScaler scaler = item.AddComponent<CanvasScaler>();
            scaler.dynamicPixelsPerUnit = 1.0f;
            RectTransform rect = item.GetComponent<RectTransform>();
            rect.sizeDelta = pixels;
            item.transform.localScale = Vector3.one * (width / pixels.x);
            Image image = item.AddComponent<Image>();
            image.color = Hex(background);
            image.raycastTarget = false;
            return new PanelRefs { canvas = canvas, rect = rect };
        }

        private TMP_Text Text(PanelRefs panel, string value, Vector2 position, Vector2 size, float fontSize, TMP_FontAsset font, string color)
        {
            GameObject item = new GameObject("Text", typeof(RectTransform));
            item.transform.SetParent(panel.transform, false);
            RectTransform rect = item.GetComponent<RectTransform>();
            rect.sizeDelta = size;
            rect.localPosition = position;
            TextMeshProUGUI text = item.AddComponent<TextMeshProUGUI>();
            text.font = font;
            text.text = value;
            text.fontSize = fontSize;
            text.color = Hex(color);
            text.raycastTarget = false;
            text.enableWordWrapping = true;
            return text;
        }

        private RawImage Raw(Transform parent, string name, Vector2 position, Vector2 size, Texture2D texture)
        {
            GameObject item = new GameObject(name, typeof(RectTransform));
            item.transform.SetParent(parent, false);
            RectTransform rect = item.GetComponent<RectTransform>();
            rect.sizeDelta = size;
            rect.localPosition = position;
            RawImage image = item.AddComponent<RawImage>();
            image.texture = texture;
            image.raycastTarget = false;
            return image;
        }

        private GameObject Box(Transform parent, string name, Vector3 position, Vector3 scale, string color, float metallic, float smoothness, bool unlit = false)
        {
            GameObject item = GameObject.CreatePrimitive(PrimitiveType.Cube);
            item.name = name;
            item.transform.SetParent(parent, false);
            item.transform.localPosition = position;
            item.transform.localScale = scale;
            UnityEngine.Object.DestroyImmediate(item.GetComponent<Collider>());
            item.GetComponent<Renderer>().sharedMaterial = Material(color, metallic, smoothness, unlit);
            item.isStatic = true;
            return item;
        }

        private GameObject Sphere(Transform parent, string name, Vector3 position, float radius, string color, bool unlit)
        {
            GameObject item = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            item.name = name;
            item.transform.SetParent(parent, false);
            item.transform.localPosition = position;
            item.transform.localScale = Vector3.one * (radius * 2);
            UnityEngine.Object.DestroyImmediate(item.GetComponent<Collider>());
            item.GetComponent<Renderer>().sharedMaterial = Material(color, 0.15f, 0.55f, unlit);
            return item;
        }

        private void Cylinder(string name, Vector3 position, float radius, float height, string color, float metallic, float smoothness)
        {
            GameObject item = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            item.name = name;
            item.transform.SetParent(transform, false);
            item.transform.localPosition = position;
            item.transform.localScale = new Vector3(radius * 2, height * 0.5f, radius * 2);
            UnityEngine.Object.DestroyImmediate(item.GetComponent<Collider>());
            item.GetComponent<Renderer>().sharedMaterial = Material(color, metallic, smoothness, false);
            item.isStatic = true;
        }

        private void Circle(Transform parent, Vector3 center, float radius, float width, string color, int segments)
        {
            LineRenderer line = Line(parent, "Archive Ring", width, color, true);
            line.positionCount = segments;
            for (int index = 0; index < segments; index++)
            {
                float angle = index / (float)segments * Mathf.PI * 2;
                line.SetPosition(index, center + new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius));
            }
        }

        private LineRenderer Line(Transform parent, string name, float width, string color, bool loop)
        {
            GameObject item = new GameObject(name);
            item.transform.SetParent(parent, false);
            LineRenderer line = item.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = loop;
            line.widthMultiplier = width;
            line.numCapVertices = 2;
            line.sharedMaterial = Material(color, 0, 0, true);
            return line;
        }

        private void CreateLight(string name, LightType type, Vector3 position, string color, float intensity, float range)
        {
            GameObject item = new GameObject(name);
            item.transform.SetParent(transform, false);
            item.transform.localPosition = position;
            Light light = item.AddComponent<Light>();
            light.type = type;
            light.color = Hex(color);
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
            hallLights.Add(light);
        }

        private Material Material(string color, float metallic, float smoothness, bool unlit)
        {
            string key = color + "/" + metallic + "/" + smoothness + "/" + unlit;
            if (materials.TryGetValue(key, out Material cached)) return cached;
            Material material = new Material(Shader.Find(unlit ? "Unlit/Color" : "Standard"));
            material.color = Hex(color);
            if (!unlit)
            {
                material.SetFloat("_Metallic", metallic);
                material.SetFloat("_Glossiness", smoothness);
            }
            materials[key] = material;
            return material;
        }

        private static Texture2D LoadTexture(string path)
        {
#if UNITY_EDITOR
            return UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(path);
#else
            return null;
#endif
        }

        private static Mesh LoadMesh(string path)
        {
#if UNITY_EDITOR
            return UnityEditor.AssetDatabase.LoadAssetAtPath<Mesh>(path);
#else
            return null;
#endif
        }

        private static Color Hex(string value)
        {
            ColorUtility.TryParseHtmlString("#" + value, out Color color);
            return color;
        }

        private sealed class PanelRefs
        {
            public Canvas canvas;
            public RectTransform rect;
            public Transform transform => rect;
        }
    }
}
