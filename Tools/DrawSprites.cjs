// Original pixel art for Moon Vault. No npm dependencies.
const fs=require('fs'), z=require('zlib'), path=require('path')
const root=path.join(__dirname,'../Assets/Resources/Art')
let w,h,data,seed=8653
const rand=n=>Math.floor((seed=seed*16807%2147483647)/2147483647*n)
function start(W,H){w=W;h=H;data=Buffer.alloc((4*w+1)*h)}
function rect(x,y,a,b,c){
  let col=parseInt(c,16)
  for(let j=Math.max(0,y|0);j<Math.min(h,y+b);j++)
    for(let i=Math.max(0,x|0);i<Math.min(w,x+a);i++)
      data.writeUInt32BE(col*256+255,j*(4*w+1)+1+4*i)
}
function disk(x,y,r,c){
 for(let j=-r;j<=r;j++){let d=Math.floor(Math.sqrt(r*r-j*j));rect(x-d,y+j,2*d+1,1,c)}
}
function number(n){let b=Buffer.alloc(4);b.writeUInt32BE(n>>>0);return b}
function chunk(type,bytes){
 let b=Buffer.concat([Buffer.from(type),bytes]), crc=-1
 for(let v of b){crc^=v; for(let i=0;i<8;i++)crc=(crc>>>1)^((crc&1)?0xedb88320:0)}
 return Buffer.concat([number(bytes.length),b,number(~crc)])
}
function save(name){
 const p=path.join(root,name+'.png');fs.mkdirSync(path.dirname(p),{recursive:true})
 fs.writeFileSync(p,Buffer.concat([Buffer.from('89504e470d0a1a0a','hex'),
 chunk('IHDR',Buffer.concat([number(w),number(h),Buffer.from([8,6,0,0,0])])),
 chunk('IDAT',z.deflateSync(data)),chunk('IEND',Buffer.alloc(0))]))
}
const ink='0c0d26',gold='ffba46',light='fff4be',aqua='64f5df'
start(480,270)
for(let j=0;j<h;j++){
 let t=Math.min(1,Math.floor(j/4)*4/165)
 rect(0,j,w,1,((16+65*t|0)*65536+(18+44*t|0)*256+(51+76*t|0)).toString(16))
}
for(let i=0;i<330;i++){
 let x=rand(w),y=rand(145),c=['8683bf','d3cfff','605ba3'][rand(3)]
 rect(x,y,1,1,c);if(i%17==0){rect(x-1,y,3,1,c);rect(x,y-1,1,3,c)}
}
for(const [r,c] of [[48,'474684'],[42,'515697'],[37,'6577ad'],[32,'90b5d4'],[30,'cdf7ee'],[27,'edfff1']])disk(310,73,r,c)
for(let i=0;i<17;i++){let x=rand(40)-20,y=rand(40)-20;if(x*x+y*y<550)disk(310+x,73+y,rand(4)+1,'d7f6ec')}
for(let i=0;i<70;i++){
 let x=rand(w),y=66+rand(82)
 for(let j=0;j<4;j++)rect(x+rand(28)-14,y+rand(5),rand(45)+5,1+rand(2),y<95?'6466a0':'7069a9')
}
function tower(x,y,r,c,lit){
 rect(x-r,y,r*2,220,c)
 for(let k=0;k<r*3;k++)rect(x-(k/3|0),y-r*3+k,(k/3|0)*2+1,1,c)
 rect(x,y-r*3-8,1,12,c);rect(x-r-2,y,r*2+4,3,c)
 for(let j=y+7;j<190;j+=13)for(let i=x-r+3;i<x+r-1;i+=5)
  if(rand(4)==0)rect(i,j,2,4,lit)
}
for(let x=0;x<w;x+=9+rand(9))tower(x,120+rand(38),5+rand(8),'3e3977','9387c4')
for(const x of [18,79,165,208,382,455]) {
 tower(x-20,129,10,'242355','c58097')
 tower(x,85+rand(37),14,'242355','ffba79')
 tower(x+14,119,8,'242355','e99989')
}
for(let x=0;x<w;x+=7)rect(x,172+rand(20),9,100,'19183c')
for(const x of [0,438]){
 rect(x,0,42,270,'111332')
 for(let j=0;j<55;j++){let d=54-Math.floor(Math.sqrt(54*54-(54-j)**2));rect(x?438-d:42,j,d,1,'111332')}
 for(let y=5;y<h;y+=12)for(let i=0;i<2;i++)rect(x+i*21,y,20,11,rand(2)?'19193d':'15173a')
 for(let i=0;i<6;i++)rect(x?438:0,26+i*3,42,2,i%2?'242048':ink)
}
for(let x=0;x<w;x+=6)rect(x,0,7,5+rand(17),ink)
for(let x of [62,121,359,418]){
 let y=40+rand(40)
 for(let i=0;i<y;i+=4){rect(x,i,2,3,ink);rect(x-1,i+2,4,2,ink)}
 disk(x,y,6,'a15566');disk(x,y,4,'ed855d');rect(x-2,y-3,5,7,light)
 rect(x-4,y-5,9,2,ink);rect(x-4,y+4,9,2,ink)
}
for(let i=0;i<6;i++)rect(0,195+i*5,480,80,['19183c','161638','141432','11122e','0f102a',ink][i])
save('World/MoonCity')
for(let k=0;k<3;k++){
 start(24,104);rect(0,0,24,104,ink)
 for(let y=4;y<80;y+=7)for(let x=-((y%2)*6);x<24;x+=12){
  let c=y<34?['292847','303054','242441'][rand(3)]:y<55?'1b1a38':'12122d'
  rect(x,y,11,6,c);rect(x,y,11,1,y<34?'414068':c)
 }
 rect(0,0,24,3,'41889d');rect(0,0,24,1,'98f8cf')
 for(let x=0;x<24;x+=2){rect(x,2,2,rand(5),'2b636d');if(rand(4)==0)rect(x,1,2,3,aqua)}
 for(let i=0;i<3;i++){let x=rand(23);for(let y=3;y<rand(19)+7;y++){rect(x,y,1,1,'327378');if(rand(3)==0)rect(x-1,y,3,1,'42aca0')}}
 save('World/Ledge'+k)
}
function sprite(name,rows){
 const colors={x:ink,w:'fff9e2',b:'7e94be',s:'455580',r:'fa4660',d:'a32254',g:gold,l:light,t:aqua,p:'ab5adc',v:'583692',o:'e77a33',a:'2a87ae'}
 let lines=rows.trim().split(/\s+/);start(Math.max(...lines.map(s=>s.length)),lines.length)
 lines.forEach((s,y)=>[...s].forEach((v,x)=>{if(colors[v])rect(x,y,1,1,colors[v])}))
 save(name)
}
sprite('Actors/Knight',`
..xxxxx...........
.xdrrrrxxx........
.xrrddxrrrx.......
.xrdx..xrrx.......
.xdx.xxxxxxxxx....
..x.xbwwwwwwbbx...
....xbwwwwwwwwbx..
....xsbbwwwwwwwx..
....xsbbxxxxxxbx..
....xsbbxtxxtxbx..
....xsbbxxxxxxbx..
....xssbbbbbbbsx..
...xxrrrrrrrrrx...
..xrdxddgggddx....
.xrrxbwwxbbwbxx...
.xrdxbbbxssbsbwx..
xrdxxssxxgggxxbx..
xdxxddxssssssxx...
xx..xxbbx..xbbx...
....xsssx..xsssx..
....xxxxx..xxxxx..`)
sprite('Actors/Guard',`
..xx..........xx..
..xpx........xpx..
..xvpxxxxxxxxpvx..
...xppppppppppx...
..xppwwpppppppvx..
.xppppppppppppvvx.
.xppxxxxxxxxxxpvx.
.xpvxrrxxxxrrxvvx.
.xvvxxllxxllxxvvx.
.xvvxxxxxxxxxxvvx.
xvvpvvvppppvvvpvvx
xvvvxxxxxxxxxxvvvx
.xxx..........xxx.`)
sprite('Actors/Blade',`
................ww
...............wwb
..............wwb.
.............wwb..
............wwb...
...........wwb....
..........wwb.....
.........wwb......
........wwb.......
...g...wwb........
...gg.wwb.........
....ggwb..........
....xgg...........
...xsxgg..........
..xsx..gg.........
.ggx..............
.gg...............`)
sprite('Loot/Heart',`
.xx..xx.
xrrxxrrx
xrwrrrrx
xrrrrrrx
.xrrrrx.
..xddx..
...xx...`)
sprite('Loot/Coin',`
..ooo..
.ogllo.
oglwogo
oglgggo
oglgggo
ogggggo
.ogggo.
..ooo..`)
sprite('Loot/Key',`
..ggg........
.glwlg.......
gl...lggggggg
gg...gglllllg
.gllgg..gg.gg
..ggg...gg.gg`)
sprite('Loot/Chest',`
..xxxxxxxxxx..
.xggggggggggx.
xgloddddddoggx
xggoddddddoggx
xggggggggggggx
xxxxxgllgxxxxx
xggddgxxgddggx
xggddggggddggx
xggddddddddggx
xggggggggggggx
xxxxxxxxxxxxxx`)
start(24,32)
for(let [r,c] of [[11,ink],[10,'495482'],[8,'273361'],[7,aqua],[6,'2799af'],[5,'185182']]){
 disk(12,12,r,c);rect(12-r,12,r*2+1,20,c)
}
for(let x of [1,20])for(let y=14;y<32;y+=6)rect(x,y,4,2,'7682aa')
rect(10,2,5,4,gold);rect(11,3,3,2,light)
for(let i=0;i<18;i++)rect(8+rand(9),10+rand(21),1,1,aqua)
save('World/Gate')

