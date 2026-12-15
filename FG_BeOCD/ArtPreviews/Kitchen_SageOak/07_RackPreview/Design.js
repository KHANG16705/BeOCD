// The rack, the contents and the foreground rails have independent drawing passes.
// Coordinates are the same in each state. Rendering an extra item never consumes the frame's RNG.
const dark='35212a',darkOak='613128',honey='e59a52',milk='fff4da',snow='fffef0',
 bronze=['583023','965024','c07734','f4ac45','ffcf65','fff0a1'],
 metal=['372d3a','5a5666','80818a','a2b2b5','d8e3df','fff9ea'],
 oakLight=['4e2725','813d26','aa562d','cc763d','e69651','ffc373','ffe197'],
 oakDark=['351e28','50262a','71372a','91472a','af6033','d07d42','f1a056'];
const f=rect,o=oval,ln=(x,y,u,v,c,a=1)=>line([x,y],[u,v],c,a);
const shadowCol='261828';
function rr(x,y,w,h,r,c,a=1){
 for(let j=0;j<h;j++){
  let b=Math.max(0,r-Math.min(j,h-1-j)),p=R(r-Math.sqrt(r*r-b*b));
  f(x+p,y+j,w-p*2,1,c,a)
 }
}
function rims(x,y,w,h,r,steps){
 for(let [c,n] of steps){
  rr(x,y,w,h,r,c);x+=n;y+=n;w-=n*2;h-=n*2;r=Math.max(0,r-n);
 }
}
function grain(x,y,w,h,vertical=false,amt=1){
 let l=vertical?h:w,b=vertical?w:h;
 for(let j=0;j<w*h*amt/560;j++){
  let a=rand(l-15),d=rand(b-3),n=Math.min(5+rand(24),l-a),k=1+rand(2);
  let c=j%3?'632e29':'ffd685';
  if(vertical)f(x+d,y+a,k,n,c,.21);else f(x+a,y+d,n,k,c,.21);
  if(n>18&&j%2)if(vertical)f(x+d+2,y+a+4,1,n-7,c,.22);else f(x+a+4,y+d+2,n-7,1,c,.22);
 }
}
function timber(x,y,w,h,vert=false,p=oakLight){
 f(x,y,w,h,p[0]);f(x+2,y+2,w-4,h-5,p[2]);f(x+3,y+3,w-6,h-9,p[3]);
 f(x+3,y+2,w-6,3,p[5]);f(x+4,y+2,w-8,1,p[6]);
 f(x+2,y+4,2,h-10,p[4]);f(x+4,y+h-8,w-8,2,p[1],.53);
 grain(x+5,y+6,w-10,h-16,vert);
}
function screw(x,y,p=bronze){
 o(x,y+1,6,6,dark);o(x,y,5,5,p[2]);o(x-1,y-1,4,4,p[4]);ln(x-2,y+2,x+2,y-2,p[0]);put(x-2,y-2,p[5])
}
function tube(x,y,w,h,p=metal){
 let vert=w<h,d=vert?w:h;
 for(let j=0;j<d;j++){
  let t=j/d,c=p[j===0||j===d-1?0:t<.2?3:t<.38?5:t<.58?4:t<.79?2:1];
  if(vert)f(x+j,y,1,h,c);else f(x,y+j,w,1,c)
 }
 if(!vert&&w>100)for(let t of [.075,.42,.79]){let a=x+R(w*t);f(a,y+2,23,2,snow);f(a+27,y+2,6,2,snow)}
}
function sparkle(x,y){
 f(x-5,y,11,1,snow);f(x,y-6,1,13,snow);f(x-1,y-2,3,5,snow)
}
function stand(x,y,w){
 for(let j=0;j<w;j+=18)ln(x+j+5,y-16,x+j,y-4,metal[0]);
 tube(x,y-21,w,6);tube(x-3,y-6,w+6,8);
 for(let xx of [x+5,x+w-14]){tube(xx,y,9,10);f(xx-2,y+9,13,3,metal[0])}
}
function backdrop(){
 im=make(1280,720);rnd=164;f(0,0,1280,720,'292731');
}
function contact(x,y,w){o(x+3,y+2,w,6,shadowCol,.43);o(x,y,w-6,3,shadowCol,.57)}
function glassDoor(x,flip){
 const y=75,w=111,h=559;
 rr(x+6,y+11,w,h,5,'171421',.68);timber(x,y,w,h,true);
 f(x+10,y+12,w-20,h-26,'8b442a');f(x+12,y+14,w-24,h-30,'ffb665');
 f(x+15,y+16,w-30,h-34,darkOak);f(x+18,y+19,w-36,h-41,'667f78');
 f(x+21,y+24,w-42,h-50,'98b8a9');
 for(let j=0;j<69;j++){
  let a=flip?j:68-j;
  f(x+21+j,y+65+a*2,1,65,'cce4c7',.54);f(x+21+j,y+140+a*2,1,14,'cce4c7',.46);
  f(x+21+j,y+344+a*2,1,27,'bdd8c3',.44)
 }
 f(x+21,y+25,w-42,12,deep,.12);f(x+22,y+26,2,h-55,'d0eacb',.7);
 let hx=x+(flip?22:74);
 for(let j of [0,94]){rr(hx-5,297+j,25,23,4,darkOak);rr(hx-3,299+j,21,18,3,bronze[2]);screw(hx+7,306+j)}
 tube(hx,305,15,102,bronze);
 for(let yy of [123,539]){
  let a=x+(flip?-14:99);tube(a,yy,26,38,bronze);tube(a+9,yy-3,9,44,bronze);
  for(let dy of [4,31])f(a+1,yy+dy,24,2,bronze[0])
 }
}
function cabinet(){
 rr(181,59,934,627,6,'171421',.7);timber(173,43,934,627);
 f(187,55,906,595,'7b3925');f(189,58,902,589,'f3a354');
 f(194,63,892,577,dark);
 for(let [a,b] of [[69,328],[358,632]]){
  f(197,a,886,b-a,'643125');
  for(let j=0;j<12;j++){
   let x=218+70*j; f(x,a,70,b-a,j%2?'80422d':'85472f');f(x,a,2,b-a,'643329');f(x+2,a,1,b-a,'a35a35');
   grain(x+4,a+4,64,b-a-12,true,.55);
  }
  for(let j of [0,1]){
   let x=j?1082:198,u=j?1059:221;
   poly([[x,a],[u,a+18],[u,b-25],[x,b]],j?'9a502e':'a75c36',darkOak)
  }
  for(let [h,alpha] of [[13,.28],[26,.23],[49,.14]])f(198,a,885,h,shadowCol,alpha);
  poly([[221,b-27],[1059,b-27],[1083,b],[197,b]],'c37a42',darkOak);
  grain(221,b-24,838,19);
 }
 for(let x of [173,1081])timber(x,57,26,594,true);
 timber(170,38,940,32);timber(167,35,946,17);
 timber(193,326,894,31);timber(169,630,942,37);
 for(let x of [186,1094])for(let y of [88,608])screw(x,y);
 glassDoor(59,false);glassDoor(1110,true);
}

