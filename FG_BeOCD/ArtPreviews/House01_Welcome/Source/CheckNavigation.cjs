// Shared geometry for mouse and keyboard, in the hall's two floor axes.
const assert=require('node:assert/strict')
const hall=require('../hall.json'),cast=require('../cast.json'),{rooms}=require('../Story.vi.json')
const nav=require('./Navigation.cjs')(hall,cast)
let moves=0
function trip(level,from,to){
 const route=nav.path(level,from,to,true)
 assert.deepEqual(route.at(-1),to,'Unreachable '+to)
 let at=from
 for(const next of route){
  assert(nav.free(level,at,next),'Clip on '+at+' to '+next);at=next
 }
 return route
}
for(const [level,nodes] of nav.nodes.entries()){
 const entry=nav.stairs[level]
 const seen=new Set([nodes.get(String(entry))])
 for(const node of seen){
  assert(node)
  for(const q of node.links){
   assert(nav.free(level,node.p,q.p));seen.add(q)
  }
  for(const d of nav.directions){
   const end=nav.move(level,node.p,d.map(x=>600*x))
   assert(nav.clear(level,end)&&nav.free(level,node.p,end))
   moves++
  }
 }
 assert.equal(seen.size,nodes.size,'Disconnected walkable floor')
 const stops=Object.entries(rooms).filter(([id])=>hall.doors[id][0]===level).map(([,r])=>r.spawn)
 stops.push(entry)
 if(!level)stops.push([65,253])
 for(const a of stops)for(const b of stops)trip(level,a,b)
}
for(const [level,start,delta,stop] of [
 [0,[120,160],[-200,0],[62,160]],[0,[120,216],[-200,0],[58,216]],
 [0,[476,130],[0,-300],[476,63]],[0,[300,200],[0,-300],[300,123]],
 [1,[300,200],[0,-300],[300,156]],[1,[480,180],[0,-300],[480,62]],
 [1,[120,180],[-200,0],[62,180]],[1,[62,180],[-10,20],[62,200]]
]){
 assert.deepEqual(nav.move(level,start,delta),stop)
 trip(level,stop,nav.stairs[level])
}
assert(!nav.clear(0,[448,40])&&!nav.clear(1,[455,40]))
assert(nav.clear(0,[62,160])&&nav.clear(0,[64,160]))
assert(!nav.free(0,[48,96],[48,240]))
assert(trip(0,[48,96],[48,240]).some(p=>p[0]>=62))
assert.deepEqual(nav.path(0,[65,253],[30,150],true),[])
assert(nav.inFront(0,[176,48],'StairFlight'))
assert(!nav.inFront(0,[300,123],'StairFlight'))
console.log('PASS connected floor nodes',nav.nodes.map(m=>m.size),moves,'swept moves, 7 blockers, edges, slide, detour and doors')
