// Mint & Warm Oak | 4 x 5 | concept compositor. Run with Node + pngjs 7.
const {PNG}=require('pngjs'), fs=require('node:fs'), path=require('node:path')
const base=path.join(__dirname,'..')
const atlases=['Fixtures','Accessories'].map(f=>PNG.sync.read(fs.readFileSync(path.join(__dirname,f+'.png'))))
const W=1280,H=720,O=[672,318],size=[256,320],height=216
const scene=new PNG({width:W,height:H}),data=scene.data, point=(u,v,z=0)=>[O[0]+u-v,O[1]+(u+v)/2-z]
const layout={roomTiles:[4,5],tilePx:[128,64],floorOrigin:O,wallHeight:height,canvas:[W,H],floorCorners:[[0,0],[256,0],[256,320],[0,320]].map(q=>point(...q)),sprites:[]}
const round=Math.round,abs=Math.abs,min=Math.min,max=Math.max,floor=Math.floor
function dot(x,y,c,a=1) {
 x=round(x);y=round(y)
 if(x<0||y<0||x>=W||y>=H)return
 const i=4*(x+W*y)
 if(a===1){data[i]=c>>16&255;data[i+1]=c>>8&255;data[i+2]=c&255;data[i+3]=255;return}
 for(let k=0;k<3;k++)data[i+k]=round(data[i+k]*(1-a)+(c>>(16-k*8)&255)*a)
}
for(let i=0;i<W*H;i++)data.writeUInt32BE(0x292731ff,i*4)
function line(p,q,c,t=1,a=1){
 let n=max(abs(p[0]-q[0]),abs(p[1]-q[1]),1)
 for(let j=0;j<=n;j++)for(let i=0;i<t;i++)dot(p[0]+(q[0]-p[0])*j/n,p[1]+(q[1]-p[1])*j/n+i,c,a)
}
function floorDraw(u0,u1,v0,v1,z,cb){
 for(let x=u0-v1;x<=u1-v0;x++)for(let y=Math.floor((u0+v0)/2);y<=(u1+v1)/2;y++){
   const u=y+x/2,v=y-x/2
   if(u<u0||v<v0||u>u1||v>v1)continue
   const color=cb(u-u0,v-v0)
   if(color!=null)dot(x+O[0],y+O[1]-z,...(Array.isArray(color)?color:[color]))
 }
}
const outline=0x432b30
// Slab, exposed sides and tilework.
for(const left of [true,false]){
 for(let t=0;t<=(left?256:320);t++){
  let [x,y]=left?point(t,320):point(256,t)
  for(let i=0;i<=16;i++)dot(x,y+i,i>=15?0x37232b:i===14?0x52343a:i<3?0x556364:i===3?0x85513b:i===5?0xe6a153:i<9?(left?0xb3693b:0x92452d):left?0x714133:0x5c342f)
 }
}
floorDraw(0,256,0,320,0,(u,v)=>{
 const x=floor(u)%32,y=floor(v)%32,i=floor(u/32),j=floor(v/32)
 if(u>=255.5||v>=319.5)return 0x4b6568
 if(u>=254||v>=318)return 0xedf3df
 if(x===0||y===0)return 0x7e999a
 if(x===1||y===1)return 0x9db8b4
 if(x===31||y===31)return 0xe4ebd9
 if(x===30||y===30)return 0xcedfd4
 if((x===5||x===6)&&y>4&&y<11&&((i*9+j*13)%7==2))return 0xcde0d7
 return [0xb8cdcc,0xb7cbcb,0xbfd3cd,0xb6cdca,0xb6ccc6][(i*13+j*7+i*j)%5]
})
const wallPos=(L,d,h)=>L?point(0,d,h):point(d,0,h)
function wall(left,len){
 const f=left?1:-1
 for(let d=0;d<=len;d++){
   const [x,b]=wallPos(left,d,0)
   for(let h=0;h<=height;h++){
     let c=left?0xadd3cc:0x98c2bb
     if(h<=83){
       let x=(d+floor(h/16)%2*16)%32,y=h%16
       c=left?0xf1eddd:0xdedfd2
       if(x===0||y===0)c=left?0xb5bcb1:0x9faea7
       else if(y===1||x===1)c=left?0xd4d9c9:0xc4cdbf
       else if(y===15||x===31)c=left?0xfffbeb:0xf0efde
     }
     if(h<9)c=[0x495658,0x54392d,0x875039,0x87432a,0x9d5534,0xbb763d,0xe6a663,0xffcf84,0x644034][h]
     if(h>=76&&h<=86){
       c=[0xb3b4a7,0x6c8986,0x487574,0x598e86,0x659d92,0x659d92,0x79b1a4,0x7cb9ab,0x457574,0xffddb0,0x7b5742][h-76]
       const p=abs((d%16)-8)+abs(h-81)
       if(p<3)c=p==2?0x34716a:0xffcd7d
     }
     if(h>=height-6)c=[0x639993,0x9b5d32,0xe29351,0xfbc27a,0xffdb9e,0xffe6b7,0x914c2e][h-height+6]
     if(d<=2||d>=len-1)c=h<9?0x542f2b:d==0?0x567971:0x779c8f
     dot(x,b-h,c)
   }
   for(let k=0;k<=8;k++)dot(x-f*k,b-height-k/2,k==8?outline:k==7?0xae6537:k===1?0xffdfa1:0xe4a264)
 }
 for(let h=0;h<=height;h++){
   const [x,y]=wallPos(left,len,h)
   for(let k=0;k<=8;k++)dot(x-f*k,y-k/2,k===0||k===8?outline:k==1?0xffd091:k===6?0x8c492e:k===7?0x77402f:left?0xbc6d3c:0x9c532f)
 }

 const cap=wallPos(left,len,height)
 line(cap,[cap[0]-8*f,cap[1]-4],outline)
}
wall(false,256);wall(true,320)
floorDraw(-8,0,-8,0,height,(u,v)=>u==0||v==0?outline:u>=7||v>=7?0xffde9a:0xe7a760)
for(let h=0;h<height;h++){dot(672,318-h,h<7?0x81492e:0x506e66,.5)}
// Flat contact shadows fall to the lower right.
function shadow(u,v,rx,ry,power=.55){
 floorDraw(0,256,0,320,0,(a,b)=>{
 let r=((a-u)/rx)**2+((b-v)/ry)**2
 return r<1?[0x2e2733,power*(r<.64?1:r<.84?.77:.48)]:null
 })
}
function patch(u,v,lu,lv,a=.42){
 floorDraw(0,256,0,320,0,(x,y)=>{
   let r=max(abs(x-u)-lu/2,0)**2+max(abs(y-v)-lv/2,0)**2
   return r<64?[0x352531,a*(r<6?1:r<25?.78:.38)]:null
 })
}
for(let i=0;i<=3;i++){
 line(point(0,i),point(256,i),0x433436,1,.12);line(point(i,0),point(i,320),0x433436,1,.12)
}
function rug(u,v,du,dv,tones){

 const sample=(a,b)=>{
 let edge=min(a,b,du-a,dv-b)
 if(max(0,6-min(a,du-a))**2+max(0,6-min(b,dv-b))**2>36)return -1
 if(edge<1)return 0
 if(edge<3)return 1
 if(edge<5||edge>=7&&edge<8)return 4
 if(edge>8 && edge<11 && (b<12||dv-b<12))return 3
   if(edge>8 && (a<16||du-a<16) && abs((b+1)%10-5)+abs(min(a,du-a)-12)<3)return 4
 return ((a+3*b)%19===3&&(b%4===0))?3:2
 }
 floorDraw(u,u+du,v,v+dv,-1,(a,b)=>sample(a,b)<0?null:[0x3c3340,.62])
 floorDraw(u,u+du,v,v+dv,1,(a,b)=>tones[sample(floor(a),floor(b))])
}


