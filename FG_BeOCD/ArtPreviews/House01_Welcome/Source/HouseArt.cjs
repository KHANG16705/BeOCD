// House 01. Stair hall and characters. Reuses the Living Room 55 raster helpers.
// Shared 1x raster routines from Kitchen_SageOak/Source/Build.cjs, with room-specific projection and faces.
const fs=require('fs'),{PNG}=require('pngjs');
let make=(width,height)=>new PNG({width,height}),im=make(1280,720),rnd=1,rand=n=>Math.floor((((rnd=Math.imul(1664525,rnd)+1013904223|0)>>>0)/4294967296)*n);
const C={},R=Math.round;
function put(x,y,c,a=1){
 x=R(x);y=R(y);if(x<0||y<0||x>=im.width||y>=im.height)return;
 let i=(y*im.width+x)*4,b=im.data,t=(C[c]??=parseInt(c,16)),alpha=b[i+3]/255*(1-a),g=a+alpha;
 for(let j=0;j<3;j++)b[i+j]=R((((t>>(16-j*8))&255)*a+b[i+j]*alpha)/g);
 b[i+3]=R(g*255)
}
function paste(src,x,y,n=1){x=R(x);y=R(y);for(let v=0;v<R(src.height*n);v++)for(let u=0;u<R(src.width*n);u++){
let i=(Math.floor(v/n)*src.width+Math.floor(u/n))*4,b=src.data;if(b[i+3])put(x+u,y+v,(b[i]*65536+b[i+1]*256+b[i+2]).toString(16),b[i+3]/255)}}
function rect(x,y,w,h,c,a=1){for(let j=0;j<h;j++)for(let i=0;i<w;i++)put(x+i,y+j,c,a)}
function line(p,q,c,a=1){let dx=q[0]-p[0],dy=q[1]-p[1],n=Math.max(1,Math.ceil(Math.max(Math.abs(dx),Math.abs(dy))));
for(let i=0;i<=n;i++)put(p[0]+dx*i/n,p[1]+dy*i/n,c,a)}
function poly(pts,c,stroke=c,a=1){let yy=pts.map(p=>p[1]);for(let y=Math.ceil(Math.min(...yy));y<Math.max(...yy);y++){
let xs=[];pts.forEach(([x1,y1],i)=>{let [x2,y2]=pts[(i+1)%pts.length];if((y1<=y&&y2>y)||(y2<=y&&y1>y))xs.push(x1+(y-y1)*(x2-x1)/(y2-y1))});xs.sort((a,b)=>a-b);for(let k=0;k<xs.length;k+=2)for(let x=Math.ceil(xs[k]);x<xs[k+1];x++)put(x,y,c,a)}
if(stroke)pts.forEach((p,i)=>line(p,pts[(i+1)%pts.length],stroke,a))}
function oval(x,y,w,h,c,a=1){for(let j=-Math.floor(h);j<=h;j++){let l=R(w*Math.sqrt(Math.max(0,1-(j/h)**2)));line([x-l,y+j],[x+l,y+j],c,a)}}
const ink='522927',iv='ffe9ba',gold='ffcf64',deep='402334',wood=['eca55c','c9793d','8e4429',ink,'ffce7e'],oak=['ffbe71','df8947','9c502f',ink,'ffe1a1'],wal=['bf6c3b','9f4f2e','6b3425','452333','f69e4e'],cream=['fff2d7','e7cba5','b29479','795044','fffbee'],sage=['bbca92','8ea679','5d7661','3d4d42','e0e8b7'],steel=['e7e3db','bcb8b9','868492','473847','fffdeb'],red=['ed7653','ca4839','963332','612335','ffbea0'],brass=['ffe793','f4ab38','ae5b26','673320','fff6c1'],black=['635564','433c4a','33303a','29212e','978094'];
let O=[608,302],P=(x,y,z=0)=>[O[0]+x-y,O[1]+(x+y)*.5-z],L=(p,q,c,a)=>line(P(...p),P(...q),c,a);
function top(x,y,w,d,z,c,b=c,a=1){poly([[x,y,z],[x+w,y,z],[x+w,y+d,z],[x,y+d,z]].map(p=>P(...p)),c,b,a)}
function front(x,y,z,w,h,c,b=c,a=1,other=false){let F=(u,v)=>P(x+(other?0:u),y+(other?u:0),z+v);poly([F(0,0),F(w,0),F(w,h),F(0,h)],c,b,a)}
function side(x,y,z,w,h,c,b=c,a=1){front(x,y,z,w,h,c,b,a,true)}
function box(x,y,z,w,d,h,A,edge=true){let [t,f,s,b,l]=A;
side(x+w,y,z,d,h,s,b);front(x,y+d,z,w,h,f,b);top(x,y,w,d,z+h,t,b);
if(edge&&w>3&&d>2){L([x+1,y+d,z+h-1],[x+w-1,y+d,z+h-1],l,.84);L([x+w-1,y+d,z+1],[x+w-1,y+d,z+h-1],t,.65);L([x+1,y+d,z+1],[x+1,y+d,z+h-1],s,.66)}}
function panel(x,y,z,w,h,A,flip=false){let f=flip?side:front,a=flip?[x,y+4]:[x+4,y];f(x,y,z,w,h,A[1],A[3]);f(...a,z+4,flip?w-8:w-8,h-8,A[2],A[4]);f(a[0]+(!flip?1:0),a[1]+(flip?1:0),z+6,w-10,h-11,A[1],A[3],.58);
if(A===wood||A===oak||A===wal){let f=(u,v)=>flip?[x,y+u,z+v]:[x+u,y,z+v];for(let i=0;i<Math.floor(h*w/162);i++){
let u=6+rand(w-12),v=6+rand(h-12);if(h>w)L(f(u,v),f(u,Math.min(h-6,v+1+rand(11))),i%2?A[0]:A[3],.28);
else L(f(u,v),f(Math.min(w-6,u+1+rand(13)),v),i%2?A[0]:A[3],.26)}
L(f(3,3),f(w-3,3),A[0],.78);L(f(3,h-3),f(w-3,h-3),A[2],.8);L(f(w-2,2),f(w-2,h-2),A[2]);}
if(flip)L([x,y+1,z+1],[x,y+1,z+h-1],A[0]);else L([x+1,y,z+1],[x+1,y,z+h-1],A[0])}
const shadow=(x,y,w,d,z=0,a=.24)=>top(x,y,w,d,z,'38182a',null,a);
function handle(x,y,z,wide=0){if(wide){box(x,y,z,wide,3,3,brass)}else box(x,y,z,3,3,13,brass)}

