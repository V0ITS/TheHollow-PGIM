using System.Collections.Generic;
using TheHollowBelow.Combat;
using TheHollowBelow.Enemies;
using TheHollowBelow.RPG;
using TheHollowBelow.Stage;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;

namespace TheHollowBelow.UI
{
    // Presentation partial of the existing owner: no new gameplay ledger, input module or persistent object.
    public sealed partial class Stage01HUD
    {
        private readonly Dictionary<string,Texture2D> art=new Dictionary<string,Texture2D>();
        private GUIStyle bodyStyle,titleStyle,smallStyle,buttonStyle,disabledButtonStyle,headingStyle;
        private readonly Dictionary<string,GUIStyle> panels=new Dictionary<string,GUIStyle>();
        private float hpTrail=-1,levelNoticeUntil;
        private int observedLevel,pauseSelection;
        private bool observedMenu;
        private Vector2 lastPointer;
        private AudioSource uiAudio;
        private AudioClip openSound,closeSound,confirmSound;
        private float memoryNoticeUntil;
        private string memoryNotice;
        private int memoryCueCount;
        private void MemoryPresentation()
        {
            var pickup=interaction.Current as TheHollowBelow.Memory.MemoryEchoPickup;
            if(pickup==null||pickup.Definition==null||!memory.IsCollected(pickup.Definition.Id)||Time.timeScale<=0)return;
            memoryNotice=pickup.Definition.DisplayName;memoryNoticeUntil=Time.time+3;
            Sound("ui_confirm");memoryCueCount++;
        }
        private static readonly Color Parchment=new Color(.92f,.88f,.77f),Gold=new Color(.76f,.59f,.32f),Blue=new Color(.4f,.71f,.8f);
        public string HealthText=>health==null?"":health.CurrentHP+" / "+health.MaxHP;
        public string EnergyText=>energy==null?"":energy.Current+" / "+energy.Maximum;
        public string ExperienceText=>rpg==null?"":rpg.AtMaxLevel?"MAX LEVEL":rpg.Experience+" / "+rpg.NextThreshold+" EXP";
        public string WeaponText=>rpg?.EquippedWeapon!=null?rpg.EquippedWeapon.DisplayName:"No weapon";
        public string PotionText=>rpg==null?"0":rpg.PotionQuantity.ToString();
        public string ObjectiveText=>stage==null?"":Status.ObjectiveText;
        public string InventorySlotText(int i){var slot=rpg?.Inventory[i];return slot?.Item==null?"Empty":slot.Item.DisplayName+" x"+slot.Quantity;}
        public LastWarden PresentedBoss=>stage is Stage04Progress fourth?fourth.Boss:stage is Stage05Progress fifth?fifth.Boss:null;
        public bool BossVisible=>PresentedBoss!=null&&PresentedBoss.Engaged&&!PresentedBoss.Health.IsDead&&!InventoryOpen&&!IsPaused&&!health.IsDead&&!Status.IsComplete&&!(stage is Stage05Progress finale&&finale.ChoicePending);
        public int PauseSelection=>pauseSelection;
        private bool Controller=>input!=null&&input.ControlScheme=="Gamepad";
        private bool DualShock=>Controller&&player.GetComponent<PlayerInput>().devices.Count>0&&player.GetComponent<PlayerInput>().devices[0] is DualShockGamepad;
        private string Hint(string keyboard,string ds,string generic)=>Controller?(DualShock?ds:generic):keyboard;
        private void ObservePresentation()
        {
            if(health==null)return;
            if(InventoryOpen&&!JournalOpen&&!Controller)
            {
                var actions=player.GetComponent<PlayerInput>().actions;var pointer=actions.FindAction("UI/Point",true).ReadValue<Vector2>();
                float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);var point=new Vector2(pointer.x/scale,(Screen.height-pointer.y)/scale);
                float x=(Screen.width/scale-1000)/2,y=(Screen.height/scale-550)/2;
                bool click=input.Pressed("UI/Click");
                if(click||(pointer-lastPointer).sqrMagnitude>1)for(int i=0;i<rpg.Inventory.Capacity;i++)if(new Rect(x+30+i%4*116,y+110+i/4*142,102,126).Contains(point))selectedSlot=i;
                lastPointer=pointer;
                if(click&&new Rect(x+515,y+446,450,38).Contains(point)){player.SuppressActionsThisFrame();rpg.TryEquip(selectedSlot);Sound("ui_confirm");}
            }
            float ratio=(float)health.CurrentHP/health.MaxHP;
            if(hpTrail<0||ratio>hpTrail)hpTrail=ratio;else hpTrail=Mathf.MoveTowards(hpTrail,ratio,Time.unscaledDeltaTime*.45f);
            if(rpg!=null){if(observedLevel>0&&rpg.Level>observedLevel)levelNoticeUntil=Time.unscaledTime+3;observedLevel=rpg.Level;}
            bool menu=IsPaused||InventoryOpen;
            if(menu!=observedMenu){Sound(menu?"ui_panel_open":"ui_panel_close");observedMenu=menu;}
        }
        private Texture2D Art(string name)
        {if(!art.TryGetValue(name,out var texture)){texture=Resources.Load<Texture2D>("HollowUI/"+name);art[name]=texture;}return texture;}
        private void Sound(string name)
        {
            if(uiAudio==null){uiAudio=gameObject.AddComponent<AudioSource>();uiAudio.playOnAwake=false;uiAudio.spatialBlend=0;uiAudio.volume=.18f;uiAudio.ignoreListenerPause=true;openSound=Resources.Load<AudioClip>("HollowUI/ui_panel_open");closeSound=Resources.Load<AudioClip>("HollowUI/ui_panel_close");confirmSound=Resources.Load<AudioClip>("HollowUI/ui_confirm");}
            uiAudio.volume=.18f*PresentationSettings.Sfx;
            var clip=name=="ui_panel_open"?openSound:name=="ui_panel_close"?closeSound:confirmSound;if(clip!=null)uiAudio.PlayOneShot(clip);
        }
        private void Styles()
        {
            if(bodyStyle!=null)return;
            bodyStyle=new GUIStyle(GUI.skin.label){fontSize=17,wordWrap=true,richText=false,padding=new RectOffset(0,0,0,0)};bodyStyle.normal.textColor=Parchment;
            smallStyle=new GUIStyle(bodyStyle){fontSize=14};smallStyle.normal.textColor=new Color(.73f,.73f,.7f);
            titleStyle=new GUIStyle(bodyStyle){fontSize=26,fontStyle=FontStyle.Bold};titleStyle.normal.textColor=Gold;
            headingStyle=new GUIStyle(bodyStyle){fontSize=16,fontStyle=FontStyle.Bold};headingStyle.normal.textColor=Gold;
            buttonStyle=new GUIStyle(bodyStyle){alignment=TextAnchor.MiddleCenter,border=new RectOffset(18,18,18,18),padding=new RectOffset(12,12,8,8)};
            buttonStyle.normal.background=Art("btn_standard_normal");buttonStyle.hover.background=Art("btn_standard_hover");buttonStyle.active.background=Art("btn_standard_pressed");
            buttonStyle.focused.background=Art("btn_standard_hover");
            disabledButtonStyle=new GUIStyle(buttonStyle);disabledButtonStyle.normal.background=Art("btn_standard_disabled");
        }
        private void Panel(Rect rect,string kind="panel_plain",int border=18)
        {if(!panels.TryGetValue(kind,out var style)){style=new GUIStyle{normal={background=Art(kind)},border=new RectOffset(border,border,border,border)};panels[kind]=style;}GUI.Box(rect,GUIContent.none,style);}
        private void Text(Rect rect,string text,GUIStyle style=null)=>GUI.Label(rect,text,style??bodyStyle);
        private void Icon(Rect rect,string name){var old=GUI.color;GUI.color=Parchment;GUI.DrawTexture(rect,Art(name),ScaleMode.ScaleToFit);GUI.color=old;}
        private void Fill(Rect rect,Color tint){var old=GUI.color;GUI.color=tint;GUI.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=old;}
        private bool Button(Rect rect,string text,bool selected=false)
        {
            var old=GUI.backgroundColor;if(selected)GUI.backgroundColor=new Color(1.4f,1.2f,.75f);
            bool clicked=GUI.Button(rect,(selected?">  ":"")+text,buttonStyle);GUI.backgroundColor=old;
            if(clicked){player.SuppressActionsThisFrame();Sound("ui_confirm");}return clicked;
        }
        private void Bar(Rect rect,float value,string fill,float trail=-1)
        {
            Panel(rect,"bar_frame",12);var inner=new Rect(rect.x+8,rect.y+4,rect.width-16,rect.height-8);
            if(trail>value)Fill(new Rect(inner.x,inner.y,inner.width*trail,inner.height),new Color(.62f,.44f,.28f));
            GUI.BeginGroup(new Rect(inner.x,inner.y,inner.width*Mathf.Clamp01(value),inner.height));GUI.DrawTexture(new Rect(0,0,inner.width,inner.height),Art(fill));GUI.EndGroup();
        }
        private string ItemIcon(ItemDefinition item)=>item==null?"shield":item.Kind==ItemKind.Consumable?"potion":item.WeaponStyle!=null&&item.WeaponStyle.presentation==WeaponStyle.BattleAxe?"attack":"sword";
        private string Category(ItemDefinition item)=>item==null?"":item.Kind==ItemKind.Consumable?"Consumable":item.WeaponStyle==null?"Sword":item.WeaponStyle.presentation==WeaponStyle.BattleAxe?"Battle Axe":item.WeaponStyle.presentation.ToString();
        private void DrawDarkUI()
        {
            if(health==null||rpg?.Inventory==null)return;Styles();
            var previous=GUI.matrix;var oldColor=GUI.color;
            float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);GUI.matrix=Matrix4x4.Scale(Vector3.one*scale);
            float w=Screen.width/scale,h=Screen.height/scale;
            try
            {
                Panel(new Rect(20,20,310,154));
                Text(new Rect(38,32,210,24),"ETHAN  /  LEVEL "+rpg.Level,headingStyle);
                Icon(new Rect(38,58,16,16),"heart");Text(new Rect(60,57,248,22),"HEALTH                    "+HealthText,smallStyle);
                Bar(new Rect(36,80,278,25),(float)health.CurrentHP/health.MaxHP,"bar_fill_hp",hpTrail);
                Text(new Rect(38,108,270,21),"ECHO ENERGY                 "+EnergyText,smallStyle);
                Bar(new Rect(36,132,278,18),energy==null?0:(float)energy.Current/energy.Maximum,"bar_fill_mp");
                Fill(new Rect(38,161,274,3),new Color(.16f,.16f,.17f));Fill(new Rect(38,161,274*(rpg.AtMaxLevel?1:(float)rpg.Experience/rpg.NextThreshold),3),Gold);
                Text(new Rect(38,178,290,22),ExperienceText,smallStyle);
                if(health.IsDead||health.CurrentHP<=health.MaxHP*.25f)Text(new Rect(38,203,290,25),health.IsDead?"FALLEN — RETURN TO THE FLAME":"LOW HEALTH — SEEK SHELTER",headingStyle);
                Panel(new Rect(w-330,20,310,134));Text(new Rect(w-312,34,274,23),"THE PATH AHEAD",headingStyle);
                Text(new Rect(w-312,61,274,48),ObjectiveText);Text(new Rect(w-312,115,274,30),Status.ProgressText,smallStyle);
                Text(new Rect(w-330,163,310,36),Status.Title,smallStyle);
                Panel(new Rect(w-330,h-145,310,125));Icon(new Rect(w-312,h-128,42,42),ItemIcon(rpg.EquippedWeapon));
                Text(new Rect(w-260,h-128,216,24),WeaponText,headingStyle);Text(new Rect(w-260,h-102,216,20),Category(rpg.EquippedWeapon),smallStyle);
                Icon(new Rect(w-310,h-70,28,28),"potion");Text(new Rect(w-270,h-70,225,24),PotionText+"  Healing Potions  ["+Hint("Q","Triangle","North")+"]",smallStyle);
                Text(new Rect(w-310,h-39,270,20),Hint("Tab","Touchpad","Select")+"  Inventory & Equipment",smallStyle);
                Text(new Rect(24,h-48,620,26),Hint("LMB  Attack   RMB  ","R2  Attack   R1  ","RT  Attack   RB  ")+player.HeavyName+Hint("   F  Parry","   L1  Parry","   LB  Parry"),smallStyle);
                Text(new Rect(24,h-27,700,22),Hint("Space  Dodge   Esc  Pause   R  ","Cross  Dodge   Options  Pause   L2  ","South  Dodge   Start  Pause   LT  ")+(energy!=null&&energy.CounterUnlocked?(energy.Current>=energy.CounterCost&&energy.CooldownRemaining<=0?"Echo Counter ready":"Echo Counter recovering / energy required"):"Echo Counter locked"),smallStyle);
                if(!IsPaused&&!health.IsDead&&interaction.Current!=null){Panel(new Rect(20,h-135,530,67),"tooltip",14);Text(new Rect(38,h-121,490,46),"["+Hint("E","Square","West")+"]  "+interaction.Current.Prompt);}
                if(Status.FeedbackVisible&&!InventoryOpen&&!IsPaused){Panel(new Rect((w-540)/2,h-225,540,69),"tooltip",14);Text(new Rect((w-504)/2,h-211,504,45),Status.Feedback,smallStyle);}
                if(Time.unscaledTime<levelNoticeUntil)Text(new Rect(w/2-140,160,280,30),"LEVEL "+rpg.Level+" REACHED",titleStyle);
                if(Time.time<memoryNoticeUntil&&!IsPaused&&!InventoryOpen&&!health.IsDead){Panel(new Rect(w/2-230,205,460,64),"tooltip",14);Text(new Rect(w/2-212,216,424,44),"JOURNAL UPDATED — "+memoryNotice,smallStyle);}
                if(BossVisible){var boss=PresentedBoss;float x=(w-490)/2;Text(new Rect(x,27,490,26),boss.BossName+" — "+boss.PhaseName,headingStyle);Bar(new Rect(x,58,490,25),(float)boss.Health.CurrentHP/boss.Health.MaxHP,"bar_fill_hp");Text(new Rect(x,87,490,36),boss.Health.CurrentHP+" / "+boss.Health.MaxHP+"   "+boss.Cue,smallStyle);}
                if(InventoryOpen)DrawDarkInventory(w,h);
                else DrawDarkModal(w,h);
            }
            finally{GUI.matrix=previous;GUI.color=oldColor;}
        }
        private void DrawDarkInventory(float w,float h)
        {
            float x=(w-1000)/2,y=(h-550)/2;Fill(new Rect(0,0,w,h),new Color(0,0,0,.65f));Panel(new Rect(x,y,1000,550),"panel_ornate",26);
            Icon(new Rect(x+30,y+25,30,30),JournalOpen?"scroll":"shield");Text(new Rect(x+74,y+22,700,40),JournalOpen?"MEMORY JOURNAL":"INVENTORY & EQUIPMENT",titleStyle);
            Text(new Rect(x+30,y+65,910,25),JournalOpen?"Recovered voices of the Hollow":"Sword  /  Greatsword  /  Battle Axe    —    owned equipment only",smallStyle);
            if(Button(new Rect(x+845,y+22,125,38),"Close")){InventoryOpen=JournalOpen=false;SetPaused(false);return;}
            if(JournalOpen)
            {
                int first=Mathf.Max(0,selectedEcho-8);
                for(int i=first;i<Mathf.Min(memory.Count,first+9);i++)if(Button(new Rect(x+30,y+106+(i-first)*39,285,35),memory.GetEcho(i).DisplayName,i==selectedEcho)){selectedEcho=i;journalScroll=Vector2.zero;}
                Panel(new Rect(x+335,y+106,630,370),"panel_inset",14);
                float height=Mathf.Max(330,bodyStyle.CalcHeight(new GUIContent(JournalText),560));
                journalScroll=GUI.BeginScrollView(new Rect(x+355,y+124,590,330),journalScroll,new Rect(0,0,560,height));Text(new Rect(0,0,560,height),JournalText);GUI.EndScrollView();
                if(Button(new Rect(x+30,y+488,935,38),"Back to Inventory  ["+Hint("Enter","Cross","South")+"]"))JournalOpen=false;
                return;
            }
            for(int i=0;i<rpg.Inventory.Capacity;i++)
            {
                var slot=rpg.Inventory[i];var rect=new Rect(x+30+(i%4)*116,y+110+(i/4)*142,102,126);
                GUI.DrawTexture(rect,Art(i==selectedSlot?"slot_selected":"slot_empty"));
                Text(new Rect(rect.x+8,rect.y+6,20,18),(i+1).ToString(),smallStyle);
                if(slot.Item!=null){Icon(new Rect(rect.x+28,rect.y+14,46,46),ItemIcon(slot.Item));Text(new Rect(rect.x+7,rect.y+66,90,42),slot.Item.DisplayName,smallStyle);Text(new Rect(rect.x+8,rect.y+108,90,18),i==rpg.Inventory.EquippedSlot?"EQUIPPED":"x"+slot.Quantity,smallStyle);}
                else Text(new Rect(rect.x+20,rect.y+48,70,24),"Empty",smallStyle);
            }
            Panel(new Rect(x+515,y+110,450,115),"panel_inset",14);Icon(new Rect(x+533,y+129,48,48),ItemIcon(rpg.EquippedWeapon));Text(new Rect(x+599,y+125,344,27),"EQUIPPED",headingStyle);Text(new Rect(x+599,y+153,344,27),WeaponText);Text(new Rect(x+533,y+191,402,25),Category(rpg.EquippedWeapon)+"  /  Attack "+player.GetComponent<TheHollowBelow.Player.PlayerStats>().Attack,smallStyle);
            var selected=rpg.Inventory[selectedSlot];var item=selected?.Item;
            Panel(new Rect(x+515,y+242,450,192),"tooltip",14);
            Text(new Rect(x+535,y+258,410,30),item==null?"Select an item":item.DisplayName,headingStyle);
            Text(new Rect(x+535,y+291,410,81),item==null?"Arrow keys / D-pad select slots in numbered order. Confirm equips the selected weapon.":item.Description);
            Text(new Rect(x+535,y+382,410,43),item==null?"":Category(item)+"  /  Quantity "+selected.Quantity+(item.Kind==ItemKind.Weapon?"  /  Attack bonus +"+item.AttackBonus:"  /  Healing "+item.Healing),smallStyle);
            if(item!=null&&item.Kind==ItemKind.Weapon)GUI.Box(new Rect(x+515,y+446,450,38),selectedSlot==rpg.Inventory.EquippedSlot?"Equipped":"Equip  ["+Hint("Enter","Cross","South")+"]",selectedSlot==rpg.Inventory.EquippedSlot?disabledButtonStyle:buttonStyle);
            if(Button(new Rect(x+30,y+412,450,46),"Memory Journal  ("+memory.Count+")",selectedSlot==rpg.Inventory.Capacity)){JournalOpen=true;selectedEcho=0;journalScroll=Vector2.zero;}
            Text(new Rect(x+30,y+494,935,32),"Navigate: "+Hint("Arrow keys","D-pad / Left stick","D-pad / Left stick")+"     Confirm: "+Hint("Enter","Cross","South")+"     Close: "+Hint("Tab / Escape","Touchpad / Circle","Select / East"),smallStyle);
        }
        private void DrawDarkModal(float w,float h)
        {
            var finale=stage as Stage05Progress;
            if(finale!=null&&(finale.ChoicePending||finale.IsComplete))
            {
                float x=(w-780)/2,y=(h-460)/2;Fill(new Rect(0,0,w,h),new Color(0,0,0,.65f));Panel(new Rect(x,y,780,460),"panel_ornate",26);
                Text(new Rect(x+28,y+25,724,60),(finale.IsComplete?"JOURNEY COMPLETE — ":"FINAL CHOICE — ")+Stage05Progress.EndingTitle(finale.IsComplete?finale.Ending:finale.PendingEnding),titleStyle);
                Text(new Rect(x+28,y+100,724,140),finale.Revelation);Text(new Rect(x+28,y+250,724,120),finale.IsComplete?finale.EndingText:Stage05Progress.Consequence(finale.PendingEnding));
                if(finale.IsComplete){if(Button(new Rect(x+28,y+394,724,40),"Restart Stage"))Restart();}
                else {if(Button(new Rect(x+28,y+394,350,40),"Confirm ["+Hint("Enter","Cross","South")+"]"))finale.ConfirmChoice();if(Button(new Rect(x+402,y+394,350,40),"Cancel ["+Hint("Escape","Circle","East")+"]"))finale.CancelChoice();}return;
            }
            if(!IsPaused&&!health.IsDead&&(worldMode||!Status.IsComplete))return;
            float px=(w-520)/2,py=(h-300)/2;Fill(new Rect(0,0,w,h),new Color(0,0,0,.6f));Panel(new Rect(px,py,520,300),"panel_ornate",26);
            bool complete=!worldMode&&Status.IsComplete;
            Text(new Rect(px+28,py+27,464,45),complete?"PATH COMPLETED":health.IsDead?"YOU HAVE FALLEN":"PAUSED",titleStyle);
            Text(new Rect(px+28,py+80,464,42),complete?"The path ahead leads deeper into the Hollow.":health.IsDead?"Return to the last flame.":"The Hollow waits.");
            if(Button(new Rect(px+28,py+142,464,42),complete?"Restart Stage":health.IsDead?"Respawn":"Resume",pauseSelection==0)) {if(complete)Restart();else if(health.IsDead)Respawn();else SetPaused(false);}
            if(complete){if(StageTravel.NextTitle(Status)!=null&&Button(new Rect(px+28,py+198,464,42),"Continue to "+StageTravel.NextTitle(Status)+" ["+Hint("E","Square","West")+"]"))StageTravel.TryContinue(Status);}
            else if(!health.IsDead&&Button(new Rect(px+28,py+198,464,42),"Restart Stage",pauseSelection==1))Restart();
            Text(new Rect(px+28,py+258,464,23),Hint("Arrows / Enter   ·   Escape to resume","D-pad / Cross   ·   Circle to resume","D-pad / South   ·   East to resume"),smallStyle);
        }
    }
}
