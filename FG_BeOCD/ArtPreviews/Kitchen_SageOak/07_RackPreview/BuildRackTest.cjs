// From this folder, run node BuildRackTest.cjs with pngjs 7. Render original native pixels at 1280 x 720.
// Import only the same raster primitives as Kitchen V2, never execute the room build.
const fs=require('fs'),{PNG}=require('pngjs');
process.chdir(__dirname);
const source=fs.readFileSync('../Source/Build.cjs','utf8');
const core=source.slice(source.indexOf("const save="),source.indexOf("let tilelist="));
const art=fs.readFileSync('Design.js','utf8').split('const steelRamp=')[0];
const layers={};
// Render only the support bars in front of the moving ceramics.
const frontUpper=art.slice(art.indexOf('  for(let [x,w] of [[222,'),art.indexOf(' timber(681,71'));
const frontLower=art.slice(art.indexOf('  for(let i=0;i<=6;i++){\n   let x=first-step/2+step*i;\n   prong(x,base'),art.indexOf('  sparkle(begin+34,602)'));
if(!frontUpper.includes('tube(')||!frontLower.includes('prong('))throw Error('Check rail geometry');
const render=`
contact=()=>{};
function layer(name,w,h,fn){
 im=make(w,h);fn();layers[name]='data:image/png;base64,'+PNG.sync.write(im).toString('base64')
}
layer('empty',1280,720,()=>{backdrop();cabinet();upper(0);lower(0)});
layer('front',1280,720,()=>{
 for(let row=0;row<2;row++){let y=183+row*120;
 ${frontUpper}
 for(let g=0;g<2;g++){
 const first=g?684:242,step=g?60:68,begin=first-28,end=first+step*5+(g?64:74),w=end-begin,base=600;
 ${frontLower}
 sparkle(begin+34,602)
 }
});
layer('blue',152,100,()=>bowl(76,93,0));
layer('green',152,100,()=>bowl(76,93,1));
layer('cup',152,114,()=>mug(61,108,0));
for(let small of [false,true]){
 const type=small?'small':'large';
 layer(type,120,224,()=>dish(40,218,small));
 // Plates lie flat until the pointer enters a compatible free channel.
 layer(type+'Flat',224,140,()=>{
  const x=112,y=65,w=small?76:105,h=small?38:52;
  for(let [dx,dy,c] of [[0,10,dark],[2,8,'ae7957'],[0,0,dark],[3,0,milk],[7,0,small?'ce7e19':'304b91'],[11,0,milk],[24,0,'deb68d'],[28,0,'fff5db']])o(x,y+dy,w-dx,h-R(dx*.51),c);
  if(small){
   o(112,67,20,12,'d66d21');o(112,65,18,11,'ffab32');o(119,61,5,2,iv);
   o(103,52,10,3,'579451');o(118,51,6,3,'7eae4f');
  }else{
   for(let i of [-1,1]){
    ln(x,y+16,x+i*18,y-10,'50783e');o(x+i*17,y+2,7,3,'679953');
    for(let j of [-1,0,1])o(x+i*17+j*6,y-10+j*3,5,3,'385fa9')
   }
  }
 })
}
`;
new Function('fs','PNG','layers',core+'\n'+art+'\n'+render)(fs,PNG,layers);
const page=fs.readFileSync('RackTest.template.html','utf8').replace('/*IMAGES*/{}',JSON.stringify(layers));
fs.writeFileSync('RackTest.html',page);
