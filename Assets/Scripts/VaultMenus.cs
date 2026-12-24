using UnityEngine;
using static MoonVault.VaultCanvas;

namespace MoonVault
{
    public sealed partial class VaultGame
    {
        string Stats {get{return "Побед: "+wins+"      Лучший результат: "+(best>0?best+" ход.":"—");}}
        void Resume(){
            Remove(panel);mode=Mode.Play;hud.gameObject.SetActive(true);
        }
        void Pause(){
            if(busy)return;
            if(mode==Mode.Play)Menu(Mode.Pause);
            else if(mode==Mode.Pause)Resume();
        }
        void Help(){
            if(busy)return;
            returnTo=mode; Menu(Mode.Help);
        }
        void Back(){
            if(returnTo==Mode.Play)Resume();else Menu(returnTo);
        }
        void Toggle(){
            muted=!muted;PlayerPrefs.SetInt("Tower2.mute",muted?1:0);PlayerPrefs.Save();
            if(muted)sounds.Stop();else Sound("Loot");
            Menu(mode);
        }
        void Next(){run.NextFloor(); BeginFloor();}
        void Buy(Goods item){
            if(run.Buy(item))Sound("Loot");
            Menu(Mode.Shop);
        }
        void Box(int width,int height) {
            ui.Picture(panel,null,720,405,1440,810,"07081FBC");
            ui.Picture(panel,null,720,405,width,height,Ink);
            ui.Picture(panel,null,720,405-height/2,width,5,Mint);
        }
        void Menu(Mode next){
            mode=next;Remove(panel);
            if(hud)hud.gameObject.SetActive(false);
            panel=Layer("Dialogs",mode.ToString());
            if(mode==Mode.Title){
                for(int i=0;i<20;i++)ui.Picture(panel,"Ledge"+i%3,i*72+36,742,72,312);
                ui.Picture(panel,"Hero0",1000,460,216,252);
                ui.Picture(panel,"Blade",1154,468,144,144);
                ui.Picture(panel,"Coin",1260,502,56,64);
                ui.Picture(panel,null,411,348,650,460,"11132DF9");
                ui.Picture(panel,null,411,118,650,5,Mint);
                ui.Label(panel,"П О Ш А Г О В Ы Й    П Л А Т Ф О Р М Е Р",411,168,610,19,Mint);
                ui.Label(panel,"ЛУННАЯ БАШНЯ",411,236,630,65);
                ui.Label(panel,"Пять этажей до трона Лунного короля",411,301,620,25,Gold);
                ui.Button(panel,"Начать игру    [ Enter ]",411,388,512,NewGame,Mint,Ink);
                ui.Button(panel,"Как играть",278,473,246,Help);
                ui.Button(panel,muted?"Звук выключен":"Звук включён",544,473,246,Toggle);
                ui.Label(panel,Stats,411,545,620,19);
                ui.Label(panel,"Ищи ключи, выбирай путь и отражай удары щитом.",720,723,1360,26);
                return;
            }
            if(mode==Mode.Help) {
                Box(1040,686);
                ui.Label(panel,"Как пройти башню",720,128,1000,42,Mint);
                string[] buttons={"A / D","Q / E","W","Пробел","F","Ключ","Монеты"};
                string[] lines={"Шаг на одну клетку влево или вправо.","Прыжок на две клетки через яму, шипы или лаву.",
                    "На лестнице смени ярус. На мосту есть сундук.","Удар по соседнему врагу. Полоска показывает его здоровье.",
                    "При знаке ! отрази удар, затем атакуй или подойди ближе.","Подбери его и войди в ворота. На пятом этаже убей короля.",
                    "Покупай улучшения между этажами. Рекорд — минимум ходов."};
                for(int i=0;i<lines.Length;i++){
                    int y=204+i*62;
                    ui.Picture(panel,null,319,y,158,46,"303256");
                    ui.Label(panel,buttons[i],319,y,156,22,Gold);
                    var line=ui.Label(panel,lines[i],807,y,766,21);
                    line.alignment=TextAnchor.MiddleLeft;
                }
                ui.Button(panel,"Понятно    [ Enter ]",720,676,398,Back,Mint,Ink);
                return;
            }
            if(mode==Mode.Shop){
                Box(1080,656);
                ui.Label(panel,"Этаж "+run.Floor+" пройден    /    Лавка",720,144,1020,43,Mint);
                ui.Label(panel,"Монеты: "+run.Coins+"       Жизни: "+run.Life+"/5       Меч: "+run.Power+"/3       Броня: "+run.Armor+"/4",720,224,1020,26);
                string[] captions={"Зелье","Заточка","Броня"};
                string[] effects={"+2 жизни","+1 к атаке","+2 к защите"};
                for(int i=0;i<3;i++){
                    Goods item=(Goods)i;
                    int x=399+i*321;
                    ui.Picture(panel,null,x,390,300,230,"222344");
                    ui.Label(panel,captions[i],x,321,280,30,Gold);
                    ui.Label(panel,effects[i],x,379,280,22);
                    ui.Button(panel,"Купить за "+run.Cost(item),x,450,250,()=>Buy(item));
                }
                ui.Label(panel,run.Hint,720,556,1000,22,Gold);
                ui.Button(panel,"Дальше    /    "+VaultRun.Names[run.Floor+1]+"    [ Enter ]",720,644,624,Next,Mint,Ink);
                return;
            }
            Box(828,520);
            bool pause=mode==Mode.Pause;
            ui.Label(panel,pause?"Пауза":mode==Mode.Win?"Башня пройдена!":"Рыцарь пал",720,223,792,52,Gold);
            ui.Label(panel,"Этаж "+run.Floor+" / 5      Собрано монет: "+run.Collected+"      Ходов: "+run.Turns,720,309,764,24);
            if(pause){
                ui.Button(panel,"Продолжить",720,397,500,Resume,Mint,Ink);
                ui.Button(panel,"Обучение",590,484,238,Help);
                ui.Button(panel,muted?"Звук выключен":"Звук включён",850,484,238,Toggle);
                ui.Button(panel,"Новый забег",720,575,500,NewGame);
            } else {
                ui.Label(panel,(record?"Новый рекорд!    ":"")+"Побеждено врагов: "+run.Kills,720,382,772,27,Mint);
                ui.Label(panel,Stats,720,456,772,23);
                ui.Button(panel,"Новый забег     [ Enter ]",720,558,471,NewGame,Mint,Ink);
            }
        }
    }
}
