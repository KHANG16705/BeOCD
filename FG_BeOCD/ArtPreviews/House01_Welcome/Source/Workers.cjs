// House 01. Shared sprite dimensions and palette. All directions have the same foot origin.
const fs=require('fs'),path=require('path'),{PNG}=require('pngjs')
const atlas=PNG.sync.read(fs.readFileSync(path.join(__dirname,'HouseCast.png')))
const ink='382531',edge='622f25',skin='ffc38b',shade='dc8857',warm='ffa873',light='ffdda0',
 ivory='ffedcb',linen='eacda5',fold='bf9271',hem='83604b',
 pine='313b32',moss='54624c',dark='414d3b',leaf='778060',rim='9ea578',
 jeans='3a3c42',wash='55525d',seam='292731',cuff='847166',sole='e3bc83',shoe='73402c',saddle='ae6439',
 brass='d89438',sun='ffdd7b',blue='517397',sky='8cb7d3',orange='e58630',dress='b64935',red='e37245'
const palette=[ink,edge,skin,shade,warm,light,ivory,linen,fold,hem,pine,moss,dark,leaf,rim,jeans,wash,seam,cuff,sole,shoe,saddle,brass,sun,blue,sky,orange,dress,red,
 '2e1d22','40211a','552b23','68322a','793b2c','884430','9c5238','bd6844','df6d28','f48935','ffc99c','fbb27f','ee9a68','ae5b35','ffdfa9',
 '392829','4e3736','604443','755857','293047','444d62','606882','7d899a','8f3f2b','e8bb84','c98537','d1a580','b4895b','51492f']
const colors=palette.map(c=>[0,2,4].map(i=>parseInt(c.slice(i,i+2),16)))
function nearest(rgb){
 let best=Infinity,key
 for(let i=0;i<colors.length;i++){
  const c=colors[i],d=(rgb[0]-c[0])**2+1.3*(rgb[1]-c[1])**2+(rgb[2]-c[2])**2
  if(d<best){best=d;key=palette[i]}
 }
 return key
}
// Atlas import uses small central samples per texel. Preserve transparent margins
// and keep a single colour per pixel for the low-resolution walk sprites.
function tile(image,x,y,width,height,w,h){
 const pixels=[]
 for(let v=0;v<h;v++)for(let u=0;u<w;u++){
  let count=0,rgb=[0,0,0]
  for(let j=-1;j<=1;j++)for(let i=-1;i<=1;i++){
   const X=Math.floor(x+(u+.5+i*.18)*width/w),Y=Math.floor(y+(v+.5+j*.18)*height/h)
   const k=(image.width*Y+X)*4
   if(image.data[k+3]<128)continue
   count++
   for(let ch=0;ch<3;ch++)rgb[ch]+=image.data[k+ch]
  }
  if(count>=5) pixels.push([u,v,nearest(rgb.map(c=>c/count))])
 }
 return pixels
}