// Draw the sheets as textures. Anchor is the near bottom corner of each asset.
// scaleU and scaleV are the front and side screen pixel ratios. 'flip' reverses the viewing side.
function place(name,atlas,clip,anchor,p,scaleU,scaleZ,skew=0,cut=null,flip=false,sh=0,edge=.4){
 const [x0,y0,x1,y1]=clip,[ax,ay]=anchor,[cx,cy]=p
 const tex=atlases[atlas],sgn=flip?-1:1
 const [sideScale,sideSkew]=cut||[scaleU,skew]
 const mask=new Map(), shade=new Set()
 const reach=Math.ceil(max(abs(x0-ax),abs(x1-ax))*max(scaleU,sideScale))+2
 const high=Math.ceil((ay-y0)*scaleZ+reach*.65)+3,low=Math.ceil((y1-ay)*scaleZ+reach*.65)+3
 for(let ix=-reach;ix<=reach;ix++){
    let side=ix*sgn>0,dx=sgn*ix/(side?sideScale:scaleU),ox=ax+dx,oy=ay-dx*(side?sideSkew:skew)/scaleZ
    if(ox<x0||ox>=x1)continue
    for(let iy=-high;iy<=low;iy++){
       let sy=oy+iy/scaleZ
       if(sy<y0||sy>=y1)continue
       let a=0,r=0,g=0,b=0,cnt=0
       for(let du=-1;du<=1;du++)for(let dv=-1;dv<=1;dv++){
         let tx=round(ox+du*.3/(side?sideScale:scaleU)),ty=round(sy+dv*.3/scaleZ)
         if(tx<x0||ty<y0||tx>=x1||ty>=y1)continue
         let j=(ty*tex.width+tx)*4,aa=tex.data[j+3]/255
         cnt++;a+=aa;r+=tex.data[j]*aa;g+=tex.data[j+1]*aa;b+=tex.data[j+2]*aa
       }
       if(!cnt||a/cnt<.45)continue
       let X=round(cx)+ix,Y=round(cy)+iy
       const q=n=>max(0,min(255,round((n/a-128)*1.06/4)*4+128))
       mask.set(X+Y*W,q(r)*65536+q(g)*256+q(b))
    }
 }
 if(sh>0)for(let k of mask.keys())dot(k%W+sh,floor(k/W)+round(sh*.66),0x3a2030,.25)
 for(let [k,c] of mask){
  let x=k%W,y=floor(k/W)
  dot(x,y,c)
  if(!mask.has(k+1)||!mask.has(k+W))dot(x,y,0x3d2428,edge)
  else if(!mask.has(k-1)||!mask.has(k-W))dot(x,y,0x502a26,edge*.7)
 }
 const coords=[...mask.keys()]
 layout.sprites.push({name,atlas,clip,anchorPx:p,screenBounds:[min(...coords.map(k=>k%W)),min(...coords.map(k=>floor(k/W))),max(...coords.map(k=>k%W)),max(...coords.map(k=>floor(k/W)))]})
}
// Back wall fittings.

