const fs=require('fs'),path=require('path'),crypto=require('crypto')
const read=f=>fs.readFileSync(path.join(__dirname,f),'utf8')
const file=f=>fs.readFileSync(path.join(__dirname,'../01_程序用图',f))
const {land,demo,links,icons}=JSON.parse(read('素材绑定.json'))
const pages=require("./对照页.cjs")(links)
const vars=Object.entries(links).filter(([key])=>key!=='gardenScene').map(([k,f])=>'--'+k+':url("data:image/png;base64,'+file(f).toString('base64')+'")').join(';')
const replacements={}
for (const [key,info] of Object.entries(icons)){
 const data=file(info.file)
 if(info.usePNG||crypto.createHash('sha256').update(data).digest('hex')!==info.original){
   replacements[key]={url:'data:image/png;base64,'+data.toString('base64'),extra:info.extra||1}
 }
}
const js='const samplePages='+JSON.stringify(pages)+'; const levelsList='+JSON.stringify(land)+',mixed='+JSON.stringify(demo)+',iconOverrides='+JSON.stringify(replacements)+';\n'+read('界面.js')
const html=read('壳模板.txt').replace('var(--gardenScene)',()=> 'url("data:image/png;base64,'+file(links.gardenScene).toString('base64')+'")').replace('/*<APP>*/',()=>js).replace('/*<STYLE>*/',()=>':root{'+vars+'}\n'+read('界面.css'))
fs.writeFileSync(path.join(__dirname,'../灵植园_交互与试铺.html'),html)
console.log('已更新试铺网页，替换物品图标 '+Object.keys(replacements).length+' 份。')