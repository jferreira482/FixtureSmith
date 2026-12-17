// SPDX-License-Identifier: GPL-3.0-or-later
// Keeps a copy of the app so it opens without internet. Online, the newest version always wins.
const C='fixturesmith-1',FILES=['./','manifest.webmanifest','icon-192.png','icon-512.png','icon-maskable.png','apple-touch-icon.png'];
addEventListener('install',e=>{skipWaiting();e.waitUntil(caches.open(C).then(c=>c.addAll(FILES.map(f=>new Request(f,{cache:'reload'})))))});
addEventListener('activate',e=>e.waitUntil(caches.keys().then(k=>Promise.all(k.filter(x=>x.startsWith('fixturesmith-')&&x!==C).map(x=>caches.delete(x)))).then(()=>clients.claim())));
addEventListener('fetch',e=>{
 const u=new URL(e.request.url);if(e.request.method!=='GET'||u.origin!==location.origin||!u.href.startsWith(registration.scope))return;
 const key=e.request.mode==='navigate'?'./':e.request;
 const net=fetch(e.request,{cache:'no-cache'}).then(async r=>{if(r.ok)await(await caches.open(C)).put(key,r.clone());return r});
 e.waitUntil(net.catch(()=>{}));
 // a slow venue network must not keep the app closed: after 3 seconds use the saved copy
 e.respondWith((async()=>{const old=await caches.match(key);if(!old)return net;
  return Promise.race([net.then(r=>r.ok?r:old,()=>old),new Promise(r=>setTimeout(()=>r(old.clone()),3000))])})());
});