const names=['An','Nhi','Lan','Minh']
const mid=[217,655,1091,1545]
const eyes=[[[244,222],[313,209]],[[697,237],[763,223]],[[1130,232],[1198,215]],[[1574,229],[1640,212]]]
const lip=[[283,264],[734,276],[1166,273],[1609,272]]
// Face and shoulders are sampled on one pixel grid for all four characters.
// The world head occupies about 38px. Hair and ribbons sit outside the head height.
function sample(id,back,w,h){
 const centre=mid[id],sx=centre-210,sy=back?447:0
 return tile(atlas,sx,sy,420,424,w,h)
}
const busts=names.map((_,id)=>[sample(id,false,58,58),sample(id,true,58,58)])
const faceX=(id,x,w)=>Math.floor((x-mid[id]+210)*w/420)
const faceY=(y,h)=>Math.floor(y*h/424)
module.exports=function build({make,set,put,rect,line,poly,oval}){
 function portrait(name,mood){
  const id=names.indexOf(name),f=make(96,102);set(f)
  const X=x=>faceX(id,x,96),Y=y=>faceY(y,102)
  for(const [x,y,c] of sample(id,false,96,102))put(x,y,c)
  const [mx,my]=[X(lip[id][0]),Y(lip[id][1])]
  if(mood==='wink'){
   for(const [a,b] of eyes[id]){
    let x=X(a),y=Y(b)
    rect(x-3,y-5,7,11,skin)
    for(let j=0;j<2;j++){line([x-4,y+1+j],[x,y-2+j],edge);line([x,y-2+j],[x+4,y+1+j],edge)}
   }
   poly([[mx-10,my-1],[mx+7,my-3],[mx+5,my+3],[mx+1,my+5],[mx-5,my+5]],'913931',edge)
   line([mx-8,my],[mx+5,my-2],ivory);line([mx-7,my+1],[mx+5,my-1],ivory)
   rect(mx-4,my+3,6,2,'f58d66')
   const x=27,y=41
   poly([[x,y],[x-4,y+10],[x-3,y+13],[x,y+14],[x+3,y+12],[x+3,y+9]],'8be2ce','336660')
   line([x,y+5],[x-1,y+10],ivory)
  }else if(mood==='concern'){
   rect(mx-5,my-2,11,5,skin);oval(mx,my,2,2,edge);rect(mx-1,my+1,3,1,'e78362')
  }else if(mood==='warm'){
   line([mx-4,my-1],[mx,my+2],edge);line([mx,my+2],[mx+4,my-2],edge)
  }
  return f
 }
 function person(name,dir,pose='Idle',frame=0){
  const id=names.indexOf(name),lan=id===2,minh=id===3,owner=id>=2,back=dir>=2,flip=dir===1||dir===3
  const carry=pose==='CarryWalk',walk=pose==='Walk'||carry,hug=pose==='Hug'
  const f=make(96,128);set(f)
  const phase=walk?[1,0,-1,0][frame]:0
  const bob=(walk&&frame%2?-1:!walk&&frame===2?1:0)+[0,2,1,-1][id]
  let ox=0,oy=0
  function at(x=0,y=0){ox=x;oy=y}
  const X=x=>flip?96-x-ox:x+ox
  function pts(a){const out=[];for(let i=0;i<a.length;i+=2)out.push([X(a[i]),a[i+1]+oy]);return out}
  function p(c,a,b=c){poly(pts(a),c,b)}
  function l(c,...a){const q=pts(a);for(let i=1;i<q.length;i++)line(q[i-1],q[i],c)}
  function r(c,x,y,w=1,h=1){rect(X(flip?x+w-1:x),y+oy,w,h,c)}
  function leg(near){
   const step=near?phase:-phase,passing=walk&&frame===(near?3:1)
   const hip=(near!==back)?42:54,k=hip+4*step+(passing?3:0),foot=hip+step*9-(passing?3:0)
   const y=(near?119:113)+(back?-3:3)*step-(passing?4:0)+(back?1:-1)
   at()
   p(lan?shade:near?jeans:seam,[hip-6,88+bob,hip+6,88+bob,k+5,102,foot+4,y-4,foot-4,y-4,k-5,102],ink)
   p(lan?skin:near?wash:jeans,[hip-4,93+bob,hip+1,92+bob,k+1,100,k-2,103,foot+1,y-7,foot-3,y-7,k-4,103])
   if(!lan)l(seam,k-3,103,k+1,101)
   at(foot,y)
   if(!back){
    p(lan?dress:shoe,[-5,-6,2,-5,5,-6,10,-1,10,2,7,4,3,4,-5,0],ink)
    l(sole,-4,-1,4,3,7,3,9,2)
    p(lan?red:saddle,[-3,-4,1,-3,4,-5,8,0,4,0])
    l(ivory,2,-3,4,-4);l(linen,4,-1,6,-2)
   }else{
    p(shoe,[-5,-6,1,-6,5,-9,10,-8,10,-5,2,1,-3,1,-5,-1],ink)
    l(sole,-4,-2,-2,0,1,0,9,-6);l(saddle,-4,-5,0,-4,5,-8,8,-8)
   }
   if(!lan){
    p(cuff,[-5,-10,0,-9,5,-10,5,-6,0,-5,-5,-6],seam)
    l(fold,-4,-9,-1,-8,1,-8)
   }
  }
  function torso(){
   at(0,bob)
   p(lan?dress:minh?blue:linen,[34,71,43,65,55,65,63,70,62,83,64,93,51,97,35,94,33,82],ink)
   if(lan){
    p(dress,[38,77,59,77,66,99,57,102,44,104,30,100],edge)
    p(red,[43,81,54,82,57,101,46,102,37,100])
    l('ffae6e',32,99,45,102,58,100,64,98)
    l(dress,45,86,40,98);l(edge,56,84,62,97)
    p('773a31',[36,81,51,84,61,82,61,85,50,87,36,85],edge);r(sun,50,84,4,2)
   }else if(minh){
    p('424e68',[36,73,41,74,44,86,58,90,62,87,63,92,50,95,35,91],ink)
    p('a83d2a',[50,70,55,70,54,75,57,88,54,91,51,88,52,76],edge)
    l(red,53,78,54,86);l(blue,38,89,46,90)
    p(shoe,[35,90,51,93,62,90,62,94,51,97,35,94],ink);r(brass,52,93,4,2)
   }else if(!back){
    p(moss,[39,72,59,71,61,81,65,96,53,99,41,99,32,96,36,78],pine)
    p(dark,[37,79,43,75,41,82,39,96,34,95])
    l(leaf,38,78,52,80,61,77);l(pine,36,82,51,85,62,82)
    l(leaf,34,95,43,97,52,97,62,95)
    p(moss,[42,86,51,87,60,85,60,93,53,95,43,94],pine)
    l(rim,44,87,51,88,59,86)
    p(id===1?orange:blue,[44,86,45,84,51,84,52,90,46,93,45,90],seam)
    l(id===1?sun:sky,45,86,49,85,50,87)
    for(let [x,y] of [[43,74],[59,73]]){r(edge,x-1,y-1,4,4);r(brass,x,y,3,3);r(sun,x,y,2)}
   }else{
    p(fold,[35,73,40,78,50,82,59,77,58,88,36,86])
    p(moss,[34,83,46,85,59,82,64,96,57,98,54,88,40,89,38,97,33,96],pine)
    p(moss,[35,67,39,67,44,75,56,84,52,86,41,78],pine)
    p(moss,[55,67,60,68,44,86,39,85],pine)
    l(leaf,57,68,44,83);l(rim,37,68,41,75)
    p(moss,[46,85,40,85,37,90,43,89,41,94,44,94,47,88,49,95,52,94,50,88,55,90,52,85],pine)
    r(leaf,45,85,4,3);l(rim,40,87,43,86,46,86)
   }
  }
  function arm(near){
   const swing=(near?-1:1)*phase
   const x=(near!==back)?33:63,y=near?72:68,bend=carry?3:swing*3
   const hand=carry?14:swing*8,low=carry?(back?8:15):20-Math.abs(swing)
   at(x,y+bob)
   p(near?skin:shade,[bend-4,7,bend+4,8,bend+4,12,hand+3,low-1,hand+3,low+3,hand,low+5,hand-3,low+3,bend-4,13],edge)
   if(near)l(light,bend-3,12,hand-2,low+1)
   l(shade,hand+1,low,hand+1,low+2);r(shade,hand-1,low+3,2)
   const cloth=lan?dress:minh?'435571':linen,hi=lan?red:minh?'6183a2':ivory
   p(cloth,[-5,0,0,-4,4,-3,6,3,bend+5,9,bend+2,12,bend-6,10,bend-6,6],owner?ink:hem)
   p(hi,[-4,0,0,-3,3,-2,3,1,bend+1,6,bend-4,6])
   l(owner?ink:hem,bend-5,7,bend,8,bend+5,7)
   l(owner?hi:ivory,bend-5,8,bend,9,bend+4,8)
  }
  function head(){
   at(19+(hug?3:0),20+bob)
   for(const [u,v,c] of busts[id][Number(back)]){
    if(v>(back?48:55)&&!(lan&&(u<10||u>48)))continue
    if(v>=48&&!(lan||back)&&(u<19||u>43))continue
    r(c,u,v)
   }
   if(!back&&((!walk&&frame===3)||hug)){
    for(let [a,b] of eyes[id]){
     const x=faceX(id,a,58),y=faceY(b,58)
     r(skin,x-1,y-2,3,5);l(edge,x-2,y,x,y+1,x+2,y)
    }
   }
  }
  function tray(){
   at(-1,22+bob-(back?11:0))
   p(edge,[44,59,61,50,87,63,87,72,70,80,44,67],ink)
   p(saddle,[45,60,70,72,86,64,86,71,70,79,45,67],edge)
   l(sole,45,61,70,73,86,65);l(edge,70,73,70,78)
   p(blue,[53,53,55,51,56,47,60,47,60,52,63,54,63,65,53,62],seam)
   r(sky,54,53,3,7);r(ivory,55,55,6,5);r(seam,55,46,6,3);r(sky,56,46,3)
   p(leaf,[68,54,71,51,71,48,76,48,76,53,78,55,78,65,73,68,67,66],pine)
   r(rim,69,55,3,8);r(sun,68,46,10,3);r(orange,72,49,4,2)
   p(sky,[59,62,66,58,81,65,81,73,74,76,73,69],seam)
   l(ivory,60,62,66,60,78,65);l(blue,75,71,80,68)
  }
  leg(false);leg(true)
  if(carry&&back)tray()
  if(!hug)arm(false)
  torso()
  if(!hug)arm(true)
  head()
  if(carry&&!back){tray();at(46,87+bob);p(skin,[-4,-2,-1,-4,3,-4,5,0,2,4,-2,4,-4,1],edge);r(shade,1,1,3)}
  return f
 }
 return {person,portrait}
}
