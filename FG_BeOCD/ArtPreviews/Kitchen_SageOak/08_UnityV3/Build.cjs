// Run node Build.cjs PATH_TO_KitchenV3 with pngjs 7 installed. No V2 assets are modified.
const fs=require('fs'),path=require('path'),{PNG}=require('pngjs');
const dest=path.resolve(process.argv[2]);
if(path.basename(dest)!=='KitchenV3')throw Error('Expected KitchenV3');
process.chdir(path.join(__dirname,'../07_RackPreview'));
const old='../../../Assets/_Game/Demos/KitchenV2/',out=dest+'/Sprites/';
for(let dir of ['Room','Close','Tiles']){
 fs.mkdirSync(out+dir,{recursive:true});
 for(let file of fs.readdirSync(old+'Sprites/'+dir))if(file.endsWith('.png'))
  fs.copyFileSync(old+'Sprites/'+dir+'/'+file,out+dir+'/'+file)
}
const m=JSON.parse(fs.readFileSync(old+'Manifest.json'));m.version='KitchenV3';
const preview=fs.readFileSync('RackTest.html','utf8');
const layers=JSON.parse(preview.split('const data=')[1].split(',images={}')[0]);
function tile(name,img){
 fs.writeFileSync(out+'Tiles/'+name+'.png',PNG.sync.write(img));
 m.tiles.push({name,sizePx:[img.width,img.height],topLeft:[0,0]});
}
for(let [name,uri] of Object.entries(layers)){
 let img=PNG.sync.read(Buffer.from(uri.split(',')[1],'base64'));tile('Fit_'+name,img);
 if(['cup','blue','green'].includes(name)){
  let a=new PNG({width:img.width,height:img.height});
  for(let k=0;k<img.data.length;k+=4)img.data.copy(a.data,a.data.length-k-4,k,k+4);
  tile('Fit_'+name+'Flat',a);
  for(let j=1;j<=6;j++){
   const theta=j*Math.PI/7,c=Math.cos(theta),s=Math.sin(theta);
   const frame=new PNG({width:200,height:200});
   for(let v=0;v<200;v++)for(let u=0;u<200;u++){
    const x=Math.floor(c*(u-100)+s*(v-100)+a.width/2),y=Math.floor(-s*(u-100)+c*(v-100)+a.height/2);
    if(x>=0&&x<a.width&&y>=0&&y<a.height)a.data.copy(frame.data,(v*200+u)*4,(y*a.width+x)*4,(y*a.width+x)*4+4)
   }
   tile('Fit_'+name+j,frame)
  }
 }
}
tile('Fit_drawer',PNG.sync.read(fs.readFileSync('Tray_Empty_1x.png')));
const src=fs.readFileSync('../Source/Build.cjs','utf8');
const art=fs.readFileSync('Design.js','utf8').split('for(let [n,state]')[0];
const extra=`
// Isometric silhouettes for the small room view, centered at the actual rack foot.
for(let type of ['large','small','cup','blue','green']){
 im=make(44,40);
 let cup=type==='cup',small=type==='small';
 if(small||type==='large'){
  let r=small?9:13;
  for(let y=-r;y<=r;y++){
   let dx=R(r*.8*Math.sqrt(1-y*y/(r*r))),x=22+R(y*.11);
   f(x-dx,35-r+y,dx*2+1,1,dark);
   if(dx>1)f(x-dx+1,35-r+y,dx*2-1,1,iv);
   if(dx>3)put(x+dx-2,35-r+y,small?'bd5723':'4468b5')
  }
 }else{
  if(cup){o(29,30,4,4,ink);o(29,30,3,3,iv);o(29,30,2,2,darkOak)}
  for(let j=0;j<=9;j++){
   let r=cup?6:4+R(j/3);
   o(22,26+j,r+1,3,dark);o(22,26+j,r,2,cup?milk:type==='blue'?'4468b5':'68a48a')
  }
  o(22,26,5,3,dark);o(22,26,4,2,iv);put(20,31,snow)
 }
 tile('Fit_iso'+type,im)
}

for(let [type,fn] of [['spoon',spoon],['fork',fork],['stick',stick],['knife',knife]]){
 im=make(110,398);
 if(type==='stick'){stick(48,0);stick(62,0)}else fn(55,0);
 tile('Fit_'+type,im)
}
// Intermediate views of the plates as their circular faces turn edge-on.
for(let small of [0,1])for(let j=1;j<=6;j++){
 im=make(232,232);
 const t=j/7, a=t*Math.PI/2, r=small?76:105;
 const rx=r*Math.cos(a)+22*Math.sin(a),ry=r*(.5+.5*Math.sin(a));
 for(let [s,c] of [[1,dark],[.96,milk],[.9,small?'cc671b':'365195'],[.82,milk],[.68,'e6bf89'],[.63,'fff1d0']]){
  for(let y=-Math.floor(ry*s);y<=ry*s;y++){
   let w=rx*s*Math.sqrt(Math.max(0,1-(y/(ry*s))**2)),x=116-y*.21256*t;
   f(R(x-w),116+y,R(x+w)-R(x-w)+1,1,c)
  }
 }
 if(small){o(116,116,12,12,'e5751e');o(121,104,4,6,'598344')}
 else for(let d of [-1,1]){ln(116,131,116+d*10,107,'427760');o(116+d*10,107,6,5,'43619d')}
 tile('Fit_'+(small?'small':'large')+j,im)
}
`;
new Function('fs','PNG','tile',src.slice(src.indexOf('const save='),src.indexOf('let tilelist='))+art+'\n'+extra)(fs,PNG,tile);

