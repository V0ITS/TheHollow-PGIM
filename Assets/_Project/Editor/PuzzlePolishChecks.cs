using System;
using System.Collections;
using System.IO;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Memory;
using TheHollowBelow.Player;
using TheHollowBelow.Stage;
using TheHollowBelow.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using static TheHollowBelow.Editor.Stage04Checks;

namespace TheHollowBelow.Editor
{
    public static class PuzzlePolishChecks
    {
        public static void Run()
        {
            PuzzlePolishSetup.Run();
            var files=Directory.GetFiles("Assets/_Project","*",SearchOption.AllDirectories); var bytes=files.Select(File.ReadAllBytes).ToArray();
            PuzzlePolishSetup.Run();
            for(int i=0;i<files.Length;i++) Require(bytes[i].SequenceEqual(File.ReadAllBytes(files[i])),"Rerun changed "+files[i]);
            Require(files.Length==Directory.GetFiles("Assets/_Project","*",SearchOption.AllDirectories).Length,"Rerun duplicated assets");
            Debug.Log("PUZZLE_POLISH_PASS: migration rerun byte preservation");
            SessionState.SetBool("Hollow.PuzzlePolishChecks.Run",true); CoreAcceptanceChecks.Run();
        }
        private static void Require(bool value,string message) { if(!value) throw new InvalidOperationException("PUZZLE_POLISH_FAILED: "+message); }
        private static IEnumerator Load(string path)
        { var operation=SceneManager.LoadSceneAsync(path); while(!operation.isDone) yield return null; for(int i=0;i<6;i++) yield return null; }
        public static IEnumerator Gameplay(Keyboard keyboard,Mouse mouse)
        {
            foreach(var path in new[]{StageTravel.Stage02Path,StageTravel.Stage03Path})
            {
                var load=Load(path); while(load.MoveNext()) yield return load.Current;
                var stage=UnityEngine.Object.FindObjectsByType<MonoBehaviour>().OfType<IStageStatus>().Single();
                foreach(var enemy in UnityEngine.Object.FindObjectsByType<Enemies.EnemyBrain>()) enemy.Health.TakeDamage(999);
                var clue=UnityEngine.Object.FindObjectsByType<StageClue>().First(c=>c.Prompt.Contains(path==StageTravel.Stage02Path?"Sluice":"index"));
                Require(!clue.Text.Contains("Optional hint:"),"Hint initially withheld");
                if(stage is Stage02Progress second)
                {
                    for(int i=0;i<2;i++) { Require(second.ActivateLever(1),"Wrong lever accepted as attempt"); yield return null; }
                    Require(second.FailedAttempts==2 && second.PuzzleProgress==0 && clue.Text.Contains("Optional hint:"),"Sluice failures/reset/hint");
                    Require(second.ActivateLever(2),"Partial sluice"); yield return null;
                    var hp=stage.Player.GetComponent<Health>(); hp.ClearInvulnerability(); hp.TakeDamage(999); stage.Player.GetComponent<PlayerRespawn>().Respawn(); yield return null;
                    Require(second.PuzzleProgress==1 && second.FailedAttempts==2,"Sluice death retains accepted latch/hints");
                    second.RestartStage(); yield return null; Require(second.PuzzleProgress==0 && second.FailedAttempts==0,"Sluice restart resets attempts");
                }
                else
                {
                    var third=(Stage03Progress)stage; var memory=stage.Player.GetComponent<PlayerMemory>();
                    Require(!third.ActivateSymbol(ArchiveSymbol.Shield) && third.FailedAttempts==0,"Missing mandatory fragment is not wrong attempt"); yield return null;
                    foreach(ArchiveSymbol s in Enum.GetValues(typeof(ArchiveSymbol))) memory.TryCollect(third.Puzzle.Fragment(s));
                    for(int i=0;i<2;i++) { Require(third.ActivateSymbol(ArchiveSymbol.Flame),"Wrong symbol attempt"); yield return null; }
                    Require(third.FailedAttempts==2 && third.PuzzleProgress==0 && clue.Text.Contains("Optional hint:"),"Archive failures/reset/hint");
                    Require(third.ActivateSymbol(ArchiveSymbol.Shield),"Partial archive"); yield return null;
                    var hp=stage.Player.GetComponent<Health>(); hp.ClearInvulnerability(); hp.TakeDamage(999); stage.Player.GetComponent<PlayerRespawn>().Respawn(); yield return null;
                    Require(third.PuzzleProgress==1 && third.FailedAttempts==2,"Archive death retains partial chronology");
                    third.RestartStage(); yield return null; Require(third.PuzzleProgress==0 && third.FailedAttempts==0,"Archive restart resets attempts");
                }
            }
            foreach(var path in new[]{StageTravel.Stage04Path,StageTravel.Stage05Path})
            {
                var load=Load(path); while(load.MoveNext()) yield return load.Current;
                var stage=UnityEngine.Object.FindObjectsByType<MonoBehaviour>().OfType<IStageStatus>().Single(); var player=stage.Player;
                player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("KeyboardMouse",keyboard,mouse);
                var reading=UnityEngine.Object.FindAnyObjectByType<SealInterpretation>();
                Require(reading!=null && player.GetComponent<PlayerMemory>().Count==0,"Local reading without optional memories");
                var inspect=UnityEngine.Object.FindObjectsByType<SealReadingInteractable>().Single(s=>s.IsInspection);
                Position(player,inspect.transform.position+Vector3.back*1.2f+Vector3.up*.05f); yield return null;
                var interaction=player.GetComponent<StageInteraction>(); interaction.RefreshTarget(); Require(interaction.Current==inspect,"Inscription reachable through interaction");
                Button(keyboard.eKey,true); yield return null; Button(keyboard.eKey,false); yield return null;
                Require(stage.Feedback==reading.Clue,"Repeatable local inscription");
                var hp=player.GetComponent<Health>(); int before=hp.CurrentHP;
                for(int i=0;i<2;i++) { Require(reading.Select(ArchiveSymbol.Eye),"Wrong optional reading"); Require(!reading.Select(ArchiveSymbol.Shield),"Same-frame dedup"); yield return null; }
                Require(reading.Progress==0 && reading.FailedAttempts==2 && hp.CurrentHP==before && reading.Hint.StartsWith("Optional hint:"),"No penalty and optional contextual hint");
                var hud=UnityEngine.Object.FindAnyObjectByType<Stage01HUD>(); hud.SetPaused(true); Require(!reading.Select(ArchiveSymbol.Shield),"Paused reading blocked"); hud.SetPaused(false); yield return null;
                foreach(var symbol in reading.IsFinal?new[]{ArchiveSymbol.Flame,ArchiveSymbol.Shield,ArchiveSymbol.Eye}:new[]{ArchiveSymbol.Shield})
                {
                    var target=UnityEngine.Object.FindObjectsByType<SealReadingInteractable>().Single(s=>!s.IsInspection && s.Symbol==symbol);
                    Position(player,target.transform.position+Vector3.back*1.2f+Vector3.up*.05f); yield return null;
                    interaction.RefreshTarget(); Require(interaction.Current==target,"Role plate reachable "+symbol);
                    Button(keyboard.eKey,true); yield return null; Button(keyboard.eKey,false); yield return null;
                }
                Require(reading.Solved && !reading.Select(ArchiveSymbol.Eye),"Solved reading stable/dedup");
                Require(reading.transform.Find("RestoredInscription").gameObject.activeSelf,"Solved visual changes");
                hp.ClearInvulnerability(); hp.TakeDamage(999); Require(!reading.Select(ArchiveSymbol.Shield),"Dead input blocked"); hud.Respawn(); yield return null;
                Require(reading.Solved,"Checkpoint respawn retains reading"); stage.RestartStage(); yield return null;
                Require(!reading.Solved && reading.FailedAttempts==0 && !reading.transform.Find("RestoredInscription").gameObject.activeSelf,"Restart resets reading/visual");
            }
            Debug.Log("PUZZLE_POLISH_PASS: wrong attempts, hints, input order, no-memory readings, checkpoint retention, restart, no penalties; existing campaigns cover skipped readings and both endings");
        }
    }
}
