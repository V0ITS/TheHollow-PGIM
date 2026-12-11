using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace TheHollowBelow.Editor
{
    // Performance pass 24 (idempotent, re-runnable). The game ran every quality level on one URP asset (Ultra by
    // default) with full-resolution SSAO, 2x MSAA on top of the camera's SMAA and shadows out to 55 m, so the
    // Quality option in Settings changed almost nothing and a laptop GPU had no lighter mode.
    // - HollowURP (High / Very High / Ultra): MSAA off (camera SMAA stays), half-resolution SSAO, shadows to 35 m.
    // - HollowURP_Medium (Medium): no SSAO, 1024 shadow map to 28 m, one cascade, 3 lights per object.
    // - HollowURP_Low (Very Low / Low): no SSAO, 80 % render scale, hard 1024 shadows to 20 m, 2 lights per object.
    // - VSync on at every level (Low used to run uncapped), default quality High instead of Ultra.
    // Unity.exe -batchmode -projectPath . -executeMethod TheHollowBelow.Editor.Performance24Setup.Run -quit
    public static class Performance24Setup
    {
        private const string Dir = "Assets/_Project/Settings/";
        private const int DefaultQuality = 3; // "High"

        [MenuItem("Tools/The Hollow Below/Performance 24 Setup")]
        public static void Run()
        {
            var high = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(Dir + "HollowURP.asset");
            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(Dir + "HollowRenderer.asset");
            if (high == null || renderer == null) throw new System.Exception("Performance24Setup: HollowURP or HollowRenderer missing");

            // Main renderer: SSAO at half resolution (same look in a dark cave, a quarter of the pixels).
            foreach (var f in renderer.rendererFeatures.OfType<ScreenSpaceAmbientOcclusion>())
            {
                var so = new SerializedObject(f);
                so.FindProperty("m_Settings.Downsample").boolValue = true;
                so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(f);
            }
            EditorUtility.SetDirty(renderer);
            // Lite renderer for the lower tiers: identical, but SSAO off.
            var lite = Copy<UniversalRendererData>(Dir + "HollowRenderer.asset", Dir + "HollowRendererLite.asset");
            foreach (var f in lite.rendererFeatures.OfType<ScreenSpaceAmbientOcclusion>()) { f.SetActive(false); EditorUtility.SetDirty(f); }
            EditorUtility.SetDirty(lite);

            Tune(high, renderer, renderScale: 1f, shadowDistance: 35f, shadowMap: 2048, soft: true, cascades: 2, lightsPerObject: 4);
            var medium = Copy<UniversalRenderPipelineAsset>(Dir + "HollowURP.asset", Dir + "HollowURP_Medium.asset");
            Tune(medium, lite, renderScale: 1f, shadowDistance: 28f, shadowMap: 1024, soft: true, cascades: 1, lightsPerObject: 3);
            var low = Copy<UniversalRenderPipelineAsset>(Dir + "HollowURP.asset", Dir + "HollowURP_Low.asset");
            Tune(low, lite, renderScale: .8f, shadowDistance: 20f, shadowMap: 1024, soft: false, cascades: 1, lightsPerObject: 2);

            AssignQualityLevels(low, medium, high);
            AssetDatabase.SaveAssets();
            Debug.Log("PERF24 done: High=HollowURP, Medium=HollowURP_Medium, Low=HollowURP_Low; default quality " + QualitySettings.names[DefaultQuality]);
        }

        private static T Copy<T>(string source, string target) where T : Object
        {
            if (AssetDatabase.LoadAssetAtPath<T>(target) == null && !AssetDatabase.CopyAsset(source, target))
                throw new System.Exception("Performance24Setup: could not copy " + source + " -> " + target);
            return AssetDatabase.LoadAssetAtPath<T>(target);
        }

        private static void Tune(UniversalRenderPipelineAsset asset, UniversalRendererData rendererData, float renderScale, float shadowDistance, int shadowMap, bool soft, int cascades, int lightsPerObject)
        {
            var so = new SerializedObject(asset);
            so.FindProperty("m_MSAA").intValue = 1;
            so.FindProperty("m_RenderScale").floatValue = renderScale;
            so.FindProperty("m_UpscalingFilter").intValue = 0; // automatic (bilinear) when below 100 %
            so.FindProperty("m_ShadowDistance").floatValue = shadowDistance;
            so.FindProperty("m_MainLightShadowmapResolution").intValue = shadowMap;
            so.FindProperty("m_SoftShadowsSupported").boolValue = soft;
            so.FindProperty("m_ShadowCascadeCount").intValue = cascades;
            so.FindProperty("m_AdditionalLightsPerObjectLimit").intValue = lightsPerObject;
            var list = so.FindProperty("m_RendererDataList");
            list.arraySize = 1; list.GetArrayElementAtIndex(0).objectReferenceValue = rendererData;
            so.FindProperty("m_DefaultRendererIndex").intValue = 0;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
        }

        private static void AssignQualityLevels(RenderPipelineAsset low, RenderPipelineAsset medium, RenderPipelineAsset high)
        {
            var qs = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset")[0]);
            var levels = qs.FindProperty("m_QualitySettings");
            for (int i = 0; i < levels.arraySize; i++)
            {
                var level = levels.GetArrayElementAtIndex(i);
                string name = level.FindPropertyRelative("name").stringValue;
                level.FindPropertyRelative("customRenderPipeline").objectReferenceValue =
                    name == "Very Low" || name == "Low" ? low : name == "Medium" ? medium : high;
                level.FindPropertyRelative("vSyncCount").intValue = 1;
            }
            qs.FindProperty("m_CurrentQuality").intValue = DefaultQuality;
            var defaults = qs.FindProperty("m_PerPlatformDefaultQuality");
            for (int i = 0; i < defaults.arraySize; i++)
            {
                var pair = defaults.GetArrayElementAtIndex(i);
                if (pair.FindPropertyRelative("first").stringValue == "Standalone") pair.FindPropertyRelative("second").intValue = DefaultQuality;
            }
            qs.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
