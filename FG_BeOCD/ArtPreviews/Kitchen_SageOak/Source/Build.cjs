// Kitchen pixel tiles. Run with Node and pngjs 7, from Kitchen_SageOak.
const fs=require('fs'),{PNG}=require('pngjs'),out='02_Assets/',review='03_Review/',root='01_Furniture/';
for(let p of [root+'Tiles',out+'Room',out+'Close',review,'Source'])fs.mkdirSync(p,{recursive:true});
const save=(n,img)=>fs.writeFileSync(n+'.png',PNG.sync.write(img)),read=n=>PNG.sync.read(fs.readFileSync(n+'.png'));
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
let tilelist=[],tiles={},scene,frame;
function tile(name,fn){rnd=71;let old=im;im=make(1280,720);fn();let x=1280,y=720,r=0,b=0;
for(let i=3;i<im.data.length;i+=4)if(im.data[i]){let u=(i>>2)%1280,v=Math.floor((i>>2)/1280);x=Math.min(x,u);r=Math.max(r,u);y=Math.min(y,v);b=Math.max(b,v)}
if(x>r)throw Error(name);let sub=make(r-x+5,b-y+5);PNG.bitblt(im,sub,x,y,r-x+1,b-y+1,2,2);
let info={name,x:x-2,y:y-2,img:sub};tiles[name]=info;save(root+'Tiles/'+name,sub);im=old}
function render(name){let t=tiles[name];paste(t.img,t.x,t.y);frame.push(name)}
function base(){
tile('Shell',()=>{
box(0,0,-12,384,320,12,wal);
for(let u=0;u<384;u+=32)for(let v=0;v<320;v+=32){
let light=((u+v)/32)%2;top(u,v,32,32,0,light?'eee1bf':'a2b092','918370');
L([u+1,v+1,0],[u+31,v+1,0],light?'fff5d3':'c8cda7');L([u+1,v+1,0],[u+1,v+31,0],'fffde0',.54);
for(let i=0;i<6;i++){let x=u+2+rand(25),y=v+3+rand(25);L([x,y,0],[x+rand(4),y,0],light?'b3987e':'e5f1b0',.32)}}
box(-6,-6,0,6,326,234,['ffd695','ecdcbc','b18e6e','663c37','fff1ca']);
side(0,0,0,320,234,'d9c7aa','7c5740');front(0,0,0,384,234,'f1e7d0','7c5740');
box(0,-6,229,384,6,5,oak);box(-6,0,229,6,320,5,oak);box(-6,316,0,6,4,230,wood);box(380,0,0,4,4,230,wood);
for(let i=0;i<8;i++)for(let j=0;j<16;j++){let x=68+j*20-(i%2)*10;let w=Math.min(20,380-x);front(x,0,87+10*i,w,10,['99ae91','96aa89','a5b89c'][rand(3)],'778775');L([x+1,0,96+10*i],[x+w-1,0,96+10*i],'e6e4ba',.78)}
box(0,0,0,3,316,9,wood);box(0,0,0,381,3,9,wood);
for(let j=1;j<=5;j++){shadow(0,0,4*j,315,0,.07);shadow(0,0,380,4*j,0,.08)}
});
tile('WindowDoor',()=>{
side(0,95,94,138,119,'836048');side(1,98,99,132,112,'f6d7a6');
side(2,102,104,124,102,'87c6d7','694435');side(2,103,106,122,65,'a6d9de');
for(let i=0;i<32;i++){let v=110+rand(105),z=157+rand(32);if(i<9)side(2,v,z,rand(9)+4,2,'fff3d9')}
for(let k=0;k<3;k++)for(let j=0;j<62;j++){let v=113+rand(102),z=143-14*k+rand(13);let [x,y]=P(2,v,z);
oval(x,y,7,9,['79aba3','6b9373','57815b'][k]);oval(x-2,y-4,4,4,['9ec4a2','a8bd76','769e53'][k]);oval(x-3,y-6,2,1,'cee187')}
for(let j of [111,132,178,187])side(3,j,107,3,97,'fff7e5',null,.25);
for(let v of [100,160,222])box(1,v,102,5,5,106,cream);
box(0,97,103,10,134,5,cream);box(0,97,205,7,134,6,oak);
for(let j=0;j<4;j++)box(3,98,195-j*4,4,132,4,cream);box(4,219,151,1,1,29,wal);
side(0,233,0,84,214,'8c6244');box(0,235,0,6,80,209,wal);
panel(6,238,2,74,204,wood,true);panel(6,245,87,60,109,oak,true);panel(6,245,10,60,71,wood,true);
for(let i=0;i<36;i++){let v=251+rand(48),z=20+rand(150);if(z>59&&z<102)continue;L([6,v,z],[6,v,z+rand(19)+1],'8b4427',.44)}
box(0,233,207,9,84,7,oak);box(0,235,0,8,4,207,oak);box(0,311,0,8,4,207,wood);
box(7,295,88,3,6,19,wal);box(9,282,97,5,16,4,brass);
side(1,87,110,9,13,'fff0ca',ink);side(1,90,113,3,7,'cca676');
});
tile('Fridge',()=>{
shadow(2,0,76,78);shadow(4,0,71,73);
box(5,3,1,65,60,8,black);
box(4,0,7,68,62,175,red);
for(let [z,h] of [[6,116],[124,58]]){
box(4,60,z,68,8,h,red);front(6,68,z+3,64,h-6,'d8523b');
L([6,68,z+4],[6,68,z+h-3],'ffaf75');L([8,68,z+h-2],[68,68,z+h-2],'ff9267');L([7,68,z+2],[69,68,z+2],'a43331');
box(58,69,z+(z==6?77:8),5,4,30,steel);
}
top(6,2,64,63,182,'e76b4d');L([7,65,182],[70,65,182],'ffa27e');
front(14,68,81,24,27,'ffe6a7',ink);front(16,68,84,20,14,'a2cfce');front(18,68,84,14,6,'86a45b');
for(let [u,z,c] of [[24,108,'fbc64e'],[45,134,'8bcdd5'],[21,155,'edba54'],[44,66,'80b69f']]){let [x,y]=P(u,69,z);oval(x,y,4,4,ink);oval(x,y-1,3,3,c);put(x-1,y-3,'fffbd9')}
front(15,68,130,11,7,'fff2c7',ink);front(37,68,148,18,6,'962f32',ink);L([39,69,152],[52,69,152],'ffdaa4')
});

tile('Breakfast',()=>{
shadow(0,96,70,136);box(0,102,1,55,124,90,wal);
box(55,101,6,3,126,84,sage);
for(let v of [102,144,186]){panel(59,v,8,40,78,sage,true);box(60,v+15,71,3,12,3,brass)}
box(0,100,89,60,128,5,cream);for(let k=0;k<58;k++){let x=5+rand(48),y=rand(116)+103;L([x,y,94],[x,y+rand(5),94],'dcb894',.55)}shadow(0,100,5,127,94,.14);
});
tile('Kitchen',()=>{
shadow(75,0,307,76);shadow(75,0,307,69);box(77,1,0,303,59,89,wal);
for(let u of [76,156,216,276,336,378])box(u,1,6,3,62,83,wood);
box(78,3,7,76,58,4,wood);front(79,61,11,76,77,'683828',ink);
for(let u of [102,132]){box(u,59,36,6,4,50,steel)}box(102,58,34,36,5,6,steel);
box(157,1,5,58,62,84,steel);front(159,63,11,54,57,'e0dcd2','78656c');front(158,63,70,56,16,'f3e5d4','93776a');front(180,64,75,19,7,'51424a',ink);
for(let x of [184,187,190,193])put(...P(x,64,78),'b7ffab');
for(let x of [164,170,204,209]){let [a,b]=P(x,64,78);oval(a,b,2,2,'776568');put(a,b,'fff3d6')}
box(167,64,61,36,3,4,steel);
for(let k=0;k<2;k++){let z=7+27*k;panel(217,63,z,58,26,wood);handle(237,63,z+14,18)}
front(218,62,61,56,27,'4f2a25',ink);
box(277,1,7,58,62,82,black);front(279,63,10,54,55,'322e38','9c8a83');front(285,63,17,42,37,'403d4a','161a29');
for(let x of [286,289,292,303])front(x,63,19,2,32,'988894',null,.22);
box(279,63,57,54,4,5,steel);front(278,63,67,56,20,'827981','382a34');
for(let u of [288,324]){let [x,y]=P(u,65,78);oval(x,y,6,6,'312534');oval(x,y,4,4,'b3a6a3');oval(x-1,y-1,3,3,'ece6d8');line([x,y],[x,y-3],ink)}
front(299,64,73,14,10,'312637',deep);for(let u=302;u<312;u+=3)L([u,65,77],[u,65,79],'ffc16e');
side(380,1,6,59,83,'8f462a',ink);side(380,4,10,52,74,'9d5030','743620');
panel(337,63,7,40,80,wood);handle(344,63,59);
box(76,0,88,308,64,6,cream);L([77,63,94],[383,63,94],'fffdf2');
for(let j=0;j<120;j++){let u=80+rand(290),v=rand(58);L([u,v,94],[u+rand(4),v,94],'c6977d',.4)}
shadow(76,0,306,12,94,.1);shadow(76,0,306,4,94,.12);
top(90,9,51,41,94,'b9b4ad','6a555a');top(93,12,45,35,94,'928791','fff6dc');top(95,14,41,31,94,'655e6a','534c56');top(101,20,35,25,94,'a8a7a9','8a8489');
let [dx,dy]=P(117,30,94);oval(dx,dy,5,2,'6e6266');oval(dx,dy,3,1,'413641');
const points=[[118,6,94],[118,6,117],[118,8,121],[118,12,123],[118,18,123],[118,21,121],[118,23,118],[118,23,113]].map(p=>P(...p));
for(let [w,c] of [[4,deep],[3,'797387'],[2,'bfbec3'],[1,'fff8ee']])for(let i=1;i<points.length;i++){let [a,b]=points[i-1],[x,y]=points[i];for(let t=0;t<=1;t+=.04)oval(R(x*t+a*(1-t))-(w==1),R(y*t+b*(1-t))-(w==1),w,w,c)}
box(126,5,94,5,6,9,steel);
top(277,4,58,54,94,'423c46',deep);
for(let [u,v] of [[292,21],[320,40]]){let [x,y]=P(u,v,94);for(let r of [19,17,12,11])oval(x,y,r,r*.5,r===19||r===12?'a29591':'3a3744')}
for(let u of [282,288,294])L([u,52,94],[u+2,52,94],'ff9062');
});
for(let opened of [false,true]){
tile(opened?'SinkOpen':'SinkClosed',()=>{
if(!opened)for(let u of [77,116]){panel(u,64,7,38,80,wood);handle(u===77?107:121,64,48)}
else for(let u of [77,152]){shadow(u,64,5,38);box(u,64,7,3,37,80,wood);panel(u+3,64,7,37,80,oak,true);box(u+3,93,49,3,3,13,brass)}
});
if(opened)tile('TrayOpen',()=>{
let y=opened?112:64;
if(opened){box(218,64,63,56,48,4,wood);top(219,65,54,46,67,'82492e',ink);for(let u of [219,232,245,257,273])box(u,64,66,1,47,4,oak);box(219,65,67,54,2,3,oak)}
});tile(opened?'TrayLipOpen':'TrayClosed',()=>{let y=opened?112:64;box(217,y-2,61,58,2,25,wood);panel(217,y,61,58,25,oak);handle(237,y,74,18)
});
}
tile('Cubbies',()=>{
front(76,0,137,200,79,'725540',null,.15);front(76,0,145,200,72,'76513d',null,.32);
box(76,0,154,200,2,65,wal);front(78,2,155,196,63,'6e3728');
for(let x of [76,145,215,273])box(x,0,154,3,32,65,wood);
box(76,0,154,200,32,3,oak);
for(let z of [157,189]){shadow(79,2,194,14,z,.24);shadow(79,2,194,7,z,.24)}
});
tile('Divider',()=>{box(76,0,186,200,32,3,oak);L([77,32,186],[275,32,186],ink)});
tile('Canopy',()=>{box(76,0,218,200,32,3,oak);
box(76,0,219,200,34,3,oak);for(let i=0;i<22;i++){let x=80+rand(174),y=rand(31);L([x,y,222],[x+rand(15),y,222],'b05725',.34)}
side(276,0,154,32,64,wood[2],ink);side(276,3,158,25,55,wood[1],ink);
box(279,0,163,54,38,8,steel);box(293,0,171,26,19,46,steel);
for(let i=0;i<4;i++)front(296+i*3,19,174,2,40,'f2e9dd',null,.26);
for(let i=0;i<4;i++)front(311,19,203+i*2,6,1,'736875');L([281,38,169],[331,38,169],'fef1c9');
for(let j=0;j<5;j++)L([285+j*4,39,167],[286+j*4,39,167],deep);
for(let z of [152,193]){box(343,0,z-11,3,12,11,wal);box(371,0,z-11,3,12,11,wal);box(337,0,z,44,22,4,oak)}
});
tile('CupboardClosed',()=>{
for(let [x,w] of [[76,35],[111,35],[146,35],[181,35],[216,30],[246,30]]){
let arr=x<216?oak:sage;panel(x,34,155,w-1,62,arr);
if(x>=146&&x<216){front(x+5,34,163,24,48,'72989b','5a3c39');front(x+6,34,165,22,20,'94b7b0','d1d0ac');front(x+6,34,188,22,21,'9fbdb6','d1d0ac');
for(let k of [10,14])front(x+k,34,165,2,44,'eaf8d4',null,.45)}
let [a,b]=P(x+([76,146,216].includes(x)?w-6:5),36,163);oval(a,b,3,3,ink);oval(a,b-1,2,2,gold);put(a-1,b-2,iv)
}});
tile('CupboardOpen',()=>{
for(let x of [76,146,216,274]){
let arr=x<216?oak:sage;box(x,32,155,2,31,62,arr);panel(x+2,32,155,31,62,arr,true);
if(x===146||x===216){box(x+2,33,155,2,30,62,arr);panel(x+4,33,155,30,62,arr,true)}
box(x+4,55,161,2,3,5,brass)}
});
tile('Table',()=>{
shadow(158,178,128,76,0,.16);for(let u of [164,268])for(let v of [180,236]){shadow(u-3,v-3,16,16);box(u,v,0,8,8,73,wood);box(u-1,v-1,59,10,10,8,wal)}
box(164,180,61,112,64,13,wood);box(160,176,72,120,72,6,oak);
for(let v of [194,212,230]){L([161,v,78],[279,v,78],'a35935',.8);L([161,v+1,78],[279,v+1,78],'ffd189')}
for(let i=0;i<59;i++){let x=162+rand(102),y=178+rand(67);L([x,y,78],[x+rand(13),y,78],i%2?'a65a32':'ffebaa',.45)}
});
for(let [x,label] of [[116,'Left'],[284,'Right']])tile('Stool'+label,()=>{
shadow(x-2,192,45,46);for(let u of [x+3,x+32])for(let v of [195,224])box(u,v,0,5,5,44,wood);
box(x+5,225,17,30,3,4,wood);box(x+33,197,17,3,31,4,wal);
box(x,192,39,40,40,5,wood);box(x+1,193,44,38,38,4,sage);top(x+4,196,32,32,48,'a9bd83','819967');
for(let u of [x+10,x+30])for(let v of [202,222]){let [a,b]=P(u,v,48);oval(a,b,2,1,'75835c');put(a,b+1,iv)}
})
}
base();
function start(){im=make(1280,720);rect(0,0,1280,720,'292731');frame=[]}

