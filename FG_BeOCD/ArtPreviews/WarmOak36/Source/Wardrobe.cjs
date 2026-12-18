// Render the interactive Warm Oak wardrobe on its native 2:1 pixel grid.
// Run from this folder with Node and pngjs. All coordinates are source pixels.
const fs=require('fs'), path=require('path'), {PNG}=require('pngjs')
const root=path.resolve(__dirname,'../../../Assets/_Game/Demos/BedroomWarmOak')
const out=path.join(root,'Sprites/Wardrobe')
fs.mkdirSync(out,{recursive:true})
let im
function canvas(width,height){im=new PNG({width,height})}
function save(id){fs.writeFileSync(path.join(out,id+'.png'),PNG.sync.write(im))}
function px(x,y,c){
 x=Math.round(x);y=Math.round(y)
 if(x>=0&&y>=0&&x<im.width&&y<im.height)
 im.data.writeUInt32BE(c*256+255,4*(y*im.width+x))
}
function line(x,y,X,Y,c){
 let n=Math.max(1,Math.abs(X-x),Math.abs(Y-y))
 for(let i=0;i<=n;i++)px(x+(X-x)*i/n,y+(Y-y)*i/n,c)
}
function stroke(c,...p){for(let i=2;i<p.length;i+=2)line(p[i-2],p[i-1],p[i],p[i+1],c)}
function poly(c,edge,...p){
 for(let y=0;y<im.height;y++){
  const xs=[]
  for(let k=0,i=p.length-2;k<p.length;i=k,k+=2){
   let a=p[i+1],b=p[k+1]
   if(Math.min(a,b)<=y&&Math.max(a,b)>y)xs.push(p[i]+(y-a)*(p[k]-p[i])/(b-a))
  }
  xs.sort((a,b)=>a-b)
  for(let k=0;k<xs.length;k+=2)for(let x=Math.ceil(xs[k]);x<xs[k+1];x++)px(x,y,c)
 }
 if(edge)stroke(edge,...p,p[0],p[1])
}
const ink=0x462533, brass=0xc7803b, bright=0xffd982
const hues=[
 [0x6e302b,0xa94635,0xdc6043,0xf48054,0xffb67c],
 [0x753729,0xb9573d,0xe7785c,0xf89a76,0xffc293],
 [0x6e3720,0xb66127,0xd88738,0xf6aa4e,0xffdb89],
 [0x714320,0xa6712d,0xd9a343,0xf3c257,0xffe996],
 [0x423e28,0x61713a,0x8b9a48,0xadb861,0xe4da82],
 [0x273f42,0x37605d,0x52897d,0x72ab95,0xa7d3b2],
 [0x23304b,0x354f6d,0x49779a,0x6596bc,0xa3c6cd],
 [0x27263e,0x334567,0x4d608a,0x7180a4,0x9cabc9]
]
const cream=[0x725039,0xa67951,0xd5a774,0xf1c88a,0xffedbb]
const rose=[0x5a3039,0x984345,0xc96c66,0xe49482,0xffcab0]
// The original FF_WARDROBE is the master. Bake the visible section at each
// overlap into its own cell, followed by the fully exposed front shirt for dragging.
// Masks follow the original hems and sleeves, in coordinates along the rail.
// In the original order every visible pixel is copied from the source unchanged.
function readSprite(name){return PNG.sync.read(fs.readFileSync(path.join(root,'Sprites',name+'.png')))}
function rgb(source,x,y){return source.data.readUInt32BE((y*source.width+x)*4)>>>8}
const oak=readSprite('Room/FF_WARDROBE')
const source=(x,y)=>rgb(oak,x+114,y+45)
const seam=[
 [2,26,36,46,55,65,74,84],[8,26,36,46,55,65,74,84],
 [12,26,36,42,53,62,73,83],[17,29,36,46,56,64,76,86],
 [19,31,38,47,58,68,78,88],[22,32,40,50,61,71,80,91],
 [26,33,42,52,62,72,82,92],[30,34,43,53,63,73,82,92],
 [32,34,43,53,63,73,82,92],[34,31,40,50,60,70,79,89],
 [56,31,40,50,60,70,79,89]
]
function slotAt(x,z){
 let k=1
 while(k<seam.length-1 && z>seam[k][0])k++
 const a=seam[k-1],b=seam[k],t=(z-a[0])/(b[0]-a[0])
 for(let i=1;i<=7;i++)if(x<Math.round(a[i]+t*(b[i]-a[i])))return i-1
 return 7
}
const cloth=[
 [0x753b2b,0x994e43,0xc4664d,0xd87859,0xe78766,0xf49c74],
 [0x85433b,0xae5944,0xd87859,0xe78766,0xf49c74,0xf4b48c],
 [0x7b492f,0x9d5631,0xc0763e,0xd88e50,0xe39954,0xeda85e],
 [0x694333,0x885831,0xb18b58,0xc5903b,0xd6a74d,0xecbe6a],
 [0x344127,0x44543c,0x586943,0x859354,0x90a161,0xacb36a],
 [0x254244,0x376563,0x447978,0x558887,0x78a19a,0x91b191],
 [0x2e3641,0x374457,0x405673,0x4b6791,0x5f80a1,0x7898b4],
 [0x252536,0x30303a,0x374457,0x405673,0x4b6791,0x5f80a1]
]
function light(c){return ((c>>16)*3+((c>>8)&255)*5+(c&255)*2)/10}
function dye(c,slot,id,z){
 if(slot===id || z<=8 || light(c)<49)return c
 // Keep brass, the wall of the recess and the original outlines.
 if(z<=18 && [0xecbe6a,0xfacb86,0xd6a74d,0xdba246,0xebd1a5,0xe5c794].includes(c))return c
 const from=cloth[slot],to=cloth[id]
 let index=0
 for(let j=1;j<from.length;j++)if(Math.abs(light(c)-light(from[j]))<Math.abs(light(c)-light(from[index])))index=j
 return to[index]
}
function segment(x,z,c){
 if(z<=1 || z>56)return false
 if(z<=8)return ![0x522927,0x492628,0x331f23,0x412329,0x592e28,0x603126,0x693328,0x753b2b].includes(c)
 if(z<18 && [0x522927,0x492628,0x331f23,0x412329,0x592e28].includes(c))return false
 if(x<=13 && z>=27 || x<22 && z>=x+34)return false
 if(z>=55 && light(c)<52)return false
 if(x>=98 && (z>=36 || z<20))return false
 return true
}
// Cover only the native area occupied by the separated cut-outs. All other
// pixels, including the brass rod and shelf trim, come from the room sprite.
canvas(94,112)
const cells=[]
for(let x=11;x<=100;x++)for(let z=2;z<=56;z++){
 const y=z+60-(x>>1),c=source(x,y)
 if(!oak.data[((y+45)*oak.width+x+114)*4+3] || !segment(x,z,c))continue
 const slot=slotAt(x,z)
 const dx=x-22-10*slot,dy=y-49+5*slot
 if(Math.abs(dx)>=16 || dy< -6 || dy>=62)throw Error('Mask outside frame')
 cells.push({slot,dx,dy,c,z})
 px(x-10,y-3,z>51?0x753b2b:0x522927)
}
save('RailOak')
for(let id=0;id<8;id++){
 canvas(32*9,68)
 for(let {slot,dx,dy,c,z} of cells){
  const color=dye(c,slot,id,z)
  px(32*slot+16+dx,6+dy,color)
  if(slot===0)px(32*8+16+dx,6+dy,color)
 }
 save('Hang'+id)
}