const cobalt=['382332','273565','354e90','4468b5','7099d8','adcbee'],
 jade=['303337','305350','47796b','68a48a','90c5a0','bde6b5'],
 porcelain=['472638','ae7957','d9aa7d','efcf9f','fff0ce','fffeec'];
function petal(x,y,w,c){
 for(let i=0;i<5;i++){
  let a=i*1.256-.33;
  o(x+Math.cos(a)*w*.65,y+Math.sin(a)*w*.65,w*.31,w*.31,c);
 }
 o(x,y,w*.24,w*.24,'f4ac45')
}
function bowl(x,y,j){
 const p=j?jade:cobalt;
 contact(x,y,67);
 // Glazed upside-down stoneware. The small ring is the unglazed foot.
 rr(x-34,y-87,68,20,5,dark);rr(x-31,y-85,62,14,4,'dcad83');
 f(x-29,y-84,50,7,milk);f(x-26,y-83,23,3,snow);
 for(let i=0;i<73;i++){
  let hw=R(29+39*Math.sqrt(1-((i-72)/72)**2)),Y=y-75+i;
  for(let k=-hw;k<=hw;k++){
   let t=k/hw;
   let c=p[t<-.85?2:t<-.66?4:t<.39?3:t<.76?2:1];
   if(i<6)c=p[2];
   if(i>=8&&i<=10||i>=57&&i<60)c=milk;
   if(i>=63)c=t>.6?'cc9467':milk;
   if(i>68)c=p[1];
   if(Math.abs(k)>hw-3||i==0)c=p[0];
   put(x+k,Y,c)
  }
 }
 for(let i=-2;i<=2;i++){
  let a=x+i*24,b=y-40+Math.abs(i)*3;
  if(!j)petal(a,b,i%2?7:10,milk);
  else{
   for(let d of [-1,1])poly([[a,b+9],[a+9*d,b+3],[a+10*d,b-4],[a+4*d,b-2]],'d8eac6');
   o(a,b-8,3,6,milk)
  }
 }
 f(x-49,y-28,4,7,snow,.6);f(x-44,y-58,13,2,snow,.7);
 f(x-57,y-11,97,2,snow);f(x-65,y-3,130,3,p[0])
}
function mug(x,y,j){
 let glaze=j?['563036','93502e','c96e41','e99357','ffb973','ffdf98']:porcelain;
 contact(x,y,53);
 for(let i of [0,1,2]){
  
  for(let b=0;b<120;b++){
   let angle=(b/119-.5)*Math.PI;
   let xx=x+41+Math.cos(angle)*32,yy=y-50+Math.sin(angle)*28;
   o(xx,yy,[10,7,3][i],[10,7,3][i],[dark,glaze[2],glaze[5]][i]);
  }
 }
 rr(x-33,y-102,66,14,4,dark);rr(x-30,y-100,60,10,3,glaze[4]);f(x-26,y-100,38,3,glaze[5]);
 for(let k=0;k<94;k++){
  let hw=R(40+6*k/93)-Math.max(0,6-k),Y=y-94+k;
  f(x-hw,Y,hw*2,1,dark);
  if(k<3||k>90)continue;
  f(x-hw+3,Y,hw*2-6,1,glaze[2]);f(x-hw+4,Y,hw*2-15,1,glaze[3]);
  f(x-hw+9,Y,hw*2-29,1,glaze[4]);
  if(k>9&&k<68)f(x-hw+11,Y,4,1,glaze[5]);
 }
 f(x-41,y-10,82,5,j?'973e30':'be5e38');f(x-37,y-10,55,2,'ed9760');
 // Cat motif rotates with the cup.
 const Y=y-48;
 for(let s of [-1,1]){
  let xx=x+s*19;
  poly([[xx-s*11,Y+12],[xx+s*10,Y+25],[xx+s*10,Y+3]],s>0?'a95a31':'67423b');
  poly([[xx-s*1,Y+12],[xx+s*7,Y+19],[xx+s*6,Y+10]],'feaa86');
  for(let d=0;d<3;d++){ln(xx-s*12,Y-2+d,xx-s*8,Y+2+d,dark);ln(xx-s*8,Y+2+d,xx-s*4,Y-2+d,dark)}
  o(xx,Y-6,5,3,'ef8967');ln(xx,Y-10,xx+s*10,Y-13,darkOak);ln(xx,Y-6,xx+s*11,Y-5,darkOak)
 }
 poly([[x-4,Y-3],[x,Y-7],[x+4,Y-3]],'8e4236');
 ln(x,Y-6,x-3,Y-10,dark);ln(x,Y-6,x+3,Y-10,dark)
}
const upperX=[298,451,604,783,953];
function upper(state){
 // Two staggered, stepped baskets expose all ten feet and the individual supports.
 for(let xx of [230,675,1036]){tube(xx,161,10,148);tube(xx-4,299,18,9)}
 for(let row=0;row<2;row++){
  let y=183+row*120;
  for(let [x,w] of [[225,453],[703,350]]){
   stand(x,y+5,w);
   for(let v=0;v<4;v++)f(x,y-12+v*3,w,1,metal[2],.66);
   for(let u=x+8;u<x+w;u+=14){ln(u,y-15,u-5,y,metal[1]);ln(u+1,y-15,u-4,y,metal[4])}
   for(let u of [x,x+w-6])tube(u,y-34,7,35)
  }
  for(let k=0;k<5;k++){
   if(state==0||state==1&&![0,4,6,8].includes(row*5+k))continue;
   if(k<3)bowl(upperX[k],y,row);else mug(upperX[k],y,0);
  }
  for(let [x,w] of [[222,459],[700,356]]){
   tube(x,y-6,w,9);tube(x-1,y+4,w+2,7);
   for(let u of [x+4,x+w-12]){tube(u,y-11,8,24);screw(u+4,y+1,metal)}
  }
 }
 timber(681,71,19,255,true);
}
function slant(x,base,t){return R(x+.21256*(base-t))}
function dish(x,base,small){
 // Edge-on ellipse with a sheared axis, a stepped foot, a rim and painted ceramics.
 const h=small?153:211,r=small?22:26;
 const rim=small?'cc671b':'304b91',soft=small?'eaaa36':'688bc8';
 function ellipse(dx,dy,rx,ry,c){
  let cy=base-h/2+dy;
  for(let y=Math.ceil(cy-ry);y<=cy+ry;y++){
   let a=rx*Math.sqrt(Math.max(0,1-((y-cy)/ry)**2));
   let mid=x+.21256*(base-y)+dx;f(R(mid-a),y,R(mid+a)-R(mid-a)+1,1,c)
  }
 }
 ellipse(-8,0,r-1,h*.45,dark);ellipse(-6,0,r-2,h*.445,'b8825e');
 ellipse(-3,0,r+1,h*.5,dark);ellipse(-2,0,r,h*.5-2,'bd8862');
 ellipse(1,0,r,h*.5-1,dark);ellipse(1,0,r-2,h*.5-3,porcelain[4]);
 ellipse(1,0,r-4,h*.5-7,rim);ellipse(1,0,r-1-5,h*.5-12,soft);
 ellipse(1,0,r-7,h*.5-14,milk);ellipse(2,0,r-10,h*.34,'e0b788');
 ellipse(4,0,r-11,h*.33,'f9dfad');ellipse(5,1,r-12,h*.313,milk);
 for(let k=0;k<2;k++){
  let yy=base-h/2+14-k*21,xx=slant(x,base,yy)+5;
  if(!small){
   ln(xx-2,yy+12,xx+1,yy-9,'427760');
   o(xx+4,yy+4,3,6,'669158');o(xx-5,yy-1,2,5,'426249');
   o(xx+1,yy-7,4,5,rim);o(xx+1,yy-8,2,2,soft);
  }else if(k===0){
   o(xx+2,yy-9,7,13,'e5751e');o(xx+4,yy-11,4,9,'ffae29');o(xx+2,yy-16,2,4,'ffe48e');
   o(xx+4,yy-26,3,6,'598344')
  }
 }
 for(let t of [0.21,0.28,0.75]){
  let y=base-R(h*t),xx=slant(x,base,y)-R(r*Math.sqrt(1-(2*t-1)**2))+4;
  ln(xx,y,xx+1,y-5,snow)
 }
}
function prong(x,y,h){
 let dx=R(h*.21256);
 for(let k=0;k<8;k++)ln(x+k,y,x+k+dx,y-h,[dark,metal[1],metal[3],snow,metal[4],metal[3],metal[1],dark][k]);
 o(x+dx+3,y-h,4,4,metal[0]);o(x+dx+3,y-h,3,3,metal[3]);put(x+dx+2,y-h-2,snow)
}
function lower(state){
 for(let g=0;g<2;g++){
  const first=g?684:242,step=g?60:68,begin=first-28,end=first+step*5+(g?64:74);
  const w=end-begin,base=600;
  tube(begin+12,568,w-13,8);tube(begin,590,w,10);
  for(let i=0;i<=6;i++){
   let x=first-step/2+step*i;
   prong(x+11,573,g?78:113);
   for(let k=0;k<5;k++)ln(x+k,600,x+11+k,573,metal[k])
  }
  for(let i=0;i<6;i++){
   if(state==0||state==1&&!(g?[1,2]:[0,1,4]).includes(i))continue;
   let x=first+step*i;
   contact(x,base,27);dish(x,base,!!g);
  }
  for(let i=0;i<=6;i++){
   let x=first-step/2+step*i;
   prong(x,base+3,g?52:74);
   tube(x-2,590,12,16);
  }
  for(let x of [begin+9,end-20]){tube(x,602,13,18);rr(x-3,618,19,6,2,metal[0])}
  tube(begin-4,599,w+8,11);
  tube(begin-3,589,w+6,7);
  for(let x of [begin+1,end-10])screw(x+4,604,metal);
  sparkle(begin+34,602)
 }
}