// Shared 2:1 coordinates, positive u runs down-right.
O=[704,268];rnd=416;

const maple=['e49a56','99502f','c57840','522927','ffdc90'];
const chestnut=['c27846','693328','a35531','331f23','fcb963'];
const trim=['ffe5ba','ac957f','dac4a7','693328','fff8db'];
const G=(x,y,z,w,d,h,A=maple)=>{
 box(x,y,z,w,d,h,A);
 if(d>4&&w>2){
 L([x+w,y+1,z+h-1],[x+w,y+d-1,z+h-1],A[4],.86);
 L([x+w,y+d-1,z+1],[x+w,y+d-1,z+h-1],A[0],.86);
 L([x+w,y+1,z+1],[x+w,y+1,z+h-1],A[1],.7)}
}
function board(x,y,z,w,d,h,A=maple){
 G(x,y,z,w,d,h,A);
 for(let j=0;j<w*d/200;j++){
 let u=x+2+rand(w-4),v=y+3+rand(d-8);L([u,v,z+h],[u,Math.min(v+rand(18)+1,y+d-2),z+h],j%3?A[1]:A[4],.28)}
}
function shade(u,v,w,d,z=0){
 shadow(u,v,w+6,d+3,z,.16);shadow(u,v,w+2,d,z,.24);
}
function dot(u,v,z,w,h,c,b=ink){
 let [x,y]=P(u,v,z);oval(x,y,w,h,b);oval(x,y,w-1,h-1,c)
}

// House 01 • The last delivery. Run with Node + pngjs 7 from any directory.
const path=require('path'),out=path.join(__dirname,'..'),dir=path.join(out,'Sprites')
for(let sub of ['Sprites','Proof'])fs.mkdirSync(path.join(out,sub),{recursive:true})
const BG='292731',creamWall='f1d4a8',teal=['95b7a3','497776','69958a','363845','d4d6aa'],dark=['ac6142','70332a','90462b','47232a','df8b48']
const info={frame:[1280,720],origin:[544,259],tile:[128,64],width:512,depth:320,rise:224,stairs:{head:[214,60],foot:[438,60],treads:14,run:16,rise:16},layers:{},doors:{
 Entry:[0,0,252,'entry'],Living:[0,0,83,'living'],Kitchen:[0,76,0,'kitchen'],
 Bedroom:[1,0,101,'bedroom'],Bath:[1,100,0,'bath']}}
