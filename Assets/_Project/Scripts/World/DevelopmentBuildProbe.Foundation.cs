#if DEVELOPMENT_BUILD && !UNITY_EDITOR
using System.Collections;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace TheHollowBelow.World
{
    public sealed partial class DevelopmentBuildProbe
    {
        bool foundationDone;
        string foundationSegment="setup";
        // Repeatable real-time workload, not acceptance or natural combat balance.
        // Reset/health fixtures occur outside measured segments; no saved changes.
        IEnumerator DriveFoundation(FiveRegionWorld world)
        {
            qaWorld=world;qaPad=InputSystem.AddDevice<Gamepad>();
            foreach(var d in InputSystem.devices.ToArray())if(d!=qaPad&&(d is Keyboard||d is Mouse||d is Gamepad))InputSystem.DisableDevice(d);
            world.player.GetComponent<PlayerInput>().SwitchCurrentControlScheme("Gamepad",qaPad);
            var player=world.player;var hp=player.GetComponent<Health>();
            Vector3 origin=player.transform.position;Quaternion rotation=player.transform.rotation;
            foreach(string scenario in new[]{"idle","combo","parry","dodge-attack","skeleton","enemies"})
            {
                foundationSegment="setup";Send(new GamepadState());player.ResetCombat();hp.ResetHealth();
                var controller=player.GetComponent<CharacterController>();controller.enabled=false;player.transform.SetPositionAndRotation(origin,rotation);controller.enabled=true;
                var enemies=Object.FindObjectsByType<EnemyBrain>().Where(e=>e.gameObject.scene==world.First.gameObject.scene&&!e.Health.IsDead).OrderBy(e=>Vector3.Distance(e.transform.position,origin)).ToArray();
                if(scenario=="skeleton"||scenario=="enemies")
                {
                    var enemy=enemies.FirstOrDefault(e=>e.Kind==EnemyKind.LostSkeleton);
                    if(enemy==null){Debug.LogError("Foundation workload requires live Skeleton");foundationDone=true;yield break;}
                    controller.enabled=false;player.transform.position=enemy.transform.position-enemy.transform.forward*1.6f;controller.enabled=true;
                    hp.GrantInvulnerability(40); // Declared survival fixture: preserves incoming AI work.
                }
                // Identical per-segment warm-up for both source variants. Old runs used2s.
                yield return new WaitForSecondsRealtime(10);
                foundationSegment=scenario;double start=Time.realtimeSinceStartupAsDouble;float next=0;
                while(Time.realtimeSinceStartupAsDouble-start<30)
                {
                    float elapsed=(float)(Time.realtimeSinceStartupAsDouble-start);
                    GamepadState input=new GamepadState();
                    if(scenario=="combo")input.rightTrigger=(elapsed%2.4f)<1.8f&&(elapsed%.10f)<.05f?1:0;
                    else if(scenario=="parry"&&(elapsed%1.2f)<.08f)input=input.WithButton(GamepadButton.LeftShoulder);
                    else if(scenario=="dodge-attack")
                    {
                        input.rightTrigger=(elapsed%2)<1&&(elapsed%.10f)<.05f?1:0;
                        if(elapsed>=next){input=input.WithButton(GamepadButton.South);next=elapsed+2;}
                        input.leftStick=(elapsed%4)<2?Vector2.up:Vector2.down;
                    }
                    else if(scenario=="skeleton"||scenario=="enemies")
                    {
                        var target=enemies.FirstOrDefault(e=>!e.Health.IsDead&&e.isActiveAndEnabled);
                        if(target!=null){var delta=target.transform.position-player.transform.position;input.rightStick=Aim(delta);if(scenario=="enemies")input.leftStick=delta.magnitude>1.7f?Aim(delta):Vector2.zero;}
                        if((elapsed%1.2f)<.08f)input=input.WithButton(GamepadButton.LeftShoulder);
                    }
                    Send(input);yield return null;
                }
            }
            Send(new GamepadState());foundationSegment="done";foundationDone=true;
        }
    }
}
#endif
