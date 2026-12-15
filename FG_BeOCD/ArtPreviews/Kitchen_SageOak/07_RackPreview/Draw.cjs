// From this folder, run node Draw.cjs with pngjs 7. Render original native pixels at 1280 x 720.
// Import only the same raster primitives as Kitchen V2, never execute the room build.
const fs=require('fs'),{PNG}=require('pngjs');
process.chdir(__dirname);
const source=fs.readFileSync('../Source/Build.cjs','utf8');
const core=source.slice(source.indexOf("const save="),source.indexOf("let tilelist="));
new Function("fs","PNG",core+"\n"+fs.readFileSync("Design.js","utf8"))(fs,PNG);
