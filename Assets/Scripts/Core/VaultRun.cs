using System;
using System.Collections.Generic;
using System.Text;

namespace MoonVault
{
    public enum Tile { Stone, Gap, Coin, Chest, Key, Gate, Spike, Lava, Guard, Skeleton, Bat, Knight, King }
    public enum Command { Left, Right, JumpLeft, JumpRight, Climb, Strike, Block }
    public enum Goods { Potion, Sword, Armor }

    public sealed class VaultRun
    {
        public const int LastFloor = 5, MaxLife = 5;
        public static readonly string[] Names = { "", "Лунные крыши", "Подземелье", "Кристальные пещеры", "Огненная крепость", "Тронный зал" };
        public int Width, Floor, Gate, BridgeLeft, BridgeRight, Position, Facing;
        public int Life=MaxLife, Power=1, Armor, Coins, Collected, Kills, Turns;
        public int Warning=-1, Attacker=-1, Hit=-1, Damage, Absorbed;
        public bool Cleared, HasKey;
        public string Hint, Layout;
        public Tile[] Map;
        public int[] Height, Health;
        public bool Won { get {return Cleared && Floor==LastFloor;} }
        public bool Upstairs { get { return Position>=Width; } }
        public bool OnLadder { get {return Ladder(Position%Width);} }
        public bool Ladder(int x) {return x==BridgeLeft || x==BridgeRight;}
        public static bool Enemy(Tile t) {return t>=Tile.Guard;}
        public static int Strength(Tile t) {
            switch(t) {
                case Tile.Skeleton:return 2;
                case Tile.Knight:return 3;
                case Tile.King:return 8;
                default:return Enemy(t)?1:0;
            }
        }
        public static string Title(Tile t) {
            switch(t) {
                case Tile.Skeleton:return "Скелет";
                case Tile.Bat:return "Крылан";
                case Tile.Knight:return "Латник";
                case Tile.King:return "Лунный король";
                default:return "Страж";
            }
        }
        readonly Random random;
        readonly ISet<string> history;
        readonly HashSet<int> starts=new HashSet<int>();
        readonly HashSet<int> sizes=new HashSet<int>();
        readonly HashSet<int> spawnPixels=new HashSet<int>();
        int recovery;
        public VaultRun(int seed,ISet<string> known=null) {
            random=new Random(seed);
            history=known ?? new HashSet<string>();
            NextFloor();
        }

