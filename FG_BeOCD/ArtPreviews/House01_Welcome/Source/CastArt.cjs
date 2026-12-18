// House 01. Same scale, foot registration and portrait grid for the whole cast.
module.exports=function buildCast({make,set,put,rect,poly,line,oval,paste,save}){
 const K='37222a',peach='ffb982',sun='ffdfac'
 const workers=require('./Workers.cjs')({make,set,put,rect,line,poly,oval})
 const directions=['SE','SW','NE','NW']
 const canvas=(w,h)=>{const f=make(w,h);set(f);return f}
 const figure=workers.person
 const meta={frame:[96,128],feet:[48,120],direction:directions,states:['Idle','Walk','CarryWalk'],columns:4,rows:12,ppu:128}
 meta.height=96
 meta.headHeight=38
 meta.footprint=[32,32]
 const cast={},portraits={}
 const variants={An:['neutral','wink'],Nhi:['neutral','wink'],Lan:['neutral','concern','warm'],Minh:['neutral','concern','warm']}
 for(const [name,moods] of Object.entries(variants)){
  for(const mood of moods){
   const portrait=workers.portrait(name,mood)
   portraits[name+'_'+mood]=portrait
   save('Sprites/'+name+'_'+mood,portrait)
  }
 }
 meta.portraits=variants
 meta.portraitSizes={An:[96,102],Nhi:[96,102],Lan:[96,102],Minh:[96,102]}
 const overview=canvas(912,476)
 rect(0,0,912,476,'292731')
 for(const [i,key] of ['An_neutral','Nhi_neutral','Lan_neutral','Minh_neutral','Lan_concern','Minh_concern','An_wink','Nhi_wink'].entries()){
  const x=18+i%4*228,y=17+Math.floor(i/4)*238
  rect(x-3,y-3,198,210,'99502f');rect(x-1,y-1,194,206,i>=6?'ffc975':'f4dbb6')
  paste(portraits[key],x,y,192/portraits[key].width)
 }
 save('Proof/Portraits',overview)
 for(let name of ['An','Nhi']){
  const sheet=canvas(384,1536)
  for(const [k,pose] of meta.states.entries())for(let d=0;d<4;d++)for(let j=0;j<4;j++){
   const sprite=figure(name,d,pose,j)
   set(sheet);paste(sprite,96*j,(k*4+d)*128)
  }
  save('Sprites/'+name,sheet)
 }
 for(const [who,dir] of [['Lan',1],['Minh',0]]){
  const sprite=figure(who,dir)
  save('Sprites/'+who,sprite);cast[who]=sprite
 }
 const bride=figure('Lan',0,'Hug'),groom=figure('Minh',1,'Hug')
 const hug=canvas(144,128)
 paste(groom,44,-4);paste(bride,5,1)
 // Layer sleeves and arms over both outfits.
 poly([[102,64],[108,67],[107,76],[101,80],[80,85],[76,80],[94,73],[96,66]],'497691',K)
 poly([[98,74],[105,77],[99,83],[94,78]],'638eaa',K)
 poly([[97,77],[99,82],[91,86],[70,86],[67,82],[70,79],[85,81]],peach,K)
 poly([[37,68],[32,72],[33,79],[45,87],[55,86],[55,79],[45,75],[43,69]],'e36842',K)
 poly([[45,78],[49,76],[57,81],[75,78],[81,76],[84,79],[83,83],[78,85],[55,88],[46,84]],peach,K)
 line([53,82],[71,80],sun)
 save('Sprites/Hug',hug)
 const plate=canvas(960,400)
 rect(0,0,960,400,'292731')
 for(let k=0;k<2;k++){
  let name=['An','Nhi'][k]
  for(let i=0;i<4;i++)for(let kind of [0,1]){
   const sprite=figure(name,i,kind?'Walk':'Idle')
   set(plate);paste(sprite,33+112*(i+4*kind),k*132)
  }
 }
 for(let [i,name] of ['An','Nhi'].entries()){
  const sprite=figure(name,i,'CarryWalk',1)
  set(plate);paste(sprite,104+i*119,264)
 }
 paste(cast.Lan,390,264);paste(cast.Minh,512,264);paste(hug,687,264)
 save('Proof/Cast',plate)
 return meta
}
