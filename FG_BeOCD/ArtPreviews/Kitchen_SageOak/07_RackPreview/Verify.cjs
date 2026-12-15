const fs=require('fs'),{PNG}=require('pngjs'),assert=require('node:assert/strict');
process.chdir(__dirname);
new Function(fs.readFileSync('Review.html','utf8').split('<script>')[1].split('</script>')[0]);
const pixels=(path,w,h)=>{
 let a=PNG.sync.read(fs.readFileSync(path+'.png'));
 assert.equal(a.width,w);assert.equal(a.height,h);
 return new Uint32Array(a.data.buffer,a.data.byteOffset,w*h)
};
for(let kind of ['Rack','Tray']){
 const frames=['Empty','Sample','Full'].map(s=>{
  let base=kind+'_'+s;
  const a=pixels(base+'_1x',1280,720),b=pixels(base+'_1920x1080',1920,1080);
  for(let y=0;y<1080;y++)for(let x=0;x<1920;x++)if(b[1920*y+x]!==a[1280*Math.floor(y*2/3)+Math.floor(x*2/3)])throw Error(base);
  return a
 });
 let [e,s,f]=frames,changed=0,sample=0,altered=0;
 for(let i=0;i<e.length;i++){
  let x=i%1280,y=Math.floor(i/1280);
  if(s[i]!=e[i]){sample++;if(s[i]!==f[i])altered++}
  if(f[i]!=e[i]){
   changed++;
   assert(kind==='Rack'?x>=220&&x<1050&&y>75&&y<610:x>=120&&x<1159&&y>113&&y<539);
  }
 }
 console.log({kind,sample,changed,altered});
 assert(changed>sample&&sample>0);assert.equal(altered,0)
}
console.log('All 12 native / nearest-neighbor PNGs verified.');