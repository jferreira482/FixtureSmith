// SPDX-License-Identifier: GPL-3.0-or-later
const COFFEE='https://ko-fi.com/Q8B72CLMP4';
const GOAT='jferreira482'; // GoatCounter site code. Empty: nothing is counted or sent
const g=/^([\w-]+)\.github\.io$/.exec(location.hostname),repo=g?'https://github.com/'+g[1]+'/'+location.pathname.split('/')[1]:'https://github.com/jferreira482/FixtureSmith';
const TO={exe:repo+'/releases/latest/download/FixtureSmith.exe',issues:repo+'/issues/new/choose',code:repo};
document.querySelectorAll('[data-to]').forEach(a=>a.href=TO[a.dataset.to]);
const c=document.getElementById('coffee');if(COFFEE&&c){c.href=COFFEE;c.hidden=false}
// the app reads the same setting, so a choice made here is kept there
document.querySelectorAll('a[data-lang]').forEach(a=>a.addEventListener('click',()=>{try{localStorage.setItem('fixturesmith.lang',a.dataset.lang)}catch(e){}}));
if(GOAT){
document.getElementById('count').hidden=false;
let skip=!g||navigator.webdriver||window!==parent;try{if(location.hash==='#dontcount')localStorage.setItem('fixturesmith.dontcount','1');if(localStorage.getItem('fixturesmith.dontcount'))skip=true}catch(e){}
const hit=(p,t,e)=>{if(skip)return;const q=new URLSearchParams({p,t,rnd:Math.random().toString(36).slice(2,7)});if(e)q.set('e','true');else if(document.referrer&&!document.referrer.startsWith(location.origin))q.set('r',document.referrer);const u='https://'+GOAT+'.goatcounter.com/count?'+q;try{if(navigator.sendBeacon&&navigator.sendBeacon(u))return}catch(x){}new Image().src=u};
const first=()=>{if(document.visibilityState!=='visible')return;document.removeEventListener('visibilitychange',first);hit(g?location.pathname.replace(/^\/[^/]+/,'').replace(/index\.html$/,''):'/',document.title)};
document.addEventListener('visibilitychange',first);first();
const on=(q,p,t)=>document.querySelectorAll(q).forEach(a=>{for(const n of ['click','auxclick'])a.addEventListener(n,ev=>{if(ev.button<2)hit(p,t,true)})});
on('[data-to=exe]','download','Download for Windows');on('a[href$="app/"]','open-app','Open in the browser');on('#coffee','coffee','Buy me a coffee');
}
