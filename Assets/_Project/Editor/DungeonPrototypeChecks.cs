using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TheHollowBelow.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.LowLevel;

namespace TheHollowBelow.Editor
{
    public static class DungeonPrototypeChecks
    {
        private const string Running="Hollow.DungeonChecks.Running";
        private static readonly Vector3[] Route = { new Vector3(0,0,20),new Vector3(0,0,32),new Vector3(0,0,56),
            new Vector3(-24,0,56),new Vector3(0,0,56),new Vector3(24,0,56) };
        private static PlayerController player;
        private static CharacterController body;
        private static Gamepad pad;
        private static int waypoint;
        private static int frames;
        private static bool failed;
        private static double deadline;
        private static InputSettings.UpdateMode oldMode;
        private static InputSettings.BackgroundBehavior oldBackground;
        private static InputSettings.EditorInputBehaviorInPlayMode oldEditor;

        public static void Run()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Run via batch mode only.");
            DungeonPrototypeGenerator.Generate();
            var paths=Directory.GetFiles(DungeonPrototypeGenerator.PrefabRoot).Concat(Directory.GetFiles(DungeonPrototypeGenerator.MaterialRoot))
                .Concat(new[]{DungeonPrototypeGenerator.ScenePath,"Assets/_Project/Scenes/PlayerMovementTest.unity",
                    "Assets/_Project/Scenes/Phase01_SetupDiagnostics.unity","Assets/_Project/Prefabs/Player/Ethan.prefab",
                    "Assets/_Project/Settings/HollowInputActions.inputactions"}).ToArray();
            var bytes=paths.Select(File.ReadAllBytes).ToArray();
            DungeonPrototypeGenerator.Generate();
            for(int i=0;i<paths.Length;i++) Require(bytes[i].SequenceEqual(File.ReadAllBytes(paths[i])),"Generator modified "+paths[i]);
            Debug.Log("DUNGEON_PASS: repeatability; existing scene, player and input preserved");
            var scene=EditorSceneManager.OpenScene(DungeonPrototypeGenerator.ScenePath);
            foreach(var root in scene.GetRootGameObjects()) foreach(var child in root.GetComponentsInChildren<Transform>(true))
                Require(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject)==0,"Missing script: "+child.name);
            foreach(var renderer in UnityEngine.Object.FindObjectsByType<Renderer>())
                foreach(var material in renderer.sharedMaterials)
                    Require(material!=null && material.shader.name=="Universal Render Pipeline/Lit","Invalid URP material: "+renderer.name);
            var cells=DungeonPrototypeGenerator.Layout();
            Physics.SyncTransforms();
            var visited=new HashSet<Vector2Int>(); var queue=new Queue<Vector2Int>();
            queue.Enqueue(Vector2Int.zero); visited.Add(Vector2Int.zero);
            while(queue.Count>0)
            {
                var cell=queue.Dequeue(); var center=new Vector3(cell.x*4,0,cell.y*4);
                Require(Physics.Raycast(center+Vector3.up*0.05f,Vector3.down,out var hit,0.2f)&&Mathf.Abs(hit.point.y)<0.05f,"Missing floor at "+cell);
                foreach(var step in new[]{Vector2Int.up,Vector2Int.down,Vector2Int.left,Vector2Int.right})
                {
                    var next=cell+step; if(!cells.ContainsKey(next)||visited.Contains(next))continue;
                    // Capsule clearance above step height; full walk-through below checks low thresholds.
                    var direction=new Vector3(step.x,0,step.y);
                    // Decorations may occupy an edge; traverse another edge instead of treating props as broken layout.
                    if(Physics.CapsuleCast(center+Vector3.up*0.62f,center+Vector3.up*1.48f,0.32f,direction,4))continue;
                    visited.Add(next); queue.Enqueue(next);
                }
            }
            foreach(var destination in new[]{new Vector2Int(0,8),new Vector2Int(-6,14),new Vector2Int(6,14)})
                Require(visited.Contains(destination),"Unreachable room destination: "+destination);
            Require(visited.Count>=cells.Count-5,"Too much floor area blocked by decorations");
            var lights=UnityEngine.Object.FindObjectsByType<Light>();
            Require(lights.Count(l=>l.type==LightType.Point)==6 && lights.Where(l=>l.type==LightType.Point).All(l=>l.shadows==LightShadows.None),"Unexpected torch light budget");
            Debug.Log($"DUNGEON_PASS: {visited.Count}/{cells.Count} connected walkable cell centers, all four rooms reachable; URP materials; no missing scripts; six unshadowed torch lights");
            Debug.Log($"DUNGEON_METRICS: renderers={UnityEngine.Object.FindObjectsByType<Renderer>().Length}, colliders={UnityEngine.Object.FindObjectsByType<Collider>().Length}, lights={lights.Length}");
            SessionState.SetBool(Running,true); Attach(); EditorApplication.EnterPlaymode();
        }

        [InitializeOnLoadMethod]
        private static void Attach()
        {
            if(!SessionState.GetBool(Running,false))return;
            deadline=EditorApplication.timeSinceStartup+120;
            EditorApplication.playModeStateChanged-=OnState; EditorApplication.playModeStateChanged+=OnState;
            EditorApplication.update-=Watch; EditorApplication.update+=Watch;
            Application.logMessageReceived-=OnLog; Application.logMessageReceived+=OnLog;
        }

        private static void OnLog(string message,string trace,LogType type)
        {
            if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)failed=true;
        }

        private static void Watch()
        {
            if(failed)Finish(false);
            else if(EditorApplication.timeSinceStartup>deadline)Debug.LogError("DUNGEON_FAILED: walkthrough timeout");
        }

        private static void OnState(PlayModeStateChange state)
        {
            if(state!=PlayModeStateChange.EnteredPlayMode)return;
            player=UnityEngine.Object.FindAnyObjectByType<PlayerController>(); body=player.GetComponent<CharacterController>();
            oldMode=InputSystem.settings.updateMode; oldBackground=InputSystem.settings.backgroundBehavior; oldEditor=InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;
            InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            pad=InputSystem.AddDevice<Gamepad>(); player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad",pad);
            Time.captureDeltaTime=1f/60f;
            var loop=PlayerLoop.GetCurrentPlayerLoop();
            for(int i=0;i<loop.subSystemList.Length;i++)if(loop.subSystemList[i].type==typeof(UnityEngine.PlayerLoop.Update))
            {
                var list=loop.subSystemList[i].subSystemList.ToList();list.Add(new PlayerLoopSystem{type=typeof(DungeonPrototypeChecks),updateDelegate=Drive});
                loop.subSystemList[i].subSystemList=list.ToArray();
            }
            PlayerLoop.SetPlayerLoop(loop);
        }

        private static void Drive()
        {
            try
            {
                frames++; if(frames<30)return;
                Require(player.transform.position.y > -0.1f && player.transform.position.y<0.4f,"Player left floor");
                Require(Quaternion.Angle(Camera.main.transform.rotation,Quaternion.Euler(40,45,0))<0.05f,"Camera rotation changed");
                var delta=Vector3.ProjectOnPlane(Route[waypoint]-player.transform.position,Vector3.up);
                if(delta.magnitude<0.2f)
                {
                    Debug.Log($"DUNGEON_PASS: player reached waypoint {waypoint} at {player.transform.position}, grounded={body.isGrounded}");
                    waypoint++;
                    if(waypoint==Route.Length){Finish(true);return;}
                    delta=Vector3.ProjectOnPlane(Route[waypoint]-player.transform.position,Vector3.up);
                }
                Require(frames<6000,"Player stuck on route");
                var forward=Vector3.ProjectOnPlane(Camera.main.transform.forward,Vector3.up).normalized;
                var right=Vector3.Cross(Vector3.up,forward);
                Vector3 direction=delta.normalized;
                InputSystem.QueueStateEvent(pad,new GamepadState{leftStick=new Vector2(Vector3.Dot(direction,right),Vector3.Dot(direction,forward))});
                InputSystem.Update();
            }
            catch(Exception exception){Debug.LogException(exception);}
        }

        private static void Finish(bool success)
        {
            if(!SessionState.GetBool(Running,false))return;
            SessionState.SetBool(Running,false); Application.logMessageReceived-=OnLog; EditorApplication.update-=Watch;
            if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);
            Time.captureDeltaTime=0; InputSystem.settings.updateMode=oldMode; InputSystem.settings.backgroundBehavior=oldBackground;
            InputSystem.settings.editorInputBehaviorInPlayMode=oldEditor;
            Debug.Log(success?"HOLLOW_DUNGEON_CHECKS_OK":"HOLLOW_DUNGEON_CHECKS_FAILED"); EditorApplication.Exit(success?0:1);
        }

        private static void Require(bool condition,string message)
        {
            if(!condition)throw new InvalidOperationException("DUNGEON_FAILED: "+message);
        }
    }
}