// Surface accents, all dimensions in design pixels.
function ellipse(x,y,rx,ry,c,a=1) {
 for(let j=-ry;j<=ry;j++)for(let i=-rx;i<=rx;i++)
   if(i*i/(rx*rx)+j*j/(ry*ry)<=1)dot(x+i,y+j,c,a)
}
function plank(u,v,z,w,d,thick,palette){
 for(let h=thick;h>=0;h--)floorDraw(u,u+w,v,v+d,z-h,(x,y)=>
   h==thick || x<1||y<1||x>w-1||y>d-1 ? palette[0] : x>y+w-d ? palette[1]:palette[2])
 floorDraw(u,u+w,v,v+d,z,(x,y)=>x<1||y<1||x>w-1||y>d-1?palette[0]:
   x>w-2||y>d-2?palette[4]:x<2||y<2?palette[2]:palette[3])
}
function jug(x,y,colors){
 let [line,dark,mid,light,shine,cap]=colors
 ellipse(x+3,y,13,5,0x492c32,.32)
 // Square sided bottle with a small handle.
 const rows=[6,8,9,10,10,10,10,10,10,10,10,10,10,10,9,9,8,8,7,7,6,5,3]
 for(let j=0;j<rows.length;j++){
  let r=rows[j]
  for(let i=-r;i<=r;i++){
   let c=abs(i)==r||!j?line:j===1?dark:i>r-5?dark:i>r-7?mid:i<-r+3?shine:i<0?light:mid
   if(i>0&&i<7&&j>=12&&j<=19){
    if((i===1||i===6||j==12||j==19))c=dark
    else if(i===2||j===13)c=line
    else continue
   }
   dot(x+i,y-j,c)
  }
 }
 for(let j=21;j<=27;j++)for(let i=-6;i<=1;i++)dot(x+i,y-j,i===-6||i===1||j===27?line:j===26?0xffdda2:i>=0?0xc67635:cap)
 ellipse(x-3,y-7,5,4,0xfff0c8)
 lineAt(x-6,y-8,6,0xe1ae68)
 lineAt(x-6,y-7,5,mid)
 lineAt(x-5,y-5,3,0xad947d)
}
function lineAt(x,y,n,c){for(let i=0;i<n;i++)dot(x+i,y,c)}
function laundry(){
 // Thin enamel top at a constant elevation, two small laundry products.
 plank(4,65,89,56,64,3,[0x6a535b,0xb19e9b,0xc5b5b4,0xfff2df,0xffffeb])
 jug(591,301,[0x3a3a4a,0x31566c,0x36859b,0x5eabb1,0xa4e3cf,0xf3a843])
 ellipse(614,294,9,4,0x4b3432,.22)
 for(let j=0;j<22;j++){
  let r=j<2?5:j<13?6:j<17?4:3
  for(let i=-r;i<=r;i++){
    let c=abs(i)===r||j===0||j===21?0x4e3042:j>=16?j===20?0xf8c7b7:0x975267:i>2?0xae6261:i===-4?0xffcb9d:i<-1?0xf8957d:0xde7769
    dot(614+i,294-j,c)
  }
 }
 ellipse(613,287,4,3,0xf9dca9)
 lineAt(611,287,4,0xbc6167)
}
function sandal(u,v){
 const pt=(a,b,z)=>point(u+a,v+b,z)
 function fill(z,x0,x1,y0,y1,rim,inside){
   floorDraw(u+x0,u+x1,v+y0,v+y1,z,(a,b)=>{
     const l=x1-x0,d=y1-y0
     if(min(a,l-a)+min(b,d-b)<2)return
     if(min(a,b,l-a,d-b)<1.15||min(a,l-a)+min(b,d-b)<3.5)return rim
     return inside
   })
 }
 fill(0,0,19,0,10,0x795a51,0x815340)
 fill(2,0,19,0,10,0x733935,0xffbb92)
 fill(4,1,11,0,10,0x783238,0xda6c53)
 fill(6,1,11,0,10,0x94473f,0xf18a64)
 line(pt(8,1,6),pt(8,9,6),0xffc791)
 line(pt(3,4,6),pt(3,7,6),0xffae76)
}

