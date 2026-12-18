// This pure function is embedded verbatim in the offline demo and exercised by Node.
module.exports=function navigation(hall,cast){
 const {wall,step,stairs,obstacles}=hall.navigation
 const [ru,rv]=cast.footprint.map(d=>d/2)
 const bounds=[wall+ru,wall+rv,hall.width-ru,hall.depth-rv]
 const levels=obstacles.map(list=>list.map(([name,u,v,right,bottom])=>[name,u-ru,v-rv,right+ru,bottom+rv]))
 const directions=[[1,0],[0,1],[0,-1],[-1,0]]
 const inBounds=([u,v])=>u>=bounds[0]&&v>=bounds[1]&&u<=bounds[2]&&v<=bounds[3]
 function clear(level,[u,v]){
  return inBounds([u,v])&&!levels[level].some(([,l,t,r,b])=>u>l&&u<r&&v>t&&v<b)
 }
 // Segment against the open interior of each footprint expanded by the player's
 // half-extents. Tangent edges are legal. Check the entire segment, even on a long frame.
 function free(level,a,b){
  if(!inBounds(a)||!inBounds(b))return false
  for(const box of levels[level]){
   let first=0,last=1
   for(let i=0;i<2;i++){
    const low=box[i+1],high=box[i+3],d=b[i]-a[i]
    if(!d){
     if(a[i]<=low||a[i]>=high){last=0;break}
    }else{
     const p=(low-a[i])/d,q=(high-a[i])/d
     first=Math.max(first,Math.min(p,q));last=Math.min(last,Math.max(p,q))
    }
   }
   if(first<last)return false
  }
  return true
 }
 function move(level,a,delta){
  let p=a.slice()
  for(let axis=0;axis<2;axis++){
   if(!delta[axis])continue
   const q=p.slice()
   q[axis]=Math.max(bounds[axis],Math.min(bounds[axis+2],q[axis]+delta[axis]))
   if(!free(level,p,q)){
    const next=delta[axis]>0
    for(const box of levels[level]){
     if(p[1-axis]<=box[2-axis]||p[1-axis]>=box[4-axis])continue
     const stop=box[axis+(next?1:3)]
     if(next&&stop>=p[axis])q[axis]=Math.min(q[axis],stop)
     if(!next&&stop<=p[axis])q[axis]=Math.max(q[axis],stop)
    }
   }
   if(free(level,p,q))p=q
  }
  return p
 }
 const distance=(a,b)=>Math.hypot(a[0]-b[0],a[1]-b[1])
 const nodes=levels.map((_,level)=>{
  const m=new Map()
  for(let u=0;u<=hall.width;u+=step)for(let v=0;v<=hall.depth;v+=step){
   const p=[u,v];if(clear(level,p))m.set(String(p),{p,links:[]})
  }
  for(const n of m.values())for(const d of directions){
   const adj=m.get(String([n.p[0]+d[0]*step,n.p[1]+d[1]*step]))
   if(adj&&free(level,n.p,adj.p))n.links.push(adj)
  }
  return m
 })
 // Join a free, off-grid WASD position without rounding into a cabinet.
 // An interaction may run only after actually reaching its requested point.
 function path(level,from,to,exact=false){
  if(!clear(level,from)||exact&&!clear(level,to))return []
  const list=nodes[level]
  let start,best=Infinity
  for(const n of list.values()){
   const d=distance(n.p,from)
   if(d<best&&free(level,from,n.p)){best=d;start=n}
  }
  if(!start)return []
  const q=[start],parent=new Map([[start,null]])
  let end=start
  best=Infinity
  for(let i=0;i<q.length;i++){
   const node=q[i],d=distance(node.p,to)
   if(d<best){best=d;end=node}
   if(d===0)break
   for(const adj of node.links)if(!parent.has(adj)){parent.set(adj,node);q.push(adj)}
  }
  let result=[]
  for(let n=end;n;n=parent.get(n))result.push(n.p.slice())
  result.reverse()
  if(best!==0&&free(level,end.p,to))result.push(to.slice())
  if(exact&&distance(result.at(-1),to)>1e-6)return []
  return result
 }
 // Objects behind the feet can overlap the body in projection. Draw only
 // objects closer to the camera after the person, independent of input blocking.
 function inFront(level,point,name){
  const box=obstacles[level].find(item=>item[0]===name)
  return !!box&&(point[0]<=box[1]||point[1]<=box[2])&&point[0]<box[3]&&point[1]<box[4]
 }
 return {directions,stairs,clear,free,move,path,inFront,nodes,bounds}
}
