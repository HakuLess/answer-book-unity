using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace AnswerBook.Editor
{
    public static class AnswerBookSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/Game.unity";
        private const string MatDir = "Assets/Generated/Materials";
        private const float PageW = 0.375f;
        private const float PageH = 0.50f;
        private const float HalfW = PageW * 0.5f;
        private const float BookY = 0.03f;
        private const float ClosedX = -HalfW;
        private const float HintY = -0.415f;

        private static readonly Dictionary<string, Material> Mats = new Dictionary<string, Material>();

        public static void BuildScene()
        {
            AssetDatabase.Refresh();
            PrepareMaterialDir();
            Mats.Clear();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Packages/com.bytedance.pico.xr/BuildingBlocks/Prefabs/Spatial Camera For Volume Space.prefab");
            if (camPrefab != null)
            {
                var cam = (GameObject)PrefabUtility.InstantiatePrefab(camPrefab);
                cam.name = "SpatialCamera";
                cam.transform.position = Vector3.zero;
                foreach (var mb in cam.GetComponents<MonoBehaviour>())
                {
                    if (mb == null || mb.GetType().Name != "SpatialCamera") continue;
                    var so = new SerializedObject(mb);
                    var dims = so.FindProperty("Dimensions");
                    if (dims != null)
                    {
                        dims.vector3Value = new Vector3(1.6f, 1.6f, 1.6f);
                        so.ApplyModifiedPropertiesWithoutUndo();
                        Debug.Log("AB_SCENE spatial dimensions=1.6");
                    }
                    else Debug.LogWarning("AB_SCENE spatial Dimensions property missing");
                }
            }
            else Debug.LogError("AB_SCENE spatial camera prefab missing");

            var world = new GameObject("AnswerBookWorld");
            world.transform.position = Vector3.zero;
            world.transform.localScale = Vector3.one * 1.2f;
            world.transform.localPosition = new Vector3(-0.225f, 0f, 0f);
            var game = world.AddComponent<AnswerBook.AnswerBookGame>();

            // Book root
            var bookRoot = new GameObject("BookRoot");
            bookRoot.transform.SetParent(world.transform, false);
            bookRoot.transform.localPosition = new Vector3(ClosedX, BookY, 0f);

            // Materials
            var coverMat = Mat("Cover", "Universal Render Pipeline/Unlit", "Assets/Resources/AnswerBook/cover.jpg", Color.white, 0f, 0f, Color.black, false, false);
            var pageLeftMat = Mat("PageLeft", "Universal Render Pipeline/Lit", "Assets/Resources/AnswerBook/page_left.jpg", Color.white, 0.0f, 0.25f, new Color(0.02f, 0.015f, 0.035f), false, false);
            var pageMat = Mat("PageAnswer", "Universal Render Pipeline/Lit", "Assets/Resources/AnswerBook/pages/page_00.jpg", Color.white, 0.0f, 0.25f, new Color(0.02f, 0.015f, 0.035f), false, false);
            var flipMat = Mat("FlipPage", "Universal Render Pipeline/Lit", "Assets/Resources/AnswerBook/page_left.jpg", Color.white, 0.0f, 0.25f, new Color(0.02f, 0.015f, 0.035f), false, false);
            var leatherMat = SolidMat("Leather", new Color(0.16f, 0.08f, 0.27f), 0.15f, 0.55f, new Color(0.015f, 0.008f, 0.03f));
            var leatherDark = SolidMat("LeatherDark", new Color(0.08f, 0.04f, 0.16f), 0.12f, 0.5f, new Color(0.005f, 0.003f, 0.012f));
            var pageEdgeMat = SolidMat("PageEdge", new Color(0.55f, 0.52f, 0.68f), 0.0f, 0.25f, new Color(0.025f, 0.02f, 0.04f));
            var goldMat = SolidMat("GoldMetal", new Color(1f, 0.76f, 0.36f), 0.85f, 0.78f, new Color(0.22f, 0.11f, 0.02f));
            var cyanMat = SolidMat("CyanGlow", new Color(0.28f, 0.92f, 1f), 0.25f, 0.6f, new Color(0.03f, 0.16f, 0.22f));
            var roseMat = SolidMat("RoseGlow", new Color(1f, 0.36f, 0.66f), 0.2f, 0.6f, new Color(0.18f, 0.03f, 0.09f));
            var purpleMat = SolidMat("PurpleGlow", new Color(0.58f, 0.36f, 1f), 0.25f, 0.6f, new Color(0.08f, 0.04f, 0.18f));

            // Cover pivot at spine
            var coverPivot = new GameObject("CoverPivot");
            coverPivot.transform.SetParent(bookRoot.transform, false);
            coverPivot.transform.localPosition = Vector3.zero;
            Quad(coverPivot.transform, "CoverFront", new Vector3(HalfW + 0.004f, 0f, -0.030f), Quaternion.identity, new Vector2(0.392f, 0.524f), coverMat);
            // gold studs on cover corners
            float sx = HalfW + 0.004f;
            foreach (var cx in new[] { sx - 0.163f, sx + 0.163f })
            {
                foreach (var cy in new[] { -0.232f, 0.232f })
                {
                    Cube(coverPivot.transform, "CoverStud", new Vector3(cx, cy, -0.036f), new Vector3(0.018f, 0.018f, 0.010f), goldMat);
                }
            }
            // spine bands
            Cube(coverPivot.transform, "SpineBandTop", new Vector3(0.004f, 0.225f, 0.012f), new Vector3(0.026f, 0.022f, 0.064f), goldMat);
            Cube(coverPivot.transform, "SpineBandBottom", new Vector3(0.004f, -0.225f, 0.012f), new Vector3(0.026f, 0.022f, 0.064f), goldMat);

            // Closed extras (pages + spine on the right when closed)
            var closedExtras = new GameObject("ClosedExtras");
            closedExtras.transform.SetParent(bookRoot.transform, false);
            Cube(closedExtras.transform, "ClosedPages", new Vector3(HalfW + 0.004f, 0f, 0.043f), new Vector3(0.368f, 0.492f, 0.038f), pageEdgeMat);
            Cube(closedExtras.transform, "ClosedSpine", new Vector3(0.002f, 0f, 0.02f), new Vector3(0.032f, 0.53f, 0.056f), leatherDark);

            // Open group
            var openGroup = new GameObject("OpenGroup");
            openGroup.transform.SetParent(bookRoot.transform, false);
            openGroup.transform.localScale = Vector3.one * 0.0001f;
            Cube(openGroup.transform, "BackCover", new Vector3(0f, 0f, 0.062f), new Vector3(0.79f, 0.532f, 0.022f), leatherMat);
            Cube(openGroup.transform, "PageBlockLeft", new Vector3(-HalfW, 0f, 0.03f), new Vector3(0.368f, 0.492f, 0.044f), pageEdgeMat);
            Cube(openGroup.transform, "PageBlockRight", new Vector3(HalfW, 0f, 0.03f), new Vector3(0.368f, 0.492f, 0.044f), pageEdgeMat);
            Cube(openGroup.transform, "OpenSpine", new Vector3(0f, 0f, 0.028f), new Vector3(0.03f, 0.532f, 0.06f), leatherDark);
            Cube(openGroup.transform, "OpenSpineGold", new Vector3(0f, 0f, -0.004f), new Vector3(0.012f, 0.5f, 0.012f), goldMat);
            var leftPage = Quad(openGroup.transform, "LeftPage", new Vector3(-HalfW, 0f, -0.008f), Quaternion.identity, new Vector2(PageW, PageH), pageLeftMat);
            var rightPage = Quad(openGroup.transform, "RightPage", new Vector3(HalfW, 0f, -0.010f), Quaternion.identity, new Vector2(PageW, PageH), pageMat);

            // Flip pivot
            var flipPivot = new GameObject("FlipPivot");
            flipPivot.transform.SetParent(bookRoot.transform, false);
            flipPivot.transform.localPosition = new Vector3(0f, 0f, -0.014f);
            flipPivot.transform.localScale = Vector3.one * 0.0001f;
            Cube(flipPivot.transform, "FlipPage", new Vector3(HalfW, 0f, 0f), new Vector3(0.368f, 0.494f, 0.007f), flipMat);

            // Rings
            var auraMat = Mat("AuraCircle", "Universal Render Pipeline/Unlit", "Assets/Resources/AnswerBook/magic_circle.png", new Color(1f, 0.88f, 0.62f, 1f), 0f, 0.3f, Color.black, true, true);
            var auraRing = Quad(world.transform, "AuraRing", new Vector3(0f, -0.315f, 0.003f), Quaternion.Euler(90f, 0f, 0f), new Vector2(0.78f, 0.78f), auraMat);
            var backMat = Mat("BackCircle", "Universal Render Pipeline/Unlit", "Assets/Resources/AnswerBook/magic_circle.png", new Color(0.72f, 0.62f, 1f, 0.82f), 0f, 0.3f, Color.black, true, true);
            var backRing = Quad(world.transform, "BackRing", new Vector3(0f, 0.035f, 0.21f), Quaternion.identity, new Vector2(0.84f, 0.84f), backMat);

            // Hint plaque
            var hintMat = Mat("HintPlaque", "Universal Render Pipeline/Unlit", "Assets/Resources/AnswerBook/hint_idle.png", Color.white, 0f, 0.3f, Color.black, true, false);
            var hintQuad = Quad(world.transform, "HintQuad", new Vector3(0f, HintY, -0.025f), Quaternion.identity, new Vector2(0.64f, 0.16f), hintMat);

            // Orbiting gems
            var orbRoot = new GameObject("OrbRoot");
            orbRoot.transform.SetParent(world.transform, false);
            orbRoot.transform.localPosition = new Vector3(0f, BookY, 0f);
            var orbMats = new[] { goldMat, cyanMat, roseMat, purpleMat };
            var orbs = new List<Transform>();
            for (int i = 0; i < 8; i++)
            {
                float ph = i * 1.7f;
                var orb = Sphere(orbRoot.transform, "Orb" + i, new Vector3(Mathf.Cos(ph) * 0.74f, 0.06f + Mathf.Sin(ph * 0.8f + i) * 0.24f, Mathf.Sin(ph) * 0.74f * 0.72f), Vector3.one * 0.028f, orbMats[i % orbMats.Length]);
                orbs.Add(orb.transform);
            }

            // Witch spirit guide + spell FX
            var witchAuraMat = Mat("WitchAura", "Universal Render Pipeline/Unlit", "Assets/Resources/AnswerBook/witch_aura.png", Color.white, 0f, 0f, Color.black, true, true);
            var witchBodyMat = Mat("WitchBody", "Universal Render Pipeline/Unlit", "Assets/Resources/AnswerBook/witch_main.png", Color.white, 0f, 0f, Color.black, true, false);
            var orbGlowMat = Mat("WitchOrbGlow", "Universal Render Pipeline/Unlit", "Assets/Resources/AnswerBook/orb_glow.png", new Color(1f, 0.96f, 0.82f, 1f), 0f, 0f, Color.black, true, true);
            var beamMat = Mat("SpellBeam", "Universal Render Pipeline/Unlit", "Assets/Resources/AnswerBook/spell_beam.png", new Color(0.85f, 0.97f, 1f, 1f), 0f, 0f, Color.black, true, true);
            var shockMat = Mat("Shockwave", "Universal Render Pipeline/Unlit", "Assets/Resources/AnswerBook/shockwave.png", new Color(1f, 0.86f, 0.55f, 1f), 0f, 0f, Color.black, true, true);
            var orbMat = SolidMat("WitchOrb", new Color(0.72f, 0.98f, 1f), 0f, 0.85f, new Color(0.35f, 0.85f, 1f));

            var witchRoot = new GameObject("WitchRoot");
            witchRoot.transform.SetParent(world.transform, false);
            witchRoot.transform.localPosition = new Vector3(0.47f, 0.01f, 0.11f);
            var witchAura = Quad(witchRoot.transform, "WitchAura", new Vector3(0f, 0f, 0.035f), Quaternion.identity, new Vector2(0.72f, 1.04f), witchAuraMat);
            var witchBody = Quad(witchRoot.transform, "WitchBody", Vector3.zero, Quaternion.identity, new Vector2(0.56f, 0.8089f), witchBodyMat);
            var witchOrbGlow = Quad(witchRoot.transform, "WitchOrbGlow", new Vector3(0.158f, 0.239f, -0.025f), Quaternion.identity, new Vector2(0.18f, 0.18f), orbGlowMat);
            var witchOrb = Sphere(witchRoot.transform, "WitchOrb", new Vector3(0.158f, 0.239f, -0.015f), Vector3.one * 0.036f, orbMat);
            var beam = Quad(world.transform, "SpellBeam", new Vector3(0.475f, 0.18f, -0.035f), Quaternion.Euler(0f, 0f, -157f), new Vector2(0.34f, 0.065f), beamMat);
            var shockwave = Quad(world.transform, "Shockwave", new Vector3(0f, BookY, -0.045f), Quaternion.identity, new Vector2(0.70f, 0.70f), shockMat);

            // Lights
            var keyLight = MakeDirectional(world.transform, "KeyLight", new Vector3(38f, -28f, 0f), new Color(1f, 0.90f, 0.78f), 0.85f);
            var rimLight = MakeLight(world.transform, "RimLight", new Vector3(0.38f, 0.14f, 0.28f), new Color(0.45f, 0.82f, 1f), 0.10f, 2.2f);
            var fillLight = MakeLight(world.transform, "FillLight", new Vector3(0.10f, -0.22f, 0.34f), new Color(0.68f, 0.48f, 1f), 0.08f, 2.2f);

            // Particle systems
            var sparkMat = ParticleMat("Spark", "Assets/Resources/AnswerBook/spark.png");
            var ambient = MakeParticles(world.transform, "AmbientParticles", sparkMat, new Color(1f, 0.82f, 0.45f, 0.9f), 14f, 0.45f, true, 90);
            var ambientCyan = MakeParticles(world.transform, "AmbientCyan", sparkMat, new Color(0.45f, 0.9f, 1f, 0.82f), 8f, 0.38f, true, 60);
            ambientCyan.transform.localPosition = new Vector3(0f, BookY, 0f);
            ambient.transform.localPosition = new Vector3(0f, BookY, 0f);
            var burst = MakeBurst(world.transform, "BurstParticles", sparkMat);
            burst.transform.localPosition = new Vector3(0f, BookY, 0f);

            // Audio listener + source
            var listener = world.AddComponent<AudioListener>();
            var src = world.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.spatialBlend = 0f;

            // Assign references
            game.bookRoot = bookRoot.transform;
            game.coverPivot = coverPivot.transform;
            game.flipPivot = flipPivot.transform;
            game.openGroup = openGroup.transform;
            game.closedExtras = closedExtras.transform;
            game.rightPage = rightPage.transform;
            game.leftPage = leftPage.transform;
            game.auraRing = auraRing.transform;
            game.backRing = backRing.transform;
            game.orbRoot = orbRoot.transform;
            game.hintQuad = hintQuad.transform;
            game.orbs = orbs.ToArray();
            game.keyLight = keyLight;
            game.rimLight = rimLight;
            game.fillLight = fillLight;
            game.ambientParticles = ambient;
            game.burstParticles = burst;
            game.witchRoot = witchRoot.transform;
            game.witchAura = witchAura.transform;
            game.witchBody = witchBody.transform;
            game.witchOrbGlow = witchOrbGlow.transform;
            game.witchOrb = witchOrb.transform;
            game.spellBeam = beam.transform;
            game.shockwave = shockwave.transform;

            // Initial visual state
            openGroup.transform.localScale = Vector3.one * 0.0001f;
            flipPivot.transform.localScale = Vector3.one * 0.0001f;
            closedExtras.transform.localScale = Vector3.one;
            bookRoot.transform.localPosition = new Vector3(ClosedX, BookY, 0f);
            coverPivot.transform.localRotation = Quaternion.identity;

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("AB_SCENE built path=" + ScenePath);
        }

        private static void PrepareMaterialDir()
        {
            if (AssetDatabase.IsValidFolder(MatDir))
            {
                AssetDatabase.DeleteAsset(MatDir);
            }
            if (!AssetDatabase.IsValidFolder("Assets/Generated"))
            {
                AssetDatabase.CreateFolder("Assets", "Generated");
            }
            AssetDatabase.CreateFolder("Assets/Generated", "Materials");
            AssetDatabase.Refresh();
        }

        private static void ConfigureBlend(Material m, bool transparent, bool additive)
        {
            if (!transparent) return;
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", additive ? 2f : 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)(additive ? BlendMode.One : BlendMode.OneMinusSrcAlpha));
            m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = (int)RenderQueue.Transparent;
            m.DisableKeyword("_ALPHATEST_ON");
        }

        private static Material SaveMat(string name, Material m)
        {
            m.name = name;
            AssetDatabase.CreateAsset(m, MatDir + "/" + name + ".mat");
            Mats[name] = m;
            return m;
        }

        private static Material Mat(string name, string shaderName, string texPath, Color baseColor, float metallic, float smoothness, Color emission, bool transparent, bool additive)
        {
            var sh = Shader.Find(shaderName);
            if (sh == null) { Debug.LogError("AB_SCENE shader missing " + shaderName); sh = Shader.Find("Universal Render Pipeline/Lit"); }
            var m = new Material(sh);
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            if (tex == null) Debug.LogWarning("AB_SCENE texture missing " + texPath);
            if (tex != null) m.SetTexture("_BaseMap", tex);
            m.SetColor("_BaseColor", baseColor);
            if (sh.name == "Universal Render Pipeline/Lit")
            {
                m.SetFloat("_Metallic", metallic);
                m.SetFloat("_Smoothness", smoothness);
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", emission);
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
            ConfigureBlend(m, transparent, additive);
            return SaveMat(name, m);
        }

        private static Material SolidMat(string name, Color color, float metallic, float smoothness, Color emission)
        {
            var sh = Shader.Find("Universal Render Pipeline/Lit");
            var m = new Material(sh);
            m.SetColor("_BaseColor", color);
            m.SetFloat("_Metallic", metallic);
            m.SetFloat("_Smoothness", smoothness);
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", emission);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            return SaveMat(name, m);
        }

        private static Material ParticleMat(string name, string texPath)
        {
            var sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (sh == null) sh = Shader.Find("Universal Render Pipeline/Unlit");
            var m = new Material(sh);
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            if (tex != null)
            {
                m.SetTexture("_BaseMap", tex);
                if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", tex);
            }
            m.SetColor("_BaseColor", Color.white);
            ConfigureBlend(m, true, true);
            return SaveMat(name, m);
        }

        private static GameObject Cube(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            var r = go.GetComponent<Renderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            return go;
        }

        private static GameObject Quad(Transform parent, string name, Vector3 pos, Quaternion rot, Vector2 size, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = rot;
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var r = go.GetComponent<Renderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            return go;
        }

        private static GameObject Sphere(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            var r = go.GetComponent<Renderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            return go;
        }

        private static Light MakeDirectional(Transform parent, string name, Vector3 euler, Color color, float intensity)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localRotation = Quaternion.Euler(euler);
            var l = go.AddComponent<Light>();
            l.type = LightType.Directional;
            l.color = color;
            l.intensity = intensity;
            l.shadows = LightShadows.None;
            return l;
        }

        private static Light MakeLight(Transform parent, string name, Vector3 pos, Color color, float intensity, float range)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = color;
            l.intensity = intensity;
            l.range = range;
            l.shadows = LightShadows.None;
            return l;
        }

        private static ParticleSystem MakeParticles(Transform parent, string name, Material mat, Color color, float rate, float radius, bool loop, int max)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = loop;
            main.playOnAwake = true;
            main.maxParticles = max;
            main.startLifetime = new ParticleSystem.MinMaxCurve(4.5f, 7.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.02f, 0.07f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.025f, 0.06f);
            main.startColor = color;
            main.gravityModifier = 0f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var em = ps.emission; em.enabled = true; em.rateOverTime = rate;
            var sh = ps.shape; sh.enabled = true; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = radius; sh.radiusThickness = 0.55f;
            var col = ps.colorOverLifetime; col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.18f), new GradientAlphaKey(0.8f, 0.7f), new GradientAlphaKey(0f, 1f) });
            col.color = new ParticleSystem.MinMaxGradient(grad);
            var sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.3f), new Keyframe(0.35f, 1f), new Keyframe(1f, 0.1f)));
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = mat;
            r.renderMode = ParticleSystemRenderMode.Billboard;
            return ps;
        }

        private static ParticleSystem MakeBurst(Transform parent, string name, Material mat)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = false;
            main.playOnAwake = false;
            main.maxParticles = 180;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.9f, 1.8f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.15f, 0.55f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.02f, 0.055f);
            main.startColor = new Color(1f, 0.88f, 0.6f, 1f);
            main.gravityModifier = -0.08f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var em = ps.emission; em.enabled = true; em.rateOverTime = 0f;
            var sh = ps.shape; sh.enabled = true; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = 0.16f; sh.radiusThickness = 0.3f;
            var col = ps.colorOverLifetime; col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(new[] { new GradientColorKey(new Color(1f, 0.94f, 0.75f), 0f), new GradientColorKey(new Color(1f, 0.62f, 0.35f), 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.9f, 0.55f), new GradientAlphaKey(0f, 1f) });
            col.color = new ParticleSystem.MinMaxGradient(grad);
            var sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0.15f)));
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = mat;
            r.renderMode = ParticleSystemRenderMode.Billboard;
            return ps;
        }

        public static void RenderPreview()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var root = GameObject.Find("AnswerBookWorld");
            var game = root != null ? root.GetComponent<AnswerBook.AnswerBookGame>() : null;
            int mode = 0;
            string arg = System.Environment.GetEnvironmentVariable("AB_PREVIEW_MODE");
            if (!int.TryParse(arg, out mode)) mode = 0;

            // Apply a representative visual state for preview.
            if (root != null)
            {
                var coverPivot = root.transform.Find("BookRoot/CoverPivot");
                var openGroup = root.transform.Find("BookRoot/OpenGroup");
                var closedExtras = root.transform.Find("BookRoot/ClosedExtras");
                var flipPivot = root.transform.Find("BookRoot/FlipPivot");
                var rightPage = root.transform.Find("BookRoot/OpenGroup/RightPage");
                var bookRoot = root.transform.Find("BookRoot");
                if (mode == 0)
                {
                    if (bookRoot != null) bookRoot.localPosition = new Vector3(ClosedX, BookY, 0f);
                    if (coverPivot != null) coverPivot.localRotation = Quaternion.identity;
                    if (openGroup != null) openGroup.localScale = Vector3.one * 0.0001f;
                    if (closedExtras != null) closedExtras.localScale = Vector3.one;
                    if (flipPivot != null) flipPivot.localScale = Vector3.one * 0.0001f;
                }
                else
                {
                    if (bookRoot != null) bookRoot.localPosition = new Vector3(0f, BookY, 0f);
                    if (coverPivot != null) { coverPivot.localRotation = Quaternion.Euler(0f, -172f, 0f); coverPivot.localPosition = new Vector3(0f, 0f, 0.078f); }
                    if (openGroup != null) openGroup.localScale = Vector3.one;
                    if (closedExtras != null) closedExtras.localScale = Vector3.one * 0.0001f;
                    if (flipPivot != null) flipPivot.localScale = Vector3.one * 0.0001f;
                    if (rightPage != null) rightPage.localScale = new Vector3(PageW, PageH, 1f);
                }
            }
            var hintGo = root != null ? root.transform.Find("HintQuad") : null;
            if (hintGo != null)
            {
                var hr = hintGo.GetComponent<Renderer>();
                var htex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Resources/AnswerBook/" + (mode == 1 ? "hint_open.png" : "hint_idle.png"));
                if (hr != null && htex != null)
                {
                    var hm = hr.material;
                    hm.SetTexture("_BaseMap", htex);
                }
            }
            if (root != null)
            {
                foreach (var ps in root.GetComponentsInChildren<ParticleSystem>())
                {
                    try { ps.Simulate(4.5f, true, true); } catch { }
                }
            }
            var aura = root != null ? root.transform.Find("AuraRing") : null;
            if (aura != null) { aura.localRotation = Quaternion.Euler(90f, 0f, 0f); aura.localScale = new Vector3(0.78f, 0.78f, 1f); }
            var back = root != null ? root.transform.Find("BackRing") : null;
            if (back != null) { back.localRotation = Quaternion.Euler(0f, 0f, 12f); back.localScale = new Vector3(0.84f, 0.84f, 1f); }
            var beamGo = root != null ? root.transform.Find("SpellBeam") : null;
            if (beamGo != null)
            {
                var br = beamGo.GetComponent<Renderer>();
                if (br != null) br.material.SetColor("_BaseColor", new Color(0.85f, 0.97f, 1f, mode == 1 ? 0.45f : 0f));
            }
            var shockGo = root != null ? root.transform.Find("Shockwave") : null;
            if (shockGo != null)
            {
                var sr = shockGo.GetComponent<Renderer>();
                if (sr != null) sr.material.SetColor("_BaseColor", new Color(1f, 0.86f, 0.55f, 0f));
            }
            var glowGo = root != null ? root.transform.Find("WitchRoot/WitchOrbGlow") : null;
            if (glowGo != null)
            {
                var gr = glowGo.GetComponent<Renderer>();
                if (gr != null) gr.material.SetColor("_BaseColor", new Color(1f, 0.96f, 0.82f, mode == 1 ? 1f : 0.72f));
            }

            var camGo = new GameObject("PreviewCamera");
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.025f, 0.015f, 0.06f, 1f);
            cam.fieldOfView = 38f;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 20f;
            cam.transform.position = new Vector3(0.02f, -0.01f, -2.15f);
            cam.transform.LookAt(new Vector3(0.02f, -0.005f, 0f));
            var rt = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32);
            rt.antiAliasing = 2;
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            tex.Apply();
            string outPath = mode == 0 ? "/tmp/ab_preview_closed.png" : "/tmp/ab_preview_open.png";
            File.WriteAllBytes(outPath, tex.EncodeToPNG());
            RenderTexture.active = null;
            cam.targetTexture = null;
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(camGo);
            Debug.Log("AB_PREVIEW saved " + outPath);
        }
    }
}