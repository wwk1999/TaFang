const fs=require('fs'),path=require('path')
module.exports=links=>{
const data=JSON.parse(fs.readFileSync(path.join(__dirname,'../02_布局与交互/状态资源.json'),'utf8'))
const map=JSON.parse(fs.readFileSync(path.join(__dirname,'../02_布局与交互/地块与植株.json'),'utf8'))
const group=data.groups
const line=(list,more='')=>'<div class="line '+more+'" style="--n:'+list.length+'">'+list.join('')+'</div>'
const sprite=(w,h,...keys)=>'<span class="sprite" style="width:'+w+'px;height:'+h+'px">'+keys.filter(Boolean).map(k=>'<i style="background-image:var(--'+k+')"></i>').join('')+'</span>'
const at=(f)=>{if(!f)return '';let id=Object.keys(links).find(k=>links[k]===f)||'ref'+Object.keys(links).length;links[id]=f;return id}
const item=(v,t)=>'<div>'+v+'<label>'+t+'</label></div>'
const head=(t,h)=>'<header><strong>灵植园　·　'+t+'</strong><small>'+h+'</small><button class="leave">返回园景　×</button></header>'
const title=t=>'<div class="heading">'+t+'</div>'
let a=head('田地与灵植','五档土地　 /　 两套笔触　 /　 五种灵植')
for(let v=0;v<2;v++){
 a+=title(v?'变化款':'基础款')+line(map.quality.map((name,g)=>item(sprite(312,156,(v?'echo':'terrain')+g),name)))
}
a+=title('勾墨灵植')+line(map.plants.map((p,j)=>{const r=204/Math.max(p.width,p.height);return item(sprite(p.width*r,p.height*r,'crop'+j),p.file.split('_').at(-1).slice(0,-4))}),'botanical')
a+='<div class="notes">两款地块可混合拼接　·　植株按根点对齐　·　根部接地层单独放置</div>'
let b=head('交互状态','指向可用目标时预选，松开确认后显示金色选框')
b+=title('田块')+line(data.states.map(({name},i)=>item(i===7?'<span style="display:grid;place-items:center">'+sprite(214,107,'terrain5')+'<span style="position:absolute">'+sprite(32,35,at(data.lock))+'</span></span>':sprite(214,107,'terrain0',i?'st'+i:null),name)))
b+=title('控件')+line(data.states.slice(0,6).map(s=>'<span>'+s.name+'</span>'),'names')
for(let [t,k] of [['物品格','物品格'],['操作按钮','常规_金底'],['辅助按钮','常规_青底'],['勾选框','方框'],['分类页签','页签'],['底部工具','工具栏']]){
 let row=group[k],dark=k==='工具栏'
 b+='<div class="controls '+(dark?'dark':'')+'"><b>'+t+'</b>'+line(data.states.slice(0,6).map(({name},j)=>{
   const key=at(row.states[name])
   if(k==='物品格')return sprite(112,128,at('08_物品格/地品_品质底格.png'),key)
   if(k==='页签')return '<div style="position:relative">'+sprite(131,71,key)+'<span style="position:absolute;inset:0;display:grid;place-items:center;opacity:'+(j===5?'.46':'1')+'">种子</span></div>'
   if(dark)return '<div style="display:grid;place-items:center">'+sprite(162,54,key)+'<span style="position:absolute;opacity:'+(j===5?'.43':'1')+'">'+sprite(35,31,at('04_园景控件/种植.png'))+'</span></div>'
   return sprite(row.width,row.height,key)
 }))+ '</div>'
}
b+='<div class="notes">地块状态按同尺寸叠加　·　锁图标独立放置　·　禁用时关闭点击响应</div>'
return [a,b]
}


