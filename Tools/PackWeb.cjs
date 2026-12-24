// Run after Moon Vault > Build Web. Creates a responsive WebGL page and a portable copy.
const fs=require('fs'), path=require('path')
const root=path.join(__dirname,'../Builds/Web')
function page(portable){
 const src=(ext,mime)=>{
  const file='Build/Web.'+ext
  if(!portable)return JSON.stringify(file)
  return 'unpack("'+fs.readFileSync(path.join(root,file)).toString('base64')+'","'+mime+'")'
 }
 return `<!doctype html>
<html lang="ru"><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
<title>Лунная башня</title>
<template id="inter-license">${fs.readFileSync(path.join(__dirname,'../Inter-LICENSE.txt'),'utf8').replaceAll('&','&amp;').replaceAll('<','&lt;')}</template>
<style>
*{box-sizing:border-box}body{margin:0;background:#080919;color:#81f7db;display:grid;place-items:center;height:100dvh;overflow:hidden;font:bold 20px system-ui}
canvas{display:block;width:100vw;height:100dvh;outline:none;touch-action:none}
#msg{position:absolute;text-align:center;max-width:90%}
</style>
<canvas id="game" tabindex="0" width="1440" height="810" aria-label="Лунная башня"></canvas>
<div id="msg">Лунная башня · загрузка…</div>
<script>
const game=document.getElementById('game'), msg=document.getElementById('msg')
function unpack(encoded,type){
 const s=atob(encoded), bytes=new Uint8Array(s.length)
 for(let i=0;i<s.length;i++) bytes[i]=s.charCodeAt(i)
 return URL.createObjectURL(new Blob([bytes],{type}))
}
const loader=document.createElement('script')
loader.onload=()=>createUnityInstance(game,{
 dataUrl:${src('data','application/octet-stream')},
 frameworkUrl:${src('framework.js','text/javascript')},
 codeUrl:${src('wasm','application/wasm')},
 companyName:'MoonVault',productName:'MoonVault',productVersion:'2.0',
 devicePixelRatio:Math.min(2,window.devicePixelRatio || 1)
},p=>msg.textContent='Лунная башня · '+Math.round(p*100)+'%').then(()=>{msg.remove();game.focus()}).catch(e=>msg.textContent=String(e))
loader.src=${src('loader.js','text/javascript')}
document.body.appendChild(loader)
</script></html>`
}
fs.writeFileSync(path.join(root,'index.html'),page(false))
fs.writeFileSync(path.join(root,'../MoonVault.html'),page(true))

