using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace TheHollowBelow.Editor
{
    public static class AudioIntegrationChecks
    {
        public const string Folder="Assets/_Project/Audio/Resources/HollowAudio/";
        public static readonly string[] Names={"impactGeneric_light_000","impactPunch_heavy_000","dungeon_ambient_1","dungeonmystic"};
        public static void Configure()
        {
            foreach(var name in Names)
            {
                var importer=(AudioImporter)AssetImporter.GetAtPath(Folder+name+".ogg");
                bool impact=name.StartsWith("impact");var settings=importer.defaultSampleSettings;
                settings.loadType=impact?AudioClipLoadType.DecompressOnLoad:AudioClipLoadType.Streaming;
                settings.compressionFormat=impact?AudioCompressionFormat.PCM:AudioCompressionFormat.Vorbis;
                settings.preloadAudioData=impact;
                settings.quality=.7f;settings.sampleRateSetting=AudioSampleRateSetting.PreserveSampleRate;
                importer.defaultSampleSettings=settings;importer.forceToMono=impact;importer.loadInBackground=false;importer.SaveAndReimport();
            }
            Debug.Log("HOLLOW_15D1_IMPORT_OK");
        }
    }
}
