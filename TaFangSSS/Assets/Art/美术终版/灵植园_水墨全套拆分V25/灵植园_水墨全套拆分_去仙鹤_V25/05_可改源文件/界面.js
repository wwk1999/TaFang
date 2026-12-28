const Q=s=>document.querySelector(s),QA=s=>Array.from(document.querySelectorAll(s)),stage=$('stage')
const capture=new URLSearchParams(location.search).has('clean'),dft=Math.max(0,ids.indexOf(location.hash.slice(1)))
const app=document.createElement('div');app.id='windows';stage.append(app)
const msg=document.createElement('div');msg.id='flash';msg.setAttribute('role','status');stage.append(msg)
const seal=['黄','玄','地','天','宇','宙']
const species='紫云英 曜日葵 幻音铃 幻紫玫 九幽紫 赤焰百合 碧海螺 粉面佛莲 紫幽草 三生花 向阳花 白玉玲 赤阳花 寒星兰 赤霞花 惊雷子 幽兰铃 空谷幽兰 醉仙球 醉仙菌 灵犀铃 紫晶铃 招财草'.split(' ')
const scost=[5,10,15,20,25,30,35,40,50,150,200,250,300,350,600,700,750,800,900,950,1000,1200,1500]
const seeds=species.map((n,i)=>({n,g:i<4?0:i<9?1:i<14?2:i<18?3:i<21?4:5,p:scost[i],a:0,k:'s'+i}))
const inv=[22,21,20,19,18,17,16,14,13,11,9,12,8,3,2,1,0]
inv.forEach((k,i)=>seeds[k].a=[94,118,79,117,213,275,89,265,95,26,24,20,1,17,4,3,4][i])
const ftypes=['催生肥','增产肥','异化肥','延时肥']
const fertilizers=[[0,5,170,300],[1,5,210,360],[0,3,43,120],[2,3,92,160],[3,3,15,180],[1,2,20,90]].map(([ty,g,a,p],i)=>({n:ftypes[ty],g,a,p,k:'f'+g,ty,id:i}))
const harvest='紫晶铃 招财草 招财草 醉仙球 醉仙菌 太素花 灵犀铃 血菩提 醉仙球 醉仙菌 血菩提 空谷幽兰 赤阳花 九幽紫 粉面佛莲 幻紫玫'.split(' ').map((n,i)=>({
 n,g:i<3?5:i<11?4:i===11?3:i===12?2:i<15?1:0,a:[4025,3120,23,843,595,1424,294,4986,163,105,35,115,279,189,252,12][i],k:'c'+i,mut:[2,8,9,10,11,15].includes(i)
}))
const details=['缩短生长时间','提高收获产量','提高变异概率','延长生长时间']
let screen=-1,tab=0,page=0,chosen=-1,buyQty=1,mode=null,money=17260000
let autoPick=new Set([0,3,13]),feedChoice=[5,5,3,-1],bulk=[false,true,false],timer,activeCell=1
const storeTabs=['种子','肥料'],bagTabs=['作物',...storeTabs],asName=t=>t.mut?'变异·'+t.n:t.n
const stocked=()=>inv.map(k=>seeds[k]).filter(v=>v.a>0)
const list=()=>screen===1?stocked():screen===2?fertilizers.filter(v=>v.a>0):screen===3?[harvest,stocked(),fertilizers.filter(v=>v.a>0)][tab]:[seeds,fertilizers][tab]
const gem='<i class="jadeGem"></i>',arrow=r=>glyph(r?'M10 4l12 12-12 12':'M22 4L10 16l12 12',22)
const sprout=glyph('M16 29V16Q16 4 29 4Q29 17 16 16M16 21Q16 10 3 10Q3 22 16 21M4 29Q16 24 28 29M17 15L25 8',27)
const openBag=glyph('M9 4q7-2 14 0l-4 7H13zM10 12h12M12 13C-5 27 8 30 16 30S37 27 20 13M16 17l-4 5 4 5 4-5z',26)
const rule=t=>`<div class="markTitle"><i></i>${head(t,29)}<b></b></div>`
function icon(item,size){
 const k=item.k
 const replacement=iconOverrides[k.startsWith('f')?k+'_'+item.ty:k]
 if(replacement)return '<i aria-hidden="true" style="display:block;flex:none;position:relative;width:'+size+'px;height:'+size+'px"><img src="'+replacement.url+'" style="position:absolute;left:50%;top:50%;transform:translate(-50%,-50%);width:'+replacement.extra*100+'%;height:'+replacement.extra*100+'%;object-fit:contain"></i>'
 if(k.startsWith('f')){
  const emblem=['','M12 29Q18 16 17 4M17 12Q11 8 17 2Q23 8 17 12M15 17Q8 17 7 10Q14 10 15 17M15 22Q8 24 5 18Q12 16 15 22M18 17Q24 16 26 10Q20 10 18 17M16 24Q23 26 26 19Q20 18 16 24','M16 4Q23 12 16 20Q9 12 16 4M16 24Q3 24 3 11Q14 12 16 24M16 24Q29 24 29 11Q18 12 16 24M5 27Q16 30 27 27M16 2V0','M6 4H26M6 28H26M9 4C9 17 23 16 23 28M23 4C23 17 9 16 9 28M10 10H22M11 24L16 20L21 24Z'][item.ty]
  return `<i class="packet q${k.slice(1)}" style="width:${size}px;height:${size}px;background-image:var(--${k})">${emblem?'<i>'+glyph(emblem,25)+'</i>':''}</i>`
 }
 const a=sprites[k],r=a.m*.515
 return `<svg class="spr" width="${size}" height="${size}" viewBox="${a.cx-r} ${a.cy-r} ${2*r} ${2*r}" aria-hidden="true"><use href="#art_${k}"/></svg>`
}
stage.insertAdjacentHTML('beforeend',`<svg style="position:absolute;height:0;width:0;pointer-events:none"><defs>${Object.entries(sprites).map(([k,a])=>`<clipPath id="cut_${k}"><path d="${a.d}"/></clipPath><image id="art_${k}" width="${a.w}" height="${a.h}" href="data:image/png;base64,${a.src}" clip-path="url(#cut_${k})"/>`).join('')}</defs></svg>`)
function tick(v){return `<i class="tick ${v?'checked':''}">${v?sv('M5 16l7 7L27 7',23):''}</i>`}
function check(txt,on,op){return `<button class="opt" data-cmd="${op}" role="checkbox" aria-checked="${on}">${tick(on)}${txt}</button>`}
const act=(name,op,kind='gold',extra='')=>`<button class="action ${kind}" data-cmd="${op}" ${extra}>${head(name,28)}</button>`
function flash(text){clearTimeout(timer);msg.textContent=text;msg.classList.add('show');timer=setTimeout(()=>msg.classList.remove('show'),2050)}
const moneyText=()=>money%10000===0?money/10000+'万':(money/10000).toFixed(4).replace(/0+$/,'')+'万'
function frame(body,meta=''){
 const name=names[screen]
 return `<section class="panel ${ids[screen]}" role="dialog" aria-modal="true" aria-label="${name}">
 <div class="panelArt"></div><i class="edgeL"></i><i class="edgeR"></i>
 <div class="band"><i class="mark"></i>${head(name,38)}<div class="bandRight">${meta}</div><button aria-label="关闭" class="shut" data-cmd="close">${closeIcon}</button></div>
 <div class="bodyBox">${body}</div></section>`
}
function autoView(){
 return frame(`<div class="blockTitle">${rule('灵植选择')}<span class="chosenCount">已选 <b>${autoPick.size}</b> / 20</span>${check('全选',autoPick.size===20,'all')}<i class="pipe"></i><button class="empty" data-cmd="none">清空</button></div>
 <div class="sowGrid">${seeds.slice(0,20).map((t,i)=>`<button role="checkbox" aria-checked="${autoPick.has(i)}" data-cmd="auto:${i}">${tick(autoPick.has(i))}${icon(t,35)}<span>${t.n}</span></button>`).join('')}</div>
 <div class="blockTitle lower">${rule('自动施肥')}<span>每类肥料可选一个品级，再次点击取消</span></div>
 <div class="feedTable">${ftypes.map((n,i)=>`<div class="frow"><div class="flabel">${icon({k:'f'+(feedChoice[i]<0?[5,5,3,2][i]:feedChoice[i]),ty:i},40)}${n}</div>${seal.map((s,j)=>`<button class="fcell q${j}" data-cmd="tier:${i}:${j}" role="checkbox" aria-checked="${feedChoice[i]===j}">${tick(feedChoice[i]===j)}${s}品</button>`).join('')}</div>`).join('')}</div>
 <div class="bottom center">${act('开始种植','start')}</div>`)
}
function card(t,i,isShop){
 const current=i===chosen
 return `<button aria-label="${seal[t.g]}品 ${asName(t)} ${isShop?'单价 '+t.p:'数量 '+t.a}" class="card q${t.g} ${current?'chosenCard':''}" data-slot="${i}" data-cmd="select:${i}" aria-pressed="${current}">
 <div class="tile"><div class="itemStamp">${seal[t.g]}</div>${isShop?'':`<b class="quantity">${t.a}</b>`}
 <div class="artIcon">${icon(t,t.k.startsWith('c')?70:t.k.startsWith('f')?77:60)}</div>
 ${t.mut?'<em class="mutation">变异</em>':''}
 <div class="caption">${t.n}</div></div>${isShop?`<span class="cost">${gem}${t.p}</span>`:''}${current?'<i class="hot"></i>':''}</button>`
}
function pager(pages){return `<div class="pager"><button aria-label="上一页" data-cmd="page:-1" ${!page?'disabled':''}>${arrow(false)}</button><span>${page+1}<small> / </small>${pages}</span><button aria-label="下一页" data-cmd="page:1" ${page+1>=pages?'disabled':''}>${arrow(true)}</button></div>`}
function inventory(){
 const shop=screen===4,bag=screen===3,pick=!shop&&!bag,entries=list()
 const per=pick?18:16,pages=Math.max(1,Math.ceil(entries.length/per))
 page=Math.min(page,pages-1)
 const part=entries.slice(page*per,(page+1)*per)
 const it=entries[chosen]
 let top,meta='',bottom='',below=''
 if(pick){
   const title=screen===1?'选择种子':'选择肥料'
   top=`<div class="blockTitle">${rule(title)}${pages>1?pager(pages):''}${check('一键'+names[screen],bulk[screen],'bulk')}</div>`
   meta=`<span>${screen===1?sprout:openBag} ${screen===1?'种子':'肥料'}　<b>${entries.length}</b> 种</span>`
   bottom=`<div class="tip">${glyph('M6 12a10 10 0 1 1 20 0v8a10 10 0 1 1-20 0ZM16 2v12H6M16 14h10',24)}右键取消${names[screen]}状态</div>${act(bulk[screen]?'一键'+names[screen]:names[screen],'use')}`
   if(screen===2&&it)below=`<div class="useDetails">${head(it.n,27)}<i class="pipe"></i><span>${details[it.ty]}</span></div>`
 }else{
   const tabs=shop?storeTabs:bagTabs
   meta=shop?`<span>${gem} <b>${moneyText()}</b></span>`:`<span>${openBag} 共 <b>${entries.length}</b> 种</span>`
   top=`<div class="tabline"><div class="tabs">${tabs.map((name,j)=>`<button class="tab" data-cmd="tab:${j}" aria-pressed="${j===tab}">${head(name,26)}</button>`).join('')}</div>
   ${shop?'<span class="hint">右键购买 1 件　 ·　 Shift ＋ 右键购买 10 件</span>':''}</div>`
   if(shop)bottom=`${pager(pages)}<div class="purchase">${it?`<div class="stepper"><button data-cmd="change:-1" aria-label="减少" ${buyQty<=1?'disabled':''}>−</button><span>${buyQty}</span><button data-cmd="change:1" aria-label="增加" ${buyQty>=99?'disabled':''}>＋</button></div><div class="total">合计 ${gem}<b>${it.p*buyQty}</b></div>${act('购买','buy')}`:''}</div>`
   else if(it)bottom=`<div class="detail">${head(asName(it),25)}<i class="pipe"></i>${seal[it.g]}品　<span>持有 ${it.a}</span></div>${pager(pages)}${tab?act(tab===1?'去种植':'去施肥','jump:'+tab,'jade'):''}`
   else bottom=pager(pages)
 }
 const gap=screen===1&&part.length===17?`<button class="replenish" data-cmd="jump:4">${glyph('M16 3v26M3 16h26',35)}前往商店</button>`:''
 return frame(`${top}<div class="cardGrid cols${pick?6:8}">${part.map((t,i)=>card(t,i+page*per,shop)).join('')}${gap}${!part.length?'<div class="blank">暂无物品</div>':''}</div>${below}
 <div class="bottom ${bag?'bagEnd':''}">${bottom}</div>`,meta)
}
function upgrade(){
 const stats=[['生长速度',100,200],['产量加成',40,60],['青石加成',30,50],['经验加成',30,50],['变异概率',0,100]]
 return frame(`<div class="evolution">
 ${['金土地','红土地'].map((name,i)=>`<div class="earthBlock"><div class="landArt ${i?'next':''}"></div><div class="landLabel">${head(name,29)}</div></div>`).join('')}
 <div class="flow">${glyph('M4 6l10 10L4 26M17 6l10 10-10 10',54)}</div></div>
 <div class="attrs">${stats.map(([name,a,b])=>`<div class="attr"><strong>${a}%</strong><span>${name}</span><strong>${b}%</strong></div>`).join('')}</div>
 <div class="bottom upgradeFoot"><div class="req">所需灵植园等级　<b>Lv.19</b> ${glyph('M5 16l7 7L27 7',21)}</div><div class="buyline">升级消耗 ${gem} <b>20000万</b>${act('升级','upgrade')}</div></div>`,`<span>${gem} <b>${moneyText()}</b></span>`)
}


