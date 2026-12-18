// Package the storyboard as a standalone offline prototype. No CDN or local server.
const fs=require('fs'),path=require('path'),root=path.join(__dirname,'..')
const read=p=>fs.readFileSync(path.join(root,p))
const hall=JSON.parse(read('hall.json')),story=JSON.parse(read('Story.vi.json')),cast=JSON.parse(read('cast.json'))
const png={}
function add(key,p){png[key]='data:image/png;base64,'+read(p).toString('base64')}
for(let f of fs.readdirSync(path.join(root,'Sprites')))if(f.endsWith('.png'))add(f.slice(0,-4),'Sprites/'+f)
for(let [key,info] of Object.entries(story.rooms)){
 add(key+'Before','../'+info.before+'.png')
 add(key+'After','../'+info.after+'.png')
}
const html=read('Source/Preview.html').toString()
 .replace('__NAVIGATION__',()=>require('./Navigation.cjs').toString())
 .replace('__DATA__',()=>JSON.stringify({hall,story,cast,png}))
fs.writeFileSync(path.join(root,'BeOCD_House01.html'),html)
