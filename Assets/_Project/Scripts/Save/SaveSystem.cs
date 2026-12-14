using System;
using System.Collections.Generic;
using System.IO;
using TheHollowBelow.Memory;
using TheHollowBelow.Player;
using TheHollowBelow.RPG;
using TheHollowBelow.Stage;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheHollowBelow.Save
{
    // Persistent save slots written only at Ember Shrines (and once when a new journey begins).
    // The live timeline stays owned by WorldSession; this class only serializes its committed checkpoint.
    public static class SaveSystem
    {
        public const int SlotCount = 3;
        public const string MenuScene = "Assets/_Project/UI/MainMenu.unity";
        public const string GameScene = "Assets/_Project/World14E/FiveRegions.unity";
        public static int ActiveSlot { get; set; }
        public static bool Restoring { get; set; }
        public static bool SceneLoading { get; private set; }
        public static string NoticeTitle { get; private set; } = "";
        public static string NoticeBody { get; private set; } = "";
        public static bool NoticeSuccess { get; private set; }
        private static float noticeUntil;
        private static SaveData pendingLoad;
        private static bool pendingNewGame;
        public static string DirectoryOverride { get; set; }
        public static string Directory => DirectoryOverride ?? Path.Combine(Application.persistentDataPath, "Saves");

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Clear()
        { ActiveSlot = 0; Restoring = SceneLoading = false; pendingLoad = null; pendingNewGame = false; noticeUntil = 0; NoticeTitle = NoticeBody = ""; LastAutosaveAt = -99; LastAutosaveFailed = false; }

        public static string PathFor(int slot) => Path.Combine(Directory, "slot" + (slot + 1) + ".json");
        public static bool Exists(int slot) => slot >= 0 && slot < SlotCount && File.Exists(PathFor(slot));

        public static SaveData Read(int slot)
        {
            try
            {
                if (!Exists(slot)) return null;
                var data = JsonUtility.FromJson<SaveData>(File.ReadAllText(PathFor(slot)));
                if (data == null || data.version > SaveData.CurrentVersion || string.IsNullOrEmpty(data.checkpointRegion)) return null;
                data.slot = slot; return data;
            }
            catch (Exception e) { Debug.LogWarning("Slot simpan " + (slot + 1) + " unreadable: " + e.Message); return null; }
        }

        public static bool Write(int slot, SaveData data, out string error)
        {
            error = null;
            if (data == null || slot < 0 || slot >= SlotCount) { error = "Tidak ada yang bisa disimpan."; return false; }
            try
            {
                System.IO.Directory.CreateDirectory(Directory);
                data.slot = slot; data.version = SaveData.CurrentVersion; data.savedAtUtc = DateTime.UtcNow.ToString("o");
                string path = PathFor(slot), temp = path + ".tmp";
                // Write-then-swap so a crash mid-write never corrupts the previous save.
                File.WriteAllText(temp, JsonUtility.ToJson(data, true));
                if (File.Exists(path)) File.Delete(path);
                File.Move(temp, path);
                return true;
            }
            catch (Exception e) { error = e.Message; Debug.LogWarning("Save failed: " + e.Message); return false; }
        }

        // Autosave: the committed checkpoint timeline is written to the active slot whenever it advances.
        public static float LastAutosaveAt { get; private set; } = -99;
        public static bool LastAutosaveFailed { get; private set; }
        public static bool Autosave(SaveData data)
        {
            if (data == null) return false;
            data.autosave = true;
            bool ok = Write(ActiveSlot, data, out string error);
            LastAutosaveAt = Time.unscaledTime; LastAutosaveFailed = !ok;
            if (!ok) Debug.LogWarning("Autosave failed: " + error);
            return ok;
        }

        public static bool Delete(int slot)
        {
            try { if (Exists(slot)) File.Delete(PathFor(slot)); return true; }
            catch (Exception e) { Debug.LogWarning(e.Message); return false; }
        }

        // Most recently written readable slot, or -1.
        public static int MostRecentSlot()
        {
            int best = -1; DateTime newest = DateTime.MinValue;
            for (int i = 0; i < SlotCount; i++)
            {
                var data = Read(i); if (data == null) continue;
                if (best < 0 || data.SavedAtLocal > newest) { best = i; newest = data.SavedAtLocal; }
            }
            return best;
        }

        public static void Notify(string title, string body, bool success, float seconds = 3.5f)
        { NoticeTitle = title; NoticeBody = body; NoticeSuccess = success; noticeUntil = Time.unscaledTime + seconds; NoticeSerial++; }
        /// <summary>Counts notices so presentation can cue each one once.</summary>
        public static int NoticeSerial { get; private set; }
        public static bool NoticeVisible => Time.unscaledTime < noticeUntil;
        public static float NoticeFade => Mathf.Clamp01((noticeUntil - Time.unscaledTime) / .5f);

        public static SaveData TakePendingLoad() { var data = pendingLoad; pendingLoad = null; return data; }
        public static bool TakePendingNewGame() { bool value = pendingNewGame; pendingNewGame = false; return value; }

        public static bool BeginNewGame(int slot, out string error)
        {
            ActiveSlot = Mathf.Clamp(slot, 0, SlotCount - 1); pendingLoad = null; pendingNewGame = true;
            return LoadScene(GameScene, "Forsaken Gate", "Turun ke ", out error);
        }

        public static bool BeginLoad(int slot, out string error)
        {
            var data = Read(slot);
            if (data == null) { error = "Slot simpan " + (slot + 1) + " kosong atau tidak dapat dibaca."; return false; }
            ActiveSlot = slot; pendingLoad = data; pendingNewGame = false;
            return LoadScene(GameScene, data.locationTitle, "Kembali ke ", out error);
        }

        public static bool ReturnToTitle(out string error)
        { pendingLoad = null; pendingNewGame = false; return LoadScene(MenuScene, "permukaan", "Naik ke ", out error); }

        private static bool LoadScene(string path, string title, string heading, out string error)
        {
            error = null;
            if (SceneLoading || StageTravel.IsLoading) { error = "Perjalanan sedang berlangsung."; return false; }
            try
            {
                StageTravel.ResetForNewGame(); Time.timeScale = 0; AudioListener.pause = false;
#if UNITY_EDITOR
                var op = UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Single));
#else
                if (!Application.CanStreamedLevelBeLoaded(path)) throw new InvalidOperationException("Scene tidak ada di build ini.");
                var op = SceneManager.LoadSceneAsync(path, LoadSceneMode.Single);
#endif
                if (op == null) throw new InvalidOperationException("Scene tidak dapat dimuat.");
                SceneLoading = true; op.completed += _ => SceneLoading = false;
                StageTransitionPresentation.Begin(op, title, heading);
                return true;
            }
            catch (Exception e) { error = e.Message; SceneLoading = false; Time.timeScale = 1; return false; }
        }

        // ---- Snapshot <-> data conversion ------------------------------------------------------

        public static void WritePlayer(SaveData data, PlayerStageSnapshot snapshot)
        {
            var rpg = snapshot.Rpg;
            data.level = rpg.Level; data.experience = rpg.Experience; data.equipped = rpg.Equipped; data.hp = snapshot.Hp;
            data.items.Clear();
            for (int i = 0; i < rpg.Items.Length; i++)
                data.items.Add(new SavedItem { id = rpg.Items[i] != null ? rpg.Items[i].Id : "", quantity = rpg.Items[i] != null ? rpg.Quantities[i] : 0 });
            data.worldRewards = new List<string>(rpg.WorldRewards ?? Array.Empty<string>());
            data.memories.Clear();
            foreach (var echo in snapshot.Memories) if (echo != null) data.memories.Add(echo.Id);
        }

        public static PlayerStageSnapshot ReadPlayer(SaveData data, PlayerCombat player, out string error)
        {
            error = null;
            var rpg = player.GetComponent<PlayerRpg>();
            if (data.items == null || data.items.Count != rpg.Inventory.Capacity) { error = "Susunan inventaris di data simpan tidak cocok dengan build ini."; return null; }
            var items = Index<ItemDefinition>(d => d.Id, rpg.Potion);
            var echoes = Index<MemoryEchoDefinition>(d => d.Id, null);
            var snapshot = new PlayerRpg.SessionSnapshot
            {
                Items = new ItemDefinition[data.items.Count], Quantities = new int[data.items.Count],
                Equipped = data.equipped, Level = Mathf.Max(1, data.level), Experience = Mathf.Max(0, data.experience),
                WorldRewards = (data.worldRewards ?? new List<string>()).ToArray()
            };
            for (int i = 0; i < data.items.Count; i++)
            {
                var saved = data.items[i];
                if (string.IsNullOrEmpty(saved.id) || saved.quantity <= 0) continue;
                if (!items.TryGetValue(saved.id, out var item)) { error = "Item tak dikenal '" + saved.id + "' di data simpan."; return null; }
                snapshot.Items[i] = item; snapshot.Quantities[i] = Mathf.Min(saved.quantity, item.MaxStack);
            }
            if (snapshot.Equipped >= 0 && (snapshot.Equipped >= snapshot.Items.Length || snapshot.Items[snapshot.Equipped] == null)) snapshot.Equipped = -1;
            var memories = new List<MemoryEchoDefinition>();
            foreach (var id in data.memories ?? new List<string>())
                if (echoes.TryGetValue(id, out var echo)) memories.Add(echo);
                else Debug.LogWarning("Save references unknown memory '" + id + "'; skipped.");
            return new PlayerStageSnapshot(snapshot, memories.ToArray(), Mathf.Max(1, data.hp));
        }

        // Definitions are shared assets referenced by the loaded region scenes and the player prefab.
        private static Dictionary<string, T> Index<T>(Func<T, string> id, T preferred) where T : UnityEngine.Object
        {
            var map = new Dictionary<string, T>(StringComparer.Ordinal);
            if (preferred != null && !string.IsNullOrEmpty(id(preferred))) map[id(preferred)] = preferred;
            foreach (var definition in Resources.FindObjectsOfTypeAll<T>())
            {
                string key = id(definition);
                if (!string.IsNullOrEmpty(key) && !map.ContainsKey(key)) map.Add(key, definition);
            }
            return map;
        }

        public static string Pretty(string id)
        {
            if (string.IsNullOrEmpty(id)) return "";
            string name = id.EndsWith("Checkpoint") ? id.Substring(0, id.Length - "Checkpoint".Length) : id;
            var builder = new System.Text.StringBuilder();
            for (int i = 0; i < name.Length; i++)
            {
                if (i > 0 && char.IsUpper(name[i]) && !char.IsUpper(name[i - 1])) builder.Append(' ');
                builder.Append(name[i]);
            }
            return builder.ToString();
        }
    }
}
