// From this directory run node Build.cjs PATH_TO_KITCHEN_V2 with pngjs 7.
// Reuse the native raster primitives and the six approved storage geometries.
const path=require('path'),fs=require('fs'),dest=path.resolve(process.argv[2]);
if(path.basename(dest)!=='KitchenV2')throw Error('Expected a KitchenV2 destination');
process.chdir(path.join(__dirname,'../05_StoragePlan'));

const source=fs.readFileSync('../Source/Build.cjs','utf8');
function fragment(from,to){
 const i=source.indexOf(from),j=source.indexOf(to,i+1);
 if(i<0||j<0)throw Error(from);
 return source.slice(i,j)
}
const raster=fragment('const save=', 'let tilelist=');
const kitchen=fragment("tile('Kitchen',()=>{","for(let opened of [false,true])").replace(/for\(let k=0;k<2;k\+\+\)\{let z=7\+27\*k;.*\nfront\(218,62,61,56,27,.*;/,'front(217,62,7,58,80,"4f2a25",ink);');
const doors=fragment("tile('CupboardClosed',()=>{","tile('CupboardOpen',()=>{").replace('let arr=x<216?', 'if(Math.floor((x-76)/70)===active)continue;let arr=x<216?');

const model=fs.readFileSync('Storage.js','utf8');
function part(start,end){
 const a=model.indexOf(start),b=model.indexOf(end,a+1);
 if(a<0||b<0)throw Error(start);
 return model.slice(a,b)
}
const program=[
 raster,fragment('let tilelist=', 'function render('),kitchen,part('function roll','// Actual'),

 part('function drawers','const spans').replace(/  (?:sample|tool).*\n/g,'\n')
 .replace('[236,254])div(u,65,2','[236,255])div(u,65,1').replace(' box(272,63',' }\nfunction lip(n){let z=61-n*27; box(272,63'),
 part('const spans','function wall'),part('function wall','function crop').replace(/ draw\(.*\n| if\(active===.*\n| for\(let \[l,r,h\].*\n/g,'\n').replace('/* LEAVES */',doors.replace("tile('CupboardClosed',()=>{","{").replace(/\}\);\s*$/,'}')),
 fs.readFileSync(path.join(__dirname,'Layers.js'),'utf8')
].join('\n');
for(let folder of ['Room','Close','Tiles'])fs.mkdirSync(path.join(dest,'Sprites',folder),{recursive:true});
new Function('require','fs','PNG','root','dest',program)(require,fs,require('pngjs').PNG,dest+'/Sprites/',dest);
