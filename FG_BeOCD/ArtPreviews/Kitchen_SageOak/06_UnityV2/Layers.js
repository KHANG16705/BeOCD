const m=JSON.parse(fs.readFileSync('../02_Assets/Manifest.json'));
m.version='KitchenV2';delete m.frames;
m.tiles=m.tiles.filter(t=>!tiles[t.name]&&!/^(Tray|Cupboard|Divider)/.test(t.name));
for(let t of m.tiles)fs.copyFileSync('../01_Furniture/Tiles/'+t.name+'.png',root+'Tiles/'+t.name+'.png');
for(let a of m.items)for(let b of [a,a.close])if(b)fs.copyFileSync('../02_Assets/'+b.sprite,root+b.sprite);
tile('Divider',()=>{for(let [l,r,h] of spans)box(l,0,h,r-l,32,3,oak)});
for(let n=-1;n<3;n++){
 tile('Upper'+(n+1),()=>wall(n));
 tile('Lower'+(n+1),()=>drawers(n));
 if(n>=0)tile('Lip'+(n+1),()=>lip(n));
}
for(let t of Object.values(tiles))m.tiles.push({name:t.name,topLeft:[t.x,t.y],sizePx:[t.img.width,t.img.height]});
Object.assign(m.surfaces,{
 DishesA:[79,2,145,32,157,192],CupsA:[79,2,145,32,195,218],
 PantryA:[218,2,273,32,157,193],PantryB:[218,2,273,32,196,218],
 Tray1:[220,65,232,109,65,85],Tray2:[233,65,244,109,65,85],
 Tray3:[245,65,256,109,65,85],Tray4:[257,65,272,109,65,85],
 Tray5:[220,65,236,109,38,58],Tray6:[237,65,255,109,38,58],Tray7:[256,65,272,109,38,58],
 Tray8:[220,65,242,109,11,31],Tray9:[244,65,272,85,11,31],Tray10:[244,87,272,109,11,31]
});
const extra=[
 ['Màng bọc',32,6,6],['Phới lồng',8,36,6],['Muỗng gỗ',6,30,4],['Găng tay lò',20,28,5],
 ['Giấy bạc',32,6,6],['Dầu mè',10,10,31],['Kẹp gắp',8,34,5],['Vá thủng',8,34,5],
 ['Phới dẹt',8,32,4],['Lót nồi',16,16,3],['Khăn xanh',20,18,5],['Lót ly',8,8,6]
];
const navy=['b8dfda','649ca7','426177','3b3043','fff3cb'];
function accessory(j){
 if(j==0)roll(-16,-3,0);
 if(j==1||j==2)tool(0,j==1?-4:-7,2,j-1);
 if(j==3)mitt(-10,-3,2);
 if(j==4){box(-16,-3,0,32,6,6,steel);front(-14,3,1,18,4,navy[2]);front(8,3,1,6,4,red[0]);L([-10,0,6],[12,0,6],iv)}
 if(j==5){
  const glass=['d99a39','ac521b','7a321b',ink,'ffbb57'];
  box(-5,-5,0,10,10,21,glass);box(-3,-3,21,6,6,7,glass);box(-3,-3,27,6,6,4,red);
  front(-5,5,4,10,12,iv,ink);side(5,-5,4,10,12,cream[2],ink);oval(27,38,3,3,red[1]);L([-4,5,17],[-4,5,20],iv)
 }
 if(j==6)for(let k of [-1,1]){
  for(let i of [-1,0,1])L([k*3+i,-14,2],[i,16,2],i?ink:iv);
  box(k*3-1,-17,2,2,8,2,red);
 }
 if(j==7||j==8){
  box(-1,-9,1,2,25,2,wood);
  if(j==7){oval(44,39,6,4,ink);oval(44,39,5,3,steel[1]);for(let x of [9,12,15])put(x+32,39,deep)}
  else {box(-4,-16,1,8,10,2,navy);for(let x of [-2,0,2])L([x,-14,3],[x,-10,3],navy[3])}
 }
 if(j==9||j==11){
  let w=j==9?8:5,z=j==9?2:5;
  for(let a=0;a<=z;a++){oval(32,48-a,w+2,w*.67,ink);oval(32,48-a,w+1,w*.67-1,a==z?iv:a%2?wood[1]:wal[1])}
  oval(32,48-z,w-1,w*.67-2,j==9?wood[1]:sage[1]);put(32,48-z,iv)
 }
 if(j==10){box(-10,-9,0,20,18,5,navy);for(let i of [4,7])L([-10,i,5],[10,i,5],iv);L([-9,9,2],[9,9,2],navy[3])}
}
// Orthographic icons share the ID and physical bounds of their isometric counterparts.
function detail(j){
 const [label,w,d,h]=extra[j],W=j==2?40:w*5,H=(j==0||j==4||j==5?h:d)*5;
 im=make(W,H);
 const frame=(x,y,a,b,c)=>{rect(x,y,a,b,ink);rect(x+2,y+2,a-4,b-4,c);rect(x+3,y+3,2,b-7,iv,.65);rect(x+3,y+3,a-6,2,iv,.7)};
 if(j==0||j==4){
  frame(0,0,W,H,j?steel[1]:navy[1]);rect(10,6,84,17,j?navy[2]:iv);
  rect(115,6,30,17,j?red[0]:gold);for(let x of [18,23,28,33])rect(x,9,3,11,wood[1]);
 }else if(j==5){
  frame(13,0,24,58,'995219');frame(0,45,W,110,'ae581f');frame(9,0,32,21,red[1]);frame(1,72,48,55,iv);
  oval(25,98,16,16,red[1]);for(let x of [17,25,33])oval(x,98,2,5,iv)
 }else if(j==3){
  for(let t of [0,2]){
   let c=t?'d96a3e':ink;
   oval(34,33,33-t,32-t,c);oval(78,61,20-t,21-t,c);rect(t+1,32,66-2*t,104,c);
   poly([[41,60],[98-t,61],[64,106]],c)
  }
  for(let i=20;i<116;i+=18){line([6,i],[61,i+15],iv);line([6,i+15],[61,i],iv)}
  frame(0,114,70,26,wood[0]);
 }else if(j==9||j==11){
  let a=W/2;for(let r=a-1;r>0;r-=4)oval(a,a,r,r,r===a-1?ink:r%8==7?wood[1]:j==9?wood[0]:sage[0]);
 }else if(j==10){
  frame(0,0,W,H,navy[1]);frame(0,0,W,H-20,navy[0]);for(let y of [48,54])rect(3,y,94,3,iv);
 }else if(j==6){
  for(let x of [6,34]){for(let i=-4;i<=4;i++)line([x+i,23],[20+i,H-6],Math.abs(i)>2?ink:steel[0]);frame(x-6,0,12,48,red[0])}
  oval(20,H-6,5,5,ink);oval(20,H-6,2,2,iv);
 }else{
  frame(15,29,10,H-31,steel[1]);frame(12,Math.floor(H*.56),16,Math.floor(H*.44),j==1?red[0]:wood[0]);
  if(j==1){for(let x of [2,10,20,29,37])for(let k of [-1,0,1]){
   let c=k?ink:steel[0];line([20+k,1],[x+k,21],c);line([x+k,21],[20+k,68],c)
  }}else if(j==8){
   frame(0,0,W,50,navy[1]);for(let x of [10,19,28])rect(x,9,3,31,navy[3])
  }else{
   oval(20,25,19,25,ink);oval(20,25,17,23,j==7?steel[0]:wood[0]);oval(20,25,12,16,j==7?steel[1]:wood[1]);
   if(j==7)for(let x of [13,20,27])for(let y of [16,25,34])oval(x,y,2,2,ink)
  }
 }
}
O=[0,0];
extra.forEach(([name,...volume],j)=>{
 let id='KV_'+String(j+1).padStart(2,'0');
 let a={id,name,volume,sprite:'Room/'+id+'.png',sizePx:[64,64],pivotPx:[32,16]};
 O=[32,48];im=make(64,64);accessory(j);
 // Some features use pixel coordinates relative to the origin.
 let x=64,y=64,r=0,b=0;
 for(let i=3;i<im.data.length;i+=4)if(im.data[i]){let u=(i>>2)%64,v=Math.floor((i>>2)/64);x=Math.min(x,u);y=Math.min(y,v);r=Math.max(r,u);b=Math.max(b,v)}
 let crop=make(r-x+5,b-y+5);PNG.bitblt(im,crop,x,y,r-x+1,b-y+1,2,2);
 a.sizePx=[crop.width,crop.height];a.pivotPx=[34-x,crop.height-50+y];
 save(root+a.sprite.slice(0,-4),crop);
 detail(j);a.close={sprite:'Close/'+id+'.png',sizePx:[im.width,im.height],pivotPx:[im.width/2,0]};
 save(root+a.close.sprite.slice(0,-4),im);m.items.push(a)
});

