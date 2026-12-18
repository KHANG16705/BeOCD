// Playwright smoke test. Run after Pack.cjs. Screenshots are the storyboard deliverables.
const {chromium}=require('playwright-core'),path=require('path'),url=require('url'),assert=require('node:assert/strict')
require('./CheckNavigation.cjs')
;(async()=>{
 let browser=await chromium.launch({executablePath:process.env.CHROME_PATH||'C:/Program Files/Google/Chrome/Application/chrome.exe',headless:true})
 try{
 let p=await browser.newPage({viewport:{width:1280,height:720}}),errors=[]
 p.on('pageerror',e=>{console.error(e);errors.push(e.message)})
 await p.goto(url.pathToFileURL(path.join(__dirname,'../BeOCD_House01.html')).href)
 const wait=async id=>{await p.waitForSelector('[data-mode="'+id+'"]',{timeout:7000});await p.waitForTimeout(60)}
 const click=async name=>{await p.locator('button[data-go="'+name+'"]').click({timeout:2500})}
 const snap=async name=>{await p.screenshot({path:path.join(__dirname,'../Proof/'+name+'.png')})}
 const next=async n=>{for(let k=0;k<n;k++){
  const art=await p.locator('.dlg img').getAttribute('data-art')
  assert.match(art,/^((Lan|Minh)_(concern|warm|neutral)|(An|Nhi)_neutral)$/)
  await click('next')
 }}
 await wait('menu');await snap('01_Menu');await click('level');await snap('02_Level');await click('pick');await click('chooseNhi');await snap('03_Worker');await click('start');await snap('04_Intro');await next(3)
 await wait('hall');await snap('05_Hall')
 const full=async name=>{await p.setViewportSize({width:1920,height:1080});await p.waitForTimeout(125);await snap(name+'_1920x1080');await p.setViewportSize({width:1280,height:720})}
 await full('Hall')
 await p.keyboard.down('d');await p.waitForTimeout(180);await p.keyboard.up('d')
 for(let name of ['Living','Kitchen','Bedroom','Bath']){
  if(name=='Bedroom'){
   async function climb(){await click('stairs');await wait('stairs')
    if(await p.locator('#stage').getAttribute('data-floor')==='0'){await p.waitForTimeout(700);await snap('Stairs')}
    await wait('hall')
   }
   await climb();await snap('06_Upper');await full('Upper');await climb();await climb()
  }
  assert.equal(await p.locator('#stage').getAttribute('data-floor'),['Living','Kitchen'].includes(name)?'0':'1')
  if(name=='Living')await p.mouse.click(470,230)
  else await click(name)
  await wait('speech');await snap(name+'_entry');await next(2)
  assert.equal(await p.locator('.dlg img').getAttribute('data-art'),'Lan_warm')
  await next(1);await wait('clean');await snap(name+'_mouse')
  if(name=='Kitchen'){await click('back');await click(name);await wait('clean')}
  await click('complete');await wait('tidy');await snap(name+'_done');await click('back')
 }
 await wait('outro');await next(3);await snap('07_Hug');await next(1);await snap('07_Leave')
 assert.equal(await p.locator('.dlg img').getAttribute('data-art'),'Nhi_neutral')
 await p.evaluate(()=>{
  const draw=ctx.drawImage.bind(ctx)
  window.exitFaces=[]
  ctx.drawImage=(sprite,...args)=>{
   if(mode==='exit'&&sprite.width===96&&sprite.height===102)
    window.exitFaces.push(Object.keys(art).find(key=>art[key]===sprite))
   return draw(sprite,...args)
  }
 })
 await next(1);await wait('exit')
 await wait('done');await p.waitForTimeout(240);await snap('08_Final')
 assert.deepEqual(await p.evaluate(()=>[...new Set(window.exitFaces)]),['Nhi_neutral'])
 assert.equal(await p.locator('.done img').getAttribute('data-art'),'Nhi_wink')
 await click('menu');await wait('menu');await click('level');await click('pick');await click('chooseAn');await click('start');await next(3);await wait('hall');await click('menu');await click('continue');await wait('hall')
 await snap('An_Hall');await full('An_Hall')
 await require('./CheckCast.cjs')(browser)
 await p.mouse.click(788,344);await wait('stairs');await wait('hall')
 await p.keyboard.press('e');await wait('stairs');await wait('hall')
 await click('Kitchen');await wait('speech');await p.keyboard.press('Space');await p.keyboard.press('Enter');await next(1);await wait('clean')
 await p.keyboard.press('Escape');await wait('hall')
 // Hold a key against the side table. A diagonal then slides along the edge.
 const stand=async (floor,at)=>p.evaluate(([f,pt])=>{level=f;pos=pt;route=[];queue=null;set('hall');draw()},[floor,at])
 await stand(0,[120,160]);await p.keyboard.down('a')
 await p.waitForFunction(()=>pos[0]===62,null,{timeout:3000})
 await p.waitForTimeout(120);await p.keyboard.up('a')
 assert.deepEqual(await p.evaluate(()=>pos),[62,160]);await snap('AtBench')
 await p.keyboard.down('a');await p.keyboard.down('s')
 await p.waitForFunction(()=>pos[1]>177,null,{timeout:3000})
 await p.keyboard.up('s');await p.keyboard.up('a')
 assert.deepEqual(await p.evaluate(()=>[pos[0]===62,pos[1]>177]),[true,true])
 // The route to the entry mat from behind the bench needs a detour.
 await stand(0,[48,96]);await p.mouse.click(352,403)
 await p.waitForFunction(()=>pos[0]===48&&pos[1]===240&&!route.length,null,{timeout:3500})
 assert.deepEqual(await p.evaluate(()=>[mode,level,queue]),['hall',0,null])
 await stand(0,[176,48]);await snap('BehindStairs')
 // Empty floor once intercepted by the stairs – click must route around the rail.
 await stand(1,[176,64]);await p.mouse.click(704,531)
 await p.waitForFunction(()=>pos[0]===352&&pos[1]===192&&!route.length,null,{timeout:5000})
 assert.deepEqual(await p.evaluate(()=>[mode,level,queue]),['hall',1,null]);await snap('PastRail')
 // Check the second actor's results image independently of the complete Nhi run.
 await p.evaluate(()=>set('done'))
 assert.equal(await p.locator('.done img').getAttribute('data-art'),'An_wink')
 await click('pick')
 assert.deepEqual(await p.locator('.worker img').evaluateAll(images=>images.map(i=>i.dataset.art)),['An_neutral','Nhi_neutral'])
 assert.deepEqual(errors,[]);console.log('PASS menu, An/Nhi, 4 door paths, first visit + return, both stair directions, 4/4, couple, portraits, replay, resume, direct clicks and keys')
 }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1})
