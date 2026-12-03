using System;
using System.Linq;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.Memory;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using TheHollowBelow.Stage;
using UnityEngine;

namespace TheHollowBelow.World
{
    // Serialized local references in a derived production scene stay intact; only shared dependencies are bound.
    public sealed class ProductionRegion : MonoBehaviour
    {
        public string regionId;
        public WorldRegion Region { get; private set; }
        public Color ambient, directionalColor;
        public float directionalIntensity;
        public Vector3 Offset => transform.position;
        public void Bind(WorldSession session)
        {
            if(gameObject.activeInHierarchy)throw new InvalidOperationException("Production region must load inactive.");
            Region = GetComponent<WorldRegion>(); var population = GetComponentInChildren<DungeonPopulation>(true);
            var first = GetComponentInChildren<Stage01Progress>(true);var second = GetComponentInChildren<Stage02Progress>(true);
            IStageStatus status = first != null ? (IStageStatus)first : second;
            Region.Bind(session,regionId,status,population);
            if(first != null)first.BindProductionWorld(Region,session.Player);else second.BindProductionWorld(Region,session.Player);
            foreach(var cp in GetComponentsInChildren<Checkpoint>(true))Region.RegisterCheckpoint(cp.name,cp);
            int index=0;
            foreach(var enemy in GetComponentsInChildren<EnemyBrain>(true).OrderBy(e=>e.transform.position.z).ThenBy(e=>e.transform.position.x))
            {
                string id="authored."+index++;Region.RegisterActor(id,enemy.GetComponent<Health>());
                enemy.BindWorld(Region,session.Player.GetComponent<Health>(),Offset.z-2,Offset.z+(first!=null?56:76));
                enemy.GetComponent<EnemyExperienceReward>()?.BindWorld(session.Player.GetComponent<PlayerRpg>(),regionId,id);
            }
            // Legacy population uses 1000 as 'no boss refuge'; world mode needs the real regional encounter limit.
            population.arenaBoundary=Mathf.Min(population.arenaBoundary,Offset.z+(first!=null?56:76));
            population.BindWorld(Region,session.Player);
            foreach(var pickup in GetComponentsInChildren<MemoryEchoPickup>(true))pickup.BindWorld(session.Player.GetComponent<PlayerMemory>());
        }
        public void ActivateAndRegister(WorldSession session)
        { gameObject.SetActive(true);session.Register(Region);Region.Activate(); }
    }
}