function set(i,key,s,u,v,lift=0){
 let z=m.surfaces[s][4]+lift;
 m.items[i][key]={surface:s,uv:[u,v],baseZ:z,positionPx:[608+u-v,302+(u+v)/2-z]}
}
for(let row of [[22,'DishesA',96,16],[12,'CupsA',112,16],[32,'DishesB',164,16],[36,'CupsB',160,16],
 [13,'PantryA',232,16],[48,'PantryB',240,12],[40,'Tray1',224,88],[42,'Tray2',236,88],
 [49,'Tray5',224,88],[50,'Tray6',240,88],[51,'Tray8',232,88],[29,'Tray9',256,76]]){
 let [i,...rest]=row;for(let key of ['before','after'])set(i,key,...rest)
}
for(let [i,...rest] of [[52,'Prep',212,44],[53,'Prep',256,16],[54,'Table',240,204],[55,'Floor',48,248],[56,'Floor',64,288],
 [57,'Prep',168,48],[58,'Floor',104,304],[59,'Breakfast',48,168]])set(i,'before',...rest);
for(let [i,...rest] of [[6,'DishesB',164,16,4],[7,'DishesB',196,16,4],[34,'DishesB',164,16,14],[35,'DishesB',196,16,14],
 [8,'CupsB',160,16,9],[9,'CupsB',180,16,9],[25,'DishesA',136,16],[26,'DishesA',116,16],
 [41,'Tray1',228,88],[43,'Tray2',240,88],[44,'Tray3',248,88],[45,'Tray3',252,88],[46,'Tray4',264,88],[47,'Tray6',248,88],
 [52,'PantryB',240,24],[53,'PantryA',260,16],[54,'Tray7',260,88],[55,'Tray7',268,88],[56,'Tray5',232,88],
 [57,'Tray10',252,96],[58,'Tray9',256,76,5],[59,'Tray10',264,96]])set(i,'after',...rest);