const loadArt=n=>PNG.sync.read(fs.readFileSync(path.join(out,'../../Assets/_Game/Demos/LivingRoom55/Sprites',n+'.png')))
const save=(n,img=im)=>fs.writeFileSync(path.join(out,n+'.png'),PNG.sync.write(img))
function layer(n,draw){
 let orig=im;im=make(1280,720);draw()
 let l=1280,t=720,r=0,b=0
 for(let y=0;y<720;y++)for(let x=0;x<1280;x++)if(im.data[(1280*y+x)*4+3]){l=Math.min(x,l);r=Math.max(x,r);t=Math.min(t,y);b=Math.max(b,y)}
 let tile=make(r-l+1,b-t+1);PNG.bitblt(im,tile,l,t,tile.width,tile.height,0,0)
 save('Sprites/'+n,tile);info.layers[n]=[l,t,tile.width,tile.height];im=orig
}
function draw(n,dy=0){let [x,y]=info.layers[n];paste(PNG.sync.read(fs.readFileSync(dir+'/'+n+'.png')),x,y+dy)}
function stroke(a,b,c,h=1){for(let i=0;i<h;i++)line([a[0],a[1]+i],[b[0],b[1]+i],c)}
function rug(u,v,w,d,colors){
 let [edge,mid,dark,light,dot]=colors
 shadow(u+2,v+2,w,d,0,.4)
 for(let i=0;i<w;i++)for(let k=0;k<d;k++){
  const x=Math.min(i,w-i-1),y=Math.min(k,d-1-k),q=Math.min(x,y)
  let c=q<1?edge:q<3?light:q<5?dark:q<12?mid:q<14?light:q==14?dark:mid
  let j=Math.abs(((x<y?k:i)+4)%12-6)+Math.abs(q-8)
  if(q>=5&&q<=11)c=j<2?dot:j<4?light:dark
  if(q>16){
   let a=Math.abs(((i+16)%40)-20),b=Math.abs(k-d/2)
   let s=a+b
   if(s<=3||s==10||s==11)c=light;else if(s<10)c=dark;else if(s<=14)c=dot
   if((x+y)%11==0&&s>15)c=dark
   if(y<23&&Math.abs((i%20)-10)+(y-15)<=7)c=light
  }
  put(...P(u+i,v+k,1),c)
 }
 for(let i=3;i<d-2;i+=3)for(let x of [u,u+w])L([x,v+i,1],[x+(x==u?-4:4),v+i,1],light)
}
function floor(up){
 G(0,0,-13,512,320,11,chestnut)
 if(!up){
 for(let i=0;i<16;i++)for(let j=0;j<10;j++){
  let x=i*32,y=j*32,c=(i+j)%2?'779d9c':'87aca6'
  top(x,y,32,32,0,c,'566c70')
  L([x+1,y+1,0],[x+1,y+30,0],'c1d1ba');L([x+1,y+1,0],[x+31,y+1,0],'b7c7ae')
  if(i&&j){top(x-4,y-4,8,8,0,'5a797f','546571');top(x-2,y-2,4,4,0,'dfbc79','f6dda2')}
 }
 for(let m of [7,10,13]){let c=m==10?'e4bf86':'496467';L([m,m,0],[512-m,m,0],c);L([m,m,0],[m,320-m,0],c);L([512-m,m,0],[512-m,320-m,0],c);L([m,320-m,0],[512-m,320-m,0],c)}
 rug(98,155,288,86,['62322e','b9593c','8c3932','fdd992','da8b4c'])
 rug(12,210,62,84,['4f3531','bd7345','8e4a30','ffe3a8','d3925c'])
 }else{
 for(let v=0;v<320;v+=16)for(let u=-rand(82);u<512;){
  let x=Math.max(u,0),r=Math.min(512,u+72+rand(42)),w=r-x
  if(w>0){
   top(x,v,w,16,0,['bd7041','c37647','be794b','ce8654'][rand(4)],'874630')
   L([x+1,v+1,0],[r-1,v+1,0],'f2ad68',.75)
   for(let i=0;i<4;i++){let X=x+rand(w),V=v+3+rand(10);L([X,V,0],[Math.min(X+10+rand(20),r),V,0],i%2?'803529':'fad688',.34)}
  }
  u=r
 }
 rug(92,158,286,86,['3c3434','4f8076','2d585c','f8d9a3','a8b590'])
 }
 for(let i=0;i<3;i++){
  L([510,0,-2-i],[510,320,-2-i],['f4b965','a75630','773a2d'][i])
  L([0,319,-2-i],[511,319,-2-i],['f4b965','a75630','773a2d'][i])
 }
}
function room(up){
 floor(up)
 side(0,0,0,320,224,up?'c8aaa0':'e1bb90',ink)
 front(0,0,0,512,224,up?'ebd3b6':'fae0b7',ink)
 for(let z=0;z<2;z++){
  let length=z?320:512
  function W(n,h,w,d,c,e=c){(z?side:front)(z?1:n,z?n:1,h,w,d,c,e)}
  let c=up?['ae7961','bd8363','875044','75372b']:z?['517876','5d8782','345358','353d46']:['73998c','7fa599','496867','39434a']
  for(let i=0;i<length;i+=32){
    W(i,0,32,65,c[0],c[2]); W(i+3,9,26,49,c[1],c[2]); W(i+6,12,20,43,c[0],c[1])
    W(i+5,11,1,44,c[2]);W(i+5,53,21,2,c[2])
    if(up)for(let j=0;j<4;j++)W(i+12,86+j*34,3,3,'e5bc98')
  }
  for(let [h,H,a] of [[0,9,chestnut],[61,5,chestnut],[66,4,maple],[209,4,maple],[214,10,chestnut]]){
   G(0,0,h,z?6:length,z?length:6,H,a)
  }
  W(0,207,length,2,'e0a370')
 }
 for(let [u,v] of [[0,0],[0,315],[507,0]])G(u,v,0,6,6,224,chestnut)
 G(-4,-4,220,10,324,5,maple);G(-4,-4,220,516,10,5,maple)
 for(let t=0;t<4;t++){shadow(5,5,t*6+1,310,0,.05);shadow(5,5,500,t*6+2,0,.05)}
}
function sconce(u,v,z){
 let [x,y]=P(u,v,z);oval(x,y,5,11,'683830');oval(x,y,3,9,'bc7037')
 for(let r=25;r>9;r-=3)oval(x,y-4,r,r,'ffcd55',.04)
 for(let j=-7;j<6;j++)line([x+j,y+4],[x+R(j*.6),y-13],j<0?'ffc558':'ffe698')
 stroke([x-7,y+4],[x+6,y+4],ink,2);stroke([x-5,y-13],[x+4,y-13],ink,2)
 line([x-5,y-12],[x-7,y+4],ink);line([x+4,y-12],[x+6,y+4],ink)
 oval(x,y+8,3,2,'6c3426');oval(x-1,y+7,2,1,gold)
}
const pal={Entry:dark,Living:['8bb3bf','3f566c','456584','302a37','bbcfc6'],Kitchen:teal,Bedroom:['bc8b87','7e4a4b','ae6761','4f2b2f','ffca93'],Bath:['91cbbf','3e7978','5c9ba0','30434a','d8ead2']}
function pict(id,x,y){
 let c='ffedb0',b='633226'
 function fill(i,j,w,h){rect(x+i-1,y+j-1,w+2,h+2,b);rect(x+i,y+j,w,h,c)}
 if(id=='Bedroom'){fill(-10,-5,2,13);fill(8,-2,2,10);fill(-7,-1,14,6);fill(-6,-5,5,3)}
 if(id=='Living'){fill(-8,-5,16,10);fill(-11,0,4,7);fill(7,0,4,7);fill(-7,1,14,5);fill(-8,7,2,2);fill(6,7,2,2)}
 if(id=='Kitchen'){fill(-8,-6,2,6);fill(-5,-6,2,13);fill(-2,-6,2,6);fill(-8,-1,8,2);fill(5,-5,2,12);oval(x+6,y-4,3,5,c)}
 if(id=='Bath'){fill(-8,0,16,6);fill(-11,-2,22,2);fill(-7,5,2,3);fill(5,5,2,3);fill(-8,-7,2,5);fill(-7,-8,5,2)}
 if(id=='Entry'){fill(-6,-1,13,9);poly([[x-10,y],[x,y-9],[x+10,y]],c);rect(x-2,y+2,4,6,b)}
}
function door(id,open){
 const [floor,u,v]=info.doors[id],left=!u,base=left?v:u,A=pal[id]
 const f=(n,d,z)=>left?[d,base+n,z]:[base+n,d,z]
 const B=(n,d,z,w,b,h,p)=>G(...f(n,d,z),left?b:w,left?w:b,h,p)
 const W=(n,d,z,w,h,c,e=c)=>(left?side:front)(...f(n,d,z),w,h,c,e)
 let a=left?A[2]:A[1]
 W(-44,7,0,88,128,'2e2630',ink)
 if(!open){
  W(-42,8,1,84,126,a,ink)
  for(let [n,z,w,h] of [[-35,10,70,34],[-35,53,70,66]]){
   W(n,8,z,w,h,A[3]);W(n+2,8,z+2,w-4,h-4,A[0]);W(n+4,8,z+4,w-8,h-8,A[3])
   W(n+6,8,z+6,w-12,h-12,A[2]);W(n+7,8,z+7,1,h-14,A[0])
   W(n+6,8,z+h-9,w-12,3,A[1])
  }
  for(let n of [-42,41])W(n,8,3,1,120,A[0])
  B(-32,8,49,5,4,13,brass);B(-30,11,56,14,3,3,brass);dot(...f(-28,14,57),3,3,'ffe393')
  for(let h of [16,102])B(39,8,h,3,2,12,brass)
 }else{
  W(-42,8,1,84,125,'393042')
  for(let t=0;t<4;t++)W(-42,8,t*10,84,10,['a36541','754536','503031','422833'][t])
  W(-37,8,35,73,87,'483d46')
 }
 for(let n of [-50,43]){
  B(n,0,0,8,12,178,chestnut)
  B(n+1,12,4,5,2,168,maple);B(n-1,2,0,10,13,15,chestnut)
 }
 B(-52,1,170,104,13,11,chestnut);B(-54,0,180,108,15,4,maple)
 // Keep the 184px casing. A fixed transom sits above the 8H door leaf.
 B(-44,1,128,88,12,6,chestnut)
 W(-43,7,134,86,36,A[3])
 for(let a=-40;a<40;a+=27){
  W(a,8,137,25,30,'e2a568',ink)
  W(a+2,8,139,21,26,'ffd697')
  W(a+2,8,158,21,7,'ffeab7')
  W(a+10,8,149,5,5,'d6944e')
  W(a+11,8,150,3,3,'fff5c2')
 }
 B(-42,4,0,85,14,3,maple)
 if(open){
  B(34,9,2,5,72,124,A)
  let face=(d,z,w,h,c)=> (left?front:side)(...(left?[d,base+39]:[base+39,d]),z,w,h,c,ink)
  face(16,10,56,34,A[2]);face(16,53,56,66,A[2])
  B(39,71,52,4,5,12,brass)
 }
 let [X,Y]=P(...f(0,10,88))
 if(!open){
  oval(X,Y,17,16,A[3]);oval(X,Y,16,15,'ffc376');oval(X,Y,14,13,'8e472a');oval(X,Y,13,12,'713921');pict(id,X,Y)
 }
}

