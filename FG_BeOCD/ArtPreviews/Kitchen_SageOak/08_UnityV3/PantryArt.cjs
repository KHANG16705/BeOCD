// Original front-facing pixel art for the kitchen close-up. Run with pngjs 7.
// node PantryArt.cjs <output directory>  (writes only the seven close-up sprites)
const fs = require('fs'), path = require('path'), { PNG } = require('pngjs')
const out = process.argv[2]
if (!out) throw Error('Supply a Close directory')
fs.mkdirSync(out, { recursive: true })
const ink = '45252a', dark = '663226', gold = 'ffbe52', white = 'fff9d9'
let im
function start(width, height) { im = new PNG({width, height}) }
function save(id) { fs.writeFileSync(path.join(out, id + '.png'), PNG.sync.write(im)) }
function fill(x, y, w, h, color) {
  const rgb = parseInt(color, 16)
  for (let j=y; j<y+h; j++) for (let i=x; i<x+w; i++) {
    if (i<0 || i>=im.width || j<0 || j>=im.height) throw Error([x,y,w,h])
    im.data.writeUInt32BE(rgb*256+255, (j*im.width+i)*4)
  }
}
const dot = (x,y,c) => fill(x,y,1,1,c)
function round(x,y,w,h,c,r=1) {
  fill(x+r,y,w-2*r,h,c)
  fill(x,y+r,w,h-2*r,c)
  if (r>1) fill(x+1,y+1,w-2,h-2,c)
}
function band(x,y,w,h,shade,base,shine) {
  round(x,y,w,h,ink)
  fill(x+1,y+1,w-2,h-2,shade)
  fill(x+1,y+1,w-4,h-3,base)
  fill(x+2,y+1,w-6,1,shine)
  fill(x+2,y+2,1,h-4,shine)
}
function glint(x,y,c) {
  fill(x-2,y,5,1,c); fill(x,y-2,1,5,c)
}
// Tiny pack lettering at the same pixel pitch as the rest of the artwork.
const glyph = {
  M:[17,27,21,21,17,17,17], A:[14,17,17,31,17,17,17],
  N:[17,25,25,21,19,19,17], G:[15,16,16,23,17,17,15],
  B:[30,17,17,30,17,17,30], O:[14,17,17,17,17,17,14],
  C:[15,16,16,16,16,16,15], I:[31,4,4,4,4,4,31], Y:[17,17,10,4,4,4,4]
}
function name(text,x,y,c) {
  for (const l of text) {
    if (l===' ') { x+=4; continue }
    glyph[l].forEach((bits,j) => {
      for(let i=0;i<5;i++) if(bits&(16>>i)) dot(x+i,y+j,c)
    })
    x+=6
  }
}
function carton(foil) {
  start(144,22)
  const [deep,main,mid,lit] = foil ? ['28354d','354d78','58719b','9fbbd9'] :
    ['174446','21635f','329082','79c7ad']
  round(0,0,144,22,ink)
  fill(1,1,142,20,deep)
  fill(1,1,140,17,main)
  fill(1,1,140,3,mid); fill(2,1,139,1,lit)
  fill(1,4,2,14,mid); fill(4,4,1,13,deep)
  fill(1,18,140,1,lit); fill(141,2,1,17,ink)
  fill(5,5,1,11,lit)
  for (let y=0;y<14;y++) {
    const x=98-Math.floor(y*.7)
    fill(x,4+y,138-x,1,foil?'cadae0':'f6dd9c')
    fill(x,4+y,2,1,foil?'87a4be':'e8ad56')
    fill(x+4,4+y,2,1,white)
  }
  // Illustration of the roll, its hollow cardboard core and the sheet.
  fill(103,13,28,4,foil?'8092ad':'8bcab4')
  fill(105,14,24,2,foil?'f8fbff':'dbf7d9')
  round(106,6,26,9,deep,2); round(107,7,24,7,foil?'8197ae':'66a69b',2)
  fill(109,7,18,5,foil?'c3d6e5':'b3e2d0'); fill(110,8,17,1,white)
  for(let j=0;j<6;j++) fill(116-(j>>1),7+j,2,1,'f5fff7')
  round(124,6,9,9,deep,2); round(125,7,7,7,white,2)
  round(127,9,4,4,'92623a'); fill(128,10,2,2,dark)
  if (foil) {
    glint(17,10,white); glint(25,13,lit); glint(134,6,white)
    name('GIAY BAC',37,8,white)
    dot(51,6,white); dot(50,7,white); dot(52,7,white)
    dot(53,5,white); dot(54,4,white); fill(73,16,2,1,white)
  } else {
    round(12,9,13,7,'da6034',2); fill(14,9,8,4,'ff9254')
    fill(16,7,6,2,'a1cd53'); fill(18,5,2,4,'d0ed7a'); dot(15,10,white)
    name('MANG BOC',37,8,white)
    dot(44,5,white); dot(45,6,white); fill(73,16,2,1,white)
  }
  fill(81,8,2,7,lit)
  for(let x=7;x<137;x+=6) fill(x,19,2,1,mid)
  save(foil?'KV_05':'KV_01')
}
function spiceSet() {
  start(96,56)
  // Low tray with a continuous oak plinth.
  band(1,34,94,20,'733821','aa5428','ed9145')
  fill(4,37,87,9,'4f2923')
  // Warm walnut pepper mill.
  band(9,14,15,29,'814022','b7602e','ec9651')
  band(7,3,19,14,'7a3925','b75b29','ef9b4e')
  band(14,0,6,5,'ac6731',gold,white)
  band(7,15,19,5,'7d321e','b56a32',gold)
  band(8,20,17,5,'884326','dd8141','f8c461')
  band(6,29,21,14,'824324','c26a30','fda959')
  fill(13,5,4,2,'ffe691'); fill(20,8,3,5,'9b4626')
  // Two glass shakers.
  for(const [x,y,base,dim,cap] of [[29,16,'fff1cd','c8b89c','79999c'],[51,12,'db6940','a0402d','c68a45']]) {
    band(x,y+5,19,38-y,'769697','b8caca',white)
    fill(x+2,y+11,15,27-y,dim); fill(x+2,y+10,12,26-y,base)
    fill(x+3,y+9,2,11,white); fill(x+6,y+10,1,4,white)
    band(x+1,y,17,9,'575357',cap,'fee8b4')
    for(let k=0;k<3;k++)fill(x+5+k*3,y+2,2,1,ink)
    for(let k=0;k<3;k++)dot(x+9+k*2,y+13+k,dim)
  }
  // Amber oil cruet, gold collar and curved spout.
  band(78,4,9,15,'99572a','e9a749','ffedac')
  fill(79,0,12,3,ink); fill(80,1,10,1,white); fill(79,2,5,3,ink); fill(80,2,2,3,'dab880')
  band(76,7,13,6,'964523',gold,white)
  round(73,16,19,27,ink,2); round(74,17,17,25,'aa521d',2)
  fill(75,18,12,19,'e98a1b'); fill(75,20,9,15,'ffb62c')
  fill(77,19,2,10,'ffec8c'); fill(77,19,2,3,white); fill(88,19,1,17,'d77e22')
  // Front slat, brass pins and recessed handhold.
  band(0,38,96,16,'873e23','c87537','ffc265')
  fill(2,41,90,3,'dd8742'); fill(4,50,88,1,'a9562c')
  for(const [x,y,w] of [[8,47,8],[16,42,11],[23,48,6],[62,42,10],[72,48,12],[77,45,4]]) fill(x,y,w,1,'b36232')
  round(32,42,32,8,'ffb65b',2); round(32,41,32,8,'8c432a',2)
  round(33,42,30,6,ink,2); fill(36,46,24,1,'663421')
  for(const x of [5,87]) {round(x,44,4,4,dark);fill(x+1,45,2,2,gold);dot(x+1,45,white)}
  fill(2,53,92,3,ink); fill(4,53,88,1,'8e4631')
  save('KT_14')
}
function smallJar(id, glass, food, shaded, lid) {
  start(36,36)
  band(6,4,24,8,shaded,glass,white)
  round(1,9,34,27,ink,2);round(2,10,32,25,'819695',2)
  round(3,10,29,23,glass,2)
  fill(4,15,27,17,shaded);fill(4,14,24,17,food)
  round(9,17,18,11,white,2)
  if(id==='KT_26') {
    for(const [x,y] of [[13,22],[18,22],[16,18]]) band(x,y,6,6,'9bb4b6','d6e0d7','ffffff')
  } else if(id==='KT_18') {
    round(13,19,5,4,'859438');round(19,18,5,5,'5d823b');fill(17,22,3,2,'718337');fill(18,23,1,3,'59622a')
  } else {
    round(13,22,8,3,'d34124');fill(20,20,3,4,'e76431');fill(22,19,2,2,'53853d');dot(12,21,'be3222')
  }
  fill(5,12,2,11,white);fill(5,25,2,3,white);fill(29,13,1,8,'f7eda2')
  band(4,0,28,9,shaded,lid,'ffe8a9')
  for(let k=7;k<30;k+=4)fill(k,4,1,3,shaded)
  save(id)
}
function sauce(){
  start(28,62)
  band(8,3,12,23,'7c4738','b36c48','ffcf7d')
  band(6,0,16,9,'9f3526','e95530','ffbf76')
  band(5,17,18,12,'8d4820','ab5b24','ffc679')
  band(1,22,26,40,'69311f','9a4320','e38941')
  band(2,30,24,21,'aa542e','f4d383','fff3ab')
  fill(4,33,20,3,'c84729');fill(4,46,20,2,'c84729')
  round(8,38,10,6,'477984',2); fill(18,39,3,4,'477984');dot(10,40,white)
  fill(4,24,2,5,'ffdd91');fill(4,52,1,7,'e89548')
  save('KT_25')
}
carton(false)
carton(true)
spiceSet()
smallJar('KT_26','e1eee0','fff5d7','c3ac89','cc7939')
smallJar('KT_18','8aafa1','5e7844','475733','6f9660')
smallJar('KT_28','f1c799','e97538','a83826','d74a26')
sauce()