// Extended edition. Pixel scenery is drawn back to front in integer coordinates.
function gradient(c1,c2,t){
 let v=0
 for(let b of [16,8,0])v=v*256+Math.round(((parseInt(c1,16)>>b)&255)*(1-t)+((parseInt(c2,16)>>b)&255)*t)
 return v.toString(16).padStart(6,'0')
}
function spire(x,y,r,len,c,c2){
 for(let j=0;j<len;j++){
  const d=Math.min(r,Math.floor(j*r*3/len))
  rect(x-d,y+j,2*d+1,1,c)
  rect(x,y+j,d+1,1,c2)
 }
}
function torch(x,y){
 for(let i=8;i>0;i--)disk(x,y,i,gradient('ffd98a','512b45',i/9))
 rect(x-1,y+3,3,14,ink);rect(x-4,y+3,9,3,'ab6046')
 spire(x,y-8,2,10,'ff933f',light)
}
for(let stage=2;stage<=5;stage++){
 start(480,270)
 let [dark,mid,bright,shine]=[[],[],['101326','32365b','5b5778','ffbd7e'],['0e1435','214973','4169aa','75f8fb'],['230f24','7e2936','d95438','ffb343'],['1c122e','452455','865074','ffd58e']][stage]
 for(let j=0;j<h;j++)rect(0,j,w,1,gradient(dark,bright,Math.min(1,Math.floor(j/4)*4/165)))
 if(stage===2||stage===5){
  for(let x=0;x<480;x+=80){
   disk(x+40,82,28,mid);rect(x+12,82,57,120,mid)
   disk(x+40,82,24,dark);rect(x+16,82,49,120,dark)
   for(let i=0;i<5;i++)rect(x+22+i*9,70,2,100,mid)
   if(stage===5){
    for(let i=0;i<4;i++)rect(x+25+9*i,65+Math.abs(1-i)*3,5,84,bright)
    disk(x+40,82,20,'663455'); disk(x+40,82,17,shine);disk(x+46,78,15,'663455')
   }
   rect(x-10,15,20,180,mid);rect(x-10,20,4,180,bright);rect(x+5,20,5,180,dark)
   for(let y=38;y<190;y+=16)rect(x-10,y,20,2,dark)
   rect(x-16,40,32,8,dark);rect(x-14,48,28,2,bright)
   if(stage===5){
    rect(x-9,43,19,49,'882744');rect(x-8,43,2,49,'e59562')
    for(let i=0;i<10;i++)rect(x-9+i,92+i,19-2*i,1,'882744')
    for(let i=0;i<8;i++)rect(x-i,71-Math.abs(4-i),1,8,shine)
   }else torch(x,79)
  }
  if(stage===2)for(let x=0;x<480;x+=2)rect(x,39+Math.floor(16*Math.abs(Math.sin(Math.PI*x/80))),3,2,ink)
 }else{
  if(stage===4){disk(248,95,49,'aa3b33');disk(248,95,42,'eb7236');disk(248,95,36,'ffc169')}
  for(let x=0;x<480;x+=10) {
   let y=90+rand(65)
   if(stage===3) spire(x,y,6+rand(13),150,mid,bright)
   else {tower(x,y,5+rand(7),mid,shine);if(rand(4)==0)rect(x,y+3,2,130,'ff7e3c')}
  }
  for(let x=0;x<480;x+=4){
   let len=rand(35)+22
   rect(x,0,5,len,dark)
   if(rand(5)==0)for(let j=0;j<20;j++)rect(x+j/4|0,len+j,Math.max(1,10-j/2),1,mid)
  }
  for(let x of [18,51,127,344,415,453]){
   spire(x,64+rand(45),17,160,dark,mid)
   if(stage===3)spire(x-9,92+rand(42),10,105,'387dad','3fd7dd')
   else torch(x,92)
  }
 }
 for(let i=0;i<135;i++)rect(rand(480),40+rand(152),1,1,rand(3)?bright:shine)
 for(let x=0;x<480;x+=4)rect(x,187+rand(12),5,90,dark)
 save('World/'+['','','Dungeon','Crystals','Furnace','Throne'][stage])
}
start(14,22)
for(let x of [0,11]){rect(x,0,3,22,'632f35');rect(x,0,1,22,'f1a654')}
for(let y of [2,8,14,20]){rect(1,y,12,2,'a76241');rect(1,y,12,1,'ffd17d')}
save('World/Ladder')
start(24,7);rect(0,0,24,7,ink);rect(0,1,24,4,'83504c');rect(0,0,24,1,'ffd082')
for(let x of [2,12,21])rect(x,2,2,2,'d4955d')
save('World/Bridge')
start(24,11);for(let x of [3,11,19])spire(x,0,3,11,'c53b50','ffbb97')
rect(0,9,24,2,'902444');save('World/Spike')
start(24,9);rect(0,3,24,6,'e3381d')
for(let x=0;x<24;x++)rect(x,2+Math.round(Math.sin(x*.6)),1,4,rand(3)?'ff851f':'ffed7a')
save('World/Lava')
sprite('Actors/Skeleton',`
....xxxxxxxx....
...xwwwwwwwwx...
..xbwwwwwwwwbx..
..xwwwwwwwwwwx..
..xwxxxwwxxxwx..
..xbxrxwwxrxbx..
..xbwwxxxxwwbx..
...xxwwwwwwxx...
....xwxwwxwx....
.....xxxxxx.....
..xxxbwwwwbxxx..
.xwbxwwxxwwxbwx.
.xwxxbbwwbbxxwx.
.xwxxwwxxwwxxwx.
.xwxxbbwwbbxxwx.
..xx.xwwwwx.xx..
....xbxxxxbx....
....xwx..xwx....
...xwwx..xwwx...
...xxxx..xxxx...`)
sprite('Actors/Bat',`
.x....................x.
.xax....x......x....xax.
.xaax...xax..xax...xaax.
.xattxx.xaaxxaax.xx ttax.
.xatttxxaaaaaaaaxxtttax.
..xaaxxaxxxxxxxxaxxaax..
..xax.xaxggxxggxax.xax..
...x..xaxllxxllxax..x...
.......xaaaaaaaa x.......
........xwxbbxwx........
.........x....x.........`.replaceAll(' ',''))
sprite('Actors/Sentinel',`
..x..........x..
.xgx........xgx.
.xogxxxxxxxxgox.
.xoggbbbbbbg gox.
..xxbbbbbbbbxx..
..xssbbbbbbssx..
..xssxxxxxxssx..
..xssrllllrssx..
..xssxxxxxxssx..
...xssbbbbssx...
.xggxxxxxxxxggx.
xgggxgbbbbgxgggx
xoooxsgbbgsxooox
.xsxxssggssxxsx.
.xgxxbbbbbbxxgx.
.xxxggggggggxxx.
...xssxxxxssx...
..xsssx..xsssx..
..xxxxx..xxxxx..`.replaceAll(' ',''))
sprite('Actors/King',`
..x.......x.......x..
..xg.....xgx.....gx..
..xgg..xgggggx..ggx..
..xgggggggrgggggggx..
...xgggggrlrgggggx...
...xooooooooooooox...
...xpppppppppppppx...
...xvvxxxxxxxxxvvx...
...xvvxrrxxxrrxvvx...
...xvvxllxxxllxvvx...
...xvvxxxxxxxxxvvx...
..xggxvvvvvvvvvxggx..
.xggggxxgggggxxggggx.
xgoooggxxgrgxxggooogx
xovvvvoxvgwgvxovvvvox
.xvppvxvvvgvvvxvppvx.
.xvvvxvvvpvpvvvxvvvx.
..xgxvvvppvppvvvxgx..
..xgxvvppvvvppvvxgx..
..xvxvppvvvvvppvxvx..
.xvvxppvvvgvvvppxvvx.
.xvvxgvvvgggvvvgxvvx.
xvvxgggggggggggggxvvx
xxxxxxbbxx.xxbbxxxxxx
....xsssx...xsssx....
....xxxxx...xxxxx....`)
// Separate keyframes for feet, cloak, plume and sword-arm poses.
const knightSource=fs.readFileSync(__filename,'utf8').split("sprite('Actors/Knight',"+String.fromCharCode(96))[1].split(String.fromCharCode(96))[0].trim().split(/\s+/)
for(let k=0;k<8;k++){
 let a=knightSource.slice()
 if(k%2) {a[0]='.xxxxxx...........';a[1]='xrrrrrrxxx........';a[2]='xrdxddxrrrx.......'}
 if(k===1||k===3){a[18]='...xbbx.....xbxx..';a[19]='..xsssx.....xsssx.';a[20]='..xxxxx.....xxxxx.'}
 if(k===2||k===4){a[18]='.....xbbxxbbx.....';a[19]='.....xssxxssx.....';a[20]='.....xxxxxxxx.....'}
 if(k>=4){a[14]='.xrrxbwwxbbwwbbbx.';a[15]='.xrdxbbbxssbswwwwx';a[16]='xrdxxssxxgggxxxxxx';a[17]='xdxxddxssssssxx...'}
 if(k===5||k===6){a[13]='xxrrxddgggddbx....';a[14]='xrdxxbwwxbbwwbbbx.';a[15]='xdxxxbbbxssbswwwwx'}
 sprite('Actors/Hero'+k,a.join('\n'))
}
for(let k=0;k<5;k++){
 start(32,32)
 for(let a=0;a<1.6;a+=.013){
  let angle=a-1.6+k*.36
  for(let r=12;r<=14;r++)rect(15+Math.cos(angle)*r,15+Math.sin(angle)*r,1,1,r===14?light:aqua)
 }
 save('Actors/Slash'+k)
}
let idle=knightSource.slice()
idle[0]='.xxxxxx...........';idle[1]='xrrrrrrxxx........';idle[2]='xrdxddxrrrx.......'
sprite('Actors/HeroIdle',idle.join('\n'))
sprite('Actors/Shield',`
.....gg.....
...ggllgg...
.ggltaatlgg.
ggtaaaaaatgg
gltaaaaaatlg
gltaalla atlg
gltaalla atlg
.gltaaaaatg.
.glaat aaalg.
..gltaaatg..
...glttlg...
....gllg....
.....gg.....`.replaceAll(' ',''))
