using System;
using System.Collections.Generic;
using TheHollowBelow.Combat;
using TheHollowBelow.Player;
using TheHollowBelow.Stage;
using UnityEngine;

namespace TheHollowBelow.Memory
{
    [RequireComponent(typeof(PlayerCombat))]
    public sealed class PlayerMemory : MonoBehaviour
    {
        [SerializeField] private MonoBehaviour stage;
        private IStageStatus Stage => stage as IStageStatus;
        private readonly List<MemoryEchoDefinition> collected = new List<MemoryEchoDefinition>();
        private readonly HashSet<string> ids = new HashSet<string>(StringComparer.Ordinal);
        private readonly HashSet<string> abilities = new HashSet<string>(StringComparer.Ordinal);
        private readonly HashSet<string> flags = new HashSet<string>(StringComparer.Ordinal);
        private PlayerCombat combat;
        private Health health;
        private bool worldNotificationsDeferred;
        public void DeferWorldNotifications(bool defer) => worldNotificationsDeferred = defer;
        public void PublishWorldMemory() => OnChanged?.Invoke();
        public int Count => collected.Count;
        public MemoryEchoDefinition GetEcho(int index) => index >= 0 && index < Count ? collected[index] : null;
        public bool IsCollected(string id) => !string.IsNullOrWhiteSpace(id) && ids.Contains(id);
        public bool HasAbility(string id) => !string.IsNullOrWhiteSpace(id) && abilities.Contains(id);
        public bool HasFlag(string id) => !string.IsNullOrWhiteSpace(id) && flags.Contains(id);
        public event Action OnChanged;
        public void BindWorld()
        { if(isActiveAndEnabled && Stage != null)Stage.OnRestarting -= ResetSession; stage = null; }
        private void Awake() { combat = GetComponent<PlayerCombat>(); health = GetComponent<Health>(); }
        private void OnEnable() { if (Stage != null) Stage.OnRestarting += ResetSession; }
        private void OnDisable() { if (Stage != null) Stage.OnRestarting -= ResetSession; }
        public bool TryCollect(MemoryEchoDefinition echo)
        {
            if (!isActiveAndEnabled || echo == null || string.IsNullOrWhiteSpace(echo.Id) || health.IsDead ||
                Time.timeScale <= 0 || combat.State != CombatState.Normal || !ids.Add(echo.Id)) return false;
            collected.Add(echo);
            if (!string.IsNullOrWhiteSpace(echo.AbilityUnlockId)) abilities.Add(echo.AbilityUnlockId);
            if (!string.IsNullOrWhiteSpace(echo.NarrativeFlag)) flags.Add(echo.NarrativeFlag);
            OnChanged?.Invoke();
            if (Stage != null) Stage.Notify("Memori pulih: " + echo.DisplayName +
                (string.IsNullOrWhiteSpace(echo.AbilityUnlockId) ? "" : " | Terbuka: " + echo.AbilityUnlockId) + " | Lihat Jurnal di Inventaris", 7);
            return true;
        }
        public void ResetSession() { collected.Clear(); ids.Clear(); abilities.Clear(); flags.Clear(); OnChanged?.Invoke(); }
        public MemoryEchoDefinition[] CaptureSession() => collected.ToArray();
        public void RestoreSession(MemoryEchoDefinition[] echoes)
        {
            collected.Clear(); ids.Clear(); abilities.Clear(); flags.Clear();
            foreach (var echo in echoes)
            {
                if (echo == null || string.IsNullOrWhiteSpace(echo.Id) || !ids.Add(echo.Id)) continue;
                collected.Add(echo);
                if (!string.IsNullOrWhiteSpace(echo.AbilityUnlockId)) abilities.Add(echo.AbilityUnlockId);
                if (!string.IsNullOrWhiteSpace(echo.NarrativeFlag)) flags.Add(echo.NarrativeFlag);
            }
            if(!worldNotificationsDeferred)OnChanged?.Invoke();
        }
    }
}
