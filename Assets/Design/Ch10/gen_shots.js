const puppeteer=require('puppeteer-core');
const fs=require('fs');
const path='F:/深蓝计划/拾光集/ShiguangVR/Assets/Resources/Ch10/phone';
const allScreens=[];
const eraTasks=[["e1t1","e1t2","e1t3"],["e2t1"],["e3t1","e3t2","e3t3","e3t4"],["e4t1","e4t2","e4t3","e4t4"],["e5t1","e5t2","e5t3","e5t4"]];
const eraDecs=[["d1","d2"],["d3"],["d4","d5"],["d6"],["d7"]];
const decValues={d1:"keep",d2:"send",d3:"keep",d4:"keep",d5:"keep",d6:"keep",d7:"a"};
(async()=>{
 const browser=await puppeteer.launch({executablePath:'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe',headless:'new',args:['--allow-file-access-from-files','--disable-gpu','--force-device-scale-factor=1']});
 const page=await browser.newPage();
 await page.setViewport({width:410,height:864,deviceScaleFactor:1});
 await page.goto('file:///F:/深蓝计划/拾光集/ShiguangVR/Assets/Design/Ch10/CH10_optimized.html',{waitUntil:'load'});
 await new Promise(r=>setTimeout(r,600));
 const wait=ms=>new Promise(r=>setTimeout(r,ms));
 async function setState(obj){await page.evaluate(obj=>{const C=window.__CH10;C.S.arg=obj.arg===undefined?null:obj.arg;Object.assign(C.S,obj);C.render();},obj);await wait(120)}
 async function shot(key,after){if(after)await page.evaluate(after);const el=await page.$('#phone');if(!el)throw new Error('no phone '+key);await el.screenshot({path:path+'/'+key+'.png'});const hotspots=await page.evaluate(()=>{const phone=document.querySelector('#phone'),p=phone.getBoundingClientRect();return[...document.querySelectorAll('#phone [data-act]')].filter(e=>{const r=e.getBoundingClientRect();return r.width>2&&r.height>2&&r.bottom>0&&r.top<864&&r.right>0&&r.left<410}).map(e=>{const r=e.getBoundingClientRect(),data={};Object.entries(e.dataset).forEach(([k,v])=>data[k]=v);return{act:e.dataset.act,text:e.innerText.trim().slice(0,80),data,x:Math.round(r.x-p.x),y:Math.round(r.y-p.y),w:Math.round(r.width),h:Math.round(r.height)}})});allScreens.push({key,hotspots});console.log(key,hotspots.length)}
 const base={view:'home',era:0,clock:1260,flags:{},dec:{},migrated:[false,false,false,false,false],fate:null,ended:false,qqTab:'board',albumLoaded:{},albumScroll:{},wxLoaded:0,smsLoaded:0,stack:[]};
 await setState(base);await shot('home');
 for(let n=0;n<=5;n++){await setState({...base,view:'mig',era:Math.min(n,4),migrated:[0,1,2,3,4].map(i=>i<n),clock:1260+Math.min(n,4)*28});await shot('migrate_'+n)}
 for(let era=0;era<5;era++){
   const migrated=[0,1,2,3,4].map(i=>i<era);
   await setState({...base,view:'era',era,arg:era,migrated,clock:1260+era*28});await shot('era_'+era+'_base');
   const flags={};eraTasks[era].forEach(id=>flags[id]=true);const dec={};eraDecs[era].forEach(id=>dec[id]=decValues[id]);
   await setState({...base,view:'era',era,arg:era,migrated,clock:1260+era*28,flags,dec});await shot('era_'+era+'_done');
 }
 await setState({...base,view:'qq',qqTab:'board',clock:1288});await shot('qq_board');
 await shot('qq_board_bottom',()=>{const e=document.querySelector('#bdScroll');if(e)e.scrollTop=e.scrollHeight});
 await setState({...base,view:'qq',qqTab:'shuo',clock:1288});await shot('qq_shuo');
 await setState({...base,view:'qq',qqTab:'log',clock:1316});await shot('qq_log');
 for(let i=0;i<6;i++){await setState({...base,view:'qq',qqTab:'log',clock:1316,flags:Object.fromEntries(Array.from({length:i+1},(_,k)=>['log'+k,true]))});await shot('qq_log_'+i)}
 await setState({...base,view:'qq',qqTab:'friend',clock:1288});await shot('qq_friend');
 for(const [key,name] of [['chen','陈晨'],['mom','妈妈'],['other','王梓涵']]){await setState({...base,view:'prof',arg:name,clock:1288});await shot('prof_'+key)}
 await setState({...base,view:'chenReply',clock:1392,dec:{d2:'send'}});await shot('chen_reply');
 await setState({...base,view:'album',clock:1372});await shot('album');
 await setState({...base,view:'albumYear',arg:'high',clock:1372});await shot('album_high');
 await setState({...base,view:'albumYear',arg:'uni',clock:1428});await shot('album_uni');
 for(const [key,y,i,clock] of [['photo_high_lamp','high',70,1372],['photo_high_grad','high',95,1372],['photo_uni_grad','uni',1202,1428]]){await setState({...base,view:'photo',photoY:y,photoIdx:i,arg:y,clock});await shot(key)}
 for(let i=0;i<96;i++){if(i===70||i===95)continue;await setState({...base,view:'photo',photoY:'high',photoIdx:i,arg:'high',clock:1316});await shot('photo_high_'+i)}
 for(let i=0;i<60;i++){await setState({...base,view:'photo',photoY:'uni',photoIdx:i,arg:'uni',clock:1344});await shot('photo_uni_'+i)}
 await setState({...base,view:'sms',clock:1372});await shot('sms');
 await setState({...base,view:'smsMom',clock:1372});await shot('sms_mom');
 await shot('sms_mom_older',()=>{const e=document.querySelector('#smsScroll');if(e){e.scrollTop=0;e.dispatchEvent(new Event('scroll',{bubbles:true}))}});
 await shot('sms_mom_all',()=>{for(let i=0;i<10;i++){const e=document.querySelector('#smsScroll');if(e){e.scrollTop=0;e.dispatchEvent(new Event('scroll',{bubbles:true}))}}});
 await setState({...base,view:'smsStat',clock:1372});await shot('sms_stat');
 await setState({...base,view:'smsBank',clock:1484});await shot('sms_bank');
 await setState({...base,view:'memo',clock:1372});await shot('memo');
 for(const id of ['m1','m2','m3','m4']){await setState({...base,view:'memoItem',arg:id,clock:1372});await shot('memo_'+id)}
 await setState({...base,view:'wx',clock:1428});await shot('wx');
 await setState({...base,view:'wxChat',arg:'mom',era:3,clock:1428});await shot('wx_mom_college');
 await shot('wx_mom_college_voice',()=>{const e=document.querySelector('[data-act="voice"]');if(e)e.click()});
 await wait(2200);await shot('wx_mom_college_voice_done');
 await setState({...base,view:'wxChat',arg:'302',era:3,clock:1428});await shot('wx_302');
 await setState({...base,view:'wxChat',arg:'ex',era:3,clock:1428});await shot('wx_ex');
 await setState({...base,view:'wxChat',arg:'mom',era:4,clock:1484});await shot('wx_mom_work');
 await shot('wx_mom_work_older',()=>{for(let i=0;i<10;i++){const e=document.querySelector('#wxScroll');if(e){e.scrollTop=0;e.dispatchEvent(new Event('scroll',{bubbles:true}))}}});
 await setState({...base,view:'wxStat',era:4,clock:1484});await shot('wx_stat');
 await setState({...base,view:'momReply',era:4,clock:1484,dec:{d7:'a'}});await shot('mom_reply_a');
 await setState({...base,view:'momReply',era:4,clock:1484,dec:{d7:'b'}});await shot('mom_reply_b');
 await setState({...base,view:'mail',clock:1484});await shot('mail');
 for(const id of ['o1','o2','o3','o4']){await setState({...base,view:'mailItem',arg:id,clock:1484});await shot('mail_'+id)}
 await setState({...base,view:'fate',era:4,migrated:[true,true,true,true,true],clock:1500});await shot('fate');
 const combos=[['a','mom','回信'],['a','keep','吃饭了吗'],['a','sell','以旧换新'],['c','mom','寄出去的手机'],['c','keep','已读'],['c','sell','格式化']];
 for(const [reply,fate,title] of combos){await page.reload({waitUntil:'load'});await wait(300);await page.evaluate(({reply,fate})=>{const C=window.__CH10;C.S.migrated=[true,true,true,true,true];C.S.flags={};['e1t1','e1t2','e1t3','e2t1','e3t1','e3t2','e3t3','e3t4','e4t1','e4t2','e4t3','e4t4','e5t1','e5t2','e5t3','e5t4'].forEach(id=>C.S.flags[id]=true);C.S.dec={d1:'keep',d2:'send',d3:'keep',d4:'keep',d5:'keep',d6:'keep',d7:reply};C.S.fate=fate;C.S.ended=false;C.S.clock=1500;C.showEnding()},{reply,fate});await wait(150);await page.screenshot({path:path+'/ending_'+title+'.png'});allScreens.push({key:'ending_'+title,hotspots:[]})}
 fs.writeFileSync('F:/深蓝计划/拾光集/ShiguangVR/Assets/Resources/Ch10/hotspots.json',JSON.stringify({screens:allScreens},null,1),'utf8');
 console.log('DONE',allScreens.length);await browser.close();
})().catch(e=>{console.error(e);process.exit(1)});
