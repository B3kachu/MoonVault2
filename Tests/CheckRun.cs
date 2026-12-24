using System;
using System.Collections.Generic;
using MoonVault;

class CheckRun {
    static int seed, floors, blocks, jumps, kings, bridges;
    static void Check(bool ok,string msg) {
        if(!ok) throw new Exception(seed+" "+msg);
    }
    static void Main() {
        var saved=new HashSet<string>();
        var first=new VaultRun(123,saved);
        var restored=new HashSet<string>(string.Join("|",saved).Split('|'));
        var check=new VaultRun(123,restored);
        Check(first.Layout!=check.Layout && restored.Count==2,"history reload");
        check.Cleared=true;check.Coins=40;check.Life=2;
        Check(check.Buy(Goods.Potion)&&check.Life==4&&check.Coins==37,"potion");
        Check(check.Buy(Goods.Potion)&&check.Life==5&&!check.Buy(Goods.Potion),"max life");
        Check(check.Buy(Goods.Sword)&&check.Buy(Goods.Sword)&&!check.Buy(Goods.Sword)&&check.Power==3,"max sword");
        Check(check.Buy(Goods.Armor)&&check.Buy(Goods.Armor)&&!check.Buy(Goods.Armor)&&check.Armor==4,"armor");
        check.Coins=0;check.Life=3;
        Check(!check.Buy(Goods.Potion)&&check.Life==3,"price");
        check.NextFloor();
        Check(check.Power==3 && check.Armor==4 && !check.Buy(Goods.Sword),"persistent gear");
        check.Position=4;check.Map[5]=Tile.Lava;
        Check(check.Act(Command.Right)&&check.Armor==2&&check.Life==3,"lava absorption");
        check.Map[6]=Tile.Spike;
        Check(check.Act(Command.Right)&&check.Armor==1,"spike");
        check.Map[7]=Tile.Gate;check.HasKey=false;
        Check(!check.Act(Command.Right)&&!check.Cleared,"locked");
        var history=new HashSet<string>();
        for(seed=0;seed<10000;seed++) {
            var g=new VaultRun(seed,history);
            var positions=new HashSet<int>();var sizes=new HashSet<int>();
            for(int f=1;f<=5;f++){
                Check(positions.Add(g.Position)&&sizes.Add(g.Width)&&g.Floor==f,"start");
                int step=g.Facing;
                for(int n=0;n<100 && !g.Cleared;n++){
                    int x=g.Position+step;
                    bool fight=VaultRun.Enemy(g.Map[x]);
                    if(g.Warning>=0 && (!fight || g.Health[x]>g.Power)){
                        Check(g.Act(Command.Block),"block");blocks++;
                    } else if(fight){
                        if(g.Map[x]==Tile.King && g.Health[x]<=g.Power)kings++;
                        Check(g.Act(Command.Strike),"strike");
                    } else if(g.Map[x]==Tile.Gap || g.Map[x]==Tile.Spike || g.Map[x]==Tile.Lava){
                        Check(g.Act(step>0?Command.JumpRight:Command.JumpLeft),"jump");jumps++;
                    } else Check(g.Act(step>0?Command.Right:Command.Left),"step "+x);
                }
                Check(g.Cleared && g.Life==VaultRun.MaxLife && g.HasKey,"finish");
                if(seed%2==0 && !g.Won){
                    int coins=g.Coins, cost=g.Cost(Goods.Sword);
                    if(g.Buy(Goods.Sword))Check(coins-g.Coins==cost,"sword");
                    g.Buy(Goods.Armor);
                }
                floors++;g.NextFloor();
            }
            Check(g.Won,"victory");
            var b=new VaultRun(seed,history);
            int dir=b.Facing;Command walk=dir==1?Command.Right:Command.Left;
            while(!b.OnLadder) {
                if(VaultRun.Enemy(b.Map[b.Position+dir]))Check(b.Act(Command.Strike),"edge");
                else Check(b.Act(walk),"walk");
            }
            Check(b.Act(Command.Climb)&&b.Upstairs,"up");
            do {Check(b.Act(walk),"bridge");}while(!b.OnLadder);
            Check(b.Act(Command.Climb)&&!b.Upstairs,"down");bridges++;
            if(seed==1){
                b.Position=Array.IndexOf(b.Map,Tile.Gap,0,b.Width)-1;
                for(int j=0;j<5 && b.Life>0;j++)Check(b.Act(Command.Right),"pit");
                Check(b.Life==0&&!b.Act(Command.Left),"defeat");
            }
        }
        Check(history.Count==60000 && kings==10000,"history");
        Console.WriteLine("OK floors {0}, blocks {1}, jumps {2}, kings {3}, bridges {4}, unique {5}",floors,blocks,jumps,kings,bridges,history.Count);
    }
}

