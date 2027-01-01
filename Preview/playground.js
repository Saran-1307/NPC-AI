"use strict";
const $ = id => document.getElementById(id);
const canvas = document.querySelector("canvas"), ctx = canvas.getContext("2d");
const files = ["Village",...village.villagers.map(v=>v.name)];
const art = Object.fromEntries(files.map(name=>{
  const img = new Image();
  img.src = "../Assets/Resources/Willow/"+name+".png";
  return [name,img];
}));
let sim=startVillage(village), selected=0, rate=1, paused=false, lastEvent, scale;
const current=()=>sim.villagers[selected];
const overrides=new Map();
const key=(v,slot)=>v.name+"/"+slot;
const previewFace=$("sample").firstElementChild;
let slot="Idle";
function sprite(v,state,t) {
  const replacement=overrides.get(key(v,state));
  if (replacement) {
    const {image,count}=replacement;
    return {image,count,frame:Math.floor(t*8)%count};
  }
  let frame = Math.floor(t*2)%2;
  if (state==="Walking") frame=[0,2,3,4][Math.floor(t*8)%4];
  if (state==="Purchasing") frame=5;
  if (state==="Eating") frame=6;
  if (state==="Resting") frame=7;
  return {image:art[v.name],frame,count:8};
}
function showFrame(element,{image,frame,count}) {
  if (element.spriteSource!==image) {
    element.spriteSource=image;
    element.style.backgroundImage="url("+image.src+")";
    element.style.backgroundSize=(100*count)+"% 100%";
  }
  element.style.backgroundPosition=(100*frame/Math.max(1,count-1))+"% 0";
}
function selectSlot(name) {
  slot=name;
  for (const b of $("slots").children) b.setAttribute("aria-pressed",b.textContent===name);
  const replacement=overrides.get(key(current(),slot));
  $("restore").disabled=!replacement;
  $("upload-status").textContent=replacement ? replacement.name+" · "+replacement.count+(replacement.count===1?" frame":" frames") : "Using the default "+name.toLowerCase()+" sprite.";
}
function refreshPortraits() {
  showFrame($("face"),sprite(current(),"Idle",0));
  sim.villagers.forEach((v,i)=>showFrame($("villagers").children[i].firstElementChild,sprite(v,"Idle",0)));
}
for (const b of $("slots").children) b.onclick=()=>selectSlot(b.textContent);
$("edit").onclick=()=>{
  $("sprite-heading").textContent=current().name+" · Character sprites";
  selectSlot(current().state);
  $("sprites").showModal();
};
$("done").onclick=()=>$("sprites").close();
$("choose").onclick=()=>$("upload").click();
$("restore").onclick=()=>{
  const id=key(current(),slot);
  URL.revokeObjectURL(overrides.get(id).image.src);
  overrides.delete(id);
  selectSlot(slot);
  refreshPortraits();
};
$("upload").onchange=async e=>{
  const file=e.target.files[0];
  if (!file) return;
  e.target.value="";
  const id=key(current(),slot), image=new Image();
  image.src=URL.createObjectURL(file);
  try {
    if (file.type!=="image/png" || file.size>8*1024*1024) throw Error();
    await image.decode();
    const count=image.width/image.height;
    if(!Number.isInteger(count)||count<1||count>32||image.width>8192) throw Error();
    if(overrides.has(id)) URL.revokeObjectURL(overrides.get(id).image.src);
    overrides.set(id,{image,count,name:file.name});
    selectSlot(slot);
    refreshPortraits();
  } catch {
    URL.revokeObjectURL(image.src);
    $("upload-status").textContent="Use a square PNG or horizontal strip up to 8192 px wide and 8 MB.";
  }
};
function clock(t) {
  return [Math.floor(t/60),Math.floor(t)%60].map(n=>String(n).padStart(2,"0")).join(":");
}
function sync() {
  const v=current();
  $("state").textContent = v.state;
  $("goal").textContent = v.goal;
  $("coins").textContent = v.coins;
  $("apples").textContent = v.apples;
  $("hunger").textContent = Math.floor(v.hunger)+"%";
  $("fill").style.width = v.hunger+"%";
  $("auto").checked = v.auto;
  $("time").textContent = clock(sim.time);
  for (const b of document.querySelectorAll("[data-action]"))
    b.setAttribute("aria-pressed",b.dataset.action===v.action);
  if (lastEvent===v.events[0]) return;
  lastEvent=v.events[0];
  $("events").replaceChildren(...v.events.map(e=>{
    const li=document.createElement("li"), time=document.createElement("time");
    time.textContent=clock(e.time);
    li.append(time,e.text);
    return li;
  }));
}
function select(i) {
  selected=(i+sim.villagers.length)%sim.villagers.length;
  $("name").textContent=current().name;
  refreshPortraits();
  [...$("villagers").children].forEach((b,index)=>b.setAttribute("aria-pressed",index===selected));
  sync();
}
sim.villagers.forEach((v,i)=>{
  const button=document.createElement("button"), face=document.createElement("span");
  face.className="face";
  face.style.backgroundImage="url("+art[v.name].src+")";
  button.append(face,v.name);
  button.onclick=()=>select(i);
  $("villagers").append(button);
});
$("next").onclick=()=>select(selected+1);
$("prev").onclick=()=>select(selected-1);
$("auto").onchange=e=>{current().setAuto(e.target.checked);sync();};
for(const b of document.querySelectorAll("[data-action]"))
  b.onclick=()=>{ current().command(b.dataset.action); sync(); };
