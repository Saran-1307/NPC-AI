const assert = require("node:assert/strict");
const fs = require("node:fs");
const simulate = require("../Preview/simulation.js");
const data = require("../Assets/Resources/Willow/VillageConfig.json");
const source = fs.readFileSync("Preview/data.js","utf8");
assert.deepEqual(data,JSON.parse(source.slice(source.indexOf("{"), source.lastIndexOf("}")+1)));
const sim = simulate(data);
const pip = sim.villagers[0];
function advance(seconds) {for (let i=0;i<seconds*60;i++) sim.tick(1/60);}
pip.setAuto(false);
pip.command("Buy");
advance(7);
assert.equal(pip.state,"Purchasing");
pip.command("Rest");
advance(5);
assert.equal(pip.coins,12);
assert.equal(pip.apples,0);
pip.command("Buy");
advance(3);
assert.equal(pip.coins,9);
assert.equal(pip.apples,1);
const hunger=pip.hunger;
pip.command("Eat");
advance(2);
assert(pip.hunger < hunger-50);
assert.equal(pip.apples,0);
pip.command("Patrol");
advance(1);
pip.setAuto(false);
const pos=[pip.x,pip.y];
advance(5);
assert.deepEqual([pip.x,pip.y],pos);

const village=simulate(data);
const trace=village.villagers.map(()=>[]);
for(let t=0;t<120;t++) {
  for(let i=0;i<60;i++) village.tick(1/60);
  village.villagers.forEach((v,j)=>{
    const {name,x:X,y:Y,coins:Coins,apples:Apples,hunger:Hunger,state,action}=v;
    trace[j].push({name,X,Y,Coins,Apples,Hunger,state,action});
  });
}
for (const points of trace) {
  assert(points.some(p=>p.state==="Purchasing"));
  assert(points.some(p=>p.state==="Eating"));
  assert(points.every(p=>p.Coins>=0 && p.Apples>=0 && p.Hunger<=100));
}
console.log("Browser behavior tests passed.");
if (process.argv.includes("--compare")) {
  const actual=trace.flat();
  const expected=JSON.parse(fs.readFileSync("Builds/trace.json","utf8"));
  assert.equal(expected.length,actual.length);
  expected.forEach((sample,i)=>{
    for(const key in sample){
      const a=actual[i][key], b=sample[key];
      assert(typeof b==="number" ? Math.abs(a-b)<1e-5 : a===b,
        sample.name+" at "+(i%120+1)+"s: "+key+" differs. Browser "+a+", C# "+b);
    }
  });
  console.log("All 360 browser samples matched C#.");
}

// Validate internal file IDs and the external GUIDs in the demo scene.
const scene = fs.readFileSync("Assets/Willowbrook.unity","utf8");
const ids = new Set([...scene.matchAll(/^--- !u!\d+ &(\d+)/gm)].map(m=>m[1]));
const guids = new Set();
function readMeta(dir){
  for(const ent of fs.readdirSync(dir,{withFileTypes:true})){
    const p=dir+"/"+ent.name;
    if (ent.isDirectory()) readMeta(p);
    else if(p.endsWith(".meta")){
      const guid=fs.readFileSync(p,"utf8").match(/^guid: (\w+)/m)[1];
      assert(!guids.has(guid) && fs.existsSync(p.slice(0,-5)),p);
      guids.add(guid);
    }
  }
}
readMeta("Assets");
readMeta("Packages/com.reinforce.townfolk2d");
for(const [,id,guid] of scene.matchAll(/\{fileID: (\d+)(?:, guid: (\w+), type: 3)?\}/g)){
  assert(guid ? guids.has(guid) : id==="0" || ids.has(id), "Broken scene reference "+(guid||id));
}
console.log("Scene reference checks passed.");
