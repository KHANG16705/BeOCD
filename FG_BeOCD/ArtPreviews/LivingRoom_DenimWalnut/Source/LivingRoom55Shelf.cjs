// Living Room 55. Standalone art renderer using the fixed shell from the original 1x study.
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
function pad(u,v,z,w,d,h,r,A,kind,twist=0,lean=0,yaw=0){
 const a=w/2,b=d/2,c=h/2,[cx,cy]=P(u+a,v+b,z+c),sq=Math.sqrt,abs=Math.abs,max=Math.max,min=Math.min;
 const bounds=R((a+b+c)*1.4),stride=bounds*2+1,grid=new Uint8Array(stride**2),samples=[];
 // rounded block with a gentle crown and a sloping backrest
 const flatP=kind==='flatPillow',throwP=kind=='cushion',sn=Math.sin(yaw),cs=Math.cos(yaw),ex=cs*a+Math.abs(sn)*b,ey=cs*b+Math.abs(sn)*a;
 function field(x,y,k){
 let X=x*cs+y*sn-lean*k,Y=y*cs-x*sn-twist*k,K=k;
 if(throwP){
 K=k*(1.0+.135*Math.cos(Y*3.25/b));Y*=1+.10*Math.cos(k*3/c);
 X+=1.7*Math.sin(k*2/c)*Math.cos(Y*2/b)
 }
 if(flatP){
   X*=1+.12*Math.cos(y*3/b);Y*=1+.13*Math.cos(x*3/a);
   K+=.9*Math.cos(2*X/a)*Math.sin(2*Y/b);
 }
 let dx=abs(X)-a+r,dy=abs(Y)-b+r,dz=abs(K)-c+r;
 let delta=sq(max(0,dx)**2+max(0,dy)**2+max(0,dz)**2)+min(0,max(dx,dy,dz))-r;
 if(flatP){
   delta+=3.1*((x/a)**2+(y/b)**2)-3.4;
   delta+=Math.max(0,1-abs(abs(x)-abs(y)-1)/2.4)*Math.max(0,(abs(x)+abs(y)-17)/9);
 }
 if(kind=='seat')delta+=1.1*((x/a)**2+(y/b)**2)-1.5;
 if(kind=='back')delta+=.95*((k/c)**2+(y/b)**2)-1.2;
 if(throwP){delta+=3.7*((k/c)**2+(Y/b)**2)-3.9;delta+=Math.min(3,Math.abs(X)*.4)*Math.max(0,1-Math.abs(Math.abs(Y)-Math.abs(k)*.83)/2.7)*Math.max(0,Math.abs(k)/c-.35)*1.8}
 return delta
 }
 for(let X=-bounds;X<=bounds;X++)for(let Y=-bounds;Y<=bounds;Y++){
 let k=min(c+4,ex+abs(lean)*c+5-X*.5-Y,ey+abs(twist)*c+5+X*.5-Y);
 let bot=max(-c-4,-ex-abs(lean)*c-5-X*.5-Y,-ey-abs(twist)*c-5+X*.5-Y);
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
 if(flatP){
   if(abs(k)<.52)light=1;
   else if(abs(k-1)<.58)light=5;
   else if(nz>.91)light=4;
   if(k>1.8&&abs(x)+abs(y)>19){
    const fold=abs(x)-abs(y)-(x*y>0?1:-2);
    if(abs(fold)<.7)light=3;
    else if(abs(fold+1.35)<.75)light=6
   }
 }
 if(kind=='seat'&&abs(k-c+3)<.45)light=6;
 if(kind=='arm'&&ny>.85&&abs(k-c+6)<.65)light=5;
 if(throwP){
 let dx=x*cs+y*sn-lean*k,dy=y*cs-x*sn-twist*k;
 if(k<-c*.55)light=Math.max(1,light-1);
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
const assert=require('node:assert/strict'),dir=__dirname+'/../05_LivingRoom55/';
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
 let file=id+(pose==='default'?'':'_'+pose);if(!process.argv.includes('--fronts'))save('Sprites/'+file,pic);
 (catalog[id]??={})[pose]={file:file+'.png',pivot:[121-l,147-t],size:[pic.width,pic.height],pic};im=prev;O=origin
}
function place(id,u,v,z,pose='default',sh=0){
 if(process.argv.includes('--fronts'))return;
 const {pic,pivot}=catalog[id][pose], [x,y]=P(u,v,z).map(R);
 assert(!layout[id],id);layout[id]={pose,base:[u,v,z],pixel:[x,y]};
 if(sh)oval(x+1,y+1,sh,Math.max(2,R(sh*.3)),deep,.32);
 paste(pic,x-pivot[0],y-pivot[1])
}
const atlas55=PNG.sync.read(fs.readFileSync(__dirname+'/Atlas55.png'));
// Convert small props from our generated texture atlas to 1x opaque pixel clusters.
function accessory(id,tile,w,h,base,edge='3c2327'){
 const r=Math.floor(tile/3),c=tile%3,d=atlas55.data;
 let source=(x,y)=>4*(y*atlas55.width+x);
 let key=p=>d[p]>130&&d[p+2]>126&&d[p+1]<82&&d[p+2]>d[p+1]*1.8;
 let x1=1300,y1=1300,x2=-1,y2=-1;
 for(let x=418*c;x<418*(c+1);x++)for(let y=418*r;y<418*(r+1);y++){
 let p=source(x,y);
 if(!key(p)&&d[p+1]>25){x1=Math.min(x,x1);y1=Math.min(y,y1);x2=Math.max(x,x2);y2=Math.max(y,y2)}
 }
 sprite(id,()=>{
 let [X,Y]=P(0,0,0);X-=R(w/2);Y+=base-h;
 const sample=(x,y)=>source(R(x1+(x+.5)*(x2-x1)/w),R(y1+(y+.5)*(y2-y1)/h));
 const empty=(x,y)=>x<0||y<0||x>=w||y>=h||key(sample(x,y));
 for(let y=0;y<h;y++)for(let x=0;x<w;x++){
 if(empty(x,y))continue;
 let p=sample(x,y),rgb=[0,1,2].map(k=>Math.min(255,R(d[p+k]/10)*10).toString(16).padStart(2,'0')).join('');
 if(empty(x+1,y)||empty(x-1,y)||empty(x,y+1)||empty(x,y-1))rgb=edge;
 put(X+x,Y+y,rgb)
 }
 })
}
accessory('Landscape',0,27,31,4);
accessory('Basket',1,44,37,10);
accessory('DinoOrange',2,36,25,3);
accessory('Headphones',3,27,21,6,'262033');
accessory('Cookies',4,30,18,7,'774334');
accessory('Cable',5,23,15,5,'241d29');
accessory('PadBlue',6,21,15,4,'251c32');
accessory('PadRed',7,21,15,4);
accessory('Domino',8,24,21,7);
sprite('Lamp',()=>stamp(P(0,0,-5),[[412,619],[415,602],[431,598],[431,581],[407,576],[391,564],[394,553],[416,510],[429,504],[446,504],[458,509],[480,557],[479,567],[459,578],[443,581],[444,600],[458,608],[459,620],[445,627],[426,627]],50));
sprite('Pencils',()=>stamp(P(0,0,-2),[[980,163],[988,168],[990,157],[999,164],[1007,158],[1013,164],[1008,181],[1010,201],[1004,206],[991,208],[983,203],[982,177]],19));
sprite('Charger',()=>{
 G(-5,-6,0,10,11,8,cream);side(5,-4,3,6,2,deep);for(let u of [-3,2])G(u,5,3,2,5,2,steel);
});
sprite('Cards',()=>{
 G(-6,-8,0,12,16,5,red);front(-5,8,1,10,3,'f1dbac');top(-5,-7,10,14,5,iv,ink);top(-3,-5,6,10,5,'a23935','cf6146');
 let [x,y]=P(0,0,5);poly([[x,y-2],[x+2,y],[x,y+2],[x-2,y]],iv)
});
sprite('Die',()=>{
 G(-4,-4,0,8,8,8,cream);for(let [u,v] of [[0,0],[2,2],[-2,-2],[2,-2],[-2,2]])put(...P(u,v,8),ink);
 for(let v of [-2,2])put(...P(4,v,4-v),ink);rect(117,143,2,2,'a32e20')
});
const palette=[
 ['aab976','35462b','688447','28352b','d1d99a'],
 ['ffb65f','8b3925','d8562f','602632','ffd994'],
 ['eeac70','723830','a5523c','4c2830','fbc17a'],
 ['8eb4c2','344562','52749a','25273a','b3d8d8']];
function art(s,x,y){
 let rows=[1,313,628,941,1253],i=4*(Math.floor(rows[s]+y*(rows[s+1]-rows[s]))*atlas.width+Math.floor(x*atlas.width));
 return atlas.data.toString('hex',i,i+3)
}
let bk=i=>'BK_'+String(i+1).padStart(2,'0');
// 8px binding, same width standing and flat. Each row uses only its four movable volumes.
// Keep the two warm sets apart in value, including the side face and the flat cover.
// The original palette is also used by the game cases, which keep their own colours.
const bindings=[palette[0],
 ['ffe99a','c88220','f5c63c','774020','fff4b3'],
 ['c17b5d','552c2b','824331','381f29','ffcf95'],
 palette[3]];
const spines=[['4c6942','587944','638545','708b49'],
 ['efb528','f6c232','facf46','ffda60'],
 ['71362d','7f3d31','8b4936','98543c'],
 ['395e85','477294','5e8ba7','8eacae']];
const bookSize={depth:18,height:28,thickness:8};
const {height:bh,thickness:bt,depth:bd}=bookSize;
for(let i=0;i<16;i++){
 const s=i>>2,j=i%4,A=bindings[s].slice(),h=bh;
 // Rotate the same contrasting binding bands with the book in both poses.
 const bands=s===1?[0]:s===2?[-2,2]:[],bandInk=s===1?'87441e':iv;
 A[2]=spines[s][j];
 sprite(bk(i),()=>{
 let x=bd/2;
 G(-x,-bt/2,0,bd,bt,h,A);
 top(1-x,1-bt/2,bd-2,bt-2,h,'efc48e',A[1]);
 L([2-x,2,h],[x-2,2,h],'fff0c1');
 side(x,-3,1,6,h-2,A[2]);L([x,3,2],[x,3,h-2],A[0],.72);
 L([x,-3,1],[x,-3,h-1],A[1],.55);
 L([x,-2,h-2],[x,2,h-2],A[4],.85);
 for(let t of [4,h-6]){L([x,-1,t],[x,1,t],gold);put(...P(x,0,t+1),iv)}
 L([x,-2,h-10],[x,2,h-10],A[4],.36);
 for(const offset of bands)side(x,-2,h/2-1+offset,4,1,bandInk);
 },'upright');
 sprite(bk(i),()=>{
 G(-bd/2,-h/2,0,bd,h,bt,A);
 front(1-bd/2,h/2,1,bd-2,bt-2,'f4d8ad',A[1]);
 side(bd/2,1-h/2,1,h-2,bt-2,A[2],A[1]);
 for(let v of [-h/2+4,h/2-5])side(bd/2,v,2,2,3,gold);
 for(const offset of bands)side(bd/2,offset-1,2,1,bt-4,bandInk);
 top(-7,-h/2+2,14,h-4,bt,A[2],gold);
 top(-4,-5,8,10,bt,A[1],A[4]);top(-1,-2,2,4,bt,'eac079')
 },'flat')
}
sprite('Console',()=>{
 G(-11,-18,0,22,36,10,cream);side(11,-16,3,32,3,'2a2736');side(11,-15,3,3,2,'59cbd8');
 for(let j=0;j<6;j++)L([-7,3+2*j,10],[4,3+2*j,10],'a18d84');top(-5,-12,4,4,10,'ddd4c7','bbaba0')
});
for(let i=0;i<3;i++){
 sprite(['Game','Movie','Music'][i],()=>{
 let A=palette[(i+1)%4];G(-8,-7,0,16,14,3,A);top(-7,-6,14,12,3,A[1],iv);
 for(let j=0;j<12;j++)for(let k=0;k<9;k++)put(...P(j-6,4-k,3),art(i+1,.36+j/38,k/10))
 if(i==2)dot(0,0,3,5,3,'b0b3c6','51304b')
 })
}
sprite('Speaker',()=>{G(-6,-16,0,12,32,13,chestnut);side(6,-15,1,30,11,'303340',ink);
 for(let v of [-9,9]){dot(6,v,6,4,4,'595262','958476');dot(6,v,6,2,2,'282836','191623')}
 for(let v of [-4,0,4])top(-1,v,2,2,13,gold,ink)});
sprite('Remote',()=>{G(-3,-12,0,6,24,3,graphite);top(-2,-10,3,3,3,'ee5545');for(let j=0;j<4;j++)top(-2,-3+3*j,4,1,3,'acafb9')});
sprite('Tray',()=>{G(-16,-25,0,32,50,3,chestnut);top(-14,-23,28,46,3,'914c30','e39b52')});
sprite('Teapot',()=>stamp(P(0,0,-4),[[792,494],[790,485],[799,485],[804,494],[811,483],[818,480],[820,474],[827,476],[828,480],[840,487],[851,487],[861,496],[859,507],[846,519],[840,528],[826,533],[811,530],[800,519]],37,'443225'));
for(let i=0;i<2;i++)sprite('Cup'+i,()=>stamp(P(0,0,-1),[[764,535],[764,521],[777,518],[787,522],[787,535],[782,543],[771,544]],13));
// Pinched seams and three independent lean angles. The back corners touch the sofa bolster.
for(let [i,A] of [rust,ochre,rust].entries()){
 sprite('Pillow'+i,()=>pad(-8,-19,0,16,38,39,5,A,'cushion',[-.10,.12,.23][i],[.18,.22,.24][i],[.01,.07,.38][i]));
 if(i<2)sprite('Pillow'+i,()=>pad(-19,-19,0,38,38,16,5,A,'flatPillow'),'flat');
}
sprite('Throw',()=>{
 O=[120-21,146-256+29];
 // Ribbed blanket over back rail. Horizontal ribs follow the arc over the cushions.
const hem=[[252,73],[253,74],[254,76],[255,78],[256,79],[259,80],[263,81],[282,81],[288,80],[293,77],[296,72],[297,65],[297,28]];
function drape(j){
 let wave=1.3*Math.cos(j*.57)+.6*Math.sin(j*.25),sag=1.5*Math.sin(j*.13);
 return hem.map(([x,z],i)=>[x+(i>8?wave:0),206+j+(i<4?(4-i)*.4:0),z+(i>9?sag:wave)])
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
 let c=Math.abs(j)==w?A[0]:k>48?'bf6d34':k==30||k==31?'ffcc69':j<0?A[j<-w*0.64?3:2]:j>2?A[1]:A[2];
 put(x+(lay?k-32:j),y+(lay?16-R(k/2)+j:-k),c)
 }}
 let X=x+(lay?34:0),Y=y-(lay?17:66);
 for(let r of [2,1])for(let j=0;j<=22;j++){
 let a=Math.PI*j/20;oval(X+(lay?Math.sin(a)*6:(1-Math.cos(a))*6),Y-(lay?(1-Math.cos(a))*6:Math.sin(a)*6),r,r,r==2?ink:'eb9745')
 }}
 sprite('Umbrella'+i,()=>umbrella(false),'up');sprite('Umbrella'+i,()=>umbrella(true),'down')
}
assert.equal(Object.keys(catalog).length,55)
function floorItem(id,u,v,pose='default',s=12){place(id,u,v,0,pose,s)}
function set(id,u,v,z,s=8){place(id,u,v,z,'default',s)}
sprite('Remote',()=>{G(-12,-3,0,24,6,3,graphite);top(-10,-2,3,3,3,'ee5545');for(let j=0;j<4;j++)top(-3+3*j,-2,1,4,3,'acafb9')},'sideways');
const drawers=[
 [['PadBlue',14,26],['PadRed',18,10],['Remote',18,40]],
 [['Headphones',14,35],['Cable',12,15],['Charger',27,15]],
 [['Movie',10,39],['Music',11,24],['Game',12,9]],
 [['Domino',12,36],['Cards',15,19],['Die',23,7]]
];
function storeAccessories(open){
 drawers.forEach((slots,i)=>{
 let v=i<2?268:128,z=i%2===0?31:12,x=i===open?49:11;
 if(i===open){
 side(49,v,z,50,18,'3e2221',ink);G(x,v+1,z,39,48,2,maple);
 top(x+1,v+2,36,46,z+2,'7e4430','482527');top(x+2,v+3,34,44,z+2,'a76338');
 G(x,v+1,z+1,39,2,12,chestnut);
 }
 for(let [id,u,w] of slots){
 let base=[x+u,v+w,z+3];
 if(open===i){
 if(id==='Remote'){place(id,...base,'sideways',4)}
 else set(id,...base,3)
 }
 else {assert(!layout[id]);layout[id]={base,pixel:P(...base),pose:id==='Remote'?'sideways':'default',stored:true}}
 layout[id].drawer=i+1
 }
 if(i===open){
 G(x,v+47,z,39,2,10,chestnut);L([x+1,v+48,z+10],[x+37,v+48,z+10],'ffbc72');G(x+36,v,z,3,50,18,maple);
 side(x+39,v+3,z+3,44,12,'b76536','9c452c');L([x+39,v+4,z+3],[x+39,v+46,z+3],'ee9c50');G(x+39,v+19,z+8,3,12,3,brass)
 }
 })
}
function render(arranged,open=-1){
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
 // Eight-pointed woven florals.
 for(let a of [104,230])for(let b of [134,224,318]){
 let x=u-a,y=v-b,r=Math.hypot(x,y),q=Math.cos(8*Math.atan2(y,x));
 if(r<15+5*q)c=r<3?'fff1cf':r<7?'ae5737':q<-.8?'ffe0ad':'ce6c42';
 if(r>21&&r<24&&Math.abs(x*y)<90)c='cd8158'
 }
 if(d>21&&(u+v)%8==0)c='eac99b';
 if(d>21&&((u-v+504)%24==0)&&rand(3)==1)c='f8daab';
 if(d>23&&d<33){
 let a=Math.abs(((m<n?v-92:u-68)+4)%14-7),b=Math.abs(d-28);
 if((a<=3&&b<=1)||(b<=3&&a<=1)||a+b==5)c='d98c61'
 }
 put(...P(u,v,1),c)
}
for(let i=70;i<272;i+=4)for(let v of [92,360]){
 let e=v==92?-1:1,l=4+rand(4);L([i,v,1],[i,v+l*e,1],'8e5035');L([i,v,2],[i,v+l*e,2],'ffe5b1')
}
// Bookcase. Clear height allows four flat books and a readable front lip.
const pitch=41, roof=10+4*pitch, crown=roof+6;
shade(3,12,38,108);G(4,12,3,34,104,8,chestnut);
G(4,12,10,4,104,roof-7,chestnut);
side(9,15,8,98,roof-6,'53292a');
G(4,12,6,34,5,roof-4,chestnut);
 for(let i=0;i<4;i++){
 let z=10+i*pitch;board(5,14,z,33,99,4,chestnut);z+=4;
 L([38,18,z],[38,108,z],'f2ac69');shadow(9,18,13,92,z,.35);
 const s=[3,2,0,1][i];
 const first=100;
 if(tidy){
 if(i===3)set('Pencils',26,45,z,6);
 if(i===2)set('Landscape',26,44,z,6);
 if(i===0)set('Basket',23,36,z,12);
 if(i===1){
 for(let j=0;j<4;j++)place(bk(11-j),28,40,z+bt*j,'flat');
 set('DinoOrange',26,82,z)
 }}
 if(tidy&&i!==1){
 for(let j=3;j>=0;j--)place(bk(s*4+j),28,first-j*bt,z,'upright')
 }else if(!tidy){
 const ids=[[0,10],[7,12],[13,2],[11,5]][i];
 place(bk(ids[1]),26,29+i*5,z,'upright');
 if(i==1||i==3)place(bk(ids[0]),24,85,z,'flat');
 else place(bk(ids[0]),26,92,z,'upright')
 }
 }
 G(4,111,5,34,5,roof-3,chestnut);
for(let i=0;i<13;i++){let u=8+rand(26),z=10+rand(127);L([u,116,z],[u,116,z+rand(26)],'bf7043',.55)}
board(3,10,roof,37,108,6,maple);
 if(tidy){
 set('DinoGreen',21,28,crown);set('Pothos',19,95,crown)
 }else {place(bk(8),19,35,crown,'flat');place(bk(3),19,35,crown+bt,'flat')}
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
 }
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
 set('Photo',39,280,55);set('Plant',19,308,55);set('Speaker',38,212,55);
 storeAccessories(open)
 }else{
 set('DinoGreen',21,305,55);set('Cup0',35,226,55);set('Teapot',34,191,55);set('Flowers',20,138,55);
 set('Music',38,282,55);
 set('Pencils',38,252,55);
 floorItem('Art1',75,16);floorItem('Art0',146,14);
 floorItem('Clock',192,18);floorItem('Rattan',303,24,'default',16);
 floorItem('Pillow1',105,77,'flat',23);
 floorItem('Umbrella0',247,37,'down');floorItem('Umbrella1',283,61,'down');
 floorItem('DinoOrange',149,55);
 floorItem('Movie',25,399);
 set('Pothos',9,399,80,12);
 floorItem('Pillow0',61,384,'flat',24);floorItem('Basket',140,415,'default',17);
 floorItem('Console',85,423);floorItem('PadRed',174,427);
 floorItem('Tray',78,300);floorItem('Headphones',29,428);
 floorItem('Plant',18,360);
 floorItem(bk(1),68,338,'flat');floorItem(bk(9),305,116,'flat');
 floorItem('Cable',113,371);
 floorItem('Landscape',149,368);
 floorItem('Charger',198,438);
 }
 // Coffee table
