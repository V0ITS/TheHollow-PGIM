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
        // Emberhold UI sounds share one synth room, so menus stay coherent; gains balance the quieter cues.
        private readonly Dictionary<string,AudioClip> uiClips=new Dictionary<string,AudioClip>();
        private static readonly Dictionary<string,float> UiGain=new Dictionary<string,float>{{"ui_hover",.45f},{"ui_scroll_tick",.7f},{"ui_select_move",.75f},{"ui_page_turn",.8f},{"ui_level_up",1.25f},{"ui_success_var_1",1.1f},{"ui_error",.85f}};
        private int uiSoundCount;private string lastUiSound;private int observedNotice=-1;
        private float memoryNoticeUntil;
        private string memoryNotice;
        private int memoryCueCount;
        private void MemoryPresentation()
        {
            var pickup=interaction.Current as TheHollowBelow.Memory.MemoryEchoPickup;
            if(pickup==null||pickup.Definition==null||!memory.IsCollected(pickup.Definition.Id)||Time.timeScale<=0)return;
            memoryNotice=pickup.Definition.DisplayName;memoryNoticeUntil=Time.time+3;
            Sound("ui_notification");memoryCueCount++;
        }
        private static readonly Color Parchment=new Color(.92f,.88f,.77f),Gold=new Color(.76f,.59f,.32f),Blue=new Color(.4f,.71f,.8f);
        public string HealthText=>health==null?"":health.CurrentHP+" / "+health.MaxHP;
        public string EnergyText=>energy==null?"":energy.Current+" / "+energy.Maximum;
        public string ExperienceText=>rpg==null?"":rpg.AtMaxLevel?"LEVEL MAKSIMAL":rpg.Experience+" / "+rpg.NextThreshold+" EXP";
        public string WeaponText=>rpg?.EquippedWeapon!=null?rpg.EquippedWeapon.DisplayName:"Tanpa senjata";
        public string PotionText=>rpg==null?"0":rpg.PotionQuantity.ToString();
        public string ObjectiveText=>stage==null?"":Status.ObjectiveText;
        public string InventorySlotText(int i){var slot=rpg?.Inventory[i];return slot?.Item==null?"Kosong":slot.Item.DisplayName+" x"+slot.Quantity;}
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
                if(click||(pointer-lastPointer).sqrMagnitude>1)for(int i=0;i<rpg.Inventory.Capacity;i++)if(new Rect(x+30+i%4*116,y+110+i/4*142,102,126).Contains(point)&&selectedSlot!=i){selectedSlot=i;Sound(click?"ui_select_move":"ui_hover");}
                lastPointer=pointer;
                if(click&&new Rect(x+515,y+446,450,38).Contains(point)){player.SuppressActionsThisFrame();TryEquipSelected();}
            }
            float ratio=(float)health.CurrentHP/health.MaxHP;
            if(hpTrail<0||ratio>hpTrail)hpTrail=ratio;else hpTrail=Mathf.MoveTowards(hpTrail,ratio,Time.unscaledDeltaTime*.45f);
            if(rpg!=null){if(observedLevel>0&&rpg.Level>observedLevel){levelNoticeUntil=Time.unscaledTime+3;Sound("ui_level_up");}observedLevel=rpg.Level;}
            NoticeSound();
            bool menu=IsPaused||InventoryOpen;
            if(menu!=observedMenu){Sound(menu?"ui_panel_open":"ui_panel_close");observedMenu=menu;}
        }
        private Texture2D Art(string name)
        {if(!art.TryGetValue(name,out var texture)){texture=Resources.Load<Texture2D>("HollowUI/"+name);art[name]=texture;}return texture;}
        private void Sound(string name)
        {
            if(uiAudio==null){uiAudio=gameObject.AddComponent<AudioSource>();uiAudio.playOnAwake=false;uiAudio.spatialBlend=0;uiAudio.ignoreListenerPause=true;}
            if(!uiClips.TryGetValue(name,out var clip)){clip=Resources.Load<AudioClip>("HollowUI/"+name);uiClips[name]=clip;}
            if(clip==null)return;
            uiAudio.volume=.18f*PresentationSettings.Sfx;uiAudio.PlayOneShot(clip,UiGain.TryGetValue(name,out float gain)?gain:1);
            uiSoundCount++;lastUiSound=name;
        }
        // Shrine saves, travel, quests and failures all arrive through SaveSystem.Notify.
        private void NoticeSound()
        {
            if(observedNotice<0){observedNotice=TheHollowBelow.Save.SaveSystem.NoticeSerial;return;}
            if(observedNotice==TheHollowBelow.Save.SaveSystem.NoticeSerial)return;
            observedNotice=TheHollowBelow.Save.SaveSystem.NoticeSerial;
            string title=TheHollowBelow.Save.SaveSystem.NoticeTitle??"";
            Sound(!TheHollowBelow.Save.SaveSystem.NoticeSuccess?"ui_error":title.Contains("TERSIMPAN")||title.StartsWith("MISI SELESAI")?"ui_success_var_1":"ui_notification");
        }
        private bool TryEquipSelected(){bool ok=rpg.TryEquip(selectedSlot);Sound(ok?"ui_equip":"ui_error");return ok;}
        private void Styles()
        {
            if(bodyStyle!=null)return;
            bodyStyle=new GUIStyle(GUI.skin.label){font=HollowUIKit.Text,fontSize=20,wordWrap=true,richText=false,padding=new RectOffset(0,0,0,0)};bodyStyle.normal.textColor=Parchment;
            smallStyle=new GUIStyle(bodyStyle){fontSize=17};smallStyle.normal.textColor=new Color(.78f,.76f,.7f);
            titleStyle=new GUIStyle(bodyStyle){font=HollowUIKit.DisplayBold,fontSize=26};titleStyle.normal.textColor=Gold;
            headingStyle=new GUIStyle(bodyStyle){font=HollowUIKit.DisplayBold,fontSize=16};headingStyle.normal.textColor=Gold;
            buttonStyle=new GUIStyle(bodyStyle){font=HollowUIKit.Display,fontSize=17,alignment=TextAnchor.MiddleCenter,border=new RectOffset(18,18,18,18),padding=new RectOffset(12,12,8,8)};
            buttonStyle.normal.background=Art("btn_standard_normal");buttonStyle.hover.background=Art("btn_standard_hover");buttonStyle.active.background=Art("btn_standard_pressed");
            buttonStyle.focused.background=Art("btn_standard_hover");
            disabledButtonStyle=new GUIStyle(buttonStyle);disabledButtonStyle.normal.background=Art("btn_standard_disabled");
        }
        private void Panel(Rect rect,string kind="panel_plain",int border=18)
        {if(!panels.TryGetValue(kind,out var style)){style=new GUIStyle{normal={background=Art(kind)},border=new RectOffset(border,border,border,border)};panels[kind]=style;}GUI.Box(rect,GUIContent.none,style);}
        private void Text(Rect rect,string text,GUIStyle style=null)=>GUI.Label(rect,text,style??bodyStyle);
        private void Icon(Rect rect,string name){var old=GUI.color;GUI.color=Parchment;GUI.DrawTexture(rect,Art(name),ScaleMode.ScaleToFit);GUI.color=old;}
        private void Fill(Rect rect,Color tint){var old=GUI.color;GUI.color=tint;GUI.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=old;}
        private bool Button(Rect rect,string text,bool selected=false,string sound="ui_confirm")
        {
            var old=GUI.backgroundColor;if(selected)GUI.backgroundColor=new Color(1.4f,1.2f,.75f);
            var content=new GUIContent((selected?">  ":"")+text);var style=buttonStyle;
            if(style.CalcSize(content).x>rect.width-10){style=new GUIStyle(buttonStyle){wordWrap=false};int fs=style.fontSize>0?style.fontSize:14;while(fs>9&&style.CalcSize(content).x>rect.width-10)style.fontSize=--fs;}
            bool clicked=GUI.Button(rect,content,style);GUI.backgroundColor=old;
            if(clicked){player.SuppressActionsThisFrame();Sound(sound);}return clicked;
        }
        private void Bar(Rect rect,float value,string fill,float trail=-1,bool segments=false)
        {
            Panel(rect,"bar_frame",12);var inner=new Rect(rect.x+8,rect.y+4,rect.width-16,rect.height-8);
            if(trail>value)Fill(new Rect(inner.x,inner.y,inner.width*trail,inner.height),new Color(.62f,.44f,.28f));
            GUI.BeginGroup(new Rect(inner.x,inner.y,inner.width*Mathf.Clamp01(value),inner.height));GUI.DrawTexture(new Rect(0,0,inner.width,inner.height),Art(fill));
            // Notches pitched across the whole well and cropped with the fill, so they never slide as it drains.
            if(segments)GUI.DrawTexture(new Rect(0,0,inner.width,inner.height),Art("bar_segments"));
            GUI.EndGroup();
        }
        private void Divider(float x,float y,float width,float alpha=1)
        {var old=GUI.color;GUI.color=new Color(1,1,1,alpha);GUI.DrawTexture(new Rect(x,y-8,width,16),Art("divider"),ScaleMode.StretchToFill);GUI.color=old;}
        private bool IconButton(Rect rect,string icon,string sound="ui_cancel")
        {
            bool hover=rect.Contains(Event.current.mousePosition);
            GUI.DrawTexture(rect,Art(hover&&Mouse.current!=null&&Mouse.current.leftButton.isPressed?"btn_icon_pressed":hover?"btn_icon_hover":"btn_icon_normal"));
            float inset=rect.width*.27f;Icon(new Rect(rect.x+inset,rect.y+inset,rect.width-inset*2,rect.height-inset*2),icon);
            bool clicked=GUI.Button(rect,GUIContent.none,GUIStyle.none);
            if(clicked){player.SuppressActionsThisFrame();Sound(sound);}return clicked;
        }
        private string ItemIcon(ItemDefinition item)=>item==null?"shield":item.Kind==ItemKind.Consumable?"potion":item.WeaponStyle!=null&&item.WeaponStyle.presentation==WeaponStyle.BattleAxe?"attack":"sword";
        private string Category(ItemDefinition item)=>item==null?"":item.Kind==ItemKind.Consumable?"Habis pakai":item.WeaponStyle==null?"Pedang":item.WeaponStyle.presentation==WeaponStyle.BattleAxe?"Kapak Perang":item.WeaponStyle.presentation==WeaponStyle.Greatsword?"Pedang Besar":"Pedang";
        private void DrawDarkUI()
        {
            if(health==null||rpg?.Inventory==null)return;Styles();
            var previous=GUI.matrix;var oldColor=GUI.color;
            float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);GUI.matrix=Matrix4x4.Scale(Vector3.one*scale);
            float w=Screen.width/scale,h=Screen.height/scale;
            try
            {
                // The pause menu owns the whole screen; gameplay panels stay hidden beneath it.
                if(PrologueActive){DrawPrologue(w,h);return;}
                DrawPrologueFade(w,h);
                // Memory page and shrine own the whole screen: no HUD, cards or toasts beneath them.
                if(EchoPageOpen){DrawEchoPage(w,h);return;}
                if(ShrineMenuOpen){DrawShrineMenu(w,h);return;}
                if(IsPaused&&!InventoryOpen&&!health.IsDead&&(worldMode||!Status.IsComplete)){DrawPauseMenu(w,h);return;}
                DrawPolishUnder(w,h);
                if(stage is Stage05Progress ending&&EpiloguePlaying(ending)){DrawEpilogue(w,h,ending);return;}
                DrawSoulsHud(w,h);DrawAutosave(w,h);
                if(!InventoryOpen&&!health.IsDead)DrawCombatOverlays(w,h);
                DrawPolishOver(w,h);
                if(InventoryOpen)DrawDarkInventory(w,h);
                else DrawDarkModal(w,h);
                DrawSaveNotice(w,h);
            }
            finally{GUI.matrix=previous;GUI.color=oldColor;}
        }
        private void DrawDarkInventory(float w,float h)
        {
            float x=(w-1000)/2,y=(h-550)/2;Fill(new Rect(0,0,w,h),new Color(0,0,0,.65f));Panel(new Rect(x,y,1000,550),"panel_ornate",26);
            Icon(new Rect(x+30,y+25,30,30),JournalOpen?"scroll":"shield");Text(new Rect(x+74,y+22,700,40),JournalOpen?"JURNAL MEMORI":"INVENTARIS & PERLENGKAPAN",titleStyle);
            Text(new Rect(x+30,y+65,910,25),JournalOpen?"Kisah perjalanan Ethan dan suara-suara Hollow yang telah dipulihkan":"Pedang  /  Pedang Besar  /  Kapak Perang    —    hanya perlengkapan yang dimiliki",smallStyle);
            Divider(x+30,y+96,940,.9f);
            if(IconButton(new Rect(x+922,y+20,48,48),"close")){InventoryOpen=JournalOpen=false;SetPaused(false);return;}
            if(JournalOpen)
            {
                int first=Mathf.Max(0,selectedEcho-8);
                for(int i=first;i<Mathf.Min(memory.Count+1,first+9);i++)if(Button(new Rect(x+30,y+106+(i-first)*39,285,35),i==0?StorySoFar:memory.GetEcho(i-1).DisplayName,i==selectedEcho,"ui_page_turn")){selectedEcho=i;journalScroll=Vector2.zero;}
                Panel(new Rect(x+335,y+106,630,370),"panel_inset",14);
                float height=Mathf.Max(330,bodyStyle.CalcHeight(new GUIContent(JournalText),560));
                journalScroll=GUI.BeginScrollView(new Rect(x+355,y+124,590,330),journalScroll,new Rect(0,0,560,height));Text(new Rect(0,0,560,height),JournalText);GUI.EndScrollView();
                if(Button(new Rect(x+30,y+488,935,38),"Kembali ke Inventaris  ["+Hint("Enter","Cross","South")+"]",false,"ui_tab_switch"))JournalOpen=false;
                return;
            }
            for(int i=0;i<rpg.Inventory.Capacity;i++)
            {
                var slot=rpg.Inventory[i];var rect=new Rect(x+30+(i%4)*116,y+110+(i/4)*142,102,126);
                GUI.DrawTexture(rect,Art(i==selectedSlot?"slot_selected":rect.Contains(Event.current.mousePosition)?"slot_hover":"slot_empty"));
                Text(new Rect(rect.x+8,rect.y+6,20,18),(i+1).ToString(),smallStyle);
                if(slot.Item!=null){Icon(new Rect(rect.x+28,rect.y+14,46,46),ItemIcon(slot.Item));var nameStyle=smallStyle;if(smallStyle.CalcSize(new GUIContent(slot.Item.DisplayName)).x>88){nameStyle=new GUIStyle(smallStyle){fontSize=Mathf.Max(11,(smallStyle.fontSize>0?smallStyle.fontSize:16)-3)};}Text(new Rect(rect.x+7,rect.y+60,90,42),slot.Item.DisplayName,nameStyle);Text(new Rect(rect.x+8,rect.y+98,90,18),i==rpg.Inventory.EquippedSlot?"DIPAKAI":"x"+slot.Quantity,smallStyle);}
                else Text(new Rect(rect.x+20,rect.y+48,70,24),"Kosong",smallStyle);
            }
            Panel(new Rect(x+515,y+110,450,115),"panel_inset",14);Icon(new Rect(x+533,y+129,48,48),ItemIcon(rpg.EquippedWeapon));Text(new Rect(x+599,y+125,344,27),"DIPAKAI",headingStyle);Text(new Rect(x+599,y+153,344,27),WeaponText);Text(new Rect(x+533,y+191,402,25),Category(rpg.EquippedWeapon)+"  /  Serangan "+player.GetComponent<TheHollowBelow.Player.PlayerStats>().Attack,smallStyle);
            var selected=rpg.Inventory[selectedSlot];var item=selected?.Item;
            Panel(new Rect(x+515,y+242,450,192),"tooltip",14);
            Text(new Rect(x+535,y+258,410,30),item==null?"Pilih item":item.DisplayName,headingStyle);
            Text(new Rect(x+535,y+291,410,81),item==null?"Tombol panah / D-pad memilih slot sesuai urutan nomor. Konfirmasi untuk memakai senjata terpilih.":item.Description);
            Text(new Rect(x+535,y+382,410,43),item==null?"":Category(item)+"  /  Jumlah "+selected.Quantity+(item.Kind==ItemKind.Weapon?"  /  Bonus serangan +"+item.AttackBonus:"  /  Penyembuhan "+item.Healing),smallStyle);
            if(item!=null&&item.Kind==ItemKind.Weapon)GUI.Box(new Rect(x+515,y+446,450,38),selectedSlot==rpg.Inventory.EquippedSlot?"Dipakai":"Pakai  ["+Hint("Enter","Cross","South")+"]",selectedSlot==rpg.Inventory.EquippedSlot?disabledButtonStyle:buttonStyle);
            if(Button(new Rect(x+30,y+412,450,46),"Jurnal Memori  ("+memory.Count+")",selectedSlot==rpg.Inventory.Capacity,"ui_tab_switch")){JournalOpen=true;selectedEcho=0;journalScroll=Vector2.zero;}
            Text(new Rect(x+30,y+494,935,32),"Navigasi: "+Hint("Tombol panah","D-pad / Stik kiri","D-pad / Stik kiri")+"     Pilih: "+Hint("Enter","Cross","South")+"     Tutup: "+Hint("Tab / Escape","Touchpad / Circle","Select / East"),smallStyle);
        }
        private void DrawDarkModal(float w,float h)
        {
            var finale=stage as Stage05Progress;
            if(finale!=null&&(finale.ChoicePending||finale.IsComplete))
            {
                // Panel grows with its (Indonesian, longer) text so paragraphs never run into each other or the buttons.
                string upper=finale.IsComplete?finale.Revelation:finale.Reckoning,lower=finale.IsComplete?finale.EndingText:Stage05Progress.Consequence(finale.PendingEnding);
                float h1=smallStyle.CalcHeight(new GUIContent(upper),724),h2=bodyStyle.CalcHeight(new GUIContent(lower),724);
                float ph=Mathf.Min(h-40,96+h1+14+h2+24+40+28),x=(w-780)/2,y=(h-ph)/2,by=y+ph-68;Fill(new Rect(0,0,w,h),new Color(0,0,0,.65f));Panel(new Rect(x,y,780,ph),"panel_ornate",26);
                Text(new Rect(x+28,y+25,724,60),(finale.IsComplete?"PERJALANAN SELESAI — ":"SIAPA DIRIMU KINI — ")+Stage05Progress.EndingTitle(finale.IsComplete?finale.Ending:finale.PendingEnding),titleStyle);Divider(x+28,y+82,724,.85f);
                Text(new Rect(x+28,y+92,724,h1),upper,smallStyle);Text(new Rect(x+28,y+92+h1+14,724,h2),lower);
                if(finale.IsComplete){if(Button(new Rect(x+28,by,350,40),"Mulai lagi"))Restart();if(Button(new Rect(x+402,by,350,40),"Kembali ke layar judul")&&!TheHollowBelow.Save.SaveSystem.ReturnToTitle(out string leaveError))TheHollowBelow.Save.SaveSystem.Notify("TIDAK DAPAT KELUAR",leaveError,false);}
                else {if(Button(new Rect(x+28,by,350,40),"Terima takdirmu ["+Hint("Enter","Cross","South")+"]"))finale.ConfirmChoice();if(Button(new Rect(x+402,by,350,40),"Belum ["+Hint("Escape","Circle","East")+"]"))finale.CancelChoice();}return;
            }
            if(IsPaused&&!health.IsDead&&(worldMode||!Status.IsComplete)){DrawPauseMenu(w,h);return;}
            if(!IsPaused&&!health.IsDead&&(worldMode||!Status.IsComplete))return;
            float px=(w-520)/2,py=(h-300)/2;Fill(new Rect(0,0,w,h),new Color(0,0,0,.6f));Panel(new Rect(px,py,520,300),"panel_ornate",26);
            bool complete=!worldMode&&Status.IsComplete;
            float tx=health.IsDead&&!complete?px+70:px+28;if(tx>px+28)Icon(new Rect(px+28,py+31,32,32),"skull");
            Text(new Rect(tx,py+27,464,45),complete?"JALAN TERLEWATI":health.IsDead?"KAMU TUMBANG":"JEDA",titleStyle);Divider(px+28,py+74,464,.85f);
            Text(new Rect(px+28,py+80,464,42),complete?"Jalan di depan mengarah lebih dalam ke Hollow.":health.IsDead?"Kembali ke api terakhir.":"Hollow menunggu.");
            if(Button(new Rect(px+28,py+142,464,42),complete?"Ulangi tahap":health.IsDead?"Bangkit kembali":"Lanjutkan",pauseSelection==0)) {if(complete)Restart();else if(health.IsDead)Respawn();else SetPaused(false);}
            if(complete){if(StageTravel.NextTitle(Status)!=null&&Button(new Rect(px+28,py+198,464,42),"Lanjut ke "+StageTravel.NextTitle(Status)+" ["+Hint("E","Square","West")+"]"))StageTravel.TryContinue(Status);}
            else if(!health.IsDead&&Button(new Rect(px+28,py+198,464,42),"Ulangi tahap",pauseSelection==1))Restart();
            Text(new Rect(px+28,py+258,464,23),health.IsDead&&!complete?Hint("Enter untuk bangkit kembali","Cross untuk bangkit kembali","South untuk bangkit kembali"):Hint("Panah / Enter   ·   Escape untuk melanjutkan","D-pad / Cross   ·   Circle untuk melanjutkan","D-pad / South   ·   East untuk melanjutkan"),smallStyle);
        }
    }
}