// Give the six pairs 12 units. Move the actual right separator one unit too.
m.surfaces.Tray3[2]=257;m.surfaces.Tray4[0]=258;
const model=fs.readFileSync('../05_StoragePlan/Storage.js','utf8');
const drawer=model.slice(model.indexOf('function drawers'),model.indexOf(' box(272,63'))
 .replace(/  (?:sample|tool).*\n/g,'\n').replace('[232,244,256]','[232,244,257]')+'}';
new Function('fs','PNG','root',src.slice(src.indexOf('const save='),src.indexOf('function render('))+
 drawer+"\ntile('Lower1',()=>drawers(0))")(fs,PNG,out);
const slots=m.slots=[];
function slot(surface,kind,u,v,w,d,x,y,step,depth=1){
 const z=m.surfaces[surface][4];
 slots.push({surface,kind,u,v,w,d,x,y,step,depth,z});
}
for(let row=0;row<2;row++)[298,451,604,783,953].forEach((x,j)=>
 slot('CupsB',j<3?'bowl':'cup',[155,169,183,196,208][j],9+16*row,j<3?14:12,j<3?14:10,x,183+120*row,j<3?152:170));
for(let g of [0,1])for(let i=0;i<6;i++)slot('DishesB',g?'small':'large',(g?184:152)+4*i,16,4,g?18:26,(g?684:242)+i*(g?60:68),600,g?60:68);
for(let a of [0,1])for(let j=0;j<3;j++)slot('Tray'+(a+1),a?'fork':'spoon',(a?[235,239,242][j]:222+4*j),88,a?3:4,a?20:18,(a?375:104)+59+70*j,a?142:150,70,2);
for(let j=0;j<6;j++)slot('Tray3','stick',246+2*j,88,2,24,688+35*j,132,35);
for(let j=0;j<3;j++)slot('Tray4','knife',260+4*j,88,4,26,973+74*j,135,74);
const list=m.items;
for(let i of [32,33,34,35,36,37,40,40,40,40,42,42,42,42,44,44,44,44,46,46]){
 list.push({...list[i],id:'V3_'+list.length});
}
// Two further small dishes are needed in addition to the original pair.
list.push({...list[34],id:'V3_80'},{...list[35],id:'V3_81'});
function place(i,key,n,level=0){
 const a=slots[n],u=Math.round(a.u/4)*4,v=Math.round(a.v/4)*4,z=a.z+3*level;
 list[i][key]={surface:a.surface,uv:[u,v],baseZ:z,slot:n,positionPx:[608+u-v,302+(u+v)/2-z]}
}
function onFloor(i,u,v){
 list[i].before={surface:'Floor',uv:[u,v],baseZ:0,positionPx:[608+u-v,302+(u+v)/2]}
}
function group(type,ids,indices,level=0){
 ids.forEach((i,j)=>{list[i].fit=type;place(i,'after',indices[j],level)})
}
group('large',[32,60,33,6,61,7],[10,11,12,13,14,15]);
group('small',[34,62,63,35,80,81],[16,17,18,19,20,21]);
group('blue',[36,37,8],[0,1,2]);group('green',[9,64,65],[5,6,7]);
group('cup',[38,39,10,11],[3,4,8,9]);
group('spoon',[40,66,67],[22,23,24]);group('spoon',[41,68,69],[22,23,24],1);
group('fork',[42,70,71],[25,26,27]);group('fork',[43,72,73],[25,26,27],1);
group('stick',[74,75,44,45,76,77],[28,29,30,31,32,33]);
group('knife',[78,46,79],[34,35,36]);
for(let i of [32,60,61,62,63,36,64,39,38,40,66,42,70,74,75,78])list[i].before={...list[i].after};
// Keep the two mugs on the counters playable and put sample cups in the rack instead.

for(let row of [[65,28,248],[67,124,304],[68,136,304],[69,148,304],[71,20,276],[72,20,300],[73,8,304],[76,260,84],[77,276,84],[79,292,84],[80,260,124],[81,296,116]])onFloor(...row);
// One plate occupies only one rail even for the former illustrative stacks.
for(let i of [6,7,8,9])list[i].name=i<8?'Đĩa men':'Bát men';
// One room sprite per pickup. Keep canvas size, center of contact and scale of the V2 item.
const singles=`
for(let i of [6,7,8,9]){
 const a=list[i], [w,h]=a.sizePx, x=a.pivotPx[0], y=h-a.pivotPx[1];
 im=make(w,h);
 if(i<8){
  const r=i===6?17:16;
  o(x,y-1,r,9,dark);o(x,y-2,r,9,dark);o(x,y-2,r-1,8,milk);
  o(x,y-2,r-3,7,cobalt[2]);o(x,y-2,r-4,6,milk);
  for(let s of [-1,1]){ln(x,y+1,x+s*4,y-5,jade[1]);o(x+s*4,y-5,2,1,cobalt[3]);put(x+s*2,y-1,jade[2])}
  a.volume[2]=4
 }else{
  for(let j=0;j<10;j++){
   let r=5+R(Math.sqrt(j/9)*6);
   o(x,y-j,r,4,dark);o(x,y-j,r-1,3,i===8?cobalt[2]:jade[3])
  }
  for(let t of [-6,-2,2,6])o(x+t,y-4,1,1,milk);
  o(x,y-9,10,3,milk);o(x,y-10,7,2,'cead87');a.volume[2]=9
 }
 save(out+a.sprite.slice(0,-4),im)
}
`;
new Function('fs','PNG','out','list',src.slice(src.indexOf('const save='),src.indexOf('let tilelist='))+art+singles)(fs,PNG,out,list);
fs.writeFileSync(dest+'/Manifest.json',JSON.stringify(m,null,2)+'\n');