shade(104,156,62,138);shadow(103,155,60,138,1,.15);
for(let u of [105,153])for(let v of [162,282])G(u,v,2,7,7,38,chestnut);
board(106,160,11,52,130,5,chestnut);
 for(let v of [162,282])G(153,v,8,7,7,31,chestnut);
G(102,159,35,60,132,5,chestnut);
board(100,154,39,64,142,6,maple);
for(let i=1;i<=2;i++){
 L([100+20*i,155,45],[100+20*i,295,45],'a05431',.68);
 L([101+20*i,155,45],[101+20*i,295,45],'ffc67a',.75)
}
 if(tidy){
 set('Flowers',125,213,45);set('Cookies',136,178,45,10);
 set('Tray',127,256,45,15);set('Teapot',127,244,48);set('Cup0',130,260,48,4);set('Cup1',130,273,48,4);
 }else{
 place(bk(4),121,272,45,'flat');set('Photo',115,177,45);set('Cookies',145,274,45);set('Speaker',114,225,45);set('PadBlue',145,235,45);set('Cup1',147,199,45,4);
 }
 if(process.argv.includes('--fronts'))im=make(1280,720);
 shade(206,114,88,224);shadow(201,114,96,225,2,.21);
for(let u of [208,278])for(let v of [119,326])G(u,v,0,9,9,16,chestnut);
G(207,117,10,80,218,6,chestnut);
pad(201,112,14,90,228,20,6,blue,'base');
pad(199,112,23,94,19,35,9,blue,'arm');
for(let i=0;i<3;i++)pad(201,131+i*63,30,68,63,16,6,blue,'seat');
for(let j=0;j<3;j++){
 let v=138+j*63;
 L([203,v,45],[204,v+46,45],'8eabb8',.65);
 for(let x of [205,209,218])L([x,v+53,46],[x+4,v+51,46],'405578',.7)
}
 if(process.argv.includes('--fronts')){
  fs.writeFileSync(frontDir+'Sofa.png',PNG.sync.write(im));
  im=make(1280,720)
 }
