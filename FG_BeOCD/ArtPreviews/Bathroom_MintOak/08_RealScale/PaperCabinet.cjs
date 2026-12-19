// Bathroom wall cabinet. Run with Node + pngjs 7 and a separate output directory.
// The pivot is the upper back left corner. U runs along the wall, V toward the room.
const { PNG } = require('pngjs')
const fs = require('fs'), path = require('path')
const out = process.argv[2]
if (!out) throw Error('Supply an export folder')
fs.mkdirSync(out, { recursive: true })
const ink='582f25', dark='77391e', oak='ca7332', light='f5ab54', sun='ffda85'
const x0=850, y0=208
const X=(u,v)=>672+u-v
const Y=(u,v,z)=>318+Math.floor((u+v)/2)-z
const front=(x,z)=>Y(x-672+24,24,z)
function render(open) {
  const im=new PNG({width:86,height:116})
  function dot(x,y,color,a=255) {
    x-=x0; y-=y0
    if(x<0 || y<0 || x>=im.width || y>=im.height)throw Error([x,y])
    im.data.writeUInt32BE(parseInt(color,16)*256+a, (y*im.width+x)*4)
  }
  function column(x,y,h,c,a) {for (let j=0;j<h;j++)dot(x,y+j,c,a)}
  // Ambient shadow where the two boards meet the wall.
  for(let x=858;x<=932;x++) {
    const along=Math.min(24,Math.max(0,932-x))
    const y=front(x,140)-24+along
    column(x,y,4,'53453c',55)
    if(x>928) column(x,y-67,67,'53453c',x===932?26:55)
  }
  // Outer faces and end grain. Both diagonals advance in two-pixel runs.
  for(let x=852;x<=928;x++){
    const start=x<876?Y(204,876-x,210):Y(x-672,0,210)
    const end=x<904?front(x,210):Y(256,928-x,210)
    column(x,start,end-start+1,light)
    dot(x,start,ink)
    if(end-start>3)dot(x,start+1,'ffc365')
    if(end-start>6)dot(x,end-2,'ffb34d')
    if(end-start>1)dot(x,end-1,sun)
    let side=x>=904
    column(x,end,71,side?'ac5727':oak)
    dot(x,end,side?dark:'934620')
    dot(x,end+70,ink)
    if(side) {
      column(x,end+1,3,'924722')
      if(x%7===2) column(x,end+12,26,'b9612c')
      if(x%9===1) column(x,end+43,14,'9f4a23')
      if(x===928 || x===904)column(x,end,71,ink)
      if(x===905)column(x,end+1,68,'d78134')
    }
  }
  for(let i=0;i<16;i++){
    const u=210+(i*17)%34, v=4+(i*7)%16
    for(let j=0;j<3+i%4;j++)dot(X(u+j,v),Y(u+j,v,210),i%2?'e79641':'ffbb5e')
  }
  // Open bays. The back is parallel to the wall and the deck is horizontal.
  for(let x=852;x<904;x++) {
    const top=front(x,210)
    if(x===852)column(x,top,71,ink)
    if(x===853)column(x,top+1,68,'ec9748')
    if(x===903)column(x,top+1,68,'873d20')
    if(x<855 || x>900)continue
    for(const [roof,z] of [[206,174],[170,144]]){
      const ceiling=front(x,roof),lip=front(x,z)
      const depth=Math.min(x-855,21)
      const back=lip-depth
      column(x,ceiling,lip-ceiling,x<876?'8d4526':'814022')
      if(x>=876 && (x-876)%12===0) column(x,ceiling,back-ceiling,'76391e')
      if(x<876)column(x,ceiling,lip-ceiling,'985127')
      if(x===876)column(x,ceiling,back-ceiling,'5b3024')
      column(x,back,depth,'bf692f')
      if(depth>0)dot(x,back,dark)
      if(depth>4)dot(x,back+1,'ad5828')
      if(depth>8)dot(x,lip-4,'d47b37')
      column(x,ceiling,2,ink)
      column(x,ceiling+2,2,'71331e')
      if(x===855 || x===900)column(x,ceiling,lip-ceiling,ink)
      dot(x,lip-1,'d78039')
      dot(x,lip,'ffc46a');dot(x,lip+1,'ec9744')
      dot(x,lip+2,'b46229');dot(x,lip+3,'8c4422')
    }
  }
  // A framed panel on two real hinges. The open leaf pivots past 90 degrees.
  const left=open?903:854, width=open?27:49
  const panelY=i=>open?front(903,207)+Math.floor(i*31/26):front(left+i,207)
  for(let i=0;i<width;i++){
    const x=left+i,y=panelY(i), edge=Math.min(i,width-1-i)
    if(open){column(x+2,y-1,35,ink);column(x+1,y-1,35,'d8873a')}
    column(x,y,34,ink)
    if(!edge) continue
    column(x,y+1,32,open?'bf6b30':'dc8338')
    dot(x,y+1,sun);dot(x,y+2,light);dot(x,y+32,'9c4b22')
    if(edge===1)column(x,y+2,30,open?'f0a652':'ffba5c')
    if(i===width-2)column(x,y+2,30,dark)
    const rail=open?3:5
    if(edge>=rail) {
      column(x,y+5,24,'8a401f')
      dot(x,y+29,'fbb85e')
      if(edge>rail){
        column(x,y+7,21,open?'d8833a':'ee9a48')
        dot(x,y+27,light)
        if(i%9===0)column(x,y+13,6,open?'d07934':'e78e3b')
        if(i===rail+1)column(x,y+7,21,'c36a2a')
      }
    }
  }
  for(let y of [254,275]){
    column(902,y,5,ink);column(903,y,5,'ffc359');column(904,y,5,dark)
    dot(903,y+1,'fff1ba')
  }
  if(!open){
    const bx=862,by=front(bx,190)
    for(let y=-3;y<=3;y++)for(let x=-3;x<=3;x++){
      const d=x*x+y*y
      if(d<=10)dot(bx+x,by+y,d>6?ink:x+y>1?'bb631f':'ffbc36')
    }
    dot(bx-1,by-1,'ffffb5');dot(bx,by-1,'fff187')
  }
  const file=open?'FIX_1_Open.png':'FIX_1_Wall.png'
  fs.writeFileSync(path.join(out,file),PNG.sync.write(im))
}
render(false)
render(true)
