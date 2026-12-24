using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using static MoonVault.VaultCanvas;

namespace MoonVault
{
    public sealed partial class VaultGame
    {
        IEnumerator Burst(Vector2 center,string color,int count,float radius){
            var group=Layer("Effects","Sparks");
            var bits=new RectTransform[count];
            for(int i=0;i<count;i++)bits[i]=ui.Picture(group,null,0,0,5+i%4,5+i%4,i%3==0?White:color).rectTransform;
            for(float t=0;t<1;t+=Time.deltaTime*2.35f){
                for(int i=0;i<count;i++){
                    float a=2*Mathf.PI*i/count;
                    bits[i].anchoredPosition=center+new Vector2(Mathf.Sin(a),Mathf.Cos(a))*radius*(1-(1-t)*(1-t))+Vector2.down*(25*t*t);
                    bits[i].localScale=Vector3.one*(1-t);
                }
                yield return null;
            }
            Remove(group);
        }
        IEnumerator Animate(Command cmd,int from,int target,Tile loot) {
            int to=run.Position,dir=run.Facing;
            bool hit=cmd==Command.Strike,block=cmd==Command.Block;
            bool jump=cmd==Command.JumpLeft||cmd==Command.JumpRight;
            bool fall=!hit&&!block&&from==to;
            bool climb=cmd==Command.Climb;
            float duration=hit?.32f:block?.16f:fall?.46f:climb?.43f:jump?.36f:.21f;
            knight.localScale=new Vector3(dir,1,1);
            Image slash=null;
            if(hit){
                Sound("Strike");
                slash=ui.Picture(knight,"Slash0",35,-40,112,112);
            } else if(jump || climb)Sound("Jump");
            else if(block)ui.Picture(knight,"Shield",dir==Mathf.Sign(run.Attacker-from)?25:-25,-39,45,58);
            Vector2 start=At(from);
            for(float time=0;time<duration;time+=Time.deltaTime){
                float t=time/duration,arc=Mathf.Sin(t*Mathf.PI);
                if(hit){
                    int frame=Mathf.Min(4,(int)(t*5));
                    hero.sprite=ui.SpriteFor("Hero"+Mathf.Min(7,4+frame));
                    slash.sprite=ui.SpriteFor("Slash"+frame);
                    slash.rectTransform.anchoredPosition=new Vector2(32,38+arc*(Y(from)-Y(run.Hit)));
                    knight.anchoredPosition=start+Vector2.right*dir*arc*22;
                    blade.localRotation=Quaternion.Euler(0,0,95-186*t);
                    blade.anchoredPosition=new Vector2(30+arc*18,35+arc*(Y(from)-Y(run.Hit)));
                    if(t>.42f){
                        items[run.Hit].GetComponent<Image>().color=Tint("FF8888");
                        if(run.Health[run.Hit]==0){
                            float scale=1-(t-.42f)/.58f;
                            items[run.Hit].localScale=new Vector3(scale,scale*scale,1);
                            items[run.Hit].localRotation=Quaternion.Euler(0,0,dir*t*84);
                        }
                    }
                } else if(fall){
                    knight.anchoredPosition=start+new Vector2((X(target)-X(from))*arc,-120*arc);
                } else if(!block){
                    hero.sprite=ui.SpriteFor(jump?"Hero2":"Hero"+(1+(int)(t*6)%3));
                    knight.anchoredPosition=Vector2.Lerp(start,At(to),t)+Vector2.up*arc*(jump?112:climb?0:16);
                }
                yield return null;
            }
            knight.anchoredPosition=At(to);
            if(slash){slash.gameObject.SetActive(false);StartCoroutine(Burst(At(run.Hit)+Vector2.up*36,"FF6771",13,52));}
            if(!hit&&!block&&!fall&&(loot==Tile.Coin||loot==Tile.Key||loot==Tile.Chest||loot==Tile.Gate)){
                Sound("Loot");
                StartCoroutine(Burst(At(to)+Vector2.up*40,loot==Tile.Gate?Mint:Gold,loot==Tile.Gate?28:12,loot==Tile.Gate?112:47));
            }
            if(run.Attacker>=0) {
                var foe=items[run.Attacker];
                Vector2 home=foe.anchoredPosition;
                for(float t=0;t<1;t+=Time.deltaTime*4.3f){
                    foe.anchoredPosition=Vector2.Lerp(home,At(to)+Vector2.up*38,.73f*Mathf.Sin(t*Mathf.PI));
                    yield return null;
                }
                if(block){Sound("Strike");StartCoroutine(Burst(At(to)+Vector2.up*43,Mint,14,54));}
            }
            if(run.Damage+run.Absorbed>0){
                Sound("Damage");
                hero.color=Tint(run.Damage>0?"FF6060":Mint);
                for(float t=0;t<1;t+=Time.deltaTime*6){
                    knight.anchoredPosition=At(to)+Vector2.right*(8*Mathf.Sin(20*t));
                    yield return null;
                }
            }
            if(run.Cleared){
                hint.text="Этаж пройден!";
                yield return new WaitForSeconds(.46f);
            }
            Draw();busy=false;Finish();
        }
    }
}

