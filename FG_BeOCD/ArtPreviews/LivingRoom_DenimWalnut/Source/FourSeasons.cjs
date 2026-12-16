// Four Seasons review. Uses the native projection and fixed furniture of Raster.cjs.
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

// Living room. Dimensions are in native half-tile pixels. Positive u runs down-right.
O=[704,268];rnd=416;
const study=PNG.sync.read(fs.readFileSync(__dirname+'/Study.png'));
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
// The study supplies only isolated curved details. Hand paths, sampled into local palettes at native size.
function stamp([X,Y],path,width,edge=ink,anchor=.5,base=1){
 let lo=Math.min(...path.map(p=>p[0])),hi=Math.max(...path.map(p=>p[0])),b=Math.max(...path.map(p=>p[1])),t=Math.min(...path.map(p=>p[1]));
 let sc=width/(hi-lo),height=R(sc*(b-t)),x=R(X-width*anchor),y=R(Y-height*base);
 let V=path.map(p=>[R((p[0]-lo)*sc),R((p[1]-t)*sc)]);
 let colors=[],px=[];
 for(let j=0;j<=height;j++)for(let i=0;i<=width;i++){
 let inside=false;
 V.forEach(([a,e],n)=>{let [f,g]=V[(n+1)%V.length];if((e>j)!=(g>j)&&i<a+(f-a)*(j-e)/(g-e))inside=!inside});
 if(!inside)continue;
 let k=4*(R(t+j/sc)*study.width+R(lo+i/sc)),rgb=Array.from(study.data.slice(k,k+3));
 px.push([x+i,y+j,rgb]);colors.push(rgb);
 }
 // Quantize to solid patches so small details do not carry the study's soft edges.
 let buckets=[colors];
 for(let n=0;n<4;n++)buckets=buckets.flatMap(a=>{
 if(a.length<4)return [a];let r=[0,1,2].map(j=>Math.max(...a.map(p=>p[j]))-Math.min(...a.map(p=>p[j]))),l=r.indexOf(Math.max(...r));
 a.sort((p,q)=>p[l]-q[l]);let half=a.length>>1;return [a.slice(0,half),a.slice(half)]});
 for(let a of buckets){let c=[0,1,2].map(j=>R(a.reduce((s,p)=>s+p[j],0)/a.length).toString(16).padStart(2,'0')).join('');for(let rgb of a)rgb.c=c}
 for(let [x,y,p] of px)put(x,y,p.c);
 if(edge)V.forEach(([i,j],n)=>line([x+i,y+j],[x+V[(n+1)%V.length][0],y+V[(n+1)%V.length][1]],edge))
}
const sprout=[[483,462],[479,438],[469,429],[472,420],[465,411],[482,411],[474,391],[488,393],[494,380],[508,375],[511,391],[523,387],[523,403],[532,406],[519,421],[523,430],[516,438],[514,460],[504,466],[490,466]];
const flower=[[785,343],[781,322],[775,319],[771,310],[767,299],[777,289],[778,282],[788,283],[795,272],[805,276],[809,283],[818,284],[825,300],[817,313],[812,314],[813,339],[804,347],[793,348]];
function landscape(u,z,w,h,n){
 G(u,1,z,w,6,h,chestnut);front(u+3,7,z+3,w-6,h-6,'ffebbe','81432a');
 let paint=(x,y,c)=>put(...P(u+x,7,z+y),c);
 for(let x=6;x<w-5;x++)for(let y=6;y<h-5;y++){
 let t=x-6,q=t/(w-12),a=(y-6)/(h-12);
 let mountain=.34+Math.abs(Math.sin(4*q+n*2))*.35;
 let c=n?'91c1cf':'e4aa73';
 if((t-w*.6)**2+(y-h*.63)**2<=23)c='fff3c3';
 if(a<mountain)c=a>mountain-.068?'fce3b3':n?'718996':'9b7065';
 if(a<.28+.23*Math.cos(q*5+n))c=n?'516e5c':'745656';
 if(a<.34)c=n?'97caca':'e69c61';
 if(a<.13+.15*Math.sin(q*5+1))c=n?'809345':'505448';
 if(a<.08+.17*Math.cos(q*7))c='394535';
 paint(x,y,c)
 }
}
let jackets=[['9bb7bf','3c556d','587b91'],['e9985a','953c35','bf5241'],['f6c05a','975032','d4903b'],['99b377','444d39','647645'],['b58272','4f3340','784354'],['7da6a3','2d4e54','437977']];
let graphite=['606072','343041','302e3b','211d29','8992a2'];
let bookpath=[[888,516],[900,504],[925,492],[947,489],[968,482],[993,512],[980,519],[962,527],[929,543],[905,532]];
const blue=['25212b','273346','303e52','3a5077','4b6391','62879f','88a9b5'];
const rust=['54272c','7c3432','963931','b05244','db6845','fc9158','ffcb8c'];
const ochre=['683529','904621','ab5b23','cc802b','de9b3e','ffc456','ffdf8c'];
const oatmeal=['704433','9e6a4a','ba8555','d09a67','e9c08b','f0d3a3','ffe9c2'];
function pad(u,v,z,w,d,h,r,A,kind,twist=0,lean=0){
 const a=w/2,b=d/2,c=h/2,[cx,cy]=P(u+a,v+b,z+c),sq=Math.sqrt,abs=Math.abs,max=Math.max,min=Math.min;
 const bounds=R((a+b+c)*1.4),stride=bounds*2+1,grid=new Uint8Array(stride**2),samples=[];
 // rounded block with a gentle crown and a sloping backrest
 const throwP=kind=='cushion';
 function field(x,y,k){
 let X=x-lean*k,Y=y-twist*k,K=k;
 if(throwP){
 K=k*(1.0+.14*Math.cos(y*3.25/b));Y=y*(1+.12*Math.cos(k*3/c));
 X+=1.7*Math.sin(k*2/c)*Math.cos(y*2/b)
 }
 let dx=abs(X)-a+r,dy=abs(Y)-b+r,dz=abs(K)-c+r;
 let delta=sq(max(0,dx)**2+max(0,dy)**2+max(0,dz)**2)+min(0,max(dx,dy,dz))-r;
 if(kind=='seat')delta+=1.1*((x/a)**2+(y/b)**2)-1.5;
 if(kind=='back')delta+=.95*((k/c)**2+(y/b)**2)-1.2;
 if(throwP){delta+=3.7*((k/c)**2+(Y/b)**2)-3.9;delta+=Math.min(3,Math.abs(X)*.4)*Math.max(0,1-Math.abs(Math.abs(Y)-Math.abs(k)*.83)/2.7)*Math.max(0,Math.abs(k)/c-.35)*1.8}
 return delta
 }
 for(let X=-bounds;X<=bounds;X++)for(let Y=-bounds;Y<=bounds;Y++){
 let k=min(c+4,a+abs(lean)*c+4-X*.5-Y,b+abs(twist)*c+4+X*.5-Y);
 let bot=max(-c-4,-a-abs(lean)*c-4-X*.5-Y,-b-abs(twist)*c-4+X*.5-Y);
 for(let i=0;i<30&&k>=bot;i++){
 let x=Y+k+.5*X,y=x-X,f=field(x,y,k);
 if(f>.12){k-=max(.15,f*.42);continue}
 let index=(Y+bounds)*stride+X+bounds;grid[index]=1;
 samples.push([index,X,Y,x,y,k]);break
 }
 }
 for(let [idx,X,Y,x,y,k] of samples){
 let nx=field(x+.5,y,k)-field(x-.5,y,k),ny=field(x,y+.5,k)-field(x,y-.5,k),nz=field(x,y,k+.5)-field(x,y,k-.5);
 let score=.28*nx+.07*ny+.94*nz,light=score<-.24?1:score<.02?2:score<.22?3:score<.56?4:score<.96?5:6;
 let edge=!grid[idx-1]||!grid[idx+1]||!grid[idx-stride]||!grid[idx+stride];
 if(kind=='back'||kind=='base'){
 if(light==4)light=3;
 if(kind=='back'&&abs(y)>b-8&&k>4&&abs(k-9+(b-abs(y))*.48)<.58)light=2;
 if(kind=='back'&&nz>.26&&nz<.42&&nx>.65)light=6;
 if(abs(y)>b-4&&nz>.12&&nz<.64)light=4;
 if(abs(y)>b-10&&abs(k-c+9+abs(y)*.13)<.55)light=max(2,light-1);
 }
 if(kind=='seat'&&abs(k-c+3)<.45)light=6;
 if(kind=='arm'&&ny>.85&&abs(k-c+6)<.65)light=5;
 if(throwP){
 let dx=x-lean*k,dy=y-twist*k;
 if(abs(dx)<.68)light=2;
 else if(abs(dx-1.2)<.53)light=6;
 else if(nz>.95&&abs(dy)<b*.4)light=5;
 if(k>c*.46&&abs(k-.84*abs(dy)-3)<.65&&dx>0)light=max(1,light-2)
 }
 put(cx+X,cy+Y,A[edge?0:light])
 }
}
function curve3(path,col,alpha=1){
 for(let i=1;i<path.length;i++)L(path[i-1],path[i],col,alpha)
}
const assert=require('node:assert/strict'),dir=__dirname+'/../02_FourSeasons/';
fs.mkdirSync(dir+'Sprites',{recursive:true});
const atlas=PNG.sync.read(fs.readFileSync(__dirname+'/Seasons.png'));
const save=(name,img)=>fs.writeFileSync(dir+name+'.png',PNG.sync.write(img));
const catalog={},states={};let layout,tidy;
function exportReview(key){
 save(key+'_1x',im);let hd=make(1920,1080);
 for(let y=0;y<1080;y++)for(let x=0;x<1920;x++)hd.data.writeUInt32BE(im.data.readUInt32BE(4*(Math.floor(y*2/3)*1280+Math.floor(x*2/3))),4*(y*1920+x));
 save(key+'_1920x1080',hd)
}
function sprite(id,draw,pose='default'){
 const prev=im,origin=O;im=make(240,240);O=[120,146];draw();
 let l=240,r=-1,t=240,b=-1;
 for(let i=3;i<im.data.length;i+=4)if(im.data[i]){
 let x=(i>>2)%240,y=Math.floor((i>>2)/240);l=Math.min(l,x);t=Math.min(t,y);r=Math.max(r,x);b=Math.max(b,y)}
 assert(l>0&&t>0&&r>=l&&r<239&&b<239,id);
 let pic=make(r-l+3,b-t+3);PNG.bitblt(im,pic,l-1,t-1,pic.width,pic.height,0,0);
 let file=id+(pose==='default'?'':'_'+pose);save('Sprites/'+file,pic);
 (catalog[id]??={})[pose]={file:file+'.png',pivot:[121-l,147-t],size:[pic.width,pic.height],pic};im=prev;O=origin
}
function place(id,u,v,z,pose='default',sh=0){
 const {pic,pivot}=catalog[id][pose], [x,y]=P(u,v,z).map(R);
 assert(!layout[id],id);layout[id]={pose,base:[u,v,z],pixel:[x,y]};
 if(sh)oval(x+1,y+1,sh,Math.max(2,R(sh*.3)),deep,.32);
 paste(pic,x-pivot[0],y-pivot[1])
}
const palette=[
 ['ffd8bc','93415b','d9707c','552535','fff0d9'],
 ['94e6dd','185674','2898a2','203653','ffed92'],
 ['ffca76','8e3326','c35b2c','622635','fff0a8'],
 ['abc9f1','273763','47639e','232642','fff9dd']];
