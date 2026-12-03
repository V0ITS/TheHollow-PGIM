using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TheHollowBelow.Player;

namespace TheHollowBelow.Editor
{
    public static class DirectionalAnimationSetup
    {
        public const string Root="Assets/_Project/Art/Animations/KevinIglesias";
        public static readonly string[] Names={"HumanM@Run01_Forward","HumanM@StrafeRun01_ForwardRight","HumanM@StrafeRun01_Right","HumanM@StrafeRun01_BackwardRight","HumanM@Run01_Backward","HumanM@StrafeRun01_BackwardLeft","HumanM@StrafeRun01_Left","HumanM@StrafeRun01_ForwardLeft"};
        public static AnimationClip[] Clips()=>Names.Select(n=>AssetDatabase.LoadAllAssetsAtPath(Root+"/"+n+".fbx").OfType<AnimationClip>().Single(c=>c.name==n)).ToArray();
        public static void Install()
        {
            foreach(string n in Names)
            {
                var importer=(ModelImporter)AssetImporter.GetAtPath(Root+"/"+n+".fbx");
                importer.animationType=ModelImporterAnimationType.Human;importer.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;
                importer.importCameras=importer.importLights=false;importer.materialImportMode=ModelImporterMaterialImportMode.None;
                var clips=importer.clipAnimations;
                foreach(var c in clips){c.lockRootRotation=c.lockRootHeightY=c.lockRootPositionXZ=true;c.loopTime=true;c.events=Array.Empty<AnimationEvent>();}
                importer.clipAnimations=clips;importer.SaveAndReimport();
                var avatar=AssetDatabase.LoadAllAssetsAtPath(importer.assetPath).OfType<Avatar>().Single();
                if(!avatar.isValid || !avatar.isHuman)throw new Exception("Invalid Kevin source Avatar: "+n);
            }
            var selected=Clips();
            if(selected.Any(c=>!c.humanMotion || c.events.Length!=0))throw new Exception("Invalid directional clips");
            var player=PrefabUtility.LoadPrefabContents(EthanVisualSetup.PrefabPath);
            try
            {
                var a=player.GetComponent<HumanoidAnimation>();
                if(a.directionalClips!=null && a.directionalClips.SequenceEqual(selected))return;
                a.directionalClips=selected;PrefabUtility.SaveAsPrefabAsset(player,EthanVisualSetup.PrefabPath);
            }
            finally{PrefabUtility.UnloadPrefabContents(player);}
        }
        public static void Locomotion()
        {Install();HumanoidAnimationChecks.Locomotion();}
        public static void Run()
        {
            Install();var before=System.IO.File.ReadAllBytes(EthanVisualSetup.PrefabPath);Install();
            if(!before.SequenceEqual(System.IO.File.ReadAllBytes(EthanVisualSetup.PrefabPath)))throw new Exception("Directional setup is not idempotent");
            SessionState.SetBool("Hollow.Animation12B5A",true);HumanoidAnimationChecks.Run();
        }
    }
}