const sheets=[0,1,2].map(i=>read('Source/Sheet'+i));
function slice(n,w,h){
let src=sheets[n>>4],row=(n%16)>>2,col=n%4,ex=[0,325,626,928,1254],ey=[0,340,620,930,1254];
let l=1254,r=0,t=1254,b=0;for(let y=ey[row];y<ey[row+1];y++)for(let x=ex[col];x<ex[col+1];x++){
if(src.data[(x+y*src.width)*4+3]<175)continue;l=Math.min(l,x);r=Math.max(r,x);t=Math.min(t,y);b=Math.max(b,y)}
let a=make(w+4,h+4);
for(let y=0;y<h;y++)for(let x=0;x<w;x++){
let cs=[0,0,0],N=0;for(let j=0;j<6;j++)for(let k=0;k<6;k++){
let xx=Math.floor(l+(x+(k+.5)/6)*(r-l+1)/w),yy=Math.floor(t+(y+(j+.5)/6)*(b-t+1)/h),p=4*(xx+yy*src.width);
if(src.data[p+3]<128)continue;
N++;for(let z=0;z<3;z++)cs[z]+=src.data[p+z]}
if(N<14)continue;let pos=((x+2)+(y+2)*a.width)*4;
for(let q=0;q<3;q++)a.data[pos+q]=Math.min(255,Math.max(0,R(cs[q]/N*1.07-10)));a.data[pos+3]=255
}return a}
function microwave(){
let old=im,orig=O;im=make(89,77);O=[50,32];
box(2,2,0,32,44,4,black);
box(0,0,2,35,48,28,cream);box(34,0,2,2,48,28,cream);
side(36,13,4,33,24,black[1],ink);
side(36,16,7,27,18,'383340','221d2e');
side(36,18,9,23,14,'514958','77717d');
for(let v of [20,24,25,31]){L([36,v,9],[36,v+7,23],'a7a6a4',.58)}
side(36,3,20,8,8,'524051',ink);for(let v of [5,7,9])L([36,v,23],[36,v,25],'c9e39a');
for(let z of [9,16]){let [x,y]=P(36,7,z);oval(x,y,3,3,ink);oval(x,y-1,2,2,'efb364');put(x-1,y-2,'fffbea')}
for(let u of [6,8,10,12,14,16,18])L([u,48,12],[u,48,21],'876253');
L([1,48,28],[33,48,28],'fffbee');L([36,14,28],[36,46,28],'fffcea');L([36,47,4],[36,47,28],iv);
let a=im;O=orig;im=old;return a}
function ladle(){
let old=im;im=make(39,26);
for(let [d,c] of [[3,ink],[2,'bf6424'],[1,'f5b458']]){for(let i=0;i<23;i++)oval(5+i,20-R(i*.5),d,d,c)}
oval(29,8,7,6,ink);oval(29,7,6,5,'e68d3c');oval(29,6,5,3,'914120');oval(28,7,4,2,'b96420');line([25,3],[30,3],iv);let a=im;im=old;return a}
function chef(){
let old=im;im=make(25,114);poly([[3,3],[7,5],[18,30],[19,65],[11,66],[11,74],[4,74]],'bbb8bc',deep);
poly([[5,8],[9,20],[10,64],[5,72]],'e2e3e8');line([17,30],[18,64],'fffcee');rect(3,70,11,41,ink);rect(5,72,7,37,'9c4e31');rect(6,72,2,36,'c37646');for(let y of [77,91,103])oval(8,y,2,2,iv);let a=im;im=old;return a}
// art dimensions, physical U,V,Z, bottom contact inside image (excluding 2px padding)
const rows=[
['Microwave',85,73,36,48,30,21,42],['Toaster',39,34,20,26,20,8],['Kettle',30,34,18,18,24,6],['Paper',20,35,14,14,29,5],
['Pot',43,31,26,26,16,9],['Pan',52,29,26,26,7,8,20],['PlateBlue',36,23,24,24,10,8],['PlateJade',34,22,22,22,10,7],
['BowlsBlue',23,20,14,14,12,4],['BowlsJade',23,20,14,14,12,4],['DotMug',16,15,12,10,11,3],['BlueMug',16,14,12,10,10,3],
['Glass',12,17,8,8,14,3],['Condiments',35,33,24,16,23,7],['Block',42,45,28,20,32,10],['DishSoap',26,30,16,12,23,5],
['Cereal',29,41,20,10,32,6],['Tea',19,21,12,12,14,5],['Bin',38,58,26,26,45,9],['Fruit',39,33,26,26,20,5],
['RiceCooker',45,41,30,30,26,10],['Phin',17,24,12,12,18,4],['Jug',26,32,18,16,23,6],['Bread',43,30,28,22,15,8],
['FishSauce',13,30,8,8,26,3],['Sugar',17,20,12,12,14,4],['Rice',30,36,20,20,26,7],['Chilli',15,17,10,10,12,3],
['Rack',54,36,32,26,13,12],['Towel',32,21,20,18,5,8],['Basil',36,38,18,18,30,6],['Flowers',37,47,16,16,38,5],
['Large',37,21,26,26,4,9],['Small',28,16,18,18,4,7],['Bowl',23,17,14,14,9,4],['Cat',17,16,12,10,11,3],
['Spoon',22,14,4,18,3,7],['Fork',23,14,4,20,3,7],['Chopsticks',26,15,4,24,2,7],['Chef',30,19,4,26,3,9],['Ladle',35,22,8,30,6,11]
];
const names='Lò vi sóng|Máy nướng bánh|Ấm điện|Giấy ăn|Nồi gang|Chảo|Chồng đĩa lam|Chồng đĩa ngọc|Chồng bát lam|Chồng bát ngọc|Cốc chấm bi|Cốc xanh|Ly thủy tinh|Bộ gia vị|Thớt và đế dao|Bộ rửa bát|Ngũ cốc|Trà|Thùng rác|Đĩa trái cây|Nồi cơm|Phin cà phê|Bình nước|Giỏ bánh|Nước mắm|Đường|Gạo|Ớt|Khay úp|Khăn|Chậu húng|Bình hoa|Đĩa lớn|Đĩa nhỏ|Bát men|Cốc mèo|Muỗng|Nĩa|Đôi đũa|Dao bếp|Vá gỗ'.split('|');
// Reuse the room projection at the item's existing local contact point.
// A one-unit move on U or V has a vertical component of half a pixel.
function projectedItem(key,w,h,px,py){
 const old=im,origin=O,draw=alignedProps[key];
 if(!draw)return null;
 im=make(w+4,h+4); // Keep the old atlas padding even at the most forward projected corner.
 const [dx,dy]=({Toaster:[-1,-1],Condiments:[-1,-2],Block:[-4,-1],
  DishSoap:[-2,-2],Cereal:[-1,-2],Rack:[0,-2],Towel:[0,-1],Fork:[-1,0]})[key]||[0,0];
 O=[px+dx,h+4-py+dy];
 try{draw();
  for(let y=0;y<im.height;y++)for(let x=0;x<im.width;x++){
   if((x<2||y<2||x>=w+2||y>=h+2)&&im.data[4*(y*im.width+x)+3])throw Error(key+" sprite padding");
  }
  return im
 }finally{O=origin;im=old}
}
function rail(p,q,base,light){
 const a=P(...p),b=P(...q);
 for(let dy of [-1,1])line([a[0],a[1]+dy],[b[0],b[1]+dy],base);
 line(a,b,light)
}
const alignedProps={
 Toaster(){
  const coral=['ff9c79','f7785e','d84d40','782f2c','ffdab2'];
  box(-6,-10,0,12,20,3,black);
  box(-8,-11,2,16,22,3,cream);
  box(-8,-11,5,16,22,11,coral);
  top(-7,-10,14,20,16,'ffcf9a','b34437');
  for(let x of [-5,2]){
   top(x,-8,3,16,16,'422c36','772f30');
   L([x,8,16],[x,-8,16],'fff1d4')
  }
  side(8,-2,7,2,7,'622938');
  box(8,-3,11,2,6,3,cream);
  L([-5,11,10],[-5,11,15],'ffb08d');L([-4,11,13],[-4,11,15],'fff7d2');
  L([8,2,4],[8,9,4],'ffedcc')
 },
 Rack(){
  const blue='244775',sky='83b7df';
  box(-15,-11,0,30,22,3,cream);
  top(-14,-10,28,20,3,'ccdeeb','637785');
  for(let u=-12;u<=12;u+=4){
   L([u,-10,3],[u,10,3],blue);L([u+1,-10,3],[u+1,10,3],'faf8e6');
   L([u,-10,3],[u,-10,9],blue);
  }
  for(let u of [-14,14]){
   for(let v=-10;v<=10;v+=5)L([u,v,3],[u,v,9],blue);
   rail([u,-10,9],[u,10,9],blue,sky)
  }
  for(let u=-14;u<=14;u+=4)L([u,10,3],[u,10,9],blue);
  for(let v of [-10,10])rail([-14,v,9],[14,v,9],blue,sky);
  L([-14,10,3],[14,10,3],blue);L([14,10,3],[14,-10,3],blue)
 },
 Towel(){
  box(-8,-7,0,16,14,4,['ffc0a5','eb7061','ba433a','80362d','ffd4b0']);
  for(let x=-8;x<8;x+=4)for(let y=-7;y<7;y+=4){
   let c=['f06755','ffa894','fff0d3'][((x+8)/4)%2+((y+7)/4)%2];
   top(x,y,3,Math.min(3,6-y),4,c)
  }
  L([-8,7,4],[8,7,4],'ffddd1');L([8,7,4],[8,-7,4],'b44034');
  L([8,6,2],[8,-6,2],'ffb092')
 },
 Cereal(){
  const wheat=['ffda5a','f9ae26','d2781e','823b22','fff39c'];
  box(-9,-4,0,18,8,27,wheat);L([-8,-3,27],[8,-3,27],'ffe894');
  L([9,-2,3],[9,-2,26],'f5ae38');
  for(let y of [11,13,15])L([9,-1,y],[9,2,y],'a35426');
  L([-1,4,10],[-1,4,22],'a14b1b');
  for(let z of [13,16,19]){
   L([-1,4,z],[-5,4,z+1],'914a20');L([-1,4,z],[3,4,z+4],'b95b18')
  }
  const [x,y]=P(0,4,6);oval(x,y,6,3,'ad5f2a');oval(x,y-1,6,3,'fff6d1');oval(x,y-2,4,1,'e6921f');
  put(x-1,y-2,'ffcc39');put(x+2,y-3,'ffdb51')
 },
 Tea(){
  const tin=['38a698','0c7e78','075456','193b3a','72d7b5'];
  box(-4,-4,0,8,8,10,tin);box(-4,-4,10,8,8,2,tin);
  for(let z of [2,10]){L([-4,4,z],[4,4,z],gold);L([4,4,z],[4,-4,z],'cf8735')}
  L([-2,4,9],[0,4,6],gold);L([0,4,6],[2,4,9],gold)
 },
 Block(){
  box(-13,-8,0,26,3,21,oak);
  L([-12,-5,20],[12,-5,20],'ffdc9a');
  for(let u of [-11,-9,-3,6,9])L([u,-5,4],[u,-5,17],wood[1],.62);
  front(-4,-5,16,8,3,'662e21',ink);L([-3,-5,15],[3,-5,15],'ffe5a4');
  box(-6,-3,0,18,11,14,wood);
  for(let u of [-3,3,9]){
   box(u-1,1,14,2,3,3,steel);
   box(u-1,1,17,2,3,8,wal);L([u-1,4,18],[u-1,4,24],'a76040');
   put(...P(u,4,23),iv);put(...P(u,4,19),iv);
   L([u,8,3],[u,8,10],'fdb663',.56)
  }
 },
 Condiments(){
  box(-10,-6,0,20,12,4,wood);
  top(-9,-5,18,10,4,'833f28');
  for(let [u,h,body,lit] of [[7,16,'b4650d','ffcd38'],[-6,10,'c4afa2','fffae6'],[0,10,'64453e','9f8171']]){
   let [x,y]=P(u,0,4);
   rect(x-3,y-h,7,h,deep);rect(x-2,y-h+1,5,h-1,body);rect(x-1,y-h+1,2,h-1,lit);
   oval(x,y-h,3,2,deep);oval(x,y-h-1,2,1,'e2d9d2');
   if(u===7){rect(x-1,y-h-6,3,6,deep);rect(x,y-h-6,1,6,'f9dcc8');line([x,y-h-6],[x+3,y-h-6],ink)}
   else put(x,y-h-1,'60535a');
  }
  front(-10,6,0,20,5,'c57231',ink);L([-9,6,4],[9,6,4],iv)
 },
 DishSoap(){
  let [x,y]=P(-3,-1,0);
  oval(x,y-3,6,3,deep);rect(x-6,y-15,13,13,deep);oval(x,y-15,6,5,deep);
  rect(x-5,y-15,11,13,'34874e');oval(x,y-15,5,4,'51a953');rect(x+3,y-15,2,12,'236845');
  rect(x-4,y-16,2,10,'9bd865');put(x-3,y-17,'fff5cc');rect(x-2,y-20,5,5,ink);rect(x-1,y-19,3,3,'fbe7bb');
  rail([-3,-1,20],[3,-1,20],ink,'fff2ca');
  box(1,-4,0,6,9,2,sage);box(1,-4,2,6,9,3,brass)
 },
 Pan(){
  for(let u of [-1,0,1])rail([u,-12,5],[u,-28,5],ink,'b56934');rail([0,-10,5],[0,-16,5],deep,'d9cfbe');
  L([0,-18,5],[0,-27,5],'ffb26b');put(...P(0,-27,5),ink);
  let [x,y]=P(0,0,0);
  oval(x,y-1,17,8,'29202a');oval(x,y-4,18,8,'493746');
  oval(x,y-6,19,9,'251e27');oval(x,y-6,18,8,'9f8884');oval(x,y-6,17,7,'3e3743');
  oval(x,y-5,15,6,'4b424e');line([x-11,y-4],[x-3,y-8],'645762');
  line([x-14,y-9],[x-8,y-12],'d6c0ae')
 },
 Spoon(){
  rail([0,9,0],[0,-6,0],deep,'e7d5cf');
  let [x,y]=P(0,-6,0);
  oval(x,y,4,3,deep);oval(x,y,3,2,'b3a8ad');oval(x+1,y,2,1,'fff7ea')
 },
 Fork(){
  rail([0,10,0],[0,-4,0],deep,'ead6ce');
  top(-2,-6,4,3,0,'cbbbc0',deep);
  for(let u of [-2,0,2]){L([u,-5,0],[u,-9,0],deep);L([u,-5,1],[u,-9,1],iv)}
 },
 Chopsticks(){
  for(let u of [-1,1]){
   L([u,11,0],[u,-11,0],'7c361f');L([u,11,1],[u,-11,1],'ed9b4a');
   L([u,11,1],[u,5,1],'d23326');put(...P(u,4,1),iv)
  }
 },
 Chef(){
  poly([P(-2,2),P(-2,-12),P(0,-13),P(2,-7),P(2,2)],'b3acb6',deep);
  L([1,1,0],[1,-8,0],'fffcec');rail([0,12,0],[0,2,0],ink,'ae6034');
  for(let v of [5,10])put(...P(0,v),iv)
 }
};


