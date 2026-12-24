using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static MoonVault.VaultCanvas;

namespace MoonVault
{
    public sealed partial class VaultGame : MonoBehaviour
    {
        enum Mode { Title, Help, Play, Pause, Shop, Loss, Win }
        Mode mode, returnTo;
        VaultCanvas ui;
        VaultRun run;
        RectTransform world, actors, hud, panel, knight, blade;
        RectTransform[] items;
        Image hero;
        Text hint;
        AudioSource sounds;
        bool busy, muted, record;
        float clock;
        int best, wins;
        const string HistoryKey="Tower2.maps";
        readonly HashSet<string> history=new HashSet<string>();
        static readonly string[] Backgrounds={"","MoonCity","Dungeon","Crystals","Furnace","Throne"};
        static readonly string[] Colors={"","FFFFFF","D6C1D2","9CDFFF","FF9070","FFE0AC"};

        void Start() {
            var cam=gameObject.AddComponent<Camera>();
            cam.orthographic=true; cam.clearFlags=CameraClearFlags.SolidColor;
            cam.backgroundColor=Tint("080919");cam.cullingMask=0;
            gameObject.AddComponent<AudioListener>();
            sounds=gameObject.AddComponent<AudioSource>();sounds.playOnAwake=false;
            muted=PlayerPrefs.GetInt("Tower2.mute")==1;
            wins=PlayerPrefs.GetInt("Tower2.wins");
            best=PlayerPrefs.GetInt("Tower2.best");
            foreach(string map in PlayerPrefs.GetString(HistoryKey,"").Split('|'))
                if(map.Length>0)history.Add(map);
            ui=new VaultCanvas(FindFirstObjectByType<Canvas>());
            Menu(Mode.Title);
        }
        void Sound(string name) {
            if(muted)return;
            var clip=Resources.Load<AudioClip>("Sound/"+name);
            if(clip)sounds.PlayOneShot(clip,.52f);
        }
        void SaveMap() {
            PlayerPrefs.SetString(HistoryKey,string.Join("|",history));
            PlayerPrefs.Save();
        }
        static void Remove(RectTransform layer) {
            if(!layer)return;
            layer.gameObject.SetActive(false);Destroy(layer.gameObject);
        }
        RectTransform Layer(string group,string name) {
            var parent=ui.Root.Find(group);
            return Node(parent?parent:ui.Root,name,720,405,1440,810);
        }
        void NewGame() {
            run=new VaultRun(Guid.NewGuid().GetHashCode() & int.MaxValue,history);
            record=false;
            BeginFloor();
        }
        void BeginFloor() {
            Remove(panel);mode=Mode.Play; SaveMap();
            ui.Background.sprite=ui.SpriteFor(Backgrounds[run.Floor]);
            Draw();
        }
        void Finish() {
            if(run.Life==0)Menu(Mode.Loss);
            else if(run.Won){
                wins++;
                record=best==0||run.Turns<best;
                if(record)best=run.Turns;
                PlayerPrefs.SetInt("Tower2.wins",wins);
                PlayerPrefs.SetInt("Tower2.best",best);
                PlayerPrefs.Save();
                Menu(Mode.Win);
            } else if(run.Cleared){run.Hint="Выбери улучшение или сохрани монеты.";Menu(Mode.Shop);}
        }
        float X(int i){return 72+(i%run.Width)*1296f/(run.Width-1);}
        float Y(int i){return i>=run.Width?264:554-run.Height[i]*37;}
        Vector2 At(int i){return new Vector2(X(i),-Y(i));}

