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
    public sealed class ArchiveProductionRegion : MonoBehaviour
    {
        public WorldRegion Region {get;private set;}
        public Color ambient,directionalColor;
        public float directionalIntensity;
        public void Bind(WorldSession session)
        {
            if(gameObject.activeInHierarchy)throw new InvalidOperationException("Load Archive inactive before typed binding.");
            Region=GetComponent<WorldRegion>();
            var population=GetComponentInChildren<DungeonPopulation>(true);
            var stage=GetComponentInChildren<Stage03Progress>(true);
            Region.Bind(session,"archive",stage,population);stage.BindProductionWorld(Region,session.Player);
            foreach(var cp in GetComponentsInChildren<Checkpoint>(true))Region.RegisterCheckpoint(cp.name,cp);
            int index=0;
            foreach(var enemy in GetComponentsInChildren<EnemyBrain>(true).OrderBy(e=>e.transform.position.z).ThenBy(e=>e.transform.position.x))
            {
                string id="authored."+index++;Region.RegisterActor(id,enemy.GetComponent<Health>());
                enemy.BindWorld(Region,session.Player.GetComponent<Health>(),transform.position.z-2,transform.position.z+90);
                enemy.GetComponent<EnemyExperienceReward>()?.BindWorld(session.Player.GetComponent<PlayerRpg>(),Region.Id,id);
            }
            population.arenaBoundary=Mathf.Min(population.arenaBoundary,transform.position.z+90);
            population.BindWorld(Region,session.Player);
            foreach(var pickup in GetComponentsInChildren<MemoryEchoPickup>(true))pickup.BindWorld(session.Player.GetComponent<PlayerMemory>());
        }
        public void ActivateAndRegister(WorldSession session)
        {gameObject.SetActive(true);session.Register(Region);Region.Activate();}
    }
}
