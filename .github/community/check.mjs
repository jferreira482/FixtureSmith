// SPDX-License-Identifier: GPL-3.0-or-later
// Checks a shared personality, and publishes or removes it when the repository owner says so.
// What people write in an issue is only ever read as data here, never run or put in a shell command.
import fs from 'node:fs';import zlib from 'node:zlib';import {createHash} from 'node:crypto';import {pathToFileURL} from 'node:url';
const DIR='community/fixtures/',CONSOLES=['Avolites Titan','grandMA2','dot2','grandMA3','ChamSys MagicQ'];
const src=fs.readFileSync('src/index.html','utf8'),cleanFx=new Function(src.slice(src.indexOf('*/',src.indexOf('/* clean:start'))+2,src.indexOf('/* clean:end */'))+';return cleanFx')();
const FN=new Set(JSON.parse(fs.readFileSync('.github/community/functions.json','utf8')));
export function read(body){
 const codes=[...new Set(String(body??'').match(/FS1\.[A-Za-z0-9_-]{20,}/g)||[])];
 if(codes.length!==1)throw Error(codes.length?'there is more than one code':'there is no code');
 if(codes[0].length>60000)throw Error('the code is too long');
 let raw;try{raw=JSON.parse(zlib.gunzipSync(Buffer.from(codes[0].slice(4),'base64url'),{maxOutputLength:4e6}).toString('utf8'))}catch{throw Error('the code is cut short or damaged')}
 const fx=cleanFx(raw),all=fx.modes.map(m=>m||fx),warn=[];
 all.forEach((m,k)=>m.ch.forEach((c,i)=>{
  if(!FN.has(c.fn))throw Error('unknown function in mode '+(k+1)+', channel '+(i+1));
  let end=-1;for(const r of[...c.ranges].sort((a,b)=>a.from-b.from)){if(r.from<=end)throw Error('overlapping ranges in mode '+(k+1)+', channel '+(i+1));end=r.to}
  if(c.fn==='oth')warn.push('mode '+(k+1)+', channel '+(i+1)+': unknown function')}));
 const sec=String(body).split(/^### /m).find(s=>s.startsWith('Tested with'))||'',tested=CONSOLES.filter(c=>sec.includes(c)&&!sec.includes('Not tested yet'));
 return{fx,tested,warn,modes:all.map(m=>({n:m.mode||m.ch.length+'CH',c:m.ch.length})),hash:createHash('sha256').update(codes[0]+'|'+tested).digest('hex').slice(0,16)};
}
const entries=()=>fs.readdirSync(DIR).filter(f=>/^\d+\.json$/.test(f)).map(f=>JSON.parse(fs.readFileSync(DIR+f,'utf8')));
export function index(){const l=entries().map(({fx,...m})=>m).sort((a,b)=>(a.maker+a.name).localeCompare(b.maker+b.name,'en')||a.id-b.id);fs.writeFileSync('community/index.json','['+l.map(x=>'\n'+JSON.stringify(x)).join(',')+(l.length?'\n':'')+']\n');return l}
export function publish(n,d,by){fs.writeFileSync(DIR+n+'.json',JSON.stringify({id:n,name:d.fx.name,maker:d.fx.maker,modes:d.modes,tested:d.tested,by,at:new Date().toISOString().slice(0,10),fx:d.fx})+'\n');index()}
export function remove(n){const f=DIR+n+'.json';if(!fs.existsSync(f))return false;fs.unlinkSync(f);index();return true}
const plain=s=>String(s).replace(/[`\r\n]/g,"'");
export function report(d){
 const same=entries().filter(e=>(e.maker+e.name).toLowerCase()===(d.fx.maker+d.fx.name).toLowerCase());
 const rows=d.fx.modes.map(m=>m||d.fx).map((m,k)=>'Mode '+plain(m.mode||k+1)+' ('+m.ch.length+' channels)\n'+m.ch.slice(0,160).map((c,i)=>'  '+(i+1)+'. '+plain(c.name)+' ['+c.fn+']'+(c.ranges.length?' '+c.ranges.length+' ranges':'')).join('\n')).join('\n\n').slice(0,50000);
 return '<!-- fs:'+d.hash+' -->\n**The file is fine and is waiting for approval.** / **O ficheiro está bom e aguarda aprovação.**\n\n```text\n'+plain(d.fx.maker+' '+d.fx.name)+'\nTested on: '+(d.tested.join(', ')||'not tested yet')+(d.warn.length?'\nTo confirm: '+d.warn.slice(0,20).join('; '):'')+(same.length?'\nSame name already published: '+same.map(e=>'no. '+e.id).join(', '):'')+'\n```\n\n<details><summary>Channels / Canais</summary>\n\n```text\n'+rows+'\n```\n\n</details>\n\nOwner: comment `/approve` to publish it, or close this issue to refuse it. / Dono: comente `/aprovar` para publicar, ou feche para recusar.';
}
async function main(){
 const ev=JSON.parse(fs.readFileSync(process.env.GITHUB_EVENT_PATH,'utf8')),n=ev.issue.number,out=o=>fs.appendFileSync(process.env.GITHUB_OUTPUT,o+'\n');
 const api=async(path,method='GET',body)=>{const r=await fetch(process.env.GITHUB_API_URL+'/repos/'+process.env.GITHUB_REPOSITORY+path,{method,headers:{authorization:'Bearer '+process.env.GH_TOKEN,accept:'application/vnd.github+json'},body:body&&JSON.stringify(body)});if(!r.ok)throw Error('GitHub '+r.status);return r.json()};
 const say=body=>api('/issues/'+n+'/comments','POST',{body});
 if(process.argv[2]==='done'){const gone=process.env.DONE==='removed';await say(gone?'Removed from the Community list. / Retirado da lista da Comunidade.':'Published. It appears in the app in about 5 minutes. Thank you! / Publicado. Aparece na app dentro de cerca de 5 minutos. Obrigado!');await api('/issues/'+n,'PATCH',{state:'closed',state_reason:gone?'not_planned':'completed'});return}
 // read the issue again: the text may have changed since this run was queued
 const issue=await api('/issues/'+n);
 if(!ev.comment){if(issue.state!=='open')return;let d;try{d=read(issue.body)}catch(e){await say('This personality cannot be accepted yet: '+plain(e.message)+'. Edit the issue to try again. / Ainda não pode ser aceite. Edite o pedido para tentar de novo.');return}await say(report(d));return}
 // only the owner gets here: the workflow checks who wrote the comment, and so does this line
 if(ev.comment.author_association!=='OWNER')return;
 const cmd=ev.comment.body.trim().toLowerCase();
 if(/^\/(remove|apagar)$/.test(cmd)){if(remove(n))out('result=removed');else await say('It is not in the list. / Não está na lista.');return}
 if(!/^\/(approve|aprovar)$/.test(cmd))return;
 let d;try{d=read(issue.body)}catch(e){await say('Not published: '+plain(e.message)+'.');return}
 // publish only what the last report showed, so an edit made after it cannot slip in
 const cs=[];for(let p=1;p<20;p++){const a=await api('/issues/'+n+'/comments?per_page=100&page='+p);cs.push(...a);if(a.length<100)break}
 const seen=cs.filter(c=>c.user.login==='github-actions[bot]'&&c.body.startsWith('<!-- fs:')).pop();
 if(!seen||seen.body.slice(8,24)!==d.hash){await say(report(d)+'\n\nIt changed since the last check. Look at it and approve again. / Mudou desde a última verificação. Veja e aprove outra vez.');return}
 publish(n,d,issue.user.login);out('result=published');
}
if(process.argv[1]&&import.meta.url===pathToFileURL(process.argv[1]).href)await main();