function art(s,x,y){
 let rows=[1,313,628,941,1253],i=4*(Math.floor(rows[s]+y*(rows[s+1]-rows[s]))*atlas.width+Math.floor(x*atlas.width));
 return atlas.data.toString('hex',i,i+3)
}
let bk=i=>'BK_'+String(i+1).padStart(2,'0');
for(let i=0;i<16;i++){
 let s=i>>2,j=i%4,h=16+5*j,A=palette[s];
 sprite(bk(i),()=>{
 G(-9,-5,0,18,10,h,A);top(-8,-4,16,8,h,'ffe2ad',A[1]);
 for(let x=0;x<9;x++)for(let y=0;y<9;y++)put(...P(9,4-x,12-y),art(s,(j+(x+.5)/9)/4,(y+.5)/9));
 for(let z of [2,13,h-2])side(9,-4,z,8,0,gold);
 if(h>18)side(9,-1,15,2,2,'ffecac');
 },'upright');
 sprite(bk(i),()=>{
 G(-9,-h/2,0,18,h,9,A);
 front(-8,h/2,1,16,7,'ffe0ad',A[1]);side(9,-h/2+1,1,h-2,7,'e5b978',A[1]);
 top(-7,-h/2+2,14,h-4,9,A[2],gold);
 for(let x=0;x<11;x++)for(let y=0;y<10;y++)put(...P(x-5,5-y,9),art(s,(j+(x+.5)/11)/4,(y+.5)/10))
 },'flat')
}
sprite('Console',()=>{
 G(-11,-18,0,22,36,10,cream);side(11,-16,3,32,3,'2a2736');side(11,-15,3,3,2,'59cbd8');
 for(let j=0;j<6;j++)L([-7,3+2*j,10],[4,3+2*j,10],'a18d84');top(-5,-12,4,4,10,'ddd4c7','bbaba0')
});
for(let v of [192,209])sprite(v==192?'PadBlue':'PadCream',()=>{
 let [x,y]=P(0,0,6);
  poly([[-8,1],[-6,-4],[-4,-5],[0,-4],[4,-7],[6,-7],[8,-4],[9,3],[7,5],[3,1],[-3,3],[-6,7],[-8,7]].map(([u,v])=>[u+x,v+y]),v==192?'617992':'e8dcc3','251b25');
 rect(x-6,y-1,5,1,'46383a');rect(x-4,y-3,1,5,'46383a');rect(x+3,y-3,2,2,'ae3a32');put(x+6,y-1,'427473');line([x-5,y-4],[x-3,y-4],'fffade')
 line([x-6,y+4],[x-4,y+2],v==192?'354960':'a59083');rect(x+4,y-5,2,1,gold)
});
for(let i=0;i<2;i++){
 sprite('Game'+i,()=>{
 let A=palette[i+1];G(-9,-7,0,18,14,3,A);top(-7,-6,14,12,3,A[1],iv);
 for(let j=0;j<12;j++)for(let k=0;k<9;k++)put(...P(j-6,4-k,3),art(i+1,.36+j/38,k/10))
 });
 sprite('Board'+i,()=>{
 let A=jackets[i].concat([ink,iv]);G(-16,-20,0,32,40,10,A);
 side(16,-18,2,36,6,A[2],A[1]);for(let k=0;k<4;k++)side(16,-15+8*k,4,3,2,gold);
 top(-14,-18,28,36,10,A[1],gold);for(let x=0;x<26;x++)for(let y=0;y<32;y++)put(...P(x-13,16-y,10),art(3-i,.33+x/84,y/32));top(-9,8,18,6,10,A[2],gold);
 for(let a=0;a<4;a++)top(-7+a*4,10,2,2,10,iv)
 })
}
sprite('Speaker',()=>{G(-6,-16,0,12,32,13,chestnut);side(6,-15,1,30,11,'303340',ink);
 for(let v of [-9,9]){dot(6,v,6,4,4,'595262','958476');dot(6,v,6,2,2,'282836','191623')}
 for(let v of [-4,0,4])top(-1,v,2,2,13,gold,ink)});
