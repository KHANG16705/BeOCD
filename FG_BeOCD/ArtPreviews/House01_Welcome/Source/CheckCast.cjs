// Native atlas bounds and screenshot checks. Run as part of Check.cjs.
const assert=require('node:assert/strict'),fs=require('fs'),{PNG}=require('pngjs'),path=require('path')
const root=path.resolve(__dirname,'..'),read=p=>fs.readFileSync(path.join(root,p))
const png=p=>PNG.sync.read(read(p+'.png'))
const {frame:[w,h],feet:[fx,fy],columns,rows}=JSON.parse(read('cast.json'))
function checkSheet(key){
 const img=png('Sprites/'+key)
 assert.equal(img.width,columns*w)
 assert.equal(img.height,rows*h)
 let palette=new Set()
 for(let row=0;row<rows;row++)for(let col=0;col<columns;col++){
  let count=0,low=0
  for(let y=0;y<h;y++)for(let x=0;x<w;x++){
   const value=img.data.readUInt32BE(((row*h+y)*img.width+col*w+x)*4)
   if(!(value&255))continue
   assert.equal(value&255,255,'Soft edge in '+key)
   assert(x>0&&x<w-1&&y>0&&y<h-1,'Clipped frame '+key+' '+row+' '+col)
   count++;low=y;palette.add(value)
  }
  assert(count>1800&&Math.abs(low-fy)<=6,'Empty or misaligned frame')
 }
 assert(palette.size<=64)
 console.log(key,rows*columns,'frames,',palette.size,'opaque colours')
 return img
}
function checkShot(img,name,scale){
 const shot=png('Proof/'+name)
 assert.equal(shot.width,1280*scale)
 assert.equal(shot.height,720*scale)
 // Intro ends at P(65,253) in the foyer, facing SE. Every interior pixel must survive.
 let best=Infinity
 for(let col=0;col<columns;col++){
  let miss=0
  for(let y=0;y<h;y++)for(let x=0;x<w;x++){
   const c=img.data.readUInt32BE((y*img.width+col*w+x)*4)
   if(!(c&255))continue
   let sx=Math.floor((356-fx+x+.5)*scale),sy=Math.floor((418-fy+y+.5)*scale)
   if(shot.data.readUInt32BE((sy*shot.width+sx)*4)!==c)miss++
  }
  best=Math.min(best,miss)
 }
 assert.equal(best,0,name+' resampled foreground pixels')
}
module.exports=async browser=>{
 const nhi=checkSheet('Nhi'),an=checkSheet('An')
 checkShot(nhi,'05_Hall',1);checkShot(nhi,'Hall_1920x1080',1.5)
 checkShot(an,'An_Hall',1);checkShot(an,'An_Hall_1920x1080',1.5)
 // Four unscaled crops from the actual room dialogue screenshots.
 const shots=await browser.newPage({viewport:{width:912,height:700}})
 const rooms=[['Living','Phòng khách',604,174],['Kitchen','Phòng bếp',264,210],
              ['Bedroom','Phòng ngủ',108,300],['Bath','Phòng tắm',305,168]]
 await shots.evaluate(async rooms=>{
  const c=document.createElement('canvas');c.width=912;c.height=700
  document.body.style.margin='0';document.body.appendChild(c)
  const g=c.getContext('2d');g.imageSmoothingEnabled=false
  g.fillStyle='#292731';g.fillRect(0,0,c.width,c.height)
  for(const [i,[name,title,sx,sy,url]] of rooms.entries()){
   const img=new Image();img.src=url;await img.decode()
   const x=16+(i%2)*448,y=54+Math.floor(i/2)*342
   g.fillStyle='#efac64';g.font='bold 15px Tahoma';g.fillText('0'+(i+1),x,y-16)
   g.fillStyle='#ffe9c8';g.font='bold 18px Tahoma';g.fillText(title,x+32,y-16)
   g.drawImage(img,sx,sy,432,284,x,y,432,284)
  }
 },rooms.map(a=>[...a,'data:image/png;base64,'+read('Proof/'+a[0]+'_entry.png').toString('base64')]))
 await shots.screenshot({path:path.join(root,'Proof/RoomEntries_1x.png')});await shots.close()
 // Review exactly the hall and portrait assets used by the standalone build.
 const proof=await browser.newPage()
 const keys=['Proof/An_Hall','Proof/05_Hall','Sprites/An_neutral','Sprites/Nhi_neutral','Sprites/An_wink','Sprites/Nhi_wink','Sprites/An','Sprites/Nhi']
 const faces=await proof.evaluate(async urls=>{
  const images=await Promise.all(urls.map(async url=>{const im=new Image();im.src=url;await im.decode();return im}))
  const c=document.createElement('canvas');c.width=874;c.height=516
  const g=c.getContext('2d');g.imageSmoothingEnabled=false
  g.fillStyle='#292731';g.fillRect(0,0,c.width,c.height)
  g.textAlign='center';g.font='bold 18px Tahoma'
  for(let i=0;i<3;i++){
   const x=94+i*256
   g.fillStyle=i===2?'#ffc571':'#ffe9c8'
   g.fillText(['Trong sảnh','Khi nói chuyện','Khi qua màn'][i],x+114,36)
   for(let j=0;j<2;j++){
    const y=58+j*224
    if(!i){g.fillStyle='#a8d4b6';g.fillText(j?'Nhi':'An',49,y+109)}
    g.fillStyle='#643829';g.fillRect(x-3,y-3,234,210)
    g.fillStyle=i===2?'#f5bd70':'#f4dbb6';g.fillRect(x,y,228,204)
    if(!i)g.drawImage(images[j],300,310,114,102,x,y,228,204)
    else g.drawImage(images[2*i+j],x+18,y,192,204)
   }
  }
  const expressions=c.toDataURL('image/png')
  c.width=1176;c.height=456
  g.imageSmoothingEnabled=false
  g.fillStyle='#272531';g.fillRect(0,0,c.width,c.height)
  for(let j=0;j<2;j++){
   const x=16+j*580,accent=j?'#efad54':'#92b9d1'
   g.fillStyle=j?'#4b3532':'#2c4145';g.fillRect(x,16,564,424)
   g.fillStyle=accent;g.fillRect(x,16,564,4)
   g.fillStyle='#f3d4a0';g.fillRect(x+28,82,192,204)
   g.drawImage(images[2+j],x+28,82,192,204)
   g.fillStyle=accent;g.font='bold 16px Tahoma';g.fillText('BeOCD    /    0'+(j+1),x+28,58)
   g.fillStyle='#fff1cb';g.font='bold 36px Tahoma';g.fillText(j?'Nhi':'An',x+28,337)
   g.fillStyle='#ffe1b8';g.font='16px Tahoma';g.fillText(j?'Búi tóc, khăn vàng':'Tóc ngắn, khăn xanh',x+28,368)
   const sprites=images[j+6]
   for(let k=0;k<2;k++){
    const cx=x+(k?465:305),cy=390
    g.fillStyle='#221f2860';g.beginPath();g.ellipse(cx,cy,57,19,0,0,Math.PI*2);g.fill()
    g.drawImage(sprites,0,k?256:0,96,128,cx-144,cy-360,288,384)
   }
  }
  return [expressions,c.toDataURL('image/png')]
 },keys.map(n=>'data:image/png;base64,'+read(n+'.png').toString('base64')))
 for(const [i,file] of ['Expressions','WorkerPair'].entries())
  fs.writeFileSync(path.join(root,'Proof/'+file+'.png'),Buffer.from(faces[i].split(',')[1],'base64'))
 await proof.close()
 // Legacy sprites are optional, used only for the separate visual comparison.
 const paths=['Male','Female'].map(s=>'../../../Assets/_Game/Sprites/Characters/Player_'+s+'_4Dir_Sheet.png')
 if(!paths.every(file=>fs.existsSync(path.join(root,file))))return
 const page=await browser.newPage({viewport:{width:960,height:420}})
 const pics=['Proof/Ground_1x.png',...paths,'Sprites/An.png','Sprites/Nhi.png'].map(file=>'data:image/png;base64,'+read(file).toString('base64'))
 const url=await page.evaluate(async urls=>{
  const [room,...art]=await Promise.all(urls.map(src=>{let i=new Image();i.src=src;return i.decode().then(()=>i)}))
  let c=document.createElement('canvas');c.width=960;c.height=420
  let g=c.getContext('2d');g.imageSmoothingEnabled=false
  g.fillStyle='#292731';g.fillRect(0,0,960,420)
  g.textAlign='center';g.font='bold 19px Tahoma'
  for(let j=0;j<2;j++){
   let x=12+j*474
   g.fillStyle=j?'#a9e3c2':'#ffe1ae'
   g.fillText(j?'BẢN MỚI   ·   96 × 128':'BẢN CŨ   ·   48 × 64',x+231,34)
   g.drawImage(room,293,265,231,161,x,53,462,322)
   for(let k=0;k<2;k++){
    let cx=x+128+k*202,cy=53+262+k*42
    g.fillStyle='#40233051';g.beginPath();g.ellipse(cx,cy-4,44,16,0,0,7);g.fill()
    g.drawImage(art[j*2+k],0,k*(j?128:64),j?96:48,j?128:64,cx-96,cy-240,192,256)
   }
  }
  g.fillStyle='#eddbb7';g.font='16px Tahoma';g.fillText('An và Nhi   •   Cùng vị trí, cùng tỷ lệ hiển thị   •   Chi tiết phóng 2×',480,403)
  return c.toDataURL('image/png')
 },pics)
 fs.writeFileSync(path.join(root,'Proof/Characters_Comparison.png'),Buffer.from(url.split(',')[1],'base64'))
 await page.close()
}