const moss=[0x395550,0x557866,0x86a775,0xa9bd80,0xe7de99]
const jade=[0x36545a,0x467778,0x609790,0x79aea1,0xf7e2ad]
rug(3,172,34,66,moss)
rug(82,138,104,55,jade)
patch(33,96,56,57)
patch(126,29,96,46)
shadow(226,47,25,26,.47)
// Door frame sits flush with the left wall.
place('Door',0,[1140,515,1500,1016],[1221,970],point(0,250),.414,.508,-.039,null,false,3)
// Twin light switch, glazed ivory.
for(let y=0;y<14;y++)for(let x=0;x<15;x++){
 const color=x===0||x===14||y===0||y===13?0x6a5141:x<2||y===12?0xffedbe:0xbb8454
 dot(...point(0,267+x,147+y),color)
 if(x>=3&&x<=11&&x!==7&&y>2&&y<11)dot(...point(0,267+x,147+y),y==3?0x705744:y>8?0xfffee4:0xe8d5ad)
}
place('Vent',1,[845,0,1250,413],[1114,367],point(238,0,145),.225,.22,.030,null,false,3)
place('Mirror',0,[640,528,1096,1015],[970,954],point(162,0,114),.291,.251,.080,[.28,-.009],false,5)
place('Towels',1,[0,842,416,1254],[183,1203],point(3,293,79),.159,.184,-.016,null,false,3)
place('LinenShelf',1,[0,0,410,416],[132,358],point(19,149,166),.253,.221,.027,[.293,-.04],false,4)
place('BathShelf',1,[418,836,842,1253],[535,1176],point(17,76,110),.196,.166,-.025,null,false,4)
place('Washer',0,[618,25,1050,496],[879,483],point(60,129),.362,.334,.092,[.466,-.030],true,0,.48)
laundry()
place('Vanity',0,[27,25,587,518],[435,503],point(170,52),.297,.378,.026,[.389,.012],false,0,.41)
place('Paper',1,[851,854,1250,1253],[1032,1150],point(195,4,65),.128,.125,.022,null,false,2)
place('Toilet',0,[1063,0,1536,513],[1248,477],point(239,62),.312,.285,.043,[.30,.004],false,0,.46)
shadow(20,286,15,12)
place('Plant',1,[419,0,828,411],[625,346],point(21,287,-3),.205,.214)
shadow(42,154,20,17)
place('Hamper',1,[0,420,417,829],[216,776],point(40,154,-10),.20,.217,0,null,false,0,.47)
shadow(231,105,12,13,.52)
place('Bin',1,[836,418,1254,824],[1045,771],point(230,105,-8),.167,.165,0,null,false,0,.54)
shadow(217,166,16,15)
place('Stool',1,[418,420,831,831],[621,770],point(215,166,-14),.203,.17,.02,[.202,-.01])
shadow(143,267,92,36,.55)
sandal(88,106);sandal(88,121)
place('Bathtub',0,[10,535,595,990],[387,962],point(217,300),.518,.399,.128,[.51,.048],false,0,.5)