sprite('Remote',()=>{G(-3,-12,0,6,24,3,graphite);top(-2,-10,3,3,3,'ee5545');for(let j=0;j<4;j++)top(-2,-3+3*j,4,1,3,'acafb9')});
sprite('Tray',()=>{G(-16,-25,0,32,50,3,chestnut);top(-14,-23,28,46,3,'914c30','e39b52')});
sprite('BookOpen',()=>stamp(P(0,0,-5),bookpath,51));
sprite('Teapot',()=>stamp(P(0,0,-4),[[792,494],[790,485],[799,485],[804,494],[811,483],[818,480],[820,474],[827,476],[828,480],[840,487],[851,487],[861,496],[859,507],[846,519],[840,528],[826,533],[811,530],[800,519]],37,'443225'));
for(let i=0;i<2;i++)sprite('Cup'+i,()=>stamp(P(0,0,-1),[[764,535],[764,521],[777,518],[787,522],[787,535],[782,543],[771,544]],13));
sprite('Tissues',()=>{G(-7,-13,0,14,26,12,maple);top(-2,-9,4,18,12,ink);
 let [x,y]=P(0,0,12);poly([[-7,2],[-10,-6],[-5,-8],[-3,-13],[2,-11],[9,-12],[6,-3]].map(([a,b])=>[x+a,y+b]),'fff5da','936d5a');
 line([x-2,y-1],[x-6,y-7],'e5c598');line([x+3,y-2],[x+6,y-10],'e5c598')});


