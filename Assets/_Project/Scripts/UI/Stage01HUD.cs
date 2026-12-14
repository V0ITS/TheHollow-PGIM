using TheHollowBelow.Combat;
using TheHollowBelow.Player;
using TheHollowBelow.Stage;
using TheHollowBelow.RPG;
using TheHollowBelow.Memory;
using UnityEngine;

namespace TheHollowBelow.UI
{
    [DefaultExecutionOrder(-200)]
    public sealed partial class Stage01HUD : MonoBehaviour
    {
        [SerializeField] private MonoBehaviour stage;
        private IStageStatus Status => (IStageStatus)stage;
        private PlayerCombat player;
        private Health health;
        private PlayerInputHandler input;
        private StageInteraction interaction;
        private PlayerRpg rpg;
        private PlayerMemory memory;
        private EchoEnergy energy;
        private int selectedEcho;
        private Vector2 journalScroll;
        public bool JournalOpen { get; private set; }
        private const string ForgottenPromise = "\n\nJanji yang Terlupakan — Ethan, setelah sang Warden\nIa menahan kegelapan di bawah. Aku bisa memahami ketakutan di balik penjagaannya tanpa menyerahkan pilihanku kepadanya. Melindungi dunia tidak harus berarti memilihkan jalan bagi semua orang yang datang sesudahnya.";
        private MemoryEchoDefinition journalEcho;
        private bool journalAftermath;
        private string journalText;
        private static string CategoryLabel(EchoCategory c) => c == EchoCategory.Ability ? "Echo Kemampuan" : c == EchoCategory.Puzzle ? "Echo Teka-teki" : c == EchoCategory.Story ? "Echo Cerita" : "Echo Kisah";
        public string JournalText
        {
            get
            {
                // Entry 0 is the chronicle; the recovered echoes follow it.
                if (selectedEcho == 0) return StoryText;
                var echo = memory != null ? memory.GetEcho(selectedEcho - 1) : null;
                bool aftermath = echo != null && echo.Id == "echo.archive.last-guardian" && stage is Stage04Progress sanctum && sanctum.BossDefeated;
                if (journalText != null && journalEcho == echo && journalAftermath == aftermath) return journalText;
                journalEcho = echo; journalAftermath = aftermath;
                // Definitions are immutable authored content during play; derive context from restored authority.
                return journalText = echo == null ? "Belum ada memori yang dipulihkan." : echo.DisplayName + "\n" + CategoryLabel(echo.Category) + " | " + echo.Source +
                    (string.IsNullOrWhiteSpace(echo.CharacterValue) ? "" : "\n\nNILAI KARAKTER: " + echo.CharacterValue.ToUpperInvariant() + "\nPelajaran: " + echo.Lesson) +
                    "\n\n" + echo.Description + "\n\n" + echo.Lore +
                    (string.IsNullOrWhiteSpace(echo.Reflection) ? "" : "\n\nRenungan Ethan\n" + echo.Reflection) +
                    (aftermath ? ForgottenPromise : "") +
                    (string.IsNullOrWhiteSpace(echo.AbilityUnlockId) ? "" : "\n\nTerbuka: " + echo.AbilityUnlockId);
            }
        }
        private int selectedSlot;
        private bool navigationHeld;
        public bool InventoryOpen { get; private set; }
        public int SelectedSlot => selectedSlot;
        public bool IsPaused { get; private set; }
        private bool worldMode;
        // True while an IMGUI menu needs the mouse cursor (pause, inventory, death, completion or the final choice).
        public bool MenuVisible => IsPaused || InventoryOpen || ShrineMenuOpen || EchoPageOpen || (health != null && health.IsDead) ||
            (stage is Stage05Progress finale && finale.ChoicePending) || (stage != null && Status.IsComplete && (!worldMode || stage is Stage05Progress));
        public void BindWorld(IStageStatus status)
        {
            stage = status as MonoBehaviour;
            if(stage == null)throw new System.ArgumentException("World HUD requires a stage component.");
            worldMode = true; Awake();
        }
        private void Awake()
        {
            if(interaction!=null)interaction.OnInteracted-=MemoryPresentation;
            player = Status.Player; health = player.GetComponent<Health>(); input = player.GetComponent<PlayerInputHandler>();
            interaction = player.GetComponent<StageInteraction>();
            rpg = player.GetComponent<PlayerRpg>();
            memory = player.GetComponent<PlayerMemory>(); energy = player.GetComponent<EchoEnergy>();
            BindGameplayAudio();
            if(isActiveAndEnabled){interaction.OnInteracted-=MemoryPresentation;interaction.OnInteracted+=MemoryPresentation;}
        }
        private void OnEnable(){BindGameplayAudio();if(interaction!=null){interaction.OnInteracted-=MemoryPresentation;interaction.OnInteracted+=MemoryPresentation;}}
        private void Update()
        {
            ObservePresentation();
            ObservePolish();
            ObserveGameplayAudio();
            if (TheHollowBelow.Save.SaveSystem.Restoring || TheHollowBelow.Save.SaveSystem.SceneLoading) return;
            ObserveChapters();
            ObserveBossIntro();
            if (UpdatePrologue()) return;
            UpdateWake();
            if (UpdateEchoVision()) return;
            if (stage is Stage05Progress finale && finale.ChoicePending)
            {
                var submit = player.GetComponent<UnityEngine.InputSystem.PlayerInput>().actions.FindAction("UI/Submit",true);
                finale.ObserveConfirmationRelease(submit.IsPressed());
                if (input.Pressed("UI/Cancel") || input.Pressed("UI/Pause")) finale.CancelChoice();
                else if (input.Pressed("UI/Submit")) finale.ConfirmChoice();
                return;
            }
            if (Status.IsComplete && (!worldMode || stage is Stage05Progress))
            {
                if(worldMode && stage is Stage05Progress)Time.timeScale=0;
                if(stage is Stage05Progress epilogue && EpiloguePlaying(epilogue)){ if(input.Pressed("UI/Submit"))AdvanceEpilogue(); return; }
                if (StageTravel.IsLoading) return;
                if (StageTravel.NextTitle(Status) != null && input.Pressed("Gameplay/Interact")) StageTravel.TryContinue(Status);
                else if (input.Pressed("UI/Submit") && (!(stage is Stage05Progress completed) || completed.CanRestartFromInput)) Restart();
                return;
            }
            if (ShrineMenuOpen) { UpdateShrineMenu(); return; }
            if (InventoryOpen)
            {
                if (health.IsDead || input.Pressed("UI/Inventory") || input.Pressed("UI/Cancel") || input.Pressed("UI/Pause"))
                { InventoryOpen = JournalOpen = false; SetPaused(false); return; }
                Vector2 navigation = player.GetComponent<UnityEngine.InputSystem.PlayerInput>().actions.FindAction("UI/Navigate", true).ReadValue<Vector2>();
                bool held = navigation.sqrMagnitude > .25f;
                if (JournalOpen && Mathf.Abs(navigation.x) > .5f)
                    journalScroll.y = Mathf.Max(0, journalScroll.y + navigation.x * 220 * Time.unscaledDeltaTime);
                if (held && !navigationHeld)
                {
                    int delta = Mathf.Abs(navigation.x) > Mathf.Abs(navigation.y) ? (navigation.x > 0 ? 1 : -1) : (navigation.y < 0 ? 1 : -1);
                    if (JournalOpen)
                    {
                        if (Mathf.Abs(navigation.y) > .5f)
                        {
                            int count = memory.Count + 1;
                            selectedEcho = (selectedEcho + delta + count) % count; journalScroll = Vector2.zero; Sound("ui_page_turn");
                        }
                    }
                    else
                    {
                        int count = rpg.Inventory.Capacity + (memory != null ? 1 : 0);
                        selectedSlot = (selectedSlot + delta + count) % count; Sound("ui_select_move");
                    }
                }
                navigationHeld = held;
                if (input.Pressed("UI/Submit"))
                {
                    if (JournalOpen) { JournalOpen = false; Sound("ui_tab_switch"); }
                    else if (selectedSlot == rpg.Inventory.Capacity) { JournalOpen = true; selectedEcho = 0; journalScroll = Vector2.zero; Sound("ui_tab_switch"); }
                    else TryEquipSelected();
                }
                return;
            }
            if (rpg != null && !health.IsDead && !IsPaused && input.Pressed("UI/Inventory"))
            { InventoryOpen = true; navigationHeld = false; SetPaused(true); return; }
            if (IsPaused) { UpdatePauseMenu(); return; }
            if (input.Pressed("UI/Pause") && !health.IsDead) OpenPauseMenu();
            else if (health.IsDead && input.Pressed("UI/Submit")) Respawn();
        }
        public void SetPaused(bool value)
        {
            if ((!worldMode && Status.IsComplete) || (stage is Stage05Progress finale && (finale.ChoicePending || finale.IsComplete))) return;
            IsPaused = value; player.SuppressActionsThisFrame(); Time.timeScale = value ? 0 : 1;
        }
        public void Respawn() { SetPaused(false); player.GetComponent<PlayerRespawn>().Respawn(); }
        public void Restart() { if (StageTravel.IsLoading) return; InventoryOpen = JournalOpen = false; IsPaused = false; selectedSlot = selectedEcho = 0; if(worldMode)Time.timeScale=1; Status.RestartStage(); }
        private void OnDisable() { DisableGameplayAudio();if(interaction!=null)interaction.OnInteracted-=MemoryPresentation;if(uiAudio!=null)uiAudio.Stop();memoryNoticeUntil=0;if (!worldMode && (IsPaused || (stage != null && Status.IsComplete))) Time.timeScale = 1; }
        private void OnGUI()
        { DrawDarkUI(); }
        private void LegacyPresentationReference()
        {
            if (health == null) return;
            float scale = Mathf.Min(Screen.width / 960f, Screen.height / 600f);
            Matrix4x4 previous = GUI.matrix; GUI.matrix = Matrix4x4.Scale(Vector3.one * scale);
            float width = Screen.width / scale, height = Screen.height / scale;
            GUI.Box(new Rect(12, 12, 440, 142), Status.Title);
            GUI.Label(new Rect(24, 38, 420, 24), $"Ethan HP: {health.CurrentHP}/{health.MaxHP} | {(rpg != null ? rpg.EquippedWeapon?.DisplayName : "Rusty Sword")}");
            GUI.Label(new Rect(24, 64, 420, 24), $"{player.HeavyName}: {player.SpecialRemaining:F1}s | Dodge: {player.DodgeRemaining:F1}s | Parry: {player.GetComponent<ParrySystem>().CooldownRemaining:F1}s");
            GUI.Label(new Rect(24, 90, 420, 24), "Tujuan: " + Status.ObjectiveText);
            GUI.Label(new Rect(24, 116, 420, 24), Status.ProgressText);
            if (Status.FeedbackVisible) GUI.Box(new Rect(12, height - 144, width - 24, 76), Status.Feedback, new GUIStyle(GUI.skin.box) { wordWrap = true });
            if (!IsPaused && !health.IsDead && (worldMode || !Status.IsComplete) && interaction.Current != null)
                GUI.Box(new Rect((width - 440) / 2, height - 62, 440, 32), interaction.Current.InputPrompt);
            GUI.Label(new Rect(12, height - 28, width - 24, 24), "LMB/R2 Attack | RMB/R1 " + player.HeavyName + " | Space/Cross Dodge | F/L1 Parry | Esc/Options Pause");
            if (rpg != null)
            {
                GUI.Box(new Rect(12, 158, 440, 60), $"Level {rpg.Level} | EXP {(rpg.AtMaxLevel ? "MAX" : rpg.Experience + "/" + rpg.NextThreshold)} | Potions: {rpg.PotionQuantity}");
                GUI.Label(new Rect(24, 184, 420, 24), "Tab/Touchpad: Inventory | Q/Triangle: Healing Potion");
            }
            if (energy != null)
                GUI.Box(new Rect(12, 222, 440, 52), $"Echo Energy: {energy.Current}/{energy.Maximum}\nR / L2: Echo Counter ({energy.CounterCost}) | {(energy.CounterUnlocked ? energy.CooldownRemaining.ToString("F1") + "s" : "Find guardian memory")}");
            if (InventoryOpen) { if (JournalOpen) DrawJournal(width, height); else DrawInventory(width, height); }
            else if (stage is Stage05Progress endingStage && (endingStage.ChoicePending || endingStage.IsComplete))
            {
                float x = (width-680)/2, y = (height-340)/2;
                var wrap = new GUIStyle(GUI.skin.label) { wordWrap = true };
                GUI.Box(new Rect(x,y,680,340),endingStage.IsComplete ? "PERJALANAN SELESAI — " + Stage05Progress.EndingTitle(endingStage.Ending) : "PILIHAN TERAKHIR — " + Stage05Progress.EndingTitle(endingStage.PendingEnding));
                GUI.Label(new Rect(x+20,y+36,640,110),endingStage.Revelation,wrap);
                GUI.Label(new Rect(x+20,y+150,640,100),endingStage.IsComplete ? endingStage.EndingText : Stage05Progress.Consequence(endingStage.PendingEnding),wrap);
                if (endingStage.IsComplete)
                { if (GUI.Button(new Rect(x+20,y+280,640,36),"Restart Stage 5 from arrival — Enter / Cross")) Restart(); }
                else
                {
                    if (GUI.Button(new Rect(x+20,y+280,310,36),"Confirm — Enter / Cross")) endingStage.ConfirmChoice();
                    if (GUI.Button(new Rect(x+350,y+280,310,36),"Cancel — Escape / Circle")) endingStage.CancelChoice();
                }
            }
            else if ((!worldMode && Status.IsComplete) || IsPaused || health.IsDead)
            {
                float x = (width - 460) / 2, y = (height - 200) / 2;
                GUI.Box(new Rect(x, y, 460, 200), !worldMode && Status.IsComplete ? Status.Title + " TUNTAS" : health.IsDead ? "PERMAINAN BERAKHIR" : "JEDA");
                if (!worldMode && Status.IsComplete)
                {
                    GUI.Label(new Rect(x + 20, y + 40, 420, 28), "Jalan di depan mengarah lebih dalam ke Hollow.");
                    if (GUI.Button(new Rect(x + 20, y + 85, 420, 36), "Restart Stage — Enter / Cross")) Restart();
                    if (StageTravel.NextTitle(Status) != null && GUI.Button(new Rect(x + 20, y + 132, 420, 36),
                        StageTravel.IsLoading ? "Memuat..." : "Lanjut ke " + StageTravel.NextTitle(Status) + " — E / Square")) StageTravel.TryContinue(Status);
                }
                else
                {
                    if (GUI.Button(new Rect(x + 20, y + 45, 420, 36), health.IsDead ? "Respawn — Enter / Cross" : "Resume — Escape / Options / Circle"))
                    { if (health.IsDead) Respawn(); else SetPaused(false); }
                    if (!health.IsDead && GUI.Button(new Rect(x + 20, y + 100, 420, 36), "Ulangi tahap")) Restart();
                }
            }
            var encounter = stage is Stage04Progress sanctum ? sanctum.Boss : stage is Stage05Progress heart ? heart.Boss : null;
            if (encounter != null && !InventoryOpen && !IsPaused && !Status.IsComplete && !health.IsDead && !(stage is Stage05Progress pending && pending.ChoicePending) && (encounter.Engaged || encounter.Health.IsDead))
            {
                var boss = encounter; float x = width - 472;
                GUI.Box(new Rect(x,12,460,112), boss.BossName + " — " + boss.PhaseName);
                GUI.Label(new Rect(x+12,38,436,24), $"HP: {boss.Health.CurrentHP}/{boss.Health.MaxHP}");
                GUI.Box(new Rect(x+12,65,436,12), "");
                Color tint = GUI.color; GUI.color = boss.Phase == 1 ? Color.cyan : new Color(1,.65f,.25f);
                GUI.DrawTexture(new Rect(x+14,67,432f*boss.Health.CurrentHP/boss.Health.MaxHP,8),Texture2D.whiteTexture); GUI.color = tint;
                GUI.Label(new Rect(x+12,82,436,24),boss.Cue);
            }
            GUI.matrix = previous;
        }
        private void DrawInventory(float width, float height)
        {
            float x = (width - 500) / 2, y = (height - 400) / 2;
            GUI.Box(new Rect(x, y, 500, 400), "INVENTORY — Tab/Touchpad or Escape/Circle to close");
            for (int i = 0; i < rpg.Inventory.Capacity; i++)
            {
                var slot = rpg.Inventory[i];
                string label = slot.Item == null ? "Kosong" : slot.Item.DisplayName + " x" + slot.Quantity;
                if (i == rpg.Inventory.EquippedSlot) label += " [Dipakai]";
                if (i == selectedSlot) label = "> " + label;
                if (GUI.Button(new Rect(x + 16, y + 30 + i * 28, 468, 26), label)) selectedSlot = i;
            }
            if (memory != null && GUI.Button(new Rect(x + 16, y + 258, 468, 28),
                (selectedSlot == rpg.Inventory.Capacity ? "> " : "") + $"Memory Journal ({memory.Count}) — Enter / Cross"))
            { JournalOpen = true; selectedEcho = 0; journalScroll = Vector2.zero; }
            var selected = rpg.Inventory[selectedSlot]?.Item;
            GUI.Label(new Rect(x + 16, y + 294, 468, 48), selected != null ? selected.Description : "Select a slot or Journal using arrows/D-pad.");
            if (selected != null && selected.Kind == ItemKind.Weapon && GUI.Button(new Rect(x + 16, y + 350, 468, 30), "Equip — Enter / Cross")) rpg.TryEquip(selectedSlot);
        }
        private void DrawJournal(float width, float height)
        {
            float x = (width - 680) / 2, y = (height - 420) / 2;
            GUI.Box(new Rect(x, y, 680, 420), "MEMORY JOURNAL — Up/Down: select | Left/Right: scroll lore");
            int first = Mathf.Max(0, selectedEcho - 9);
            for (int i = first; i < Mathf.Min(memory.Count, first + 10); i++)
                if (GUI.Button(new Rect(x + 12, y + 34 + (i - first) * 30, 230, 28),
                    (selectedEcho == i ? "> " : "") + memory.GetEcho(i).DisplayName)) { selectedEcho = i; journalScroll = Vector2.zero; }
            var style = new GUIStyle(GUI.skin.label) { wordWrap = true };
            float textHeight = Mathf.Max(330, style.CalcHeight(new GUIContent(JournalText), 388));
            journalScroll = GUI.BeginScrollView(new Rect(x + 252, y + 34, 416, 330), journalScroll, new Rect(0, 0, 388, textHeight));
            GUI.Label(new Rect(0, 0, 388, textHeight), JournalText, style); GUI.EndScrollView();
            if (GUI.Button(new Rect(x + 12, y + 378, 656, 30), "Back to Inventory — Enter / Cross")) JournalOpen = false;
        }
    }
}