        public void NextFloor() {
            if (Floor>0 && (!Cleared || Won)) return;
            Floor++;
            // Five different lengths and five different on-screen spawn points.
            // Sample from all remaining valid pairs.
            var choices=new List<int>();
            for(int n=14;n<=18;n++) if(!sizes.Contains(n))
                foreach(int i in new[]{0,1,2,n-3,n-2,n-1})
                    if(!starts.Contains(i) && !spawnPixels.Contains(SpawnX(i,n))) choices.Add(n*100+i);
            if(choices.Count==0) throw new InvalidOperationException("No spawn");
            int choice=choices[random.Next(choices.Count)];
            Width=choice/100; Position=choice%100;
            sizes.Add(Width); starts.Add(Position); spawnPixels.Add(SpawnX(Position,Width));
            Facing=Position<3?1:-1;
            Gate=Facing>0?Width-1:0;
            Map=new Tile[Width*2]; Height=new int[Map.Length]; Health=new int[Map.Length];
            HasKey=Cleared=false; Warning=Attacker=Hit=-1; recovery=0;
            do { while(!Generate()) {} Layout=Signature(); } while(!history.Add(Layout));
            Hint=Floor==5?"Победи короля, чтобы получить ключ. Перед ударом ставь блок.":
                Floor==1?"Найди ключ. Шаг на одну клетку, прыжок на две. У лестницы нажми W.":
                Floor==4?"Перепрыгивай лаву. Латник наносит два урона.":
                Floor==3?"Крылан атакует с двух клеток. Нажми F для блока.":
                "Перепрыгивай шипы. Блок даёт время для ответного удара.";
        }
        static int SpawnX(int i,int w) {return (int)Math.Round(72+1296.0*i/(w-1));}
        int Take(List<int> list) {
            int k=random.Next(list.Count),x=list[k]; list.RemoveAt(k);return x;
        }
        bool Generate() {
            Array.Clear(Map,0,Map.Length);Array.Clear(Health,0,Health.Length);
            BridgeLeft=random.Next(2,5);
            BridgeRight=Width-1-random.Next(2,5);
            int y=random.Next(3);
            var holes=new List<int>();
            var free=new List<int>();
            for(int x=0;x<Width;x++) {
                y=Math.Max(0,Math.Min(2,y+random.Next(-1,2)));
                Height[x]=y;Height[x+Width]=5;
                if(x<BridgeLeft || x>BridgeRight) Map[x+Width]=Tile.Gap;
                if(x>0 && x<Width-1 && (x-Position)*Facing>0 && !Ladder(x)) free.Add(x);
                if(x>BridgeLeft && x<BridgeRight) holes.Add(x);
            }
            int gaps=1+random.Next(Math.Min(4,Floor+1));
            while(holes.Count>0 && gaps-->0) {
                int gap=Take(holes); Map[gap]=Tile.Gap;free.Remove(gap);
                holes.RemoveAll(i=>Math.Abs(i-gap)<2);
            }
            Map[Gate]=Tile.Gate;
            // Keep every landing clear. Hazard and enemy tiles can be bypassed or fought.
            var safe=free.FindAll(i=>Map[i-1]!=Tile.Gap && Map[i+1]!=Tile.Gap && Math.Abs(i-Position)>1);
            if(Floor==LastFloor) {
                // Pick the arena first. A boss can never be on the upper route.
                if(safe.Count==0) return false;
                int king=Take(safe); Map[king]=Tile.King;free.Remove(king);safe.RemoveAll(i=>Math.Abs(i-king)==1);
            }
            if(Floor>=2 && safe.Count==0) return false;
            if(Floor>=2) {
                int hazard=Take(safe);Map[hazard]=Floor==4?Tile.Lava:Tile.Spike;free.Remove(hazard);
                safe.RemoveAll(i=>Math.Abs(i-hazard)==1);
            }
            if(Floor<5 && (safe.Count==0 || free.Count<=3)) return false;
            int count=Floor==1?2:Floor==5?1:3;
            while(safe.Count>0 && count-->0 && free.Count>3) {
                int x=Take(safe);free.Remove(x);
                Map[x]=Floor==4?Tile.Knight:Floor==3?Tile.Bat:Floor==2?Tile.Skeleton:Tile.Guard;
            }
            if(Floor!=LastFloor) Map[Take(free)]=Tile.Key;
            while(free.Count>0) Map[Take(free)]=Tile.Coin;
            int chest=Width+random.Next(BridgeLeft+1,BridgeRight);
            for(int i=Width+BridgeLeft+1;i<Width+BridgeRight;i++) Map[i]=i==chest?Tile.Chest:Tile.Coin;
            if(Floor>=2) {
                int foe=chest==Width+BridgeLeft+1?chest+1:chest-1;
                Map[foe]=Floor==3?Tile.Bat:Floor==4?Tile.Knight:Tile.Skeleton;
            }
            for(int i=0;i<Map.Length;i++) Health[i]=Strength(Map[i]);
            return true;
        }
        string Signature() {
            var b=new StringBuilder();
            for(int i=0;i<Map.Length;i++) b.Append((char)('A'+(int)Map[i]*3+Height[i]));
            return b.ToString();
        }

        public int Cost(Goods item) { return item==Goods.Potion?3:item==Goods.Sword?Power*6:4; }
        public bool Buy(Goods item) {
            if(!Cleared || Won) return false;
            if((item==Goods.Potion && Life==MaxLife)||(item==Goods.Sword && Power>=3)||(item==Goods.Armor && Armor>=4))
                return Refuse("Уже достигнут максимум.");
            if(Coins<Cost(item))return Refuse("Недостаточно монет.");
            Coins-=Cost(item);
            if(item==Goods.Potion) Life=Math.Min(MaxLife,Life+2);
            if(item==Goods.Sword) Power++;
            if(item==Goods.Armor) Armor=Math.Min(4,Armor+2);
            Hint="Покупка добавлена.";return true;
        }

