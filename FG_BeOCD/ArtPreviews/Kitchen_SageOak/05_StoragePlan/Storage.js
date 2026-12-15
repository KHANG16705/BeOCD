/* RASTER */
const manifest=JSON.parse(fs.readFileSync('../02_Assets/Manifest.json'));
const spr=new Map(manifest.items.map(i=>[i.id,read('../02_Assets/'+i.sprite.slice(0,-4))]));
const layers=new Map(manifest.tiles.map(i=>[i.name,{p:i.topLeft,a:read('../01_Furniture/Tiles/'+i.name)}]));
function draw(n){let {p,a}=layers.get(n);paste(a,...p)}
function tile(name,fn){fn()}
function sample(id,u,v,z){let m=manifest.items.find(a=>a.id===id),a=spr.get(id),[x,y]=P(u,v,z);
 oval(x,y,Math.floor(m.volume[0]*.55),Math.max(1,Math.floor(m.volume[1]*.21)),'3e2328',.32);
 paste(a,x-m.pivotPx[0],y+m.pivotPx[1]-a.height)}
function roll(x,y,z){
 box(x,y,z,32,6,6,['f7eab3','77aba8','47777c','423343','fff1c2']);
 front(x+2,y+6,z+1,16,3,'eff0d8');front(x+22,y+6,z+1,7,3,'e89741');
 L([x+1,y+2,z+6],[x+31,y+2,z+6],iv)
}
function tool(x,y,z,which){
 const stick=(c,t)=>{L([x,y,z],[x,y+22,z],c);L([x+1,y,z],[x+1,y+22,z],t);L([x-1,y,z],[x-1,y+22,z],c)};
 if(which===0){
  stick(ink,'ffa057');
  for(let u of [-4,-2,0,2,4]){let a=[x+u,y-8,z],b=[x,y-14,z];L([x,y,z],a,'c2d4e1');L(a,b,'e5edf3')}
 }else{
  stick(ink,'f3be74');let [a,b]=P(x,y-4,z);oval(a,b,5,4,ink);oval(a,b,4,3,'eba558');oval(a,b,2,1,'bc632f')
 }
}
function mitt(x,y,z){
 const corners=[[0,0],[1,-6],[5,-10],[10,-10],[13,-7],[13,1],[17,-3],[20,-1],[20,3],[14,10],[14,16],[0,16]];
 poly(corners.map(([u,v])=>P(x+u,y+v,z)),'d97f37',ink);
 for(let i=0;i<=9;i+=4)L([x+i,y-4,z],[x+i,y+13,z],'fdb963');
 top(x,y+13,14,4,z,'ffe8ab',ink)
}
// Actual front and independent shells. The two sides rise from the base to the underside of the lip.
function drawers(n){
 for(let j=2;j>=0;j--){
  let z=61-j*27;
  if(j!==n){panel(217,64,z,58,25,wood);handle(237,64,z+13,18)}
 }
 if(n<0)return;
 let z=61-n*27;
 front(218,63,z+1,56,23,'462529',ink);
 box(218,63,z+1,56,48,3,wal);
 top(220,65,52,44,z+4,'905232',ink);
 box(218,63,z+3,56,2,17,wal);
 box(218,63,z+2,2,48,18,wood);
 const div=(x,y,w,d)=>box(x,y,z+4,w,d,6,oak);
 if(n===0){for(let u of [232,244,256])div(u,65,1,44);
  sample('CT_01',224,84,z+5);sample('CT_03',236,84,z+5)
 }else if(n===1){for(let u of [236,254])div(u,65,2,44);
  tool(228,84,z+6,0);tool(244,84,z+6,1)
 }else{div(242,65,2,44);div(244,85,28,2);
  sample('KT_30',256,76,z+5);mitt(221,80,z+7)
 }
 box(272,63,z+2,2,48,18,wood);
 side(274,65,z+4,44,14,'b96936','773f26');
 L([274,66,z+17],[274,108,z+17],'ec9e53');
 L([274,66,z+8],[274,108,z+8],'9a4c29');
 box(217,110,z,58,2,25,wood);panel(217,112,z,58,25,oak);handle(237,112,z+13,18);
}
const spans=[[76,146,192],[146,216,186],[216,276,193]];
function wall(active){
 draw('Cubbies');
 if(active===0)sample('KT_23',100,20,157);
 if(active===1)sample('DS_01',164,16,157);
 if(active===2)sample('KT_14',240,24,157);
 for(let [l,r,h] of spans)box(l,0,h,r-l,32,3,oak);
 if(active===0)sample('KT_13',112,24,195);
 if(active===1)sample('DS_05',172,16,189);
 if(active===2)roll(224,24,196);
 draw('Canopy');
 /* LEAVES */
 if(active<0)return;
 const [l,r]=spans[active],A=active===2?sage:oak,d=(r-l)/2-2;
 for(let x of [l]){
  box(x,34,155,2,d,62,A);panel(x+2,34,155,d,62,A,true);
  if(active===1){side(x+2,39,162,d-9,48,'8baead',ink);side(x+2,42,163,3,46,'c7e4db');side(x+2,40,185,d-11,2,wood[0],ink)}
  box(x+2,34+d-6,161,2,3,5,brass)
 }
 // Open the far leaf beyond 90 degrees so the contents remain readable.
 const edge=(u,z)=>P(r-1+u*.88,34+u*.47,z);
 const plank=(a,b,lo,hi,c,B)=>poly([edge(a,lo),edge(b,lo),edge(b,hi),edge(a,hi)],c,B);
 let w=d+1;
 plank(0,w,155,217,A[1],ink);
 plank(4,w-4,160,212,active===1?'9dbab5':A[2],A[0]);
 line(edge(w,155),edge(w,217),A[2]);
 const f=edge(w,155),t=edge(w,217);
 poly([f,t,[t[0]+3,t[1]-1],[f[0]+3,f[1]-1]],A[2],ink);
 line(edge(1,216),edge(w,216),iv);
 if(active===1)line(edge(4,186),edge(w-4,186),ink);
 const [a,b]=edge(w-3,163);oval(a+4,b,2,2,ink);oval(a+4,b-1,1,1,gold)
}
function crop(x,y,w,h){let result=make(w,h);PNG.bitblt(im,result,x,y,w,h,0,0);return result}
let details=[];
for(let state=0;state<=6;state++){
 im=make(1280,720);rnd=71;rect(0,0,1280,720,'292731');
 draw('Shell');draw('WindowDoor');draw('Fridge');draw('Breakfast');
 sample('KT_01',24,132,94);sample('KT_02',24,180,94);sample('KT_03',28,212,94);
 /* BODY */
 draw('SinkClosed');drawers(state<4?-1:state-4);
 sample('KT_16',144,56,94);sample('KT_29',172,24,94);sample('KT_05',292,20,94);
 sample('KT_21',360,32,94);
 wall(state>0&&state<=3?state-1:-1);
 sample('KT_31',352,12,197);sample('KT_18',372,12,197);sample('KT_25',348,12,156);
 draw('StoolLeft');draw('Table');sample('KT_32',208,188,78);sample('KT_24',260,232,78);
 sample('KT_20',220,216,78);sample('KT_11',180,224,78);draw('StoolRight');
 save('Room'+state,crop(270,48,742,632));
 if(state>0){
  let [x,y]=state<=3?[665+(state-1)*70,181+(state-1)*35]:[764,390+27*(state-4)];
  let zoom=crop(x-84,y-75,168,150);details.push(zoom);save('Focus'+state,zoom);
 }
}
im=make(3*168*3+32,2*150*3+24);
rect(0,0,im.width,im.height,'292731');
details.forEach((s,i)=>paste(s,8+(i%3)*512,8+Math.floor(i/3)*458,3));save('Compare',im)