const rail=$('rail')
function resize(){
 const r=capture?0:Math.min(52,Math.max(36,innerHeight*.057))
 const s=Math.min(innerWidth/1920,(innerHeight-r)/1080)
 stage.style.transform=`translate(${(innerWidth-s*1920)/2}px,${(innerHeight-r-s*1080)/2}px) scale(${s})`
 rail.style.height=r+'px';rail.hidden=capture
}
addEventListener('resize',resize);resize()
function draw(){
 const focus=app.contains(document.activeElement)?document.activeElement.dataset.cmd:''
 app.hidden=screen===-1
 app.innerHTML=screen===-1?'':screen===0?autoView():screen===5?upgrade():inventory()
 for(const el of rail.querySelectorAll('button[data-view]'))el.setAttribute('aria-pressed',el.dataset.view===String(screen))
 if(focus&&Q('#windows [data-cmd="'+focus+'"]'))Q('#windows [data-cmd="'+focus+'"]').focus({preventScroll:true})
}
function open(n,preferred){
 if(n>=0){picker.hidden=true;markPlot(-1)}
 msg.classList.remove('show')
 screen=n;mode=null;tab=0;page=0;buyQty=1
 updateTargets()
 chosen=[1,2,4].includes(n)?Math.max(0,list().indexOf(preferred)):-1
 if(n===1)page=Math.floor(chosen/18)
 draw()
}
function buy(i,count){
 const it=list()[i],delta=it.p*count
 if(delta>money)return flash('青石不足')
 money-=delta;it.a+=count
 if(tab===0&&!inv.includes(i))inv.push(i)
 Q('.currency').lastChild.nodeValue=moneyText()
 draw();flash('已购入 '+it.n+' × '+count)
}
const opened=new Set(tiles.filter(t=>t.flower>=0).map(t=>t.id))
const ripe=new Set(tiles.filter(t=>t.percent===100).map(t=>t.id))
const cells=tiles.filter(t=>t.flower>=0)
function pos(id){return ordered.findIndex(t=>t.id===id)}
function rate(id){return QA('#rates .rate')[ordered.filter(t=>t.flower>=0).findIndex(t=>t.id===id)]}
function plant(id,t){
 if(opened.has(id)||!t||t.a<=0)return false
 const el=$('herbs').children[pos(id)]
 el.innerHTML=roots(id)+`<span class="young">${icon(t,49)}</span>`;el.hidden=false;rate(id).hidden=false
 rate(id).querySelector('.stem i').style.width='8%';rate(id).classList.remove('ripe')
 rate(id).querySelector('span').textContent=seal[t.g];rate(id).querySelector('em').innerHTML=sprout
 opened.add(id);t.a--;return true
}
function remove(id){opened.delete(id);ripe.delete(id);$('herbs').children[pos(id)].hidden=true;rate(id).hidden=true}
function feed(id,t){
 if(!opened.has(id)||!t||t.a<1)return false
 const e=rate(id);e.querySelector('em').innerHTML=icon(t,23);t.a--;return true
}
function useItem(){
 const it=list()[chosen],tool=screen,all=bulk[tool]
 if(!it)return flash('请先选择物品')
 const name=names[tool]
 open(-1)
 if(all){
   const count=cells.filter(t=>tool===1?plant(t.id,it):feed(t.id,it)).length
   flash(count?'已'+name+' '+count+' 块土地':tool===1?'暂无空地，请先收获成熟灵植':'暂无可施肥的灵植')
 }else{mode={tool,it};flash('已选'+it.n+'，点击田块'+name+'，右键取消')}
}
function startAuto(){
 if(!autoPick.size)return flash('请先选择灵植')
 const picks=Array.from(autoPick).map(i=>seeds[i])
 if(!picks.some(t=>t.a))return flash('所选种子库存不足')
 let count=0
 for(const t of cells)if(!opened.has(t.id)){
    const seed=picks.find(s=>s.a>0)
    if(plant(t.id,seed)){count++;feedChoice.forEach((g,j)=>feed(t.id,fertilizers.find(f=>f.g===g&&f.ty===j&&f.a>0)))}
 }
 open(-1);flash(count?'已按配置种植 '+count+' 块土地':'已保存配置，暂无空地可种植')
}
function sceneClick(id){
 if(!mode){activeCell=id;return open(5)}
 if(mode.tool===0){if(!opened.has(id))return flash('这块地已空置');remove(id);return flash('已铲除')}
 const ok=mode.tool===1?plant(id,mode.it):feed(id,mode.it)
 if(!ok)return flash(mode.it.a<1?'库存不足':mode.tool===1?'请选择空地':'请选择已种植的田块')
 flash('已'+names[mode.tool]+' · '+mode.it.n)
}
function click(cmd){
 const [type,a,b]=cmd.split(':'),n=Number(a),k=Number(b)
 if(type==='close')return open(-1)
 if(type==='jump')return open(n,[1,2].includes(n)?list()[chosen]:null)
 if(type==='start')return startAuto()
 if(type==='upgrade')return flash('青石不足，升级需要 20000万青石')
 if(type==='use')return useItem()
 if(type==='buy')return buy(chosen,buyQty)
 if(type==='all')autoPick=autoPick.size===20?new Set():new Set(Array.from({length:20},(_,i)=>i))
 if(type==='none')autoPick.clear()
 if(type==='auto')autoPick.has(n)?autoPick.delete(n):autoPick.add(n)
 if(type==='tier')feedChoice[n]=feedChoice[n]===k?-1:k
 if(type==='bulk')bulk[screen]=!bulk[screen]
 if(type==='select'){chosen=screen===3&&chosen===n?-1:n;buyQty=1}
 if(type==='tab'){tab=n;page=0;chosen=screen===4?0:-1;buyQty=1}
 if(type==='page'){page+=n;chosen=screen===4?page*16:screen===3?-1:page*18;buyQty=1}
 if(type==='change')buyQty=Math.max(1,Math.min(99,buyQty+n))
 draw()
}
rail.innerHTML=`<div class="previewTabs">${['园景',...names].map((n,i)=>`<button data-view="${i-1}"><em>${i}</em>${n}</button>`).join('')}</div>`
rail.onclick=e=>{const t=e.target.closest('[data-view]');if(t)open(+t.dataset.view)}
app.onclick=e=>{const b=e.target.closest('button[data-cmd]');if(b&&!b.disabled)click(b.dataset.cmd);else if(e.target===app)open(-1)}
stage.addEventListener('contextmenu',e=>{
 e.preventDefault()
 const card=e.target.closest('[data-slot]')
 if(screen===4&&card)return buy(+card.dataset.slot,e.shiftKey?10:1)
 if(screen===1||screen===2||screen===-1)open(-1)
})
document.addEventListener('keydown',e=>{
 if(e.ctrlKey||e.metaKey||e.altKey)return
 if(e.key==='Escape')open(-1)
 if(/^[0-6]$/.test(e.key))open(+e.key-1)
 if(['ArrowLeft','ArrowRight'].includes(e.key)&&[1,3,4].includes(screen)){
 const but=Q('[data-cmd="page:'+(e.key==='ArrowRight'?'1':'-1')+'"]');if(but&&!but.disabled)but.click()
 }
})
QA('#jobs>div').forEach((e,i)=>e.onclick=()=>{
 if(i===1){mode={tool:0};return flash('点击要铲除的田块，右键取消')}
 open([1,-1,2,3,4][i])
})
Q('.last .cmd').onclick=()=>open(0)
Q('.last .gold').onclick=()=>{
 if(!ripe.size)return flash('暂无成熟灵植')
 const count=ripe.size;for(const id of [...ripe]){remove(id);harvest[(id-1)%harvest.length].a++}
 flash('已收获 '+count+' 株灵植')
}
Q('#head .help').onclick=()=>flash('点击田块查看土地升级，按 1 至 6 切换弹窗')
Q('#head .close').onclick=Q('#back').onclick=()=>{exitBrush();open(-1);flash('当前为离线预览')}
QA('.plot').forEach((e,i)=>{e.onclick=()=>plotAction(tiles[i].id)})
window.ready=Promise.all(wash.map(async (src,i)=>{const im=new Image();im.src=src;im.className='washLayer '+(i?'grasses':'');await im.decode();return im})).then(arr=>{
 $('scene').replaceChildren(...arr)
 open(ids.includes(location.hash.slice(1))?dft:-1)
})
// 五档土地。单格采用独立背景，选中和悬停是共用叠层。
const gardenTools=document.createElement('div')
gardenTools.className='editStrip'
gardenTools.innerHTML='<button data-tool="edit">试铺土地</button><button data-tool="empty">隐藏植株</button><button data-tool="reset">原版</button>'
rail.append(gardenTools)
const picker=document.createElement('div');picker.id='picker'
picker.innerHTML=levelsList.map((name,n)=>'<button data-grade="'+n+'"><i style="background-image:var(--terrain'+n+')"></i>'+name+'</button>').join('')+'<button data-grade="-1">退出试铺</button>'
stage.append(picker);picker.hidden=true
let grade=0,layout=[...mixed],plain=false,empty=false
const plots=QA('.plot')
const variations=[0,0,0,1,1,0,0,1,1,0,0,1,1,1,0,1,0,1,1,0]
function applyPlots(){
 updateTargets()
 plots.forEach((el,i)=>{
   const g=layout[i]
   el.dataset.level=plain?'':g
   el.classList.toggle('blocked',g===5)
   el.style.backgroundImage='var(--'+(g<5&&variations[i]?'echo':'terrain')+g+')'
 })
 $('view').classList.toggle('bare',empty)
 Q('[data-tool="empty"]').textContent=empty?'显示植株':'隐藏植株'
 Q('[data-tool="reset"]').textContent='重置田地'
 for(const el of picker.querySelectorAll('button'))el.setAttribute('aria-pressed',String(+el.dataset.grade===grade))
 Q('[data-tool="edit"]').setAttribute('aria-pressed',String(!picker.hidden))
}
function exitBrush(){
 picker.hidden=true
 plots.forEach(el=>el.classList.remove('picked'))
 applyPlots()
}
function useTool(type){
 open(-1)
 if(type==='edit'){picker.hidden=!picker.hidden;if(!picker.hidden){plain=false;empty=true}}
 if(type==='empty')empty=!empty
 if(type==='reset'){plain=false;layout=[...mixed];picker.hidden=true;empty=false;plots.forEach(el=>el.classList.remove('picked'))}
 applyPlots()
}
gardenTools.onclick=e=>{const b=e.target.closest('[data-tool]');if(b)useTool(b.dataset.tool)}
picker.onclick=e=>{const b=e.target.closest('[data-grade]');if(!b)return;grade=+b.dataset.grade;if(grade<0){grade=0;exitBrush()}applyPlots()}
function plotAction(id){
 if(layout[id-1]===5)return flash('此处土地尚未解锁')
 if(!picker.hidden){
   layout[id-1]=grade
   plots.forEach((el,i)=>el.classList.toggle('picked',i===id-1))
   applyPlots();return
 }
 if(mode && mode.it && !mode.it.a)return flash("库存不足")
 const allowed=mode&&(mode.tool===1?!opened.has(id):opened.has(id))
 sceneClick(id);if(allowed)markPlot(id)
}
rail.querySelector('.previewTabs').addEventListener('click',exitBrush)
document.addEventListener('keydown',e=>{if(e.key==='Escape'||/^[0-6]$/.test(e.key))exitBrush()})
stage.addEventListener('contextmenu',exitBrush)
stage.addEventListener('click',e=>{if(e.target.closest('footer'))exitBrush()},true)
applyPlots()
// 当普通浏览、工具模式和试铺发生切换，统一重新计算可操作性。
function updateTargets(){
 const editing=!picker.hidden
 plots.forEach((e,i)=>{
  const n=i+1
  let v='normal'
  if(layout[i]===5)v='locked'
  else if(!editing && mode && mode.it && mode.it.a<1)v='disabled'
  else if(!editing && mode && (mode.tool===1?opened.has(n):!opened.has(n)))v='invalid'
  else if(editing || mode)v='ready'
  e.dataset.target=v
  e.setAttribute('aria-disabled',String(['locked','disabled','invalid'].includes(v)))
  e.setAttribute('aria-pressed',String(e.classList.contains('picked')))
 })
 QA('#jobs>div').forEach((e,i)=>e.classList.toggle('taking',i===1&&mode?.tool===0||i===0&&mode?.tool===1||i===2&&mode?.tool===2))
}
function markPlot(n){
 plots.forEach((el,i)=>el.classList.toggle('picked',n===i+1))
}
const board=document.createElement('div')
board.id='samples'
board.hidden=true
stage.append(board)
const selectScreen=document.createElement('select')
selectScreen.setAttribute('aria-label','切换场景和弹窗')
selectScreen.innerHTML=['园景',...names].map((v,i)=>'<option value="'+(i-1)+'">'+v+'</option>').join('')
rail.querySelector('.previewTabs').append(selectScreen)
selectScreen.onchange=()=>{hideBoard();exitBrush();open(+selectScreen.value)}
const navKit=document.createElement('div')
navKit.id='proof'
navKit.innerHTML='<button data-show="0">地块与植株</button><button data-show="1">交互状态</button>'
rail.prepend(navKit)
function hideBoard(){
 board.hidden=true
 navKit.querySelectorAll('button').forEach(e=>e.setAttribute('aria-pressed','false'))
}
function displayBoard(n){
 const same=!board.hidden&&board.dataset.show===''+n
 hideBoard()
 if(same)return
 open(-1);exitBrush()
 board.dataset.show=n
 board.innerHTML=samplePages[n]
 board.hidden=false
 navKit.children[n].setAttribute('aria-pressed','true')
}
navKit.onclick=e=>{if(e.target.dataset.show!=null)displayBoard(+e.target.dataset.show)}
board.onclick=e=>{if(e.target.closest('.leave'))hideBoard()}
gardenTools.addEventListener('click',hideBoard,true)
document.addEventListener('keydown',e=>{
 if(e.ctrlKey||e.altKey||e.metaKey)return
 if(e.key==='Escape'||/^[0-6]$/.test(e.key))hideBoard()
 if(e.key==='7'||e.key==='8')displayBoard(+e.key-7)
})
stage.addEventListener('contextmenu',hideBoard)
new MutationObserver(()=>{selectScreen.value=String(screen)}).observe(app,{attributes:true,childList:true})
stage.addEventListener('click',()=>queueMicrotask(updateTargets))
plots.forEach((e,i)=>{
  e.setAttribute('role','button')
  e.setAttribute('aria-label','田块 '+(i+1))
  e.tabIndex=layout[i]===5?-1:0
  e.onkeydown=ev=>{if(ev.key==='Enter'||ev.key===' '){ev.preventDefault();e.click()}}
})
updateTargets()