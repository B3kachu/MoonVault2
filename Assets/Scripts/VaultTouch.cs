using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using static MoonVault.VaultCanvas;

namespace MoonVault
{
    // Keep the 16:9 board intact. Extra touch controls fit in the portrait margins.
    public sealed partial class VaultGame
    {
        RectTransform touch;
        Text readout,advice;
        Mode lastMode;
        void TouchButton(string title,int x,int y,int width,UnityAction action,string color="34345C") {
            var pad=Node(touch,title,x,y,0,0);
            pad.localScale=Vector3.one*2.35f;
            ui.Button(pad,title,0,0,width,action,color,color==Mint?Ink:White);
        }
        void LateUpdate(){
            if(ui==null)return;
            if(Screen.height<Screen.width*1.28f){
                if(touch){Remove(touch);touch=null;}
                return;
            }
            if(!touch || lastMode!=mode){
                Remove(touch);lastMode=mode;
                touch=Node(ui.Root.parent,"Portrait controls",0,0,1440,810);
                touch.anchorMin=touch.anchorMax=new Vector2(.5f,.5f);
                touch.anchoredPosition=Vector2.zero;
                readout=ui.Label(touch,"ЛУННАЯ БАШНЯ",720,-234,1420,64,Mint);
                advice=ui.Label(touch,"Поверни экран для крупного вида",720,-105,1420,46);
                if(mode==Mode.Play){
                    TouchButton("Шаг ←",257,939,184,()=>Play(Command.Left));
                    TouchButton("Лестница",720,939,184,()=>Play(Command.Climb));
                    TouchButton("Шаг →",1183,939,184,()=>Play(Command.Right));
                    TouchButton("Прыжок ←",257,1110,184,()=>Play(Command.JumpLeft));
                    TouchButton("Удар",720,1110,184,()=>Play(Command.Strike),Mint);
                    TouchButton("Прыжок →",1183,1110,184,()=>Play(Command.JumpRight));
                    TouchButton("Блок",490,1280,184,()=>Play(Command.Block),"953458");
                    TouchButton("Пауза",950,1280,184,Pause);
                } else if(mode==Mode.Shop){
                    TouchButton("Зелье",257,968,184,()=>Buy(Goods.Potion));
                    TouchButton("Меч",720,968,184,()=>Buy(Goods.Sword));
                    TouchButton("Броня",1183,968,184,()=>Buy(Goods.Armor));
                    TouchButton("Дальше",720,1150,360,Next,Mint);
                } else if(mode==Mode.Help) TouchButton("Понятно",720,968,360,Back,Mint);
                else if(mode==Mode.Pause) TouchButton("Продолжить",720,968,360,Resume,Mint);
                else {
                    TouchButton("Начать забег",720,968,360,NewGame,Mint);
                    TouchButton("Как играть",720,1150,360,Help);
                }
            }
            if(mode==Mode.Play || mode==Mode.Shop){
                readout.text="Жизни "+run.Life+"    Монеты "+run.Coins+"    Этаж "+run.Floor+"/5";
                advice.text=mode==Mode.Shop?"Зелье 3    •    Меч "+run.Cost(Goods.Sword)+"    •    Броня 4":
                    run.Warning>=0?"Опасность! Ударь врага или ставь блок.":run.OnLadder?"Можно сменить ярус.":run.HasKey?"Иди к воротам.":run.Floor==5?"Победи короля.":"Подбери ключ.";
            }
        }
    }
}