// Folded gingham towel, viewed directly from above.
im=make(100,90);rect(0,0,100,90,ink);rect(2,2,96,86,'c55442');
rect(2,3,96,78,'f6aa77');for(let i=5;i<96;i+=18){
 rect(i,3,8,78,'bb4738',.6);if(i<75)rect(2,i,96,8,'bb4738',.6);
 for(let y=5;y<75;y+=18)rect(i,y,8,8,'ad3f35')
}
for(let y of [4,76,80,85])rect(3,y,94,2,iv);
save(root+'Close/KT_30',im);
m.items[29].close={sprite:'Close/KT_30.png',sizePx:[100,90],pivotPx:[50,0]};
// Inset oak grain at native canvas resolution. Pick boundaries stay inside the rails.
for(let [name,w,h] of [['ShelfBack',526,174],['Bin1',124,358],['Bin2',169,358],['Bin3',225,358],['Bin4',291,174]]){
 const shelf=name==='ShelfBack';
 im=make(w,h);rnd=33;
 rect(0,0,w,h,ink);rect(2,2,w-4,h-4,shelf?'85442d':'a65d35');
 for(let x=0;x<w;x+=44){rect(x+2,3,2,h-6,'5c3126',.16);rect(x+4,3,2,h-6,'ffbf6b',.09)}
 for(let t=0;t<w*h/255;t++){
  let x=3+rand(w-6),y=4+rand(h-9);rect(x,y,1+rand(2),Math.min(h-y-2,3+rand(28)),t%2?'ffba65':'55212a',.16)
 }
 for(let k of [5,10,18]){
  rect(2,2,w-4,k,deep,.12);rect(2,2,k,h-4,deep,.08);
 }
 if(shelf){
  rect(2,h-36,w-4,34,'c3773e');rect(2,h-36,w-4,2,'64322b');
  for(let i=0;i<60;i++)rect(3+rand(w-43),h-4-rand(28),rand(40),1,ink,.26)
 }
 for(let x of [4,w-7])for(let y of [4,h-8]){
  rect(x,y,3,4,ink);rect(x+1,y+1,2,2,gold)
 }
 rect(1,h-3,w-2,2,wood[0]);rect(w-3,1,2,h-3,wood[0]);
 save(root+'Tiles/'+name,im);m.tiles.push({name,topLeft:[0,0],sizePx:[w,h]});
}
fs.writeFileSync(dest+'/Manifest.json',JSON.stringify(m,null,2)+'\n');