for(let [i,A] of [rust,ochre,oatmeal,rust].entries())sprite('Pillow'+i,()=>pad(-8,-18,0,15,36,39,5,A,'cushion',i%2?.18:-.23,.27));
sprite('Throw',()=>{
 O=[120-21,146-256+29];
 // Ribbed blanket over back rail. Horizontal ribs follow the arc over the cushions.
const hem=[[235,49],[238,55],[243,60],[247,68],[251,75],[256,79],[263,81],[282,81],[288,80],[293,77],[296,72],[297,65],[297,28]];
function drape(j){
 let wave=1.3*Math.cos(j*.57)+.6*Math.sin(j*.25),sag=1.5*Math.sin(j*.13);
 return hem.map(([x,z],i)=>[x+(i>8?wave:0),206+j+(i<4?4-i:0),z+(i>9?sag:wave)])
}
for(let j=0;j<49;j++){
 let a=drape(j),b=drape(j+1),stripe=j%11==2||j%11==3;
 for(let i=0;i<a.length-1;i++){
 let c=i<3?3:i<8?5:i==8?6:i==9?5:4;
 if(Math.sin(j*.57)>.53)c--;if(stripe)c-=2;
 let shade=j==0||j==48?ink:oatmeal[max1(c)];
 poly([a[i],b[i],b[i+1],a[i+1]].map(p=>P(...p)),shade)
 }
 function max1(n){return Math.max(1,n)}
 let [u,v,z]=a.at(-1);L([u,v,z],[u,v,z+1],ink);
 for(let k of [3,6,7])put(...P(u,v,z+k),k==3?'fff3c5':'bb7448');
 if(j%4==1){
 let [x,y]=P(u,v,z);line([x,y],[x-1,y+5],ink);line([x+1,y+1],[x+1,y+6],'fde3a8');oval(x,y+6,2,2,ink);oval(x,y+6,1,2,'f0bd83');put(x-1,y+6,'fff1c5')
 }
}
curve3(drape(0),'5a3630');curve3(drape(49),'603831');
},'drape');
sprite('Throw',()=>{
 for(let k of [0,7])pad(-18,-28,k,36,56,10,4,oatmeal,'seat');
 for(let v=-24;v<28;v+=10){
 for(let d=0;d<3;d++){L([-15,v+d,16],[15,v+d,16],'b37543');L([16,v+d,15],[18,v+d,11],'9f623c')}
 }
 for(let v=-26;v<27;v+=4){L([19,v,10],[20,v,4],ink);L([20,v,10],[21,v,5],iv)}
},'fold');
sprite('Plant',()=>stamp(P(0,0,-3),sprout,33,'462826'));
sprite('Flowers',()=>stamp(P(0,0,-2),flower,26));
sprite('Pothos',()=>{stamp(P(0,0,0),[[800,137],[796,121],[807,109],[809,92],[818,79],[839,71],[848,58],[865,67],[879,59],[891,66],[888,82],[898,91],[889,110],[893,129],[884,136],[890,145],[873,153],[860,141],[853,173],[843,185],[847,203],[841,215],[842,243],[834,251],[830,228],[824,219],[829,206],[822,191],[814,214],[806,205],[808,186],[798,174],[793,149]],56,'3c3622',.51,.44);});
sprite('Photo',()=>{stamp(P(0,0,-3),[[521,429],[563,410],[575,451],[533,470]],27);});
sprite('DinoGreen',()=>{ stamp(P(0,0,-2),[[965,86],[967,78],[977,74],[984,76],[988,86],[990,92],[1007,100],[1014,110],[1023,103],[1022,114],[1013,118],[1010,126],[1005,126],[1000,120],[992,120],[989,126],[978,123],[978,115],[979,95],[967,92]],34,'34402a')});
sprite('DinoOrange',()=>{
 let pts=[[-16,-8],[-12,-7],[-9,-11],[-6,-13],[-3,-18],[1,-15],[5,-17],[7,-12],[10,-12],[12,-7],[17,-5],[13,-2],[9,-3],[8,1],[5,1],[4,-2],[-3,-1],[-4,3],[-7,3],[-7,-1],[-13,-3]];
 poly(pts.map(p=>P(0,0,0).map((n,i)=>n+p[i])),'db7942','612b2d');
 let [x,y]=P(0,0);oval(x-11,y-6,4,3,'f3a254');put(x-12,y-7,ink);
 for(let i of [-6,-1,4]){oval(x+i,y-11,2,3,'a54433');oval(x+i-1,y-12,1,2,'fcb94c');put(x+i,y-6,iv)}
});
for(let i=0;i<2;i++)sprite('Art'+i,()=>landscape(-30,0,60,46,i));
sprite('Clock',()=>{stamp(P(0,0,20),[[1172,207],[1175,196],[1185,185],[1195,182],[1208,184],[1220,192],[1230,205],[1234,222],[1231,235],[1225,245],[1215,251],[1202,249],[1191,244],[1180,231],[1174,219]],36,ink,.5,.5);});
sprite('Rattan',()=>{
 let [x,y]=P(0,0);oval(x,y,15,6,ink);rect(x-16,y-34,33,34,ink);
 for(let t=-15;t<=15;t++)for(let j=0;j<35;j++){
 let q=R(Math.sqrt(225-t*t)*.36),k=Math.floor(j/4);put(x+t,y-j+q,j%4==0?'98502a':(t+k*3+15)%6==0?'a95b28':t>7?'bc6835':j%4==3?'ffc76a':'e89442')}
 oval(x,y-34,16,6,ink);oval(x,y-34,15,5,'ffcc75');oval(x,y-34,13,4,'542a25')
});
for(let i=0;i<2;i++){
 let A=i?['5f262a','b64433','dc5936','ffab55']:['232032','324461','476993','97bbca'];
 function umbrella(lay){
 let [x,y]=P(0,0);
 for(let k=0;k<67;k++){
 let w=k<8?1:k<41?R(2+(k-8)*.15):k<50?R(7-(k-41)*.66):1;
 for(let j=-w;j<=w;j++){
 let c=Math.abs(j)==w?A[0]:k>48?'bf6d34':k==30||k==31?'ffcc69':j<0?A[3-(k+j)%2]:j>3?A[1]:A[2];
 put(x+(lay?k-32:j),y+(lay?16-R(k/2)+j:-k),c)
 }}
 let X=x+(lay?34:0),Y=y-(lay?17:66);
 for(let r of [2,1])for(let j=0;j<=22;j++){
 let a=Math.PI*j/20;oval(X+(lay?Math.sin(a)*6:(1-Math.cos(a))*6),Y-(lay?(1-Math.cos(a))*6:Math.sin(a)*6),r,r,r==2?ink:'eb9745')
 }}
 sprite('Umbrella'+i,()=>umbrella(false),'up');sprite('Umbrella'+i,()=>umbrella(true),'down')
}
assert.equal(Object.keys(catalog).length,48);
function floorItem(id,u,v,pose='default',s=12){place(id,u,v,0,pose,s)}
function set(id,u,v,z,s=8){place(id,u,v,z,'default',s)}
const shelfMap=[[11,5],[13,2],[7,12],[0,10]];
const shelfIds=s=>tidy?[0,1,2,3].map(j=>4*s+j):shelfMap[s];
function render(arranged){
 tidy=arranged;layout={};im=make(1280,720);rnd=416;
 rect(0,0,1280,720,'292731');
G(0,0,-15,320,448,13,chestnut);G(0,0,-6,320,448,6,chestnut);
for(let v=0;v<448;v+=16) for(let x=-rand(98);x<320;){
 let u=Math.max(0,x),w=Math.min(320,x+100+rand(32))-u;
 top(u,v,w,16,0,['b3693e','b76e41','ac633d','bb7143','b5683b'][rand(5)],'8b4f32');
 L([u+1,v+15,0],[u+w-1,v+15,0],'e3985a',.68);
 for(let i=0;i<w/17;i++){let t=u+rand(w),s=v+2+rand(12);L([t,s,0],[Math.min(u+w-1,t+rand(34)),s,0],i%3?'844d35':'e79f6e',.24)}
 x=u+w;
}
// Wall masonry
side(0,0,0,448,224,'d99b74');
for(let i=0;i<20;i++)for(let v=i%2?-14:0;v<448;v+=28){
 let a=Math.max(v,0),w=Math.min(v+28,448)-a-1,z=11*i+1;
 let c=['ad5841','b36047','b66143','af5941','bd694b','ac5840'][rand(6)];
 side(0,a,z,w,10,c);L([0,a,z+10],[0,a+w,z+10],'da8961',.65);
 L([0,a,z],[0,a+w,z],'803931',.62);
 L([0,a,z],[0,a,z+9],'df9c73');L([0,a+1,z],[0,a+1,z+9],'8c4936',.7);if(!rand(3)&&w>16)L([0,a+4,z+3],[0,a+6+rand(9),z+3],'94442e',.45)
}
front(0,0,0,320,224,'dac4a7','ac957f');
G(-6,442,0,6,6,224,chestnut);G(314,-6,0,6,6,224,chestnut);
G(0,-6,220,320,6,6,trim);G(-6,0,220,6,448,6,trim);
G(0,0,0,4,444,11,chestnut);G(4,0,0,312,4,11,chestnut);
for(let i=1;i<6;i++){shadow(4,4,4*i,440,0,.07);shadow(4,4,312,4*i,0,.055)}
top(-6,-6,6,6,226,'ffe5ba','693328');L([-5,0,226],[0,0,226],'fff8dc');
// Window glass, trees, woodwork and blind
side(0,330,68,108,125,'702f29');side(1,332,72,104,118,'ffe5ba');side(2,336,80,94,104,'8bc5cf');
side(2,336,80,94,69,'a3d6df');
for(let i=0;i<15;i++){let v=339+rand(75),z=133+rand(27);side(2,v,z,rand(12)+4,2,'fff1d4')}
for(let k=0;k<3;k++)for(let i=0;i<50;i++){
 let v=344+rand(80),h=123-16*k+rand(13)+R(Math.sin(v/16)*6),[x,y]=P(2,v,h);
 oval(x,y,7,10,['79aba3','6b9373','57815b'][k]);oval(x-2,y-4,4,4,['9ec4a2','a8bd76','769e53'][k]);oval(x-3,y-6,2,1,'cee187')
}
for(let v of [340,356,361,394,401,424])side(3,v,81,2,95,'fffbe0',null,.26);
for(let v of [331,380,429])G(1,v,75,5,5,109,trim);
G(0,329,74,12,109,6,trim);G(0,329,182,7,109,8,maple);
for(let i=0;i<5;i++)G(3,331,178-4*i,5,105,4,['facc88','985631','d89a57','804026','ffe7a9']);
for(let v of [339,425]){
 L([9,v,181],[9,v,145],ink);L([10,v,181],[10,v,145],'ffda83');dot(9,v,144,2,3,gold)
}


// Door and framed art on plaster
front(210,0,9,99,190,'b89a7e');G(212,1,0,90,4,199,chestnut);
G(210,0,0,6,10,202,maple);G(298,0,0,6,10,202,maple);G(210,0,196,94,10,7,maple);
front(217,5,2,80,192,'b96e3c',ink);
for(let u of [221,259])for(let [z,h] of [[8,72],[94,94]]){
 panel(u,6,z,34,h,wood);L([u+4,6,z+5],[u+4,6,z+h-5],'7e3d2a');L([u+5,6,z+h-5],[u+30,6,z+h-5],'7e3d2a');
}
for(let z of [30,156])G(216,6,z,2,3,12,brass);
G(284,6,77,7,3,18,chestnut);dot(288,10,86,5,6,'c17530');G(272,10,85,16,4,4,brass);
front(194,1,90,10,14,'ffefc8','8e694e');front(197,1,93,4,8,'ddbb8b','af8161');
 if(tidy){set('Art1',102,0,131,0);set('Art0',102,0,77,0);set('Clock',170,6,127,0)}
 // Woven rug, bands in warp and weft
shade(68,92,204,268);
for(let u=68;u<=272;u++)for(let v=92;v<=360;v++){
 let m=Math.min(u-68,272-u),n=Math.min(v-92,360-v),d=Math.min(m,n),p=Math.abs(((m<n?v-92:u-68)+2)%16-8);
 let c=d==0?'976044':d==1||d==4||d==17?'b2593e':d<=3||d==16?'e4b279':d<18?'ffdfaf':'efd0a2';
 if(d>=6&&d<=14&&(Math.abs(d-10)+p<=4||p==7&&Math.abs(d-10)<2))c=p+Math.abs(d-10)<2?'f9ce8d':'c37753';
 if(d>=20&&d<=21)c='deae7f';
 if(d>21&&(u+v)%8==0)c='eac99b';
 if(d>21&&((u-v+504)%24==0)&&rand(3)==1)c='f8daab';
 put(...P(u,v,1),c)
}
for(let i=70;i<272;i+=4)for(let v of [92,360]){
 let e=v==92?-1:1,l=4+rand(4);L([i,v,1],[i,v+l*e,1],'8e5035');L([i,v,2],[i,v+l*e,2],'ffe5b1')
}
// Bookcase
shade(3,12,38,108);G(4,12,3,34,104,8,chestnut);
G(4,12,10,4,104,161,chestnut);
side(9,15,8,98,162,'53292a');
G(4,12,6,34,5,164,chestnut);
 for(let i=0;i<4;i++){
 let z=10+i*39;board(5,14,z,33,99,4,chestnut);z+=4;
 let season=3-i;
 if(i==0){
  G(11,24,z,24,37,23,wood);
 for(let j=0;j<5;j++)for(let l=0;l<7;l++)side(35,25+l*5,z+1+j*4,4,3,(j+l)%2?'d9914c':'edb366','b76c38');
 side(35,35,z+13,14,5,ink);
 }
 if(i==1&&tidy)set('DinoGreen',26,87,z);
 if(i==2&&tidy)set('DinoOrange',26,89,z);
 if(i==3){
  stamp(P(25,29,z-3),[[980,163],[988,168],[990,157],[999,164],[1007,158],[1013,164],[1008,181],[1010,201],[1004,206],[991,208],[983,203],[982,177]],17)
 }
 let v0=i==0?101:i==3?97:65;
 let ids=shelfIds(season);for(let j=ids.length-1;j>=0;j--)place(bk(ids[j]),27,v0-(tidy?10*j:18*j),z,'upright');
 if(i==3&&tidy){set('Game0',24,46,z);set('Game1',24,46,z+3)}
 }
 G(4,111,5,34,5,165,chestnut);
for(let i=0;i<13;i++){let u=8+rand(26),z=10+rand(127);L([u,116,z],[u,116,z+rand(26)],'bf7043',.55)}
board(3,10,168,37,108,6,maple);
 for(let s=0;s<4;s++){
 let [x,y]=P(33,116,155-39*s+(s==3?16:0));oval(x,y,6,7,ink);oval(x,y,5,6,'e8a452');oval(x,y,4,5,palette[s][1]);glyph(s,x,y,3)
 }
 if(tidy)set('Pothos',14,102,174);
 else {place(bk(8),19,35,174,'flat');place(bk(3),19,35,183,'flat')}
 // TV console
shade(6,126,45,194);shadow(8,128,40,190,0,.32);
for(let u of [10,39])for(let v of [134,306])G(u,v,0,6,6,14,chestnut);
G(5,126,10,41,194,40,chestnut);side(46,179,14,88,34,'351f24','281b26');
side(46,181,15,84,30,'48262a','763927');side(46,181,16,84,7,'9b4e32');
for(let v of [128,268])for(let z of [12,31]){
 G(46,v,z,3,50,18,maple);side(49,v+3,z+3,44,12,'b76536','9c452c');
 L([49,v+4,z+3],[49,v+46,z+3],'ee9c50');
 G(49,v+19,z+8,3,12,3,brass)
}
for(let i=0;i<14;i++){let u=8+rand(35),z=15+rand(26);L([u,320,z],[u,320,z+rand(7)],'c57840',.5)}
board(4,124,49,46,198,6,maple);
 if(tidy){
 const behind=PNG.sync.read(PNG.sync.write(im));set('Console',35,239,16,0);
 for(let y=325;y<=420;y++)for(let x=450;x<532;x++){
 let v=750-x,h=268+(46+v)*.5-y;
 if(v>=266||h>39||h<15){let p=4*(1280*y+x);im.data.writeUInt32BE(behind.data.readUInt32BE(p),p)}
 }set('PadBlue',43,190,17,0);set('PadCream',43,210,17,0);
 }
 for(let v of [167,272]){
 shadow(13,v,23,4,55);G(12,v,55,22,4,3,graphite);G(19,v,57,6,4,9,graphite)
}
G(18,148,61,5,146,86,graphite);side(23,149,62,144,84,'1d202a');side(23,152,66,138,77,'2c3445','111922');
for(let j=0;j<77;j++)for(let i=0;i<138;i++){
 let s=i+j*.87;
 if((s>78&&s<113)||(s>=117&&s<121)||(s>171&&s<186))put(...P(23,152+i,66+j),s>120?'333c4c':'404f63');
}
L([23,150,145],[23,291,145],'677180');L([23,150,63],[23,291,63],'454552');side(23,218,63,7,1,'969596');put(...P(23,154,63),'ff5943');
 if(tidy){
 set('Speaker',38,215,55);set('Photo',39,292,55);set('Plant',18,308,55);set('Flowers',20,137,55)
 }else{
 set('DinoGreen',21,305,55);set('Cup0',35,233,55);set('Teapot',34,191,55);set('Flowers',20,138,55);set('Game0',36,272,55);
 }
 if(!tidy){
 floorItem('Art1',75,16);floorItem('Art0',146,14);
 floorItem('Clock',192,18);floorItem('Rattan',303,24,'default',16);
 floorItem('Pillow1',110,79);
 floorItem('Umbrella0',238,36,'down');floorItem('Umbrella1',279,65,'down');
 set('DinoOrange',21,78,174);
 floorItem('Game1',25,391);
 set('Pothos',9,399,80,12);
 floorItem('Pillow0',61,376);floorItem('Board0',136,412);
 floorItem('Pillow2',117,378);floorItem('Tissues',29,422);
 floorItem('Console',86,423);floorItem('PadCream',171,428);
 floorItem('Tray',81,294);
 floorItem('Plant',15,361);
 floorItem(bk(1),67,344,'flat');floorItem(bk(9),305,116,'flat');
 }
 // Coffee table
shade(104,156,62,138);shadow(103,155,60,138,1,.15);
for(let u of [105,153])for(let v of [162,282])G(u,v,2,7,7,38,chestnut);
board(106,160,11,52,130,5,chestnut);
 if(tidy){set('Board0',136,257,16,0);set('Board1',136,197,16,0)}
 for(let v of [162,282])G(153,v,8,7,7,31,chestnut);
G(102,159,35,60,132,5,chestnut);
board(100,154,39,64,142,6,maple);
for(let i=1;i<=2;i++){
 L([100+20*i,155,45],[100+20*i,295,45],'a05431',.68);
 L([101+20*i,155,45],[101+20*i,295,45],'ffc67a',.75)
}
 if(tidy){
 set('Tissues',115,174,45);set('BookOpen',142,193,45);
 set('Tray',127,256,45,15);set('Teapot',125,244,48);set('Cup0',130,260,48,4);set('Cup1',130,273,48,4);
 set('Remote',153,222,45)
 }else{
 place(bk(4),121,272,45,'flat');set('Photo',115,177,45);set('Speaker',114,225,45);set('PadBlue',145,235,45);set('Cup1',147,199,45,4);
 }
 shade(206,114,88,224);shadow(201,114,96,225,2,.21);
for(let u of [208,278])for(let v of [119,326])G(u,v,0,9,9,16,chestnut);
G(207,117,10,80,218,6,chestnut);
pad(201,112,14,90,228,20,6,blue,'base');
pad(199,112,23,94,19,35,9,blue,'arm');
for(let i=0;i<3;i++)pad(201,131+i*63,30,68,63,16,6,blue,'seat');
for(let i=0;i<3;i++)pad(257,129+63*i,35,22,63,42,8,blue,'back',0,.18);
 if(tidy){
 set('Pillow0',243,154,44,0);set('Pillow1',228,177,44,0);set('Pillow2',245,282,44,0);set('Pillow3',231,302,44,0)
 }else{set('Pillow3',227,167,44,0);place(bk(14),223,272,46,'flat');set('Remote',219,215,46,0)}
 for(let i=0;i<3;i++)pad(271,114+i*75,22,21,75,54,7,blue,'back',0,.06);
pad(199,319,23,94,21,35,10,blue,'arm');
// Welt around the rolled arm, stitched seam above sofa apron.
 curve3([[201,335,37],[202,338,45],[205,340,49],[209,340,50],[284,340,50],[289,339,48],[291,338,43]],'263345');
curve3([[202,335,37],[203,338,44],[206,340,48],[209,340,49],[284,340,49],[289,339,47]],'608199');
for(let i=0;i<3;i++){
 let v=114+75*i;
 L([292,v+8,29],[292,v+66,29],'27354a');
 L([292,v+8,30],[292,v+66,30],'486389');
 for(let j=0;j<8;j++)L([292,v+10+7*j,31],[292,v+12+7*j,31],'58759a',.56)
}
 if(tidy)place('Throw',250,229,29,'drape');
 // End table, lamp
function endTable(){O[0]-=24;O[1]+=12;
shade(212,358,56,54);
for(let u of [214,256])for(let v of [360,402])G(u,v,0,7,7,55,chestnut);
 G(215,361,9,47,47,5,chestnut);G(256,402,0,7,7,37,chestnut);G(212,358,36,53,53,16,chestnut);
 side(265,360,37,49,14,'bc6736',ink);dot(267,385,44,3,3,'eca538');put(...P(267,386,45),iv);
board(210,356,51,57,57,6,maple);
prop(230,392,57,[[412,619],[415,602],[431,598],[431,581],[407,576],[391,564],[394,553],[416,510],[429,504],[446,504],[458,509],[480,557],[479,567],[459,578],[443,581],[444,600],[458,608],[459,620],[445,627],[426,627]],50);
 O[0]+=24;O[1]-=12;}
 endTable();
 if(!tidy)place(bk(6),245,397,57,'flat');


 if(tidy){
 set('Rattan',177,23,0,15);
 for(let i=0;i<2;i++)place('Umbrella'+i,174+7*i,25-5*i,3,'up');
 let [x,y]=P(177,23,0);
 let src=catalog.Rattan.default;
 for(let j=-34;j<=4;j++)for(let k=-16;k<=16;k++)if(j>=-34+Math.sqrt(256-k*k)*.23){
 let p=4*((j+src.pivot[1])*src.pic.width+k+src.pivot[0]);if(src.pic.data[p+3])put(x+k,y+j,src.pic.data.toString('hex',p,p+3))}
 }else{
 floorItem('Board1',300,364);floorItem('BookOpen',305,300);
 floorItem('Throw',301,225,'fold',19);
 floorItem(bk(15),306,149,'flat')
 }
 const key=tidy?'02_Arranged':'01_Unpacked';states[key]=layout;
 console.log(key,Object.keys(layout).length,Object.keys(catalog).filter(k=>!layout[k]));
 assert.equal(Object.keys(layout).length,48);
 exportReview(key)
}
render(false);render(true);
fs.writeFileSync(dir+'Inventory.json',JSON.stringify({catalog,states},(k,v)=>k==='pic'?undefined:v,2));