        bool Near(int index,int range) {
            return index>=0 && index<Map.Length && Enemy(Map[index]) && index/Width==Position/Width &&
                Math.Abs(index-Position)<=range;
        }
        int FindThreat() {
            foreach(int d in new[]{Facing,-Facing,2*Facing,-2*Facing}) {
                int i=Position+d;
                if(Near(i,1) || (Near(i,2) && Map[i]==Tile.Bat)) return i;
            }
            return -1;
        }
        bool Refuse(string s) {Hint=s;return false;}
        void Reward(int n) {Coins+=n;Collected+=n;Hint="Монеты  +"+n;}
        void Hurt(int n) {
            int blocked=Math.Min(n,Armor); Armor-=blocked;Absorbed+=blocked;
            int loss=Math.Min(n-blocked,Life);Life-=loss;Damage+=loss;
        }
        public int Target(Command cmd) {
            if(cmd==Command.Climb) return OnLadder?Position+(Upstairs?-Width:Width):-1;
            int dx=cmd==Command.Left?-1:cmd==Command.JumpLeft?-2:cmd==Command.Right?1:cmd==Command.JumpRight?2:0;
            int col=Position%Width+dx;
            return col<0 || col>=Width?-1:Position+dx;
        }

        public bool Act(Command cmd) {
            if(Cleared || Life==0)return false;
            Hit=Attacker=-1;Damage=Absorbed=0;Hint="";
            int old=Warning;
            if(cmd==Command.Strike) {
                Hit=Near(Position+Facing,1)?Position+Facing:Near(Position-Facing,1)?Position-Facing:-1;
                if(Hit<0)return Refuse("Подойди к противнику вплотную.");
                Facing=Math.Sign(Hit-Position);
                Health[Hit]=Math.Max(0,Health[Hit]-Power);
                if(Health[Hit]==0) {
                    bool king=Map[Hit]==Tile.King; Map[Hit]=Tile.Stone;Kills++;Reward(2);
                    if(king){HasKey=true;Hint="Король пал! Ключ у тебя. Войди в ворота.";}
                } else Hint=Title(Map[Hit])+"   •   Осталось здоровья: "+Health[Hit];
            } else if(cmd==Command.Block) {
                if(old<0)return Refuse("Блок нужен, когда над врагом появился знак !");
                recovery=1;Hint="Удар отражён. Теперь атакуй!";
            } else {
                int x=Target(cmd);
                if(x<0)return Refuse(cmd==Command.Climb?"Встань на клетку с лестницей.":"Край карты.");
                if(Enemy(Map[x]))return Refuse("Клетка занята. Бей с соседней клетки.");
                if(Map[x]==Tile.Gate && !HasKey)return Refuse(Floor==5?"Сначала победи короля.":"Сначала возьми ключ.");
                if(cmd!=Command.Climb) Facing=Math.Sign(x-Position);
                Tile t=Map[x];
                if(t==Tile.Gap) {
                    Hurt(1);Hint="Падение! Перепрыгни разрыв с края.";
                } else {
                    Position=x;
                    switch(t) {
                        case Tile.Coin:Reward(1);break;
                        case Tile.Chest:Reward(5);Life=Math.Min(MaxLife,Life+1);Hint="Сундук! +5 монет и лечение";break;
                        case Tile.Key:HasKey=true;Hint="Ключ у тебя! Иди к воротам.";break;
                        case Tile.Gate:Cleared=true;break;
                        case Tile.Spike:case Tile.Lava:Hurt(t==Tile.Lava?2:1);Hint=t==Tile.Lava?"Лава!":"Шипы!";break;
                    }
                    if(t==Tile.Coin || t==Tile.Chest || t==Tile.Key)Map[x]=Tile.Stone;
                }
            }
            Turns++;
            if(!Cleared && Life>0 && old>=0 && Near(old,Map[old]==Tile.Bat?2:1)) {
                Attacker=old;
                if(cmd!=Command.Block) {
                    Hurt(Map[old]==Tile.King || Map[old]==Tile.Knight?2:1);
                    Hint="Получен удар. Блок отражает атаку.";
                }
            }
            Warning=recovery>0?-1:FindThreat();
            if(recovery>0)recovery--;
            return true;
        }
    }
}