const spec=[],icons=[],close=[],pad=n=>String(n).padStart(2,'0');
for(let j=0;j<48;j++){
let i=j<32?j:j<46?32+Math.floor((j-32)/2):j-7;
let [key,w,h,W,D,H,off,px]=rows[i],id=(j<32?'KT_'+pad(j+1):j<40?'DS_'+pad(j-31):'CT_'+pad(j-39));
let a=alignedProps[key]?projectedItem(key,w,h,(px??R(w*.5))+2,off+2):i===0?microwave():i===40?ladle():slice(i,w,h);icons.push(a);
let file=id+'_'+key;save(out+'Room/'+file,a);
let m={id,name:names[i],sprite:'Room/'+file+'.png',sizePx:[w+4,h+4],pivotPx:[(px??R(w*.5))+2,off+2],volume:[W,D,H]};spec.push(m);
if(i===5)m.handle={direction:'-V',size:[6,16,4],baseZ:4};
if(j>=32){
let [cw,ch]=[[99,95],[74,71],[64,46],[55,45],[25,81],[23,84],[17,98],[21,110],[44,126]][i-32];
let ic=i===39?chef():slice(i===40?47:i+8,cw,ch);close[j]=ic;save(out+'Close/'+file,ic);
m.close={sprite:'Close/'+file+'.png',sizePx:[cw+4,ch+4],pivotPx:[2+R(cw/2),i<36?2:2+R(ch/2)],target:i<36?'DishShelf':'Tray'+(i<39?i-35:4)}
}
}
function scale(img,n){let old=im;im=make(R(img.width*n),R(img.height*n));paste(img,0,0,n);let a=im;im=old;return a}
function sheet(list,cols,w,h){let old=im;im=make(cols*w,Math.ceil(list.length/cols)*h);list.forEach((a,i)=>{paste(a,(i%cols)*w+(w-a.width)/2,Math.floor(i/cols)*h+(h-a.height)/2)});let tmp=im;im=old;return tmp}
let atlas=sheet(icons,8,92,76);save(out+'Room48',atlas);
let closeAtlas=sheet(close.slice(32),8,116,142);save(out+'Close16',closeAtlas);
start();paste(atlas,270,0);paste(closeAtlas,176,436);save(review+'Inventory',im);