for(let i=0;i<3;i++)pad(257,129+63*i,35,22,63,42,8,blue,'back',0,.18);
 if(tidy){
 set('Pillow0',244,152,44,17);set('Pillow1',224,169,43,17);set('Pillow2',245,297,44,18)
 }else{set('Pillow2',244,156,44,17);place(bk(14),223,272,46,'flat');set('Remote',219,215,46,0)}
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
 if(process.argv.includes('--fronts')){
  fs.writeFileSync(frontDir+'SofaFront.png',PNG.sync.write(im));return;
 }
 if(tidy)place('Throw',250,236,29,'drape');
 // End table, lamp
function endTable(){O[0]-=24;O[1]+=12;
shade(212,358,56,54);
for(let u of [214,256])for(let v of [360,402])G(u,v,0,7,7,55,chestnut);
 G(215,361,9,47,47,5,chestnut);G(256,402,0,7,7,37,chestnut);G(212,358,36,53,53,16,chestnut);
 side(265,360,37,49,14,'bc6736',ink);dot(267,385,44,3,3,'eca538');put(...P(267,386,45),iv);
board(210,356,51,57,57,6,maple);
 O[0]+=24;O[1]-=12;}
 endTable();
 if(tidy){
 let [x,y]=P(236,409,57);
 for(let k=0;k<28;k++){let a=k*Math.PI/14;oval(x+R(23*Math.cos(a)),y+R(10*Math.sin(a)),3,2,'f5d89e')}
 oval(x,y,23,10,'ffe8bc');oval(x,y,21,9,'cf9863');oval(x,y,20,8,'ffe3ab');
 for(let k=0;k<24;k++){let a=k*Math.PI/12;oval(x+R(17*Math.cos(a)),y+R(7*Math.sin(a)),1,1,'b57342')}
 set('Lamp',236,409,57,13)
 }
 else {place(bk(6),245,397,57,'flat');set('Die',230,416,57,3);set('Cards',223,391,57)}
 if(tidy){
 set('Rattan',177,23,0,15);
 for(let i=0;i<2;i++)place('Umbrella'+i,174+7*i,25-5*i,3,'up');
 let [x,y]=P(177,23,0);
 let src=catalog.Rattan.default;
 for(let j=-34;j<=4;j++)for(let k=-16;k<=16;k++)if(j>=-34+Math.sqrt(256-k*k)*.23){
 let p=4*((j+src.pivot[1])*src.pic.width+k+src.pivot[0]);if(src.pic.data[p+3])put(x+k,y+j,src.pic.data.toString('hex',p,p+3))}
 }else{
 floorItem('Lamp',295,369,'default',14);floorItem('Domino',305,300);
 floorItem('Throw',301,225,'fold',19);
 floorItem(bk(15),306,149,'flat');
 floorItem('Game',311,273,'default',7)
 }
 const key=tidy?'02_Arranged':'01_Unpacked';
 console.log(key,Object.keys(layout).length,Object.keys(catalog).filter(k=>!layout[k]));
 assert.equal(Object.keys(layout).length,55);
 if(open<0){states[key]=layout;exportReview(key)}
}
// Run LivingRoom55Shelf.cjs --fronts to rebuild the occluding furniture planes.
// Geometry is in the room's original 2:1 basis. The open tray has a solid base,
// two full length side rails, a rear return and a separate near wall and fascia.
function exportFronts(){
 const out=__dirname+'/../../../Assets/_Game/Rooms/LivingRoom/Sprites/';
 function write(name){
  fs.writeFileSync(out+name+'.png',PNG.sync.write(im));
  im=make(1280,720);
 }
 im=make(1280,720);
 for(let i=0;i<4;i++){
  let v=i<2?268:128,z=i%2===0?31:12,x=49;
  side(x,v,z,50,18,'351d21',ink);
  G(x-1,v,z,40,50,3,chestnut);
  top(x,v+2,37,46,z+3,'925132','522927');
  for(let k=0;k<4;k++)L([x+4,v+7+k*10,z+3],[x+35,v+7+k*10,z+3],'b76c39');
  G(x-1,v,z,3,50,16,chestnut);
  G(x-1,v,z,39,3,9,maple);
  L([x,v+2,z+9],[x+36,v+2,z+9],'ffcc80');
  L([x+2,v+3,z+4],[x+35,v+3,z+4],'693127');
  write('Drawer'+i);
  G(x-1,v+47,z,39,3,9,chestnut);
  front(x,v+50,z+1,36,7,'914b2f','643025');
  L([x,v+50,z+7],[x+36,v+50,z+7],'c37d43');
  L([x,v+49,z+9],[x+36,v+49,z+9],'ffcb83');
  G(x+36,v,z,3,50,18,maple);
  side(x+39,v+3,z+3,44,12,'b76536','9c452c');
  L([x+39,v+4,z+3],[x+39,v+46,z+3],'ee9c50');
  G(x+39,v+19,z+8,3,12,3,brass);
  write('Lip'+i);
 }
 // Restrict the front to the actual bookcase and cubby. No painted wall outside the posts.
 const room=PNG.sync.read(fs.readFileSync(out+'Room.png'));
 for(let y=102;y<440;y++)for(let x=440;x<=735;x++){
  let v=742-x,z=268+(38+v)*.5-y;
  let mask=x>=598 && x<=730 && z>=10 && z<=180 &&
   (v>=111 || v<=17 || z>=174 || (z-14)%41>=37);
  if(x>=446 && x<=594 && y>=308 && y<=432){
   v=750-x;z=268+(46+v)*.5-y;
   mask=v>=266||v<=180||z>39||z<15;
  }
  if(mask){let k=4*(y*1280+x);im.data.writeUInt32BE(room.data.readUInt32BE(k),k)}
 }
 write('Trim');
}
const frontDir=__dirname+'/../../../Assets/_Game/Rooms/LivingRoom/Sprites/';
if(process.argv.includes('--fronts')){
 exportFronts();render(false);process.exit(0);
}
render(false);render(true);
fs.writeFileSync(dir+'Inventory.json',JSON.stringify({bookSize,catalog,states},(k,v)=>k==='pic'?undefined:v,2));
// Direct crops for examining the bindings and cushion seams. No other camera or art pass.
const arranged=im;
im=make(1376,704);rect(0,0,1376,704,'292731');
for(let [x,y,w,h,X,Y,factor] of [[570,68,188,284,16,68,2],[561,333,316,220,412,22,3]]){
 const sample=make(w,h);PNG.bitblt(arranged,sample,x,y,w,h,0,0);
 paste(sample,X,Y,factor);
}
save('05_Details',im);
im=arranged;
// Four independent drawer views from the very same room, no change of projection.
let views=make(1280,720);
for(let i=0;i<4;i++){
 render(true,i);
 let cut=make(300,160);
 PNG.bitblt(im,cut,i<2?310:450,i<2?322:248,300,160,0,0);
 let scene=im;im=views;
 if(!i)rect(0,0,1280,720,'292731');
 paste(cut,28+624*(i>>1),26+348*(i%2),2);im=scene;
}
im=views;exportReview('03_Drawers')


// Inventory proof. Every asset at the same integer pixel magnification.
const collection=[
 'DinoGreen','Pothos','Landscape','Pencils','DinoOrange','Basket','Lamp','Plant','Photo','Art1','Art0',
 ...Array.from({length:16},(_,i)=>bk(i)),
 'Tray','Teapot','Cup0','Cup1','Cookies','Flowers',
 'Pillow0','Pillow1','Pillow2','Throw','Clock','Rattan','Umbrella0','Umbrella1','Console','Speaker','Remote',
 'PadBlue','PadRed','Headphones','Cable','Charger','Game','Movie','Music','Cards','Domino','Die'
];
assert.deepEqual(collection.slice().sort(),Object.keys(catalog).sort());
im=make(1920,1080);rect(0,0,1920,1080,'292731');
collection.forEach((id,i)=>{
 let x=3+i%11*174,y=Math.floor(i/11)*216;
 let pose=catalog[id].upright||catalog[id].up||catalog[id].fold||catalog[id].default;
 let {pic}=pose;rect(x+1,y+1,172,214,'34323e');rect(x+2,y+2,170,212,'302e39');
 paste(pic,x+87-pic.width,y+108-pic.height,2);
});
save('04_Items55_1920x1080',im)