// A low box with rounded folded corners. Every band follows the same pair of axes.
function fold(cx,cy,a,b,h,c){
 const [edge,dark,base,light,hi]=c
 const point=(u,v,z=0)=>[cx+u-v,cy+(u+v)/2-z]
 const shape=(z,round)=>[[0,round],[round,0],[a-round,0],[a,round],[a,b-round],[a-round,b],[round,b],[0,b-round]].flatMap(([u,v])=>point(u,v,z))
 for(let j=0;j<h;j++)poly(dark,edge,...shape(j,2))
 for(let j=1;j<h;j++){
  line(...point(1,b,j),...point(a-1,b,j),j===1?dark:base)
  line(...point(a,b-1,j),...point(a,1,j),j===1?base:light)
 }
 poly(light,edge,...shape(h,2))
 stroke(hi,...point(1,b-1,h),...point(a-2,b-1,h),...point(a-1,b-2,h),...point(a-1,1,h))
 return point
}
// Folded clothing retains the project's original masks, seams and pivots.
// Only swap cloth palette entries. The gold stitching and underlayer are shared.
function variant(id,original,from,to){
 const art=readSprite("Items/"+original)
 const map=new Map(from.map((c,i)=>[c,to[i]]))
 canvas(art.width,art.height)
 for(let y=0;y<art.height;y++)for(let x=0;x<art.width;x++){
  const index=(y*art.width+x)*4,c=rgb(art,x,y)
  if(art.data[index+3])px(x,y,map.get(c)??c)
 }
 save(id)
}
variant('FoldCoral','IT_13_BLUE',[0x2b2b3e,0x353d59,0x455273,0x546286,0x6c789a,0x808bae,0x949dc0,0xa6a9be],
 [0x45252b,0x653033,0x864039,0xa35044,0xbb6250,0xd87859,0xe78766,0xf4a782])