// U,V,Z in room coordinates. All horizontal room anchors snap to 4.
const surfaces={
Floor:[0,0,384,320,0], Breakfast:[1,101,59,227,94], Sink:[77,1,155,63,94], Prep:[156,1,275,63,94],Cook:[277,4,335,58,94],Landing:[337,1,383,63,94],
Table:[161,177,279,247,78],LeftSeat:[117,193,155,231,48],RightSeat:[285,193,323,231,48],
DishesA:[79,2,145,32,157,186],DishesB:[148,2,215,32,157,186],CupsA:[79,2,145,32,189,218],CupsB:[148,2,215,32,189,218],
PantryA:[218,2,273,32,157,186],PantryB:[218,2,273,32,189,218],Spices:[338,1,380,21,156,193],SpicesTop:[338,1,380,21,197,234],
Tray1:[220,67,232,110,70,85],Tray2:[233,67,245,110,70,85],Tray3:[246,67,257,110,70,85],Tray4:[258,67,272,110,70,85],
BoxA:[156,256,300,312,5],BoxB:[328,132,380,252,5],
}
const obstacles=[[4,0,72,68],[76,0,384,64],[0,100,60,228],[160,176,280,248],[116,192,156,232],[284,192,324,232]]
// Each set lists numbered objects on a common support.
function positions(before){
let spots=[],putAt=(s,...arr)=>arr.forEach(([n,x,y,up=0])=>{if(spots[n-1])throw Error(n);spots[n-1]={s,x,y,up}});
if(before){
 putAt('Breakfast',[1,24,132],[26,12,200],[38,36,212],[11,44,184],[36,20,172]);
 putAt('Sink',[16,144,56]);
 putAt('Prep',[29,176,24],[33,208,44],[37,200,12],[12,220,16],[14,256,16],[13,236,44],[25,260,44]);
 putAt('Cook',[5,292,20]);
 putAt('Landing',[20,364,32]);
 putAt('Floor',[19,76,184],[21,132,272],[2,92,280],[3,352,96],[27,76,236]);
 putAt('Table',[6,260,224],[39,212,228],[40,172,212],[34,212,196],[35,256,188],[32,180,188],[42,232,196],[43,244,204],[45,184,228],[47,196,228],[48,272,196]);
 putAt('Prep',[30,168,48]);putAt('RightSeat',[24,304,212]);
 putAt('BoxA',[7,172,272],[8,208,272],[9,244,268],[10,276,268],[41,196,296],[44,216,296],[46,240,296],[4,284,300],[22,168,300]);
 putAt('BoxB',[15,352,152],[17,356,192],[18,344,232],[28,368,232]);
 putAt('Breakfast',[23,48,168]);putAt('Floor',[31,40,292]);
}else{
 putAt('Breakfast',[1,24,132],[2,24,180],[3,28,212],[17,48,204]);
 putAt('Prep',[4,248,12],[15,212,16],[29,172,24],[30,224,48]);
 putAt('Sink',[16,144,56]);
 putAt('Cook',[5,292,20],[6,320,40]);
 putAt('Landing',[21,360,32]);putAt('Floor',[19,344,100]);
 putAt('DishesA',[7,96,16],[8,128,16]);putAt('DishesB',[33,164,16],[34,196,16],[35,164,16,4],[36,196,16,4]);
 putAt('CupsA',[9,92,16],[10,116,16],[13,136,16]);
 putAt('CupsB',[37,160,16],[38,180,16],[39,196,16],[40,208,16]);
 putAt('PantryA',[14,240,20]);putAt('PantryB',[27,232,16],[26,252,24]);
 putAt('Spices',[25,348,12],[28,368,12]);putAt('SpicesTop',[31,352,12],[18,372,12]);
 putAt('Table',[11,180,224],[12,260,196],[20,220,216],[23,176,192],[24,260,232],[32,208,188]);
 putAt('Tray1',[41,224,88],[42,228,88]);putAt('Tray2',[43,236,88],[44,240,88]);
 putAt('Tray3',[45,248,88],[46,252,88]);putAt('Tray4',[47,260,88],[48,268,88]);
 putAt('Table',[22,232,188]);
}
return spots}
function unpack(){
for(let [s,[x,y,u,v]] of Object.entries(surfaces).filter(([k])=>k.startsWith('Box')))tile(s,()=>{
shadow(x-3,y-3,u-x+8,v-y+8);box(x-2,y-2,0,u-x+4,v-y+4,5,wal);
top(x,y,u-x,v-y,5,'efcf93','a66540');for(let d=3;d<v-y;d+=4)L([x,y+d,5],[u,y+d,5],'bb8b5b',.35);
box(x-2,y-2,5,u-x+4,2,10,wood);box(x-2,y-2,5,2,v-y+4,10,oak)
})
}unpack();
function check(b){
let spots=positions(b),coll=[],over=(a,c)=>[0,1,2].every(i=>a[i]<c[i+3]&&a[i+3]>c[i]),pairs=0;
let test=(n,r,c)=>{pairs++;if(over(r,c))throw Error(n+' intersects '+c.join(','))};
for(let j=0;j<48;j++){
let {s,x,y,up}=spots[j],m=spec[j],[w,d,h]=m.volume,[x0,y0,x1,y1,z,ceiling=Infinity]=surfaces[s],r=[x-w/2,y-d/2,z+up,x+w/2,y+d/2,z+up+h];
if(r[0]<x0||r[1]<y0||r[3]>x1||r[4]>y1||r[5]>ceiling||x%4||y%4)throw Error(m.id+' bounds '+s+' '+r);
if(s==='Sink')test(m.id,r,[90,9,94,141,50,140]);
if(s==='Floor')for(let [l,t,u,v] of obstacles.concat(b?[surfaces.BoxA,surfaces.BoxB]:[]))test(m.id,r,[l,t,0,u,v,234]);
for(let [name,other] of coll)test(m.id+' vs '+name,r,other);
if(j===5){let hand=[x-3,y-29,z+4,x+3,y-13,z+8];if(hand[1]<y0)throw Error('handle');for(let [name,other] of coll)test('handle vs '+name,hand,other);coll.push(['handle',hand])}
coll.push([m.id,r]);let anchor=P(x,y,z+up);m[b?'before':'after']={surface:s,uv:[x,y],baseZ:z+up,positionPx:anchor};
}
return {objects:spots.length,mainPairs:48*47/2,totalChecks:pairs}}
let qa=[check(true),check(false)];console.log(qa);