function prop(u,v,z,s,w,dx=0,dy=0,edge=ink){
 let [x,y]=P(u,v,z);oval(x+1,y,w*.36,w*.13,'431a25',.38);stamp([x+dx,y+dy+R(.1*w)],s,w,edge)
}
// Front elevation. Each spine has the same 40 px reference width. Cut the atlas at the same four seams as the room sprites.
function flat(x,y,w,h,c,b=ink){
 rect(x,y,w,h,b);if(w>2&&h>2)rect(x+1,y+1,w-2,h-2,c)
}
function glyph(s,x,y,r){
 const c=['ffb0af','ffdb6a','fc8242','d1f6ff'][s];
 function star(n,r1,r2,col,b){
 let pts=Array.from({length:2*n},(_,i)=>[x+Math.sin(i*Math.PI/n)*(i%2?r1:r2),y-Math.cos(i*Math.PI/n)*(i%2?r1:r2)]);
 poly(pts,col,b)
 }
 if(s===0){
 for(let i=0;i<5;i++){
 let a=i*Math.PI*.4,X=x+Math.sin(a)*r*.53,Y=y-Math.cos(a)*r*.53,l=Math.ceil(r*.45);
 oval(X,Y,l,l,'803348');oval(X,Y,l-1,l-1,c);put(X-1,Y-1,'fff0bd')}
 oval(x,y,R(r*.26),R(r*.26),gold)
 }
 if(s===1){star(8,r*.54,r,'ffca55','ffc454');oval(x,y,R(.55*r),R(.55*r),'924429');oval(x,y,R(.46*r),R(.46*r),'fff28c')}
 if(s===2){
 let pts=[[0,-10],[3,-4],[5,-6],[5,-2],[9,-4],[8,1],[10,2],[3,5],[4,7],[-4,7],[-3,5],[-10,2],[-8,0],[-9,-4],[-4,-2],[-5,-6],[-2,-4]];
 poly(pts.map(([a,b])=>[x+a*r/10,y+b*r/10]),c);line([x,y-r*.4],[x,y+r],'ffca70')
 }
 if(s===3)for(let i=0;i<6;i++){
 let a=i*Math.PI/3,f=(d,l)=>[x+Math.sin(a)*d+l*Math.cos(a),y+Math.cos(a)*d-l*Math.sin(a)];
 line([x,y],f(r,0),c);for(let k of [-1,1])line(f(r*.53,0),f(r*.78,k*.26),c)
 }
}
function medal(x,y,s,r){
 for(let [d,c] of [[0,'401e24'],[1,'ffe498'],[3,'b6672b'],[5,'592825'],[6,palette[s][1]]])oval(x,y,r-d,r-d,c);
 glyph(s,x,y,r-8)
}
function binding(i,x,base){
 let s=i>>2,j=i%4,h=66+20*j,y=base-h,A=palette[s];
 flat(x,y,40,h,A[2],A[3]);rect(x+2,y+2,2,h-4,A[0]);rect(x+36,y+1,3,h-2,A[1]);rect(x+4,y+1,31,1,A[0]);
 for(let k of [y+5,base-8,base-52]){
 rect(x+1,k,38,4,A[1]);rect(x+2,k,36,2,'f8c46c');rect(x+4,k,26,1,iv)
 }
 if(j>0){let yy=y+8+10*j;glyph(s,x+20,yy,8);if(j>1){for(let a of [-1,1]){rect(x+19,yy+a*14,3,3,gold);rect(x+20,yy+a*14-1,1,5,iv)}}
 if(j==3)for(let a of [-1,1])rect(x+10,yy+a*21,20,1,gold)}
 for(let u=0;u<38;u++)for(let v=0;v<36;v++){
 put(x+1+u,base-46+v,art(s,(j+(u+.5)/38)/4,(v+.5)/36))
 }
 for(let k=0;k<=j;k++)rect(x+19-3*j+6*k,base-4,2,2,iv)
}
function rail(x,y,w,h){
 flat(x,y,w,h,'99462a');rect(x+1,y+1,w-2,2,'ffda83');rect(x+2,y+3,w-4,h-6,'c57840');rect(x+3,y+h-4,w-6,1,'e49959');
 for(let k=0;k<w/26;k++){let a=rand(w-45);rect(x+4+a,y+4+rand(h-9),4+rand(32),1,k%3?'ae5b32':'e38e4f')}
}
function woven(x,y){
 flat(x,y,122,84,'854125');
 for(let j=0;j<8;j++)for(let k=0;k<12;k++){
 let X=x+2+k*10,Y=y+3+j*10;rect(X,Y,9,9,(j+k)%2?'db8f41':'bb602e');rect(X,Y,9,2,(j+k)%2?'ffdc7d':'ec9f49');rect(X+1,Y+2,1,5,'f0b558')
 }
 flat(x-2,y-6,126,11,'e09242');rect(x,y-5,122,2,'ffdb78');
 for(let j=0;j<12;j++)rect(x+4+j*10,y-4,2,8,'a7592c');
 flat(x+36,y+13,50,18,'924127');flat(x+38,y+14,46,14,'492525');rect(x+39,y+28,44,2,'ffbf57')
}
function stego(x,y){
 let f=pts=>pts.map(([a,b])=>[x+a,y+b]),fill=(p,c,d=c)=>poly(f(p),c,d),o=(a,b,w,h,c)=>oval(x+a,y+b,w,h,c);
 const edge='532233';
 for(let [u,v] of [[-11,-30],[21,-34]]){
 fill([[u-5,v],[u+6,v],[u+5,-8],[u+10,-4],[u+9,-2],[u-4,-2]],'9d4332',edge)
 }
 for(let [u,v,w] of [[-31,-37,7],[-21,-45,10],[-7,-50,12],[8,-51,13],[23,-46,11],[34,-38,8],[44,-32,6]]){
 let pts=[[u-w,v+7],[u-w+1,v-w*.4],[u-w*.25,v-w*1.37],[u+w*.47,v-w*1.5],[u+w,v-w*.25],[u+w-2,v+8]];
 fill(pts,'b03e30',edge);fill([pts[0],pts[1],pts[2],[u+2,v-1]],'f58b39');fill([pts[1],pts[2],[u+1,v-w*.9]],'ffca5d');
 }
 let body=[[-58,-26],[-57,-32],[-52,-36],[-44,-37],[-40,-43],[-33,-45],[-27,-43],[-20,-48],[-9,-52],[7,-54],[21,-51],[30,-45],[40,-33],[48,-28],[60,-29],[58,-25],[48,-20],[35,-18],[28,-19],[22,-14],[16,-12],[15,-5],[11,0],[0,0],[-2,-3],[2,-10],[-4,-10],[-17,-14],[-20,-3],[-23,0],[-34,0],[-35,-3],[-31,-9],[-32,-19],[-37,-22],[-45,-20],[-54,-21]];
 fill(body,'b84e31',edge);
 fill([[-56,-25],[-56,-31],[-52,-35],[-42,-36],[-37,-42],[-31,-43],[-27,-41],[-19,-47],[-8,-50],[7,-52],[20,-49],[29,-44],[38,-34],[50,-26],[55,-26],[44,-23],[33,-24],[19,-30],[16,-21],[9,-14],[1,-13],[-17,-18],[-25,-22],[-33,-25],[-43,-23]],'eb803c');
 fill([[-20,-45],[-5,-50],[9,-51],[19,-47],[23,-42],[4,-45],[-12,-41],[-24,-36]],'fda549');
 fill([[-56,-30],[-49,-34],[-39,-34],[-34,-30],[-23,-27],[-18,-21],[4,-16],[-3,-13],[-18,-16],[-30,-23],[-47,-22],[-55,-24]],'ffbc63');
 for(let [a,b] of [[-25,-1],[9,-1]]){
 o(a,b-15,7,11,'d76836');o(a-2,b-17,5,7,'ed8238');
 for(let j=0;j<3;j++)o(a-7+3*j,b-1,1,1,'ffcc7a')
 }
 for(let [a,b] of [[-16,-33],[-7,-37],[2,-33],[12,-39],[22,-34],[29,-31],[33,-28]]){
 o(a,b,3,3,'b14b2a');o(a-1,b-1,2,2,'ffcd6b')
 }
 o(-36,-35,4,4,edge);o(-37,-36,1,1,'fff7c7');o(-52,-31,1,1,edge);o(-37,-28,3,1,'db5b3b');line([x-54,y-26],[x-46,y-25],edge)
}
function closeShelf(sorted){
 im=make(1280,720);rect(0,0,1280,720,'292731');rnd=197;
 tidy=sorted;flat(391,32,498,665,'6d3427','361c20');
 for(let i=0;i<4;i++){
 let base=185+i*159;
 flat(432,base-140,416,144,'7c3d2b','4b2322');
 for(let x=437;x<845;x+=67){
 rect(x,base-136,1,132,'5d2c27');rect(x+1,base-136,1,130,'8a4931');
 for(let j=0;j<8;j++)rect(x+3+rand(54),base-124+rand(70),1,11+rand(32),j%2?'713526':'87432c')
 }
 rect(433,base-140,414,17,'421b28',.4);rect(433,base-140,414,6,'421b28',.4);
 for(let k of [1,-1]){let x=640+k*208;
 poly([[x,base-144],[x-14*k,base-130],[x-14*k,base-10],[x,base+3]],'9d502d',ink)}
 poly([[433,base+4],[448,base-10],[832,base-10],[848,base+4]],'df8e48',ink);
 let x=[456,631,631,456][i];
 let ids=shelfIds(i);
 ids.forEach((k,j)=>{
 let u=x+j*(tidy?40:74);
 rect(u+6,base-64-(k%4)*20,40,68+20*(k%4),'341728',.38);
 binding(k,u,base)
 });
 if(i===0){
 stamp([783,base],[[980,163],[988,168],[990,157],[999,164],[1007,158],[1013,164],[1008,181],[1010,201],[1004,206],[991,208],[983,203],[982,177]],51);
 if(tidy)for(let j=0;j<2;j++){
 let A=palette[j+1],a=645+j*6;flat(a,base-16*(j+1),83,16,A[2],A[3]);
 rect(a+2,base-15-16*j,79,2,A[0]);rect(a+12,base-11-16*j,51,6,A[1]);rect(a+65,base-10-16*j,8,5,iv)
 }}
 if(i==3)woven(679,base-84);
 if(tidy&&i==2){oval(528,base-3,56,6,'58242a',.5);stamp([530,base],[[965,86],[967,78],[977,74],[984,76],[988,86],[990,92],[1007,100],[1014,110],[1023,103],[1022,114],[1013,118],[1010,126],[1005,126],[1000,120],[992,120],[989,126],[978,123],[978,115],[979,95],[967,92]],113,'34402a')}
 if(tidy&&i==1){oval(528,base-3,56,6,'58242a',.5);stego(528,base)}
 rail(423,base+4,434,14)
 }
 for(let x of [390,848]){
 flat(x,33,42,658,'aa532e');rect(x+3,36,35,650,'cb783c');
 for(let j=0;j<40;j++)rect(x+5+rand(32),50+rand(560),1,7+rand(62),j%2?'b56031':'df8e4b');
 rect(x+2,38,2,647,'ffcd71');rect(x+37,38,3,647,'803b26');
 for(let i=0;i<4;i++){
 let y=117+i*159;
 if(x<640)medal(x+21,y,i,20);
 else for(let k of [-1,1]){let d=y+60*k;oval(x+20,d,4,4,ink);oval(x+20,d-1,3,3,'e9a443');rect(x+18,d-3,3,2,iv)}
 }}
 rail(382,21,516,25);rail(384,680,512,19);
 exportReview(sorted?'03_Bookcase':'04_Books')
}
closeShelf(true);closeShelf(false)