const indigo=[0x192233,0x293953,0x314365,0x334769,0x394f73,0x4a6690,0x54709c,0x5575a5]
variant('DenimBlue','IT_13_JEANS',indigo,[0x233146,0x334a67,0x415e7c,0x466686,0x4e7194,0x668bac,0x749bbc,0x83a8c6])
variant('DenimSlate','IT_13_JEANS',indigo,[0x212735,0x2d3541,0x353e4e,0x404959,0x475265,0x606e84,0x738094,0x8391a3])
function pocket(id,c,type){
 canvas(36,28)
 const [edge,dark,base,light,hi]=c
 if(type==='Belt'){
  for(let y=17;y>=11;y--)for(let x=-11;x<=11;x++){
   let z=Math.round(5*Math.sqrt(1-(x/11)**2))
   line(18+x,y-z,18+x,y+z,y===11?light:x<0?dark:base)
   px(18+x,y+z,y===17?edge:y===11?hi:x<0?dark:base)
   px(18+x,y-z,edge)
  }
  for(let r=6;r>=1;r-=3)for(let a=0;a<6.29;a+=.04)px(18+r*Math.cos(a),11+Math.round(r*.52*Math.sin(a)),edge)
  poly(dark,ink,12,15,18,16,18,22,12,21)
  stroke(bright,13,20,13,16,17,17,17,21,13,20);px(15,18,brass)
  stroke(light,20,16,20,20);px(24,17,edge)
 }else if(type==='Socks'){
  for(let x of [21,14]){
   poly(base,edge,x-6,13,x-5,10,x+2,6,x+5,6,x+7,9,x+7,14,x-1,20,x-5,19,x-6,17)
   poly(light,null,x-5,12,x+1,8,x+4,7,x+6,10,x,14)
   stroke(hi,x-4,11,x+2,7,x+4,7)
   stroke(dark,x-5,14,x-3,12,x,12,x+1,14,x+1,17,x-2,19,x-4,17)
   stroke(cream[4],x,10,x+3,12,x+4,15);px(x-2,15,hi)
  }
 }else{
  const p=fold(18,9,12,14,5,c)
  if(type==='Briefs'){
   poly(hi,edge,...p(1,2,5),...p(1,12,5),...p(4,13,5),...p(4,1,5))
   stroke(dark,...p(5,2,5),...p(10,6,5),...p(10,8,5),...p(5,12,5))
   stroke(base,...p(6,4,5),...p(9,7,5),...p(6,10,5))
   px(...p(2,7,5),dark)
  }else{
   for(let i of [6,9])stroke(hi,...p(i,1,5),...p(i,13,5),...p(i,14,1))
   stroke(dark,...p(12,2,2),...p(12,12,2))
   for(let i=2;i<13;i+=3)px(...p(12,i,1),hi)
  }
 }
 save(id)
}
pocket('BeltCocoa',[0x431f1e,0x673229,0x914830,0xb56a3e,0xe8a969],'Belt')
pocket('BeltNavy',[0x252130,0x36303c,0x464453,0x74656a,0xb0a098],'Belt')
for(const [t,pal] of [['Socks',[cream,hues[6],rose]],['Briefs',[hues[7],hues[5],hues[6]]],['Towel',[rose,cream,hues[5]]]])
 pal.forEach((c,i)=>pocket(t+i,c,t))