const frames={};
function room(title,mode,opened=false){
start();let before=mode==='before',spots=positions(before),seen=new Set();
function props(...which){if(mode==='base')return;let ids=spots.map(({s,x,y,up},i)=>({s,x,y,up,i})).filter(m=>which.includes(m.s)).sort((a,b)=>(a.up-b.up)||((a.x+a.y)-(b.x+b.y)));
for(let {i,s,x,y,up} of ids){
let m=spec[i],a=icons[i],[w,d,h]=m.volume,[u,v]=m[mode].positionPx;
let z=surfaces[s][4]+up;
if(seen.has(i))throw Error(i);seen.add(i);
shadow(x-w*.49,y-d*.52,w*1.06,d*1.07,z,.2);
oval(u,v,w*.57,d*.23,'432332',.43);
paste(a,u-m.pivotPx[0],v+m.pivotPx[1]-a.height);
frame.push(m.id)
}}
for(let n of ['Shell','WindowDoor','Fridge','Breakfast'])render(n);
props('Breakfast');
render('Kitchen');render(opened?'SinkOpen':'SinkClosed');
if(opened){render('TrayOpen');props('Tray1','Tray2','Tray3','Tray4');render('TrayLipOpen')}else {render('TrayClosed')}
props('Sink','Prep','Cook','Landing');
render('Cubbies');if(opened)props('DishesA','DishesB','PantryA');render('Divider');
if(opened)props('CupsA','CupsB','PantryB');render('Canopy');props('Spices','SpicesTop');
render(opened?'CupboardOpen':'CupboardClosed');
props('Floor');if(before){for(let k of ['BoxB','BoxA']){render(k);props(k)}}
render('StoolLeft');props('LeftSeat');render('Table');props('Table');render('StoolRight');props('RightSeat');
frames[title]={order:frame,visibleLayers:seen.size,inside:spec.filter((_,j)=>mode!=='base'&&!seen.has(j)).map(m=>m.id)};
save(title+'_1x',im);save(title+'_1920x1080',scale(im,1.5));save(title+'_2x',scale(im,2));
}
room(root+'Furniture','base');room(root+'FurnitureOpen','base',true);
room(review+'01_Before','before');room(review+'02_After','after');room(review+'03_AfterOpen','after',true);

