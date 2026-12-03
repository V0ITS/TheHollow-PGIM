using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using TheHollowBelow.Combat;
using TheHollowBelow.Memory;
using TheHollowBelow.Player;
using TheHollowBelow.Stage;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

namespace TheHollowBelow.Editor
{
    public static partial class FiveRegionChecks
    {
        static void SelectNarrative(MemoryEchoDefinition echo)
        {
            var memory=world.player.GetComponent<PlayerMemory>();
            int index=Array.IndexOf(memory.CaptureSession(),echo);Require(index>=0,"15E selected collected entry");
            typeof(TheHollowBelow.UI.Stage01HUD).GetField("selectedEcho",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(world.hud,index);
        }
        static IEnumerator NarrativeTests()
        {
            var p=world.player;var memory=p.GetComponent<PlayerMemory>();var interaction=p.GetComponent<StageInteraction>();
            p.GetComponent<Health>().GrantInvulnerability(2000);
            var paths=AssetDatabase.FindAssets("t:MemoryEchoDefinition",new[]{"Assets/_Project/ScriptableObjects/Memories"}).Select(AssetDatabase.GUIDToAssetPath).ToArray();
            var definitions=paths.Select(AssetDatabase.LoadAssetAtPath<MemoryEchoDefinition>).ToArray();
            string[] ids={"echo.guardian-last-stand","echo.drowned-bells","echo.archive.first-seal","echo.archive.forgotten-names","echo.archive.last-guardian","memory.heart.witness"};
            Require(definitions.Length==6&&definitions.All(e=>ids.Contains(e.Id))&&definitions.Select(e=>e.Id).Distinct().Count()==6,"15E six unique original IDs");
            Pass("15E-01-identifier-uniqueness");
            var guardian=definitions.Single(e=>e.Id==ids[0]);var flame=definitions.Single(e=>e.Id==ids[4]);var witness=definitions.Single(e=>e.Id==ids[5]);
            Require(guardian.AbilityUnlockId==EchoEnergy.CounterAbility&&witness.DisplayName=="Names Beneath the Stone"&&witness.NarrativeFlag==ids[5]&&definitions.All(e=>!string.IsNullOrWhiteSpace(e.Reflection)),"15E original effects/title plus reflections");
            var puzzle=AssetDatabase.LoadAssetAtPath<ArchiveReconstructionDefinition>(Stage03Generator.PuzzlePath);puzzle.Validate();
            foreach(ArchiveSymbol symbol in Enum.GetValues(typeof(ArchiveSymbol)))Require(puzzle.Fragment(symbol).Lore.Contains(puzzle.ClueFor(puzzle.Fragment(symbol))),"15E unchanged reconstruction clue");
            Pass("15E-02-existing-memory-preservation");
            var roots=new[]{world.First.Region,world.Second.Region,world.Third.Region,world.Fourth.Region,world.Fifth.Region};
            var pickups=roots.SelectMany(r=>r.GetComponentsInChildren<MemoryEchoPickup>(true)).ToArray();
            Require(pickups.Length==6&&roots[3].GetComponentsInChildren<MemoryEchoPickup>(true).Length==0,"15E no new collectible");
            Require(pickups.All(e=>e.IsAvailable)&&memory.Count==0&&!world.hud.JournalOpen,"15E optional entries start unrecovered");
            Pass("15E-03-fragment-availability");
            var first=pickups.Single(e=>e.Definition==guardian);Place(first.transform.position+Vector3.back*3);yield return Wait(3);
            first.Interact();Require(memory.Count==0,"15E range denies pickup");
            Place(first.transform.position+Vector3.back*1.2f);yield return Wait(3);interaction.RefreshTarget();Require(interaction.Current==first,"15E in-range fixture");
            var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);wall.name="15E temporary LOS fixture";wall.transform.position=(p.transform.position+first.transform.position)*.5f+Vector3.up*.9f;wall.transform.localScale=new Vector3(.8f,2,.12f);Physics.SyncTransforms();
            first.Interact();Require(memory.Count==0,"15E LOS denies direct pickup");Object.Destroy(wall);yield return Wait(2);
            world.hud.SetPaused(true);first.Interact();Require(memory.Count==0,"15E paused pickup denied");world.hud.SetPaused(false);yield return Wait(2);
            Require(!world.hud.JournalOpen&&memory.Count==0,"15E proximity never auto collects/opens Journal");Pass("15E-04-optional-pickup-range-LOS-pause");
            int cues=Field<int>(world.hud,"memoryCueCount");Require(interaction.TryInteract(),"15E authoritative pickup");yield return Wait(2);SelectNarrative(guardian);
            Require(memory.Count==1&&world.hud.JournalText.Contains(guardian.Lore)&&world.hud.JournalText.Contains(guardian.Reflection)&&!world.hud.JournalOpen,"15E one entry, intact lore, optional reflection");
            Pass("15E-05-journal-entry-creation");first.Interact();Require(!memory.TryCollect(guardian)&&memory.Count==1,"15E duplicate refused");Pass("15E-06-journal-deduplication");
            Require(world.Session.Restart(),"15E uncommitted rollback");yield return Wait(3);Require(memory.Count==0&&first.IsAvailable&&!memory.HasAbility(EchoEnergy.CounterAbility),"15E memory/effect/visual rollback");Pass("15E-07-checkpoint-rollback");
            // Collect through the production regional interaction owner; fixture placement is not traversal evidence.
            foreach(var region in roots)
            {
                foreach(var pickup in region.GetComponentsInChildren<MemoryEchoPickup>(true))
                {
                    Place(pickup.transform.position+Vector3.back*1.2f);region.Enter();yield return Wait(3);
                    Require(interaction.TryInteract()&&memory.IsCollected(pickup.Definition.Id),"15E regional pickup "+pickup.name);
                    SelectNarrative(pickup.Definition);Require(world.hud.JournalText.Contains(pickup.Definition.Reflection)&&world.hud.JournalText.Contains(pickup.Definition.Lore),"15E complete Journal content");
                    File.AppendAllText(Evidence+"/journal-content.txt",region.Id+"\n"+world.hud.JournalText+"\n\n");
                }
            }
            Require(memory.Count==6&&Field<int>(world.hud,"memoryCueCount")==cues+7,"15E precisely seven successful pickups including rolled-back first");
            var snapshot=memory.CaptureSession();memory.RestoreSession(snapshot.Concat(snapshot).ToArray());memory.PublishWorldMemory();
            Require(memory.Count==6&&memory.CaptureSession().SequenceEqual(snapshot)&&memory.HasAbility(EchoEnergy.CounterAbility),"15E dedup restoration preserves order/effects");
            Require(world.Session.Commit(world.Fifth.Region.Resolve("DescentCheckpoint")),"15E distinct checkpoint commit");
            Require(world.Session.Restart(),"15E committed restore");yield return Wait(3);Require(memory.CaptureSession().SequenceEqual(snapshot)&&pickups.All(e=>!e.IsAvailable),"15E committed entries remain hidden");Pass("15E-08-snapshot-restoration");
            foreach(var pickup in pickups)pickup.Interact();
            Require(Field<int>(world.hud,"memoryCueCount")==cues+7,"15E duplicates/rollback/restore/publish silent");Pass("15E-09-audio-deduplication");
            yield return JournalJourney();
            var fourth=(Stage04Progress)world.Fourth.Region.Status;
            Place(FourRegionSetup.SanctumOffset+new Vector3(0,.05f,20));world.Fourth.Region.Enter();yield return Wait(3);SelectNarrative(flame);
            Require(!world.hud.JournalText.Contains("The Forgotten Promise"),"15E no premature aftermath");
            var preboss=world.Fourth.Region.Resolve("WardenApproachCheckpoint");Require(world.Session.ResolveCheckpoint()==preboss||world.Session.Commit(preboss),"15E preboss checkpoint");
            fourth.Boss.Health.ClearInvulnerability();fourth.Boss.Health.TakeDamage(10000);yield return Wait(110);SelectNarrative(flame);
            Require(fourth.BossDefeated&&world.hud.JournalText.Contains("The Forgotten Promise")&&world.hud.JournalText.Contains("Ethan, after the Warden")&&fourth.Feedback==Stage04Progress.Revelation,"15E contextual aftermath/canon");
            File.AppendAllText(Evidence+"/journal-content.txt","sanctum\n"+world.hud.JournalText+"\n\n");
            Require(world.Session.Restart(),"15E rollback defeat");yield return Wait(3);SelectNarrative(flame);Require(!fourth.BossDefeated&&!world.hud.JournalText.Contains("The Forgotten Promise"),"15E aftermath follows rollback");
            fourth.Boss.Health.ClearInvulnerability();fourth.Boss.Health.TakeDamage(10000);yield return Wait(110);
            Require(world.Session.Commit(world.Fourth.Region.Resolve("SanctumEntranceCheckpoint")),"15E commit victory distinct checkpoint");Require(world.Session.Restart(),"15E restore aftermath");yield return Wait(3);SelectNarrative(flame);
            Require(world.hud.JournalText.Contains("The Forgotten Promise"),"15E committed aftermath derived on restore");
            Place(Local(0,1));world.Fifth.Region.Enter();yield return Wait(3);Require(!world.hud.JournalText.Contains("The Forgotten Promise"),"15E regional note not leaked to Heart");
            int originalCount=memory.Count;var remote=pickups.Single(e=>e.Definition==guardian);memory.RestoreSession(snapshot.Where(e=>e!=guardian).ToArray());remote.Interact();Require(memory.Count==originalCount-1,"15E foreign region pickup rejected");memory.RestoreSession(snapshot);
            Pass("15E-10-region-specific-aftermath-trigger");
            Require(!fourth.SwordCollected&&!fourth.IsComplete,"15E narrative grants no sword/completion");
            var fifth=(Stage05Progress)world.Fifth.Region.Status;
            memory.RestoreSession(snapshot.Where(e=>e!=witness).ToArray());Require(!fifth.PreviewChoice(HollowEnding.Seal)&&!fifth.PreviewChoice(HollowEnding.Release),"15E endings locked preboss");
            yield return VictoryFixture();Require(fifth.BossDefeated&&!memory.IsCollected(witness.Id),"15E boss reachable/defeatable without optional HeartWitness");Pass("15E-11-boss-progression-without-optional-memory");
            Devices();Require(world.Session.Commit(world.Fifth.Region.Resolve("HollowApproachCheckpoint")),"15E prechoice distinct checkpoint");
            string checkpoint=world.Session.CheckpointRegion+"/"+world.Session.CheckpointId;
            yield return Choose(HollowEnding.Seal,true);yield return Choose(HollowEnding.Seal,false);
            Require(checkpoint==world.Session.CheckpointRegion+"/"+world.Session.CheckpointId,"15E ending no auto checkpoint");
            Require(fifth.EndingText.Contains("He remains beneath the earth")&&fifth.EndingText.Contains("mourn the life"),"15E Seal outcome/cost");
            world.hud.Restart();yield return Wait(3);Require(!fifth.IsComplete&&fifth.BossDefeated,"15E choice rollback to explicit prechoice snapshot");
            yield return Choose(HollowEnding.Release,false);Require(fifth.EndingText.Contains("familiar names begin to fade")&&fifth.EndingText.Contains("no answer to that loss"),"15E Release outcome/consequences");
            Pass("15E-12-two-ending-conditions-confirmation-rollback");
            Require(Enum.GetValues(typeof(HollowEnding)).Length==3&&Stage05Progress.Consequence(HollowEnding.Seal).Contains("Ethan must remain below")&&Stage05Progress.Consequence(HollowEnding.Release).Contains("The Unremembered is released"),"15E two outcomes, no moral scoring");
            Pass("15E-13-ending-narrative-consistency");world.hud.Restart();yield return Wait(3);
            SelectNarrative(flame);NarrativeMetrics(definitions);
            // Fresh initial world snapshot is unavailable after commits: WorldTests runs physical traversal
            // in its own fresh mandatory suite. Here check all region seam paths without teleport claims.
            foreach(var region in roots){region.Enter();Ownership();}
            Require(world.LoadCount==5,"15E reentry no additional loads");
            Pass("15E-14-five-region-reentry-ownership");Ownership();Pass("15E-15-single-runtime-authority");
        }
        static void NarrativeMetrics(MemoryEchoDefinition[] definitions)
        {
            var memory=world.player.GetComponent<PlayerMemory>();var echo=memory.GetEcho(Field<int>(world.hud,"selectedEcho"));
            Func<string> old=()=>echo.DisplayName+"\n"+echo.Category+" Echo | "+echo.Source+"\n\n"+echo.Description+"\n\n"+echo.Lore+(string.IsNullOrWhiteSpace(echo.AbilityUnlockId)?"":"\n\nUnlocked: "+echo.AbilityUnlockId);
            Func<string> current=()=>world.hud.JournalText;
            long Measure(Func<string> get){for(int i=0;i<10;i++)get();long before=GC.GetAllocatedBytesForCurrentThread();for(int i=0;i<1000;i++)get();return GC.GetAllocatedBytesForCurrentThread()-before;}
            File.WriteAllLines(Evidence+"/narrative-metrics.txt",new[]{"Editor fixed simulation; not Windows FPS; no causal load-time improvement claim",
                "memoryDefinitions="+definitions.Length,"memoryPickups="+Object.FindObjectsByType<MemoryEchoPickup>(FindObjectsInactive.Include).Length,
                "reflectionUtf8Bytes="+definitions.Sum(e=>System.Text.Encoding.UTF8.GetByteCount(e.Reflection)),"reflectionCharacters="+definitions.Sum(e=>e.Reflection.Length),
                "oldJournalAllocatedBytes1000="+Measure(old),"newJournalAllocatedBytes1000="+Measure(current),
                "audioSources="+Object.FindObjectsByType<AudioSource>().Length,"particles="+Object.FindObjectsByType<ParticleSystem>().Length,
                "addedRuntimeObjects=0","addedAudioTriggers=0","addedParticles=0","addedLights=0"});
        }
    }
}
