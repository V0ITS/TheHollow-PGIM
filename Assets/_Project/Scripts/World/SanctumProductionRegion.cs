using System;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Memory;
using TheHollowBelow.RPG;
using TheHollowBelow.Stage;
using UnityEngine;

namespace TheHollowBelow.World
{
    public sealed class SanctumProductionRegion : MonoBehaviour
    {
        public WorldRegion Region {get;private set;}
        public Color ambient,directionalColor;
        public float directionalIntensity;
        public void Bind(WorldSession session)
        {
            if(gameObject.activeInHierarchy || Region!=null || session==null || session.Player==null)
                throw new InvalidOperationException("Bind inactive Sanctum once before activation.");
            Region=GetComponent<WorldRegion>();
            var population=GetComponentInChildren<DungeonPopulation>(true);
            var stage=GetComponentInChildren<Stage04Progress>(true);
            Region.Bind(session,"sanctum",stage,population);stage.BindProductionWorld(Region,session.Player);
            foreach(var cp in GetComponentsInChildren<Checkpoint>(true))Region.RegisterCheckpoint(cp.name,cp);
            var boss=stage.Boss;var offset=new Vector2(transform.position.x,transform.position.z);
            boss.BindWorld(Region,session.Player.GetComponent<Health>(),boss.ArenaMin+offset,boss.ArenaMax+offset);
            Region.RegisterBoss("boss.last-warden",boss);
            boss.GetComponent<EnemyExperienceReward>()?.BindWorld(session.Player.GetComponent<PlayerRpg>(),Region.Id,"boss.last-warden");
            int index=0;
            foreach(var enemy in GetComponentsInChildren<EnemyBrain>(true).OrderBy(e=>e.transform.position.z).ThenBy(e=>e.transform.position.x))
            {
                string id="authored."+index++;Region.RegisterActor(id,enemy.GetComponent<Health>());
                enemy.BindWorld(Region,session.Player.GetComponent<Health>(),transform.position.z-2,population.arenaBoundary);
                enemy.GetComponent<EnemyExperienceReward>()?.BindWorld(session.Player.GetComponent<PlayerRpg>(),Region.Id,id);
            }
            // Generator translates absolute homes/boundary once; patrol offsets remain relative.
            population.BindWorld(Region,session.Player);
            foreach(var pickup in GetComponentsInChildren<MemoryEchoPickup>(true))pickup.BindWorld(session.Player.GetComponent<PlayerMemory>());
        }
        public void ActivateAndRegister(WorldSession session)
        {
            if(Region==null || Region.Session!=session)throw new InvalidOperationException("Sanctum owner mismatch.");
            gameObject.SetActive(true);session.Register(Region);Region.Activate();
        }
    }
}