for(const button of document.querySelectorAll("[data-rate]"))
  button.onclick=()=>{
    rate=+button.dataset.rate;
    for (const b of document.querySelectorAll("[data-rate]"))
      b.setAttribute("aria-pressed",b===button);
  };
function pause(value) {
  paused=value;
  const b=$("pause");
  b.querySelector("span").textContent=paused?"Play":"Pause";
  b.setAttribute("aria-label",paused?"Resume simulation":"Pause simulation");
  b.querySelector("svg").innerHTML=paused?'<path d="M5 3L17 10L5 17Z" fill="currentColor"/>':'<path d="M6 4v12M14 4v12" stroke-width="3.5"/>';
}
$("pause").onclick=()=>pause(!paused);
$("reset").onclick=()=>{
  sim=startVillage(village);
  document.querySelector("[data-rate]").click();
  pause(false);
  select(0);
};
document.addEventListener("keydown",e=>{
  if(e.code==="Space" && e.target===document.body) { e.preventDefault(); if(!e.repeat)pause(!paused); }
});
function hit(e) {
  const b=canvas.getBoundingClientRect();
  const x=(e.clientX-b.left)*480/b.width, y=(e.clientY-b.top)*320/b.height;
  let best=19, index=-1;
  sim.villagers.forEach((v,i)=>{
    const d=Math.hypot(v.x-x,v.y-15-y);
    if (d<best) {best=d; index=i;}
  });
  return index;
}
canvas.onpointermove=e=>{canvas.style.cursor=hit(e)>=0?"pointer":"default";};
canvas.onclick=e=>{const i=hit(e);if(i>=0)select(i);};
function circle(x,y,r,fill) {
  ctx.fillStyle=fill;
  ctx.beginPath();ctx.arc(x,y,r,0,Math.PI*2);ctx.fill();
}
function ambient(t) {
  for(let i=0;i<5;i++) {
    const life=(t*.26+i/5)%1;
    circle(135+life*9,14-life*22,2+life*3,"rgba(255,244,212,"+(.55-life*.55)+")");
  }
  for (let i=0;i<26;i++) {
    const y=(i*67+t*6)%320;
    if(y>122 && y<185)continue;
    const x=417+Math.floor(Math.abs(y-146)/16)*2-Math.floor(Math.max(0,y-208)/6)+Math.sin(i*23)*12;
    ctx.fillStyle="#cbffff";
    ctx.fillRect(Math.floor(x),Math.floor(y),2+2*Math.sin(i+t*2),1);
  }
  for (let i=0;i<23;i++) {
    const x=(i*117+t*4)%480,y=(i*59+6*Math.sin(t+i)+320)%320;
    ctx.fillStyle="#fff9a2ac";
    ctx.fillRect(Math.floor(x),Math.floor(y),1.5,1.5);
  }
}
function path(v) {
  if (!v.path.length || !$("route").checked || v.state!=="Walking") return;
  let p=v;
  for (const index of v.path) {
    const q=village.points[index], d=Math.hypot(q.x-p.x,q.y-p.y);
    for (let i=5;i<d;i+=7) {
      const x=p.x+(q.x-p.x)*i/d,y=p.y+(q.y-p.y)*i/d;
      circle(x,y,1.95,"#7f553fbe");circle(x,y,1.25,"#fff6cb");
    }
    p=q;
  }
  circle(p.x,p.y,5,"#1d4540");circle(p.x,p.y,3.6,"#97ffbf");circle(p.x,p.y,1.6,"#326458");
}
function actor(v,t) {
  const x=Math.round(v.x),y=Math.round(v.y);
  ctx.save();ctx.translate(x,y);
  ctx.fillStyle="#43283452";ctx.beginPath();ctx.ellipse(0,-1,12,3.5,0,0,Math.PI*2);ctx.fill();
  if (v===current()) {
    ctx.strokeStyle="#203835";ctx.lineWidth=2.7;ctx.beginPath();ctx.ellipse(0,-1,14,5,0,0,Math.PI*2);ctx.stroke();
    ctx.strokeStyle="#9affc8";ctx.lineWidth=1.4;ctx.stroke();
  }
  const {image,frame}=sprite(v,v.state,t);
  if (v.left)ctx.scale(-1,1);
  const w=image.height;
  ctx.drawImage(image,frame*w,0,w,w,-16,-31,32,32);
  ctx.restore();
}
function tag(v) {
  const below=v.y<138 && v.x>310;
  const x=Math.round(v.x),y=Math.round(v.y)+(below?23:-36);
  ctx.font="bold 8px Segoe UI, sans-serif";ctx.textAlign="center";
  const w=Math.ceil(ctx.measureText(v.name).width)+13;
  ctx.fillStyle="#15242b";
  ctx.beginPath();ctx.roundRect(x-w/2,y-15,w,13,4);ctx.fill();
  const tip=below?y-14:y-3;
  ctx.beginPath();ctx.moveTo(x-3,tip);ctx.lineTo(x+3,tip);ctx.lineTo(x,tip+(below?-4:4));ctx.fill();
  ctx.fillStyle="#a3fcca";ctx.fillText(v.name,x,y-5.8);
}
function render() {
  ctx.setTransform(scale,0,0,scale,0,0);
  ctx.imageSmoothingEnabled=false;
  ctx.drawImage(art.Village,0,0);
  ambient(sim.time);
  path(current());
  for (const v of [...sim.villagers].sort((a,b)=>a.y-b.y || (a===current()?1:-1)))actor(v,sim.time);
  tag(current());
}
let last,acc=0,ui=0;
function loop(ms) {
  const dt=Math.min(.1,(ms-(last??ms))/1000);
  last=ms;
  if ($("sprites").open) {
    showFrame(previewFace,sprite(current(),slot,ms/1000));
  } else if (!paused) {
    acc+=dt*rate;
    while(acc>=1/60){sim.tick(1/60);acc-=1/60;}
    ui+=dt;
    if(ui>=.08){sync();ui=0;}
  }
  render();
  requestAnimationFrame(loop);
}
Promise.all(Object.values(art).map(img=>img.decode())).then(()=>{
  scale=canvas.width/480;
  select(0);
  requestAnimationFrame(loop);
}).catch(()=>{
  $("error").hidden=false;
  $("error").textContent="Village art could not load. Keep Preview and Assets together or use the standalone preview.";
});