function present(file,w,h,k){
 const p=new PNG({width:w,height:h})
 for(let y=0;y<h;y++)for(let x=0;x<w;x++){
    let X=floor((x+.5-w/2)/k+640),Y=floor((y+.5-h/2)/k+360)
    p.data.writeUInt32BE(data.readUInt32BE((Y*W+X)*4),(y*w+x)*4)
 }
 fs.writeFileSync(path.join(base,file+'.png'),PNG.sync.write(p))
}
present('Bathroom_MintOak_1x',1280,720,1)
present('Bathroom_MintOak_1920x1080',1920,1080,1.5)
present('Bathroom_MintOak_Detail_2x',1920,1080,2)
const guide=(a,b)=>{
 line(a,b,0x2d3c4a,3,.48)
 line([a[0],a[1]+1],[b[0],b[1]+1],0xffe98f)
}
for(let i=0;i<=4;i++)guide(point(i*64,0),point(i*64,320))
for(let j=0;j<=5;j++)guide(point(0,j*64),point(256,j*64))
for(let i=0;i<=4;i++)for(let j=0;j<=5;j++){
 let [x,y]=point(i*64,j*64)
 ellipse(x,y+1,2,2,0x423031)
 ellipse(x,y+1,1,1,0xffffdb)
}
present('Bathroom_MintOak_Grid_2x',1280,1080,2)
fs.writeFileSync(path.join(__dirname,'ReviewLayout.json'),JSON.stringify(layout,null,2)+'\n')

