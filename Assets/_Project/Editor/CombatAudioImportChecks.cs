using UnityEditor;
using UnityEngine;
namespace TheHollowBelow.Editor
{
    public static class CombatAudioImportChecks
    {
        public static readonly string[] Names={"footstep_concrete_000.ogg","footstep_concrete_001.ogg","impactBell_heavy_000.ogg","sword-clash-03.wav","tube-plastic-whoosh-01.wav","magical_1.ogg","magical_2.ogg","magical_3.ogg","magical_4.ogg","magical_5.ogg","magical_7.ogg"};
        public static void Configure()
        {
            foreach(var name in Names)
            {
                var importer=(AudioImporter)AssetImporter.GetAtPath(AudioIntegrationChecks.Folder+name);var s=importer.defaultSampleSettings;
                s.loadType=AudioClipLoadType.DecompressOnLoad;s.compressionFormat=AudioCompressionFormat.PCM;s.preloadAudioData=true;s.sampleRateSetting=AudioSampleRateSetting.PreserveSampleRate;
                importer.defaultSampleSettings=s;importer.forceToMono=true;importer.loadInBackground=false;importer.SaveAndReimport();
            }
            Debug.Log("HOLLOW_15D2_IMPORT_OK");
        }
    }
}