const steelRamp=['352838','5a5060','807886','a9a8af','cdd3d3','edf0e5','fffff5'];
function well(x,w){
 // A laminated insert with a shadowed lip, sage lining and rounded router cuts.
 rims(x,95,w,457,24,[
 ['ffe7a6',2],['cf8442',2],['74332a',3],['9c502c',5],['592f29',3],['353e3b',3],
 ['4b6358',4],['708f7b',2],['80a28a',1]]);
 rr(x+23,119,w-46,401,6,'638773',.19);
 for(let y=120;y<525;y+=9)for(let xx=x+24+(y%2)*5;xx<x+w-25;xx+=10){
  f(xx,y,2,1,'385449',.22);f(xx+1,y+1,2,1,'c1ce9f',.18)
 }
 for(let j of [0,1,2])f(x+22,117+j*3,w-44,3,'30423e',.14-j*.035);
 f(x+21,121,4,403,'30423e',.24);f(x+w-24,121,3,403,'adc6a4',.44);
 f(x+25,530,w-50,2,'b2caa3',.75);
 for(let i of [0,1]){let a=i?x+w-16:x+12;f(a,121,3,400,i?'f6b465':'713822',.5)}
}
function handle(x,y){
 const p=steelRamp;
 for(let j=0;j<213;j++){
  let t=j/212,b=R(8.5+7*Math.pow(t,3)+2*Math.cos(t*6.28));
  if(j>198)b=R(17*Math.sqrt(1-((j-198)/15)**2));
  let a=y+j;
  f(x-b,a,b*2+1,1,p[0]);if(b<4||j>=211)continue;
  f(x-b+2,a,2*b-3,1,p[1]);f(x-b+3,a,b*2-7,1,p[4]);f(x-b+4,a,3,1,p[6]);
  f(x+b-6,a,3,1,p[2]);f(x-1,a,3,1,p[j>136&&j<162?3:5]);
  if(j>28&&j<151)f(x-4,a,2,1,p[3]);
  if(j>151&&j<172)f(x-b+5,a,b,1,p[6])
 }
 for(let j of [7,13,168,172]){f(x-8,y+j,17,2,p[2]);f(x-7,y+j+2,14,1,p[6])}
 let Y=y+190;
 o(x,Y,9,11,p[2]);o(x,Y-1,8,10,p[5]);o(x,Y-1,7,9,p[3]);
 poly([[x,Y-8],[x+4,Y-1],[x,Y+5],[x-4,Y-1]],p[5],p[1]);
 f(x,Y-4,1,6,p[6])
}
function spoon(x,y){
 const p=steelRamp;
 handle(x,y+109);
 for(let j=0;j<115;j++){
  let t=j/114,w=R((23+6*t)*Math.sqrt(Math.max(0,1-(2*t-1)**2)));
  if(j>97)w=Math.max(w,11);
  for(let k=-w;k<=w;k++){
   let u=k/Math.max(1,w),edge=w-Math.abs(k);
   let c=p[3];
   if(u<-.43+.41*t)c=p[2];
   if(u<-.63+.39*t)c=p[1];
   if(u>.07+.31*t)c=p[4];if(u>.52-.12*t)c=p[5];
   if(t<.18-u*.09)c=p[2];if(t<.09-u*.04)c=p[4];
   if(t>.7-u*.14)c=p[4];if(t>.81-u*.05)c=p[5];if(t>.93)c=p[3];
   if(edge<=7)c=u<0?p[3]:p[2];
   if(edge<=5)c=u<0?p[6]:p[4];
   if(edge<=3)c=u<0?p[4]:p[2];
   if(edge<2||j<2)c=p[0];
   if(j>103&&Math.abs(k)<8)c=p[k<-4?6:k>3?2:4];
   put(x+k,y+j,c)
  }
 }
 for(let j=0;j<3;j++){
  ln(x-14+j,y+20,x-20+j,y+34,p[5]);ln(x+17+j,y+48,x+14+j,y+65,p[6])
 }
 o(x-9,y+18,3,4,p[6]);o(x+10,y+72,3,5,p[6]);
 f(x-16,y+91,21,2,p[6]);f(x-11,y+95,13,1,p[6])
}
function fork(x,y){
 const p=steelRamp;
 handle(x,y+126);
 for(let j=0;j<130;j++){
  let width=j<=86?R(22+j*.036):R(11+14*(1+Math.cos(Math.PI*(j-86)/42))*.5);
  for(let k=-width;k<=width;k++){
   let a=width-Math.abs(k),u=k/width;
   let c=p[u<-.7?6:u<-.3?3:u<.15?5:u<.6?4:2];
   let groove=Math.min(...[-12,0,12].map(z=>Math.abs(k-z)));
   if(j<83&&groove<3&&!(j>80&&groove>1))continue;
   if(j<83&&groove===3)c=p[0];
   if(j<84&&groove===4)c=p[2];
   if(j<83&&groove===5)c=p[6];
   if(j>=83&&j<97&&groove<2)c=p[2];
   if(j>96&&j<100)c=p[5];
   if(a<2||j<2)c=p[0];
   if(j<=3&&(groove<=4||a<=1))continue;
   put(x+k,y+j,c)
  }
 }
 f(x-16,y+102,31,2,p[6]);f(x-12,y+107,26,2,p[3])
}
function stick(x,y){
 for(let j=0;j<386;j++){
  let a=j<70?2:j<157?3:j<237?4:6;
  f(x-a,y+j,2*a+1,1,dark);
  if(j<2||j>=383)continue;
  let red=j>257;
  f(x-a+2,y+j,2*a-3,1,red?'8e2b27':'a55328');
  f(x-a+2,y+j,a,1,red?'c34131':'e48b3e');
  f(x-a+1,y+j,1,1,red?'f87a47':'ffd676');
  if(j>8&&j<49&&j%7<2)f(x-a+1,y+j,2*a-1,1,'8b4924');
 }
 for(let z of [251,258,274,357,377])tube(x-6,y+z,13,6,bronze);
 for(let z of [297,311,325])poly([[x,y+z-5],[x+3,y+z],[x,y+z+5],[x-3,y+z]],z===311?milk:gold)
}
function knife(x,y){
 const p=steelRamp;
 for(let i=0;i<221;i++){
  let b=i<30?R(25*Math.sqrt(1-((30-i)/30)**2)):25;
  let left=x-b+R(10*i/220),right=x+b-R(3*i/220);
  if(i>=158)right-=R(11*(i-158)/62);
  let w=right-left;
  f(left,y+i,w+1,1,p[0]); if(w<6||i<2)continue;
  f(left+2,y+i,w-3,1,p[2]);f(left+3,y+i,w-7,1,p[4]);
  f(left+4,y+i,3,1,p[5]);f(right-10,y+i,6,1,p[5]);f(right-5,y+i,2,1,p[6]);
  for(let j=8;j<w-9;j++){
   let t=i+j*.64;
   if(t>35&&t<138||t>158&&t<191)put(left+j,y+i,p[3]);
   if(t>70&&t<92||t>99&&t<106||t>162&&t<168)put(left+j,y+i,p[5]);
   if(j<12&&t>54&&t<154)put(left+j,y+i,p[4]);
  }
 }
 for(let j=0;j<3;j++)ln(x+13+j,y+36,x+12+j,y+123,p[6]);
 rr(x-17,y+218,34,163,11,dark);
 rr(x-14,y+220,28,157,8,'68332a');
 rr(x-13,y+220,21,155,6,'a74d2b');
 f(x-10,y+224,4,144,'d98241');f(x+8,y+222,2,149,'51252a');
 for(let j=0;j<9;j++)f(x-6+((j*17)%12),y+222+((13*j)%115),1,19,'723029',.6);
 for(let j of [246,295,345])screw(x,y+j,bronze);
 tube(x-17,y+210,34,15);tube(x-14,y+367,28,11,bronze);
}
function object(x,y,fn,low=false){
 const scene=im;im=make(110,398);fn(55,0);const a=im;im=scene;
 for(let j=0;j<a.height;j++)for(let i=0;i<a.width;i++)if(a.data[(j*a.width+i)*4+3]){
  put(x+i-55+6,y+j+6,shadowCol,.26);
  put(x+i-55+2,y+j+3,shadowCol,.23);
 }
 paste(a,x-55,y);
 if(low)for(let j=0;j<a.height;j++)for(let i=0;i<a.width;i++)if(a.data[(j*a.width+i)*4+3])put(x+i-55,y+j,deep,.115)
}
function drawer(state){
 rr(78,75,1140,594,12,'171421',.65);
 timber(68,57,1144,586);f(84,72,1112,516,dark);
 f(88,75,1104,497,'854427');f(91,80,1098,489,'ecaa5b');
 f(93,82,1094,487,'f6bb6c');grain(95,85,1090,477,true,1.4);
 const xs=[104,375,646,917];
 for(let x of xs)well(x,259);
 for(let x of [367,638,909]){
  f(x,101,4,445,'fdda92');f(x+4,108,2,432,'b4602e',.6);
  for(let y of [107,539])screw(x+2,y)
 }
 for(let x of [68,1188])timber(x,61,24,531,true);
 timber(66,54,1148,26);timber(61,568,1158,79);
 f(64,571,1150,3,'ffda88');f(76,584,1128,2,'a5532d');f(76,586,1128,2,'fac578');
 for(let x of [89,1191])screw(x,612);
 for(let x of [480,770]){
  rims(x,591,30,42,5,[[dark,2],['ffcf64',3],['aa552e',2],['cf8741',1]]);
  screw(x+15,601);screw(x+15,623)
 }
 rr(476,612,334,15,4,shadowCol,.4);tube(482,604,316,17,bronze);
 for(let x of [482,787])tube(x,600,11,25,bronze);
 sparkle(518,608);
 if(state===0)return;
 for(let a=0;a<2;a++){
  let fn=a===0?spoon:fork;
  for(let j=0;j<3;j++){
   let x=xs[a]+59+j*70,y=a===0?150:142;
   if(state==1&&j>0)continue;
   object(x+6,y+26,fn,true);
   object(x-5,y,fn);
  }
 }
 for(let j=0;j<(state===1?2:6);j++){
  let x=xs[2]+42+j*35;
  object(x-7,132,stick);object(x+7,132,stick)
 }
 for(let j=0;j<(state===1?1:3);j++)object(xs[3]+56+j*74,135,knife)
}

for(let [n,state] of ['Empty','Sample','Full'].entries()){
 for(let art of ['Rack','Tray']){
  backdrop();
  if(art==='Rack'){cabinet();upper(n);lower(n)}else drawer(n);
  let name=art+'_'+state;
  save(name+'_1x',im);
  let raw=im;im=make(1920,1080);
  const src=new Uint32Array(raw.data.buffer,raw.data.byteOffset,1280*720),dst=new Uint32Array(im.data.buffer,im.data.byteOffset,1920*1080);
  for(let y=0;y<1080;y++)for(let x=0;x<1920;x++)dst[y*1920+x]=src[Math.floor(y*2/3)*1280+Math.floor(x*2/3)];
  save(name+'_1920x1080',im)
 }
}