function border(x,y,w,h,c){rect(x,y,w,1,c);rect(x,y+h-1,w,1,c);rect(x,y,1,h,c);rect(x+w-1,y,1,h,c)}
function plank(x,y,w,h){rect(x,y,w,h,ink);rect(x+1,y+1,w-2,h-3,'c97136');border(x+2,y+2,w-4,h-5,'f7ad5d');rect(x+2,y+1,w-4,1,'ffdc8c');
for(let i=0;i<w*h/135;i++){let a=x+4+rand(w-9),b=y+4+rand(h-9);rect(a,b,Math.min(rand(13)+1,x+w-4-a),1,i%2?'9b4926':'ffb662',.42)}
}
const closeFrames={};
function inset(type,filled){
let isDish=type==='Dish',img=make(560,324),old=im;im=img;rnd=168;
if(isDish){
plank(55,10,450,304);rect(68,22,424,275,'512d2d');rect(72,26,416,265,'956044');
for(let y of [26,162]){rect(72,y,416,11,'744233');rect(72,y,416,4,'603127');for(let x=80;x<486;x+=35)rect(x,y,1,106,'7a4b32',.6)}
for(let x of [4,503]){plank(x,23,53,281);rect(x+6,31,41,263,ink);rect(x+8,33,37,259,'849d98');rect(x+11,36,31,253,'a9c8bb');
for(let y of [54,262]){rect(x+(x===4?48:-5),y,10,17,ink);rect(x+(x===4?49:-4),y+1,8,14,gold)}
rect(x+18,130,13,55,ink);rect(x+20,132,9,51,'ea9326');rect(x+21,133,4,49,'ffdb74')}
for(let y of [136,276]){rect(72,y-12,416,13,'efae62');plank(68,y,424,14)}
plank(274,26,12,110);
for(let x of [110,220,336,428]){rect(x-8,229,16,47,ink);rect(x-6,230,12,46,'c98d53')}
}else{
plank(25,31,510,249);rect(41,46,478,213,ink);rect(44,49,472,207,'824729');
for(let k=0;k<4;k++){let x=50+k*116;rect(x,54,112,196,ink);rect(x+2,57,108,191,'51776e');rect(x+6,62,100,183,'779785');
if(k!==3)plank(x+111,54,6,196)}
plank(25,267,510,28);rect(215,280,130,16,'582b25');rect(217,281,126,11,'ffa73a');rect(219,282,122,3,'ffe689')
}
let arr=isDish?[[130,276],[240,276],[340,276],[432,276],[131,136],[217,136],[341,136],[429,136]]:[[82,148],[131,148],[198,148],[247,148],[314,148],[363,148],[421,148],[474,148]];
if(filled)arr.forEach(([x,y],n)=>{let i=n+(isDish?32:40),a=close[i],m=spec[i].close;
let [dx,dy]=m.pivotPx;
m.anchorPx=[x,y];if(isDish)oval(x,y-2,R(a.width*.44),3,ink,.55);
else oval(x+3,y+4,R(a.width*.43),R(a.height*.45),deep,.22);
paste(a,x-dx,y+dy-a.height)
});
if(isDish)for(let x of [130,240,340,432])for(let d of [-21,21]){rect(x+d-3,266,7,10,ink);rect(x+d-2,267,5,8,'e6a453');rect(x+d-1,267,3,2,iv)}
im=old;let name=type+(filled?'_Full':'_Empty');save(out+name,img);closeFrames[name]=img;
}
for(let t of ['Dish','Tray'])for(let b of [false,true])inset(t,b);
start();for(let [i,k] of ['Dish_Empty','Dish_Full','Tray_Empty','Tray_Full'].entries())paste(closeFrames[k],62+596*(i%2),32+Math.floor(i/2)*342);save(review+'04_CloseUp_1x',im);save(review+'04_CloseUp_1920x1080',scale(im,1.5));
let manifest={version:'Kitchen_SageOak_01',canvas:[1280,720],origin:O,cellPx:[128,64],snapUV:4,ppu:128,surfaces,tiles:Object.values(tiles).map(({name,x,y,img})=>({name,sprite:'../01_Furniture/Tiles/'+name+'.png',topLeft:[x,y],sizePx:[img.width,img.height]})),items:spec,frames};
fs.writeFileSync(out+'Manifest.json',JSON.stringify(manifest,null,2)+'\n')
fs.writeFileSync(review+'Checks.json',JSON.stringify({before:qa[0],after:qa[1],frames:Object.fromEntries(Object.entries(frames).map(([k,f])=>[k,[f.visibleLayers,f.inside.length]])),gridPx:[128,64],drawerClearance:176-112},null,2)+'\n')

function visibility(f,when){
let mask=new Uint8Array(1280*720),out={};
for(let id of [...f.order].reverse()){
let j=spec.findIndex(m=>m.id===id),obj=tiles[id],a=obj?.img||icons[j];
let x=obj?.x??spec[j][when].positionPx[0]-spec[j].pivotPx[0],y=obj?.y??spec[j][when].positionPx[1]+spec[j].pivotPx[1]-a.height;
let total=0,num=0;for(let v=0;v<a.height;v++)for(let u=0;u<a.width;u++){
if(a.data[(v*a.width+u)*4+3]<170)continue;
let k=(y+v)*1280+(x+u);total++;if(!mask[k])num++;mask[k]=1
}
if(j>=0){out[id]=R(num*100/total);if(!total)throw Error(id+' empty');}
}
return out}
const results={before:visibility(frames[review+'01_Before'],'before'),afterOpen:visibility(frames[review+'03_AfterOpen'],'after')};
console.log('Initial visible %', Object.entries(results.before).filter(a=>a[1]<90),'Open <10%',Object.entries(results.afterOpen).filter(a=>a[1]<10));
fs.writeFileSync(review+'Visibility.json',JSON.stringify(results,null,2)+'\n');

if(Object.keys(results.before).length!==48||Math.min(...Object.values(results.before))<75||Math.min(...Object.values(results.afterOpen))===0)throw Error('occluded');
for(let j=32;j<48;j++){
let a=spec[j].close,[x,y]=a.anchorPx,[w,h]=a.sizePx,[px,py]=a.pivotPx;
if(x-px<0||y+py-h<0||x-px+w>560||y+py>324)throw Error('outside');
for(let k=32;k<j;k++){
let b=spec[k].close;if(a.target!==b.target)continue;
let [X,Y]=b.anchorPx,[W,H]=b.sizePx,[PX,PY]=b.pivotPx;
if(x-px+2<X-PX+W-2&&x-px+w-2>X-PX+2&&y+py-h+2<Y+PY-2&&y+py-2>Y+PY-H+2)throw Error('close overlap')
}
}
console.log('Close-up OK')


