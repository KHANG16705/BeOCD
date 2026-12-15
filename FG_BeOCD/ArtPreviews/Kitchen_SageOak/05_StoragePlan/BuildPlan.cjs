// Derive a non-destructive concept from the native kitchen pixel renderer.
// Run node BuildPlan.cjs with pngjs 7. Only this folder receives output.
const path=require('path'),fs=require('fs');
process.chdir(__dirname);
const source=fs.readFileSync('../Source/Build.cjs','utf8');
function fragment(from,to){
 const i=source.indexOf(from),j=source.indexOf(to,i+1);
 if(i<0||j<0)throw Error(from);
 return source.slice(i,j)
}
const raster=fragment('const save=', 'let tilelist=');
const kitchen=fragment("tile('Kitchen',()=>{","for(let opened of [false,true])").replace(/for\(let k=0;k<2;k\+\+\)\{let z=7\+27\*k;.*\nfront\(218,62,61,56,27,.*;/,'front(217,62,7,58,80,"4f2a25",ink);');
const doors=fragment("tile('CupboardClosed',()=>{","tile('CupboardOpen',()=>{").replace('let arr=x<216?', 'if(Math.floor((x-76)/70)===active)continue;let arr=x<216?');
const code=[raster,kitchen,doors].join('\n');
const program=fs.readFileSync('Storage.js','utf8').replace('/* RASTER */',raster).replace('/* BODY */',kitchen).replace('/* LEAVES */',doors);
new Function('require','fs','PNG',program)(require,fs,require('pngjs').PNG);