function windowPane(){
 side(7,198,81,96,98,ink)
 side(8,200,83,92,95,'88cbd5')
 for(let i=0;i<28;i++){let n=204+rand(81),z=100+rand(60);side(8,n,z,5+rand(5),3,'bce6de')}
 for(let i=0;i<65;i++){let v=209+rand(75),z=92+rand(37),[x,y]=P(8,v,z);oval(x,y,7,8,['558963','97b464','89a44c'][i%3]);oval(x-2,y-3,3,2,'c8ce64')}
 for(let i of [198,244,290])G(6,i,80,5,5,100,trim)
 for(let z of [81,131,177])G(6,198,z,6,96,4,trim)
 G(4,194,77,15,106,6,maple)
 for(let z=154;z<=180;z+=5)G(9,195,z,4,101,4,maple)
 L([15,287,158],[15,287,122],ink);dot(15,287,119,2,4,'ed9743')
}
function plant(u,v,z,s=1){
 let [x,y]=P(u,v,z),l='36302a'
 let shape=(pts,c,e=l)=>poly(pts.map(([m,n])=>[x+s*m,y+s*n]),c,e)
 oval(x,y+1,17*s,6*s,'47202b',.36)
 shape([[-16,-25],[16,-25],[12,-3],[9,0],[-9,0],[-12,-3]],'bd5739')
 shape([[-14,-23],[-5,-23],[-4,-3],[-10,-4]],'e68244','df783e')
 oval(x,y-24*s,18*s,7*s,l);oval(x,y-25*s,17*s,6*s,'ffa961')
 oval(x,y-25*s,13*s,4*s,'6a3d29')
 for(let i=0;i<12;i++){
  let a=i*2.4,dx=Math.cos(a)*(12+rand(18)),h=15+rand(16)
  let p=[x+s*dx,y-s*(25+h)],mid=[x+s*dx*.55,y-s*(25+h*.68)]
  stroke([x,y-24*s],mid,'495329',2)
  shape([[dx*.3,-25-h*.52],[dx*.52-7,-25-h*.92],[dx,-25-h-4],[dx*.64+6,-25-h*.7],[dx*.3,-25-h*.52]],['7a9236','abb23d','4e792f','91a336'][i%4])
  line(mid,p,'e0cf59')
 }
}
function sideTable(u,v,up){
 shade(u,v,34,55);for(let i of [u+2,u+27])for(let j of [v+3,v+50])G(i,j,0,5,5,41,chestnut)
 board(u+2,v+2,9,30,52,3,chestnut)
 let [a,b]=P(u+18,v+27,12);paste(loadArt('BK_13_flat'),a-24,b-20)
 G(u+27,v+50,0,5,5,41,chestnut);G(u,v,32,34,56,13,chestnut);G(u+32,v+3,34,3,50,9,maple);dot(u+36,v+28,38,3,2,'e8a342')
 board(u-2,v-2,44,38,60,5,maple);plant(u+15,v+37,49,.62)
 let [x,y]=P(u+18,v+15,49);paste(loadArt(up?'Landscape':'Photo'),x-15,y-28)
 for(let k=0;k<3;k++){let [a,b]=P(u+17,v+39,76);oval(a-8+8*k,b-k%2*4,3,3,'fff0ca');oval(a-8+8*k,b-k%2*4,1,1,'f0b348')}
}
function hallClock(){
 let x=461,y=8;shade(x,y,32,33)
 G(x,y,3,33,35,122,dark);G(x-2,y-2,1,37,39,10,chestnut)
 G(x+3,y+35,15,27,2,57,wood);G(x+6,y+37,19,21,1,48,dark)
 front(x+7,y+39,21,18,45,'472832',ink);L([x+16,y+39,66],[x+16,y+39,30],gold)
 dot(x+16,y+39,30,6,8,'dda150')
 G(x-2,y-1,77,37,40,6,maple);G(x-2,y-1,83,37,39,39,chestnut)
 G(x-4,y-3,122,41,43,5,maple)
 for(let i=0;i<6;i++)G(x-3+2*i,y,127+i*2,39-4*i,38,2,chestnut)
 let [X,Y]=P(x+16,y+39,104)
 oval(X,Y,16,17,ink);oval(X,Y,14,15,'ffbf66');oval(X,Y,13,14,'f9e2b9')
 for(let j=0;j<12;j++){let a=j*Math.PI/6;put(X+11*Math.cos(a),Y+12*Math.sin(a),ink)}
 stroke([X-4,Y-5],[X,Y],ink,2);line([X,Y],[X+8,Y-4],ink)
}
function wallArt(u,z,variant){
 let [x,y]=P(u,10,z)
 paste(loadArt('Art'+variant),x-37,y-61)
}
function still(up){
 room(up)
 if(up){
  windowPane()
  for(let j=0;j<2;j++)wallArt(282+84*j,101,1-j)
  sconce(457,11,146)
  // Plant and clock are drawn as separate foreground layers.
 }else{
  wallArt(362,148,1);sconce(433,9,164)
 }
 sconce(9,up?183:168,137);sconce(177,10,145)
}
function post(u,v,z,h,wide=false){
 let w=wide?8:5
 G(u-w/2,v-w/2,z,w,w,h,chestnut)
 if(wide){
  G(u-5,v-5,z,10,10,8,wood);G(u-5,v-5,z+h-6,10,10,5,wood);G(u-6,v-6,z+h-1,12,12,4,maple)
  G(u-4,v-4,z+h+3,8,8,3,chestnut)
 }else G(u-3,v-3,z+h*.45,6,6,6,maple)
}
function rail(a,b,n,high=55){
 let start=P(...a),end=P(...b)
 const pp=(p,z)=>[p[0],p[1]-z]
 for(let i=1;i<n;i++)post(...a.map((v,k)=>R(v+(b[k]-v)*i/n)),high-2)
 for(let z of [high,6]){
  for(let [h,c] of [[4,ink],[3,'763622'],[1,'b76432'],[-1,'f29e50'],[-2,'ffd180'],[-3,ink]])stroke(pp(start,z-h),pp(end,z-h),c,2)
 }
 post(...a,high,true);post(...b,high,true)
}
function stairs(){
 shadow(211,9,232,97,0,.19)
 front(214,99,1,224,18,'7f412f',ink)
 poly([P(214,100,0),P(214,100,211),P(438,100,0)],'743a2c',ink)
 for(let i=0;i<14;i++){
  let x=214+16*i,h=208-i*16
  if(h>0){
   front(x,100,0,16,h,'8b4731','572a28')
   front(x+2,100,5,12,Math.max(h-9,3),'964e31','733524')
   L([x+3,100,6],[x+3,100,h-6],'ce763f')
  }
 }
 // Fourteen risers. Treads share their ends with the next vertical face.
 for(let i=-1;i<14;i++){
  let x=214+i*16,h=208-i*16
  if(i<13)side(x+16,14,h-16,86,16,'a35431','5a2925')
  top(x,14,16,86,h,maple[0],ink)
  for(let j=0;j<3;j++)L([x+3+j*4,20+rand(12),h],[x+3+j*4,52+rand(42),h],j==1?'fad88b':'ac5e37',.62)
  L([x+15,15,h],[x+15,99,h],'ffe099')
  if(i<13){L([x+16,15,h-2],[x+16,99,h-2],'77332b');L([x+16,15,h-14],[x+16,99,h-14],'ca7033')}
 }
 rail([204,15,224],[428,15,0],14,48)
}
function stairFront(){
 let a=P(206,101,211),b=P(430,101,-3)
 stroke(a,b,'431e23',12);stroke(a,b,'a8542b',9);stroke(a,b,'e48c43',3)
 rail([206,101,224],[430,101,0],14,52)
}
function landing(){
 // Real hole through the upper boards. Lower flight visible through the opening.
 for(let y=0;y<720;y++)for(let x=0;x<1280;x++){
  let u=y-O[1]+(x-O[0])/2,v=u-x+O[0]
  if(u>=214&&u<=438&&v>=7&&v<=134)im.data.writeUInt32BE(0,4*(1280*y+x))
 }
 front(214,8,-15,224,15,'9b5633',ink)
 side(214,8,-14,125,14,'84422c',ink)
}
function landingFront(){
 G(210,131,0,230,8,5,chestnut);G(436,7,0,7,130,5,chestnut)
 rail([440,12,0],[440,134,0],7,48)
 rail([214,134,0],[326,134,0],6,48)
 rail([326,134,0],[440,134,0],6,48)
}
O=info.origin;rnd=240
layer('Ground',()=>still(false))
layer('StairFlight',stairs)
layer('StairRail',stairFront)
layer('Upper',()=>{
 still(true);landing()
 let topFloor=im
 im=make(1280,720);rect(0,0,1280,720,'622f28')
 draw('StairFlight',224);draw('StairRail',224)
 for(let y=310;y<558;y++)for(let x=610;x<=990;x++){
  let k=(y*1280+x)*4
  if(!topFloor.data[k+3])topFloor.data.writeUInt32BE(im.data.readUInt32BE(k),k)
 }
 im=topFloor
})
layer('Clock',hallClock)
layer('Pot',()=>plant(480,29,0,1.2))
layer('EntryBench',()=>sideTable(10,138,false))
layer('Umbrellas',()=>{
 let [x,y]=P(30,193,0);paste(loadArt('Rattan'),x-17,y-41);paste(loadArt('Umbrella0_up'),x-13,y-81);paste(loadArt('Umbrella1_up'),x-2,y-79);paste(loadArt('Rim'),x-17,y-41)
})
layer('LandingBench',()=>sideTable(10,158,true))
layer('Balustrade',landingFront)
for(let name of Object.keys(info.doors))for(let open of [false,true])layer(name+(open?'Open':'Closed'),()=>door(name,open))
function level(up){
 im=make(1280,720);rect(0,0,1280,720,BG)
 if(up){draw('Upper');draw('Balustrade')}
 else {draw('Ground');draw('StairFlight');draw('StairRail')}
 for(let [key,[k]] of Object.entries(info.doors))if(k==up)draw(key+'Closed')
 draw(up?'LandingBench':'EntryBench');draw(up?'Pot':'Clock')
 if(!up)draw('Umbrellas')
}
level(0);save('Proof/Ground_1x')
level(1);save('Proof/Upper_1x')
im=make(1280,960);rect(0,0,1280,960,BG)
for(let n of ['Ground','LivingClosed','EntryClosed','KitchenClosed','EntryBench','Umbrellas','Clock','StairFlight','StairRail'])draw(n,224)
for(let n of ['Upper','BathClosed','BedroomClosed','LandingBench','Pot','Balustrade'])draw(n)
save('Proof/Both_1x')
info.navigation={
 step:16, wall:14,doorHeight:128,handleHeight:56,tableHeight:49,
 stairs:[[464,80],[176,64]],
 // [id, uMin, vMin, uMax, vMax, height]. Coordinates are floor units, not image bounds.
 obstacles:[
  [['EntryBench',8,136,46,196,49],['Umbrellas',18,181,42,205,81],['Clock',459,6,496,47,139],['StairFlight',198,8,438,107,224]],
  [['LandingBench',8,156,46,216,49],['Pot',463,12,497,46,73],['Balustrade',208,7,446,140,54]]
 ]
}
fs.writeFileSync(out+'/hall.json',JSON.stringify(info,null,2))

// Dialogue portraits and in-room sprites share the same drawing and palette.
const castMeta=require('./CastArt.cjs')({make,set:target=>{im=target},put,rect,poly,line,oval,paste,save})
fs.writeFileSync(out+'/cast.json',JSON.stringify(castMeta,null,2))

// Transparent UI stamps and a threshold for the bedroom's cutaway entrance.
im=make(179,47)
const logo={B:['11110','10001','10001','11110','10001','10001','11110'],e:['00000','00000','01110','10001','11111','10000','01111'],O:['01110','10001','10001','10001','10001','10001','01110'],C:['01111','10000','10000','10000','10000','10000','01111'],D:['11110','10001','10001','10001','10001','10001','11110']}
for(let pass=0;pass<3;pass++)[...'BeOCD'].forEach((id,k)=>{
 for(let j=0;j<7;j++)for(let i=0;i<5;i++)if(logo[id][j][i]=='1'){
  let x=2+36*k+6*i,y=7+j*5
  if(pass==0)rect(x-2,y-2,10,12,'231926')
  if(pass==1)rect(x,y+1,6,7,k<2?'a64c37':'306060')
  if(pass==2){rect(x,y,6,5,k<2?'ffc26d':'92d0b6');if(j==0||logo[id][j-1][i]=='0')rect(x,y,6,1,'fff0bc')}
 }
})
save('Sprites/Wordmark')
// Continue the outside edge of the floor, leaving the laptop and loose props clear.
im=make(140,92);O=[70,6]
G(0,0,-16,64,64,16,['b16638','80442f','5c3028','42232a','d68b4e'])
for(let h=8;h<64;h+=8)L([h,1,0],[h,63,0],'894626')
rug(7,5,50,54,['59372f','904733','6d332a','eab679','b66944'])
G(61,0,0,3,64,2,wood)
// Only the left fascia is exposed. The old room floor abuts the right edge.
for(let x=70;x<im.width;x++)for(let y=70-Math.floor((x-70)/2);y<im.height;y++)
 im.data.writeUInt32BE(0,(y*im.width+x)*4)
save('Sprites/Threshold')
im=make(43,40);poly([[21,38],[1,17],[1,8],[6,2],[15,2],[21,8],[28,2],[36,2],[41,8],[41,17]],'ee6951','652d32')
rect(7,6,7,3,'ffebbc');rect(5,9,3,4,'ffebbc')
save('Sprites/Heart')
