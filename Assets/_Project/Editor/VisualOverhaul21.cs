using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace TheHollowBelow.Editor
{
    // Batch tool: CC0 PBR textures on world materials (triplanar), post-processing, SSAO, soft shadows.
    // Re-runnable. Unity.exe -batchmode -projectPath . -executeMethod TheHollowBelow.Editor.VisualOverhaul21.Run
    public static class VisualOverhaul21
    {
        const string Tex = "Assets/_Project/Art/Textures21/";
        const string ShaderName = "TheHollowBelow/Triplanar21";

        // material path, texture id, tile size (m), moss, wetness, object space, metallic, smoothness scale
        static readonly (string mat, string tex, Vector2 tile, float moss, float wet, bool obj, float metal, float smooth)[] Map =
        {
            ("Assets/_Project/Art/Atmosphere12C5/Stage1MasonrySoft.mat", "Bricks113A", new Vector2(2.6f,2.6f), .15f, 0, false, 0, .5f),
            ("Assets/_Project/Art/Atmosphere12C5/Stage2MasonrySoft.mat", "Bricks100", new Vector2(3.2f,1.6f), .35f, .35f, false, 0, .55f),
            ("Assets/_Project/Art/Atmosphere12C5/Stage3MasonrySoft.mat", "Bricks113A", new Vector2(2.4f,2.4f), 0, 0, false, 0, .45f),
            ("Assets/_Project/Art/Atmosphere12C5/Stage4MasonrySoft.mat", "Bricks066", new Vector2(3f,3f), 0, 0, false, 0, .5f),
            ("Assets/_Project/Art/Atmosphere12C5/Stage5MasonrySoft.mat", "Rock030", new Vector2(3.5f,3.5f), 0, .15f, false, 0, .55f),
            ("Assets/_Project/Art/Atmosphere12C5/Stage1WornFloorSoft.mat", "PavingStones142", new Vector2(2.6f,2.6f), .3f, 0, false, 0, .5f),
            ("Assets/_Project/Art/Atmosphere12C5/Stage2WornFloorSoft.mat", "PavingStones138", new Vector2(1.6f,3.2f), .45f, .55f, false, 0, .6f),
            ("Assets/_Project/Art/Atmosphere12C5/Stage3WornFloorSoft.mat", "PavingStones142", new Vector2(2.4f,2.4f), 0, 0, false, 0, .45f),
            ("Assets/_Project/Art/Atmosphere12C5/Stage4WornFloorSoft.mat", "PavingStones142", new Vector2(2.8f,2.8f), 0, 0, false, 0, .55f),
            ("Assets/_Project/Art/Atmosphere12C5/Stage5WornFloorSoft.mat", "Rock030", new Vector2(3.5f,3.5f), 0, .2f, false, 0, .55f),
            ("Assets/_Project/Art/LivingDungeon/Stage1Masonry.mat", "Bricks113A", new Vector2(2.6f,2.6f), .15f, 0, false, 0, .5f),
            ("Assets/_Project/Art/LivingDungeon/Stage2Masonry.mat", "Bricks100", new Vector2(3.2f,1.6f), .35f, .35f, false, 0, .55f),
            ("Assets/_Project/Art/LivingDungeon/Stage3Masonry.mat", "Bricks113A", new Vector2(2.4f,2.4f), 0, 0, false, 0, .45f),
            ("Assets/_Project/Art/LivingDungeon/Stage4Masonry.mat", "Bricks066", new Vector2(3f,3f), 0, 0, false, 0, .5f),
            ("Assets/_Project/Art/LivingDungeon/Stage5Masonry.mat", "Rock030", new Vector2(3.5f,3.5f), 0, .15f, false, 0, .55f),
            ("Assets/_Project/Art/LivingDungeon/Stage1WornFloor.mat", "PavingStones142", new Vector2(2.6f,2.6f), .3f, 0, false, 0, .5f),
            ("Assets/_Project/Art/LivingDungeon/Stage2WornFloor.mat", "PavingStones138", new Vector2(1.6f,3.2f), .45f, .55f, false, 0, .6f),
            ("Assets/_Project/Art/LivingDungeon/Stage3WornFloor.mat", "PavingStones142", new Vector2(2.4f,2.4f), 0, 0, false, 0, .45f),
            ("Assets/_Project/Art/LivingDungeon/Stage4WornFloor.mat", "PavingStones142", new Vector2(2.8f,2.8f), 0, 0, false, 0, .55f),
            ("Assets/_Project/Art/LivingDungeon/Stage5WornFloor.mat", "Rock030", new Vector2(3.5f,3.5f), 0, .2f, false, 0, .55f),
            ("Assets/_Project/Art/ConnectedWorld12C6/ArchiveMasonry.mat", "Bricks113A", new Vector2(2.4f,2.4f), 0, 0, false, 0, .45f),
            ("Assets/_Project/Art/ConnectedWorld12C6/FloodworksMasonry.mat", "Bricks100", new Vector2(3.2f,1.6f), .35f, .4f, false, 0, .55f),
            ("Assets/_Project/Art/ConnectedWorld12C6/SanctumMasonry.mat", "Bricks066", new Vector2(3f,3f), 0, 0, false, 0, .5f),
            ("Assets/_Project/Art/ConnectedWorld12C6/CoreMasonry.mat", "Rock030", new Vector2(3.5f,3.5f), 0, .15f, false, 0, .55f),
            ("Assets/_Project/Art/ConnectedWorld12C6/FortressMasonry.mat", "Bricks113A", new Vector2(2.6f,2.6f), .1f, 0, false, 0, .5f),
            ("Assets/_Project/Materials/Dungeon/MediumStone.mat", "Bricks113A", new Vector2(2.4f,2.4f), .1f, 0, false, 0, .5f),
            ("Assets/_Project/Materials/Dungeon/AgedStone.mat", "Bricks066", new Vector2(2.6f,2.6f), .15f, 0, false, 0, .5f),
            ("Assets/_Project/Materials/Dungeon/DarkStone.mat", "Rock030", new Vector2(3f,3f), 0, 0, false, 0, .5f),
            ("Assets/_Project/Materials/Dungeon/OldWood.mat", "WoodFloor043", new Vector2(1.6f,.8f), 0, 0, true, 0, .4f),
            ("Assets/_Project/Materials/Dungeon/Iron.mat", "Metal053B", new Vector2(1.2f,1.2f), 0, 0, true, .65f, .7f),
            ("Assets/_Project/Art/VisualPolish19/CarvedStone.mat", "Bricks066", new Vector2(2.2f,2.2f), 0, 0, false, 0, .5f),
            ("Assets/_Project/Art/VisualPolish19/ForgedIron.mat", "Metal053B", new Vector2(.8f,.8f), 0, 0, true, .7f, .7f),
            ("Assets/_Project/Art/VisualPolish19/AgedBronze.mat", "Metal053B", new Vector2(.8f,.8f), 0, 0, true, .75f, .75f),
            ("Assets/_Project/Art/LivingDungeon/WeatheredLimestone.mat", "Bricks066", new Vector2(1.6f,1.6f), .1f, 0, true, 0, .45f),
            ("Assets/_Project/Art/LivingDungeon/WetBasalt.mat", "Rock030", new Vector2(1.6f,1.6f), 0, .45f, true, 0, .55f),
            ("Assets/_Project/Art/LivingDungeon/OldIron.mat", "Metal053B", new Vector2(.8f,.8f), 0, 0, true, .65f, .7f),
            ("Assets/_Project/Art/LivingDungeon/RootWood.mat", "WoodFloor043", new Vector2(1.2f,.6f), .2f, 0, true, 0, .35f),
        };

        public static void Run()
        {
            try
            {
                ImportTextures(); RetargetMaterials(); VfxMaterials(); PostProcessing(); RendererQuality(); Cameras(); SaveShrineSetup.CreateKeeperPrefab();
                AssetDatabase.SaveAssets(); Debug.Log("HOLLOW_21_VISUAL_OK"); EditorApplication.Exit(0);
            }
            catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        static void ImportTextures()
        {
            AssetDatabase.Refresh();
            foreach (var path in Directory.GetFiles(Tex, "*.jpg", SearchOption.AllDirectories).Select(p => p.Replace('\\', '/')))
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                bool normal = path.EndsWith("_Normal.jpg"), smooth = path.EndsWith("_Smooth.jpg");
                importer.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
                importer.sRGBTexture = !normal && !smooth; importer.mipmapEnabled = true; importer.anisoLevel = 8;
                importer.wrapMode = TextureWrapMode.Repeat; importer.maxTextureSize = 2048; importer.textureCompression = TextureImporterCompression.CompressedHQ;
                if (smooth) { importer.textureType = TextureImporterType.SingleChannel; var s = importer.GetDefaultPlatformTextureSettings(); }
                importer.SaveAndReimport();
            }
        }

        static float MeanLuma(string id)
        {
            var bytes = File.ReadAllBytes(Tex + id + "/" + id + "_Albedo.jpg"); var t = new Texture2D(2, 2); t.LoadImage(bytes);
            var small = new RenderTexture(64, 64, 0); Graphics.Blit(t, small); RenderTexture.active = small;
            var read = new Texture2D(64, 64, TextureFormat.RGBA32, false); read.ReadPixels(new Rect(0, 0, 64, 64), 0, 0); RenderTexture.active = null;
            float sum = read.GetPixels().Average(c => c.grayscale); UnityEngine.Object.DestroyImmediate(t); UnityEngine.Object.DestroyImmediate(read); small.Release();
            return Mathf.Max(.1f, sum);
        }

        static void RetargetMaterials()
        {
            var shader = Shader.Find(ShaderName) ?? throw new Exception("Triplanar shader missing or failed to compile");
            var luma = Map.Select(m => m.tex).Distinct().ToDictionary(id => id, MeanLuma);
            foreach (var m in Map)
            {
                var mat = AssetDatabase.LoadAssetAtPath<Material>(m.mat);
                if (mat == null) { Debug.LogWarning("HOLLOW_21 skip missing " + m.mat); continue; }
                var tint = mat.HasProperty("_BaseColor") ? mat.GetColor("_BaseColor") : Color.gray;
                tint.a = 1;
                mat.shader = shader;
                mat.SetColor("_BaseColor", tint);
                mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Tex + m.tex + "/" + m.tex + "_Albedo.jpg"));
                mat.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Tex + m.tex + "/" + m.tex + "_Normal.jpg"));
                mat.SetTexture("_SmoothMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Tex + m.tex + "/" + m.tex + "_Smooth.jpg"));
                mat.SetVector("_TileSize", new Vector4(m.tile.x, m.tile.y, 0, 0));
                bool metal = m.metal > 0;
                // Keep authored palette brightness (old grain texture ~0.88 mean), slightly darker for contrast.
                mat.SetFloat("_AlbedoBoost", Mathf.Clamp(.85f * .879f / luma[m.tex], .8f, 3f) * (metal ? .55f : 1));
                mat.SetFloat("_Desaturate", metal ? .7f : .45f);
                mat.SetFloat("_MossAmount", m.moss); mat.SetFloat("_Wetness", m.wet);
                mat.SetFloat("_ObjectSpace", m.obj ? 1 : 0); mat.SetFloat("_Metallic", m.metal); mat.SetFloat("_Smoothness", m.smooth);
                mat.SetFloat("_BumpScale", metal ? .8f : 1.15f); mat.SetFloat("_Variation", metal ? .15f : .4f); mat.SetFloat("_BlendSharpness", 6);
                mat.enableInstancing = true;
                EditorUtility.SetDirty(mat);
            }
        }

        // URP Particles/Unlit with the soft glow sprite: additive sparks/embers, alpha-blended smoke/ash.
        static void VfxMaterials()
        {
            const string glowPath = "Assets/_Project/Art/LivingDungeon/SoftGlow.png", dir = "Assets/_Project/Art/VFX21/Resources/HollowVFX";
            var gi = (TextureImporter)AssetImporter.GetAtPath(glowPath);
            gi.textureType = TextureImporterType.Default; gi.alphaIsTransparency = true; gi.wrapMode = TextureWrapMode.Clamp; gi.mipmapEnabled = true; gi.SaveAndReimport();
            var glow = AssetDatabase.LoadAssetAtPath<Texture2D>(glowPath);
            Directory.CreateDirectory(dir);
            var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? throw new Exception("Particles/Unlit missing");
            Material Make(string path, bool add)
            {
                var m = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (m == null) { m = new Material(shader); AssetDatabase.CreateAsset(m, path); }
                m.shader = shader; ConfigureParticle(m, glow, add); return m;
            }
            Make(dir + "/VfxAdditive.mat", true); Make(dir + "/VfxSmoke.mat", false);
            var motes = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Art/LivingDungeon/Motes.mat");
            if (motes != null) ConfigureParticle(motes, glow, true);
        }

        static void ConfigureParticle(Material m, Texture2D glow, bool additive)
        {
            m.SetTexture("_BaseMap", glow); m.SetColor("_BaseColor", Color.white);
            m.SetFloat("_Surface", 1); m.SetFloat("_Blend", additive ? 2 : 0); m.SetFloat("_ZWrite", 0); m.SetFloat("_Cull", 0);
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)(additive ? UnityEngine.Rendering.BlendMode.One : UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha));
            m.SetFloat("_SrcBlendAlpha", (float)UnityEngine.Rendering.BlendMode.One); m.SetFloat("_DstBlendAlpha", (float)(additive ? UnityEngine.Rendering.BlendMode.One : UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha));
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            m.SetOverrideTag("RenderType", "Transparent"); m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            EditorUtility.SetDirty(m);
        }

        static T Override<T>(VolumeProfile profile) where T : VolumeComponent
        { if (!profile.TryGet<T>(out var c)) c = profile.Add<T>(true); c.active = true; return c; }

        static void PostProcessing()
        {
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/DefaultVolumeProfile.asset") ?? throw new Exception("DefaultVolumeProfile missing");
            var tone = Override<Tonemapping>(profile); tone.mode.Override(TonemappingMode.ACES);
            var bloom = Override<Bloom>(profile); bloom.threshold.Override(.95f); bloom.intensity.Override(.6f); bloom.scatter.Override(.68f); bloom.tint.Override(new Color(1f, .9f, .78f));
            var color = Override<ColorAdjustments>(profile); color.postExposure.Override(.35f); color.contrast.Override(16f); color.saturation.Override(-14f); color.colorFilter.Override(new Color(1f, .97f, .93f));
            var smh = Override<ShadowsMidtonesHighlights>(profile);
            smh.shadows.Override(new Vector4(.88f, .94f, 1.08f, -.04f)); smh.midtones.Override(new Vector4(1f, .99f, .97f, 0)); smh.highlights.Override(new Vector4(1.08f, 1f, .9f, .02f));
            var vignette = Override<Vignette>(profile); vignette.intensity.Override(.32f); vignette.smoothness.Override(.45f); vignette.color.Override(new Color(.02f, .015f, .01f));
            var grain = Override<FilmGrain>(profile); grain.type.Override(FilmGrainLookup.Thin1); grain.intensity.Override(.16f); grain.response.Override(.8f);
            var chroma = Override<ChromaticAberration>(profile); chroma.intensity.Override(.05f);
            var white = Override<WhiteBalance>(profile); white.temperature.Override(-4f);
            EditorUtility.SetDirty(profile);
            foreach (var c in profile.components) EditorUtility.SetDirty(c);
        }

        static void RendererQuality()
        {
            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/_Project/Settings/HollowRenderer.asset") ?? throw new Exception("Renderer missing");
            if (!renderer.rendererFeatures.Any(f => f != null && f.GetType().Name == "ScreenSpaceAmbientOcclusion"))
            {
                var type = typeof(ScriptableRendererFeature).Assembly.GetType("UnityEngine.Rendering.Universal.ScreenSpaceAmbientOcclusion") ?? throw new Exception("SSAO type missing");
                var ssao = (ScriptableRendererFeature)ScriptableObject.CreateInstance(type); ssao.name = "Ambient Occlusion";
                AssetDatabase.AddObjectToAsset(ssao, renderer);
                var so = new SerializedObject(renderer); so.Update();
                var features = so.FindProperty("m_RendererFeatures"); features.arraySize++; features.GetArrayElementAtIndex(features.arraySize - 1).objectReferenceValue = ssao;
                AssetDatabase.TryGetGUIDAndLocalFileIdentifier(ssao, out string _, out long localId);
                var map = so.FindProperty("m_RendererFeatureMap"); map.arraySize++; map.GetArrayElementAtIndex(map.arraySize - 1).longValue = localId;
                so.ApplyModifiedPropertiesWithoutUndo();
                var settings = new SerializedObject(ssao); var s = settings.FindProperty("m_Settings");
                if (s != null)
                {
                    void Set(string name, float v) { var p = s.FindPropertyRelative(name); if (p != null) p.floatValue = v; }
                    Set("Intensity", 1.6f); Set("Radius", .45f); Set("DirectLightingStrength", .3f); Set("Falloff", 60);
                    settings.ApplyModifiedPropertiesWithoutUndo();
                }
                EditorUtility.SetDirty(renderer);
            }
            var urp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/_Project/Settings/HollowURP.asset");
            var u = new SerializedObject(urp); u.Update();
            u.FindProperty("m_SoftShadowsSupported").boolValue = true;
            u.FindProperty("m_ShadowDistance").floatValue = 55;
            var cascades = u.FindProperty("m_ShadowCascadeCount"); if (cascades != null) cascades.intValue = Mathf.Max(cascades.intValue, 2);
            u.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(urp);
        }

        static void EnablePost(Camera camera)
        {
            var data = camera.GetComponent<UniversalAdditionalCameraData>() ?? camera.gameObject.AddComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = true; data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing; data.antialiasingQuality = AntialiasingQuality.High;
            EditorUtility.SetDirty(data);
        }

        static void Cameras()
        {
            foreach (var path in new[] { "Assets/_Project/World14E/FiveRegions.unity", "Assets/_Project/UI/MainMenu.unity" })
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                foreach (var camera in scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Camera>(true))) EnablePost(camera);
                foreach (var light in scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Light>(true)).Where(l => l.type == LightType.Directional))
                { light.shadows = LightShadows.Soft; EditorUtility.SetDirty(light); }
                EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            }
        }
    }
}