        void Draw() {
            Remove(world);Remove(actors);Remove(hud);
            world=Layer("Platforms",VaultRun.Names[run.Floor]);
            actors=Layer("Actors","Characters and loot");
            items=new RectTransform[run.Map.Length];
            for(int i=0;i<run.Map.Length;i++){
                float x=X(i), y=Y(i), pitch=1296f/(run.Width-1);
                var tile=run.Map[i];
                if(tile==Tile.Gap)continue;
                if(i<run.Width){
                    ui.Picture(world,"Ledge"+((i+run.Floor)%3),x,y+185,pitch+1,370,Colors[run.Floor]);
                    if(run.Ladder(i)){
                        float height=y-264;
                        int parts=Mathf.CeilToInt(height/76);
                        for(int j=0;j<parts;j++)ui.Picture(world,"Ladder",x,264+(j+.5f)*height/parts,42,height/parts+1);
                        ui.Label(world,"W",x,300,42,19,White);
                    }
                } else ui.Picture(world,"Bridge",x,y+11,pitch+1,22);

                Image item=null;
                switch(tile){
                    case Tile.Gate:
                        item=ui.Picture(actors,"Gate",x,y-50,74,100,run.HasKey?"FFFFFF":"8881A9");
                        if(!run.HasKey)ui.Picture(actors,"Key",x,y-43,39,18);
                        break;
                    case Tile.Coin:item=ui.Picture(actors,"Coin",x,y-37,28,32);break;
                    case Tile.Chest:item=ui.Picture(actors,"Chest",x,y-23,56,44);break;
                    case Tile.Key:item=ui.Picture(actors,"Key",x,y-37,52,24);break;
                    case Tile.Lava:case Tile.Spike:
                        item=ui.Picture(actors,tile.ToString(),x,y-14,pitch-5,29);break;
                }
                if(VaultRun.Enemy(tile)){
                    bool boss=tile==Tile.King;
                    float h=boss?108:tile==Tile.Bat?36:tile==Tile.Guard?46:68;
                    float w=boss?84:tile==Tile.Bat?72:tile==Tile.Guard?63:55;
                    float top=y-h-(tile==Tile.Bat?40:0);
                    item=ui.Picture(actors,tile==Tile.Knight?"Sentinel":tile.ToString(),x,top+h/2,w,h);
                    int max=VaultRun.Strength(tile);
                    if(max>1){
                        float bar=w*run.Health[i]/max;
                        ui.Picture(actors,null,x,top-12,w+4,10,Ink);
                        ui.Picture(actors,null,x+(bar-w)/2,top-12,bar,6,boss?Gold:"FF6077");
                    }
                    if(i==run.Warning){
                        ui.Picture(actors,null,x,top-37,30,32,"AE244A");
                        ui.Label(actors,"!",x,top-37,32,28);
                    }
                }
                if(item)items[i]=item.rectTransform;
            }
            knight=Node(actors,"Knight",X(run.Position),Y(run.Position),0,0);
            knight.localScale=new Vector3(run.Facing,1,1);
            hero=ui.Picture(knight,"Hero0",0,-36,62,72);
            blade=ui.Picture(knight,"Blade",30,-35,38,38).rectTransform;
            DrawHud();
        }
        void DrawHud() {
            hud=Layer("Interface","HUD");
            ui.Picture(hud,null,720,47,1440,94,"10122BF9");
            for(int i=0;i<VaultRun.MaxLife;i++)
                ui.Picture(hud,"Heart",37+i*34,34,30,27,i<run.Life?"FFFFFF":"563E64");
            ui.Label(hud,"Броня "+run.Armor+"    Меч "+run.Power,108,68,205,18,Mint);
            ui.Picture(hud,"Coin",249,47,28,32);ui.Label(hud,run.Coins.ToString(),300,47,65,27,Gold);
            ui.Label(hud,run.Floor+" / 5     "+VaultRun.Names[run.Floor],540,47,410,26);
            ui.Label(hud,"Ход "+run.Turns,831,47,155,22);
            ui.Picture(hud,"Key",951,47,42,20,run.HasKey?"FFFFFF":"806275");
            ui.Label(hud,run.HasKey?"Открыто":"Закрыто",1043,47,136,21,run.HasKey?Mint:White);
            ui.Button(hud,"?",1165,45,68,Help);
            ui.Button(hud,"Пауза  [ P ]",1312,45,194,Pause);
            ui.Picture(hud,null,720,714,1440,192,Ink);
            ui.Picture(hud,null,720,619,1440,3,"41426A");
            hint=ui.Label(hud,"",720,659,1390,23,Gold);
            SetHint();
            ActionButton("Q   Прыжок ←",113,198,Command.JumpLeft);
            ActionButton("A   Шаг ←",306,166,Command.Left);
            ActionButton(run.Upstairs?"W   Вниз":"W   Вверх",488,176,Command.Climb,run.OnLadder?"2C806F":"34345C");
            ActionButton("Пробел   Удар",704,232,Command.Strike,Mint,Ink);
            ActionButton("F   Блок",918,172,Command.Block,run.Warning>=0?"AF365A":"34345C");
            ActionButton("D   Шаг →",1100,166,Command.Right);
            ActionButton("E   Прыжок →",1301,210,Command.JumpRight);
        }
        void ActionButton(string title,int x,int width,Command command,string bg="34345C",string fg=White) {
            ui.Button(hud,title,x,739,width,()=>Play(command),bg,fg);
        }
        void SetHint(){
            string message=run.Hint;
            if(run.Warning>=0) {
                int i=run.Warning;
                message=VaultRun.Title(run.Map[i])+"  •  "+run.Health[i]+" здоровья. "+
                    (Math.Abs(i-run.Position)==1 && run.Health[i]<=run.Power?"Добей врага пробелом!":"Опасность! Нажми F, чтобы отразить удар.");
            }
            if(string.IsNullOrEmpty(message))message=run.OnLadder?"W — перейти на другой ярус.":
                run.Upstairs?"Спустись по лестнице в конце моста.":run.HasKey?"Ворота открыты. Иди к выходу!":
                run.Floor==5?"Победи короля, чтобы открыть ворота.":"Подбери ключ. Перепрыгивай разрывы с края.";
            hint.text=message;
        }
        void Play(Command cmd){
            if(busy||mode!=Mode.Play)return;
            int from=run.Position, target=run.Target(cmd);
            Tile loot=target<0?Tile.Stone:run.Map[target];
            if(!run.Act(cmd)){hint.text=run.Hint;return;}
            busy=true;
            StartCoroutine(Animate(cmd,from,target,loot));
        }
        void Update(){
            if(busy)return;
            if(mode==Mode.Play){
                clock+=Time.deltaTime;
                hero.rectTransform.anchoredPosition=new Vector2(0,36+2*Mathf.Sin(clock*4));
                hero.sprite=ui.SpriteFor((int)(clock*2)%2==0?"Hero0":"HeroIdle");
                blade.localRotation=Quaternion.Euler(0,0,Mathf.Sin(clock*4)*6);
                for(int i=0;i<items.Length;i++){
                    var t=run.Map[i];
                    if(t==Tile.Coin || t==Tile.Key || t==Tile.Bat)
                        items[i].anchoredPosition=At(i)+Vector2.up*((t==Tile.Bat?58:38)+5*Mathf.Sin(clock*3+i));
                }
            }
            bool enter=Input.GetKeyDown(KeyCode.Return);
            if(Input.GetKeyDown(KeyCode.P)||Input.GetKeyDown(KeyCode.Escape)){
                if(mode==Mode.Help)Back();else Pause();return;
            }
            if(mode!=Mode.Play){
                if(enter){
                    if(mode==Mode.Help)Back();else if(mode==Mode.Pause)Resume();
                    else if(mode==Mode.Shop)Next();else NewGame();
                }
                return;
            }
            if(Input.GetKeyDown(KeyCode.A)||Input.GetKeyDown(KeyCode.LeftArrow)) Play(Command.Left);
            else if(Input.GetKeyDown(KeyCode.D)||Input.GetKeyDown(KeyCode.RightArrow)) Play(Command.Right);
            else if(Input.GetKeyDown(KeyCode.Q)) Play(Command.JumpLeft);
            else if(Input.GetKeyDown(KeyCode.E)) Play(Command.JumpRight);
            else if(Input.GetKeyDown(KeyCode.W)||Input.GetKeyDown(KeyCode.UpArrow)||Input.GetKeyDown(KeyCode.DownArrow))Play(Command.Climb);
            else if(Input.GetKeyDown(KeyCode.Space))Play(Command.Strike);
            else if(Input.GetKeyDown(KeyCode.F))Play(Command.Block);
        }
    }
}
