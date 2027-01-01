// The small JS counterpart to the Unity sample. Runs offline, with no engine install.
function startVillage(config) {
  const {points, shop, threshold, price, hungerRate} = config;
  const distance = (a,b) => Math.hypot(a.x-b.x, a.y-b.y);
  function route(from, destination) {
    // Like Village.Plan, search backwards and break equal-distance ties by point index.
    const cost = points.map(() => Infinity), previous = [], visited = [];
    cost[destination] = 0;
    while (true) {
      let at=-1;
      for (let i=0;i<points.length;i++) {
        if (!visited[i] && (at<0 || cost[i]<cost[at])) at=i;
      }
      if (at<0 || !Number.isFinite(cost[at]) || at===from) break;
      visited[at]=true;
      for (const next of points[at].links) {
        const value = cost[at] + distance(points[at],points[next]);
        if (value >= cost[next]) continue;
        previous[next] = at;
        cost[next] = value;
      }
    }
    if (!Number.isFinite(cost[from])) throw Error("Unreachable waypoint");
    const path = [];
    for (let at=from; at!==destination; at=previous[at]) path.push(previous[at]);
    return {path, length:cost[from]};
  }

  let now = 0;
  class Villager {
    constructor(data) {
      Object.assign(this,data);
      this.x = points[this.start].x;
      this.y = points[this.start].y;
      this.at = this.start;
      this.path = [];
      this.events = [];
      this.index = this.apples = this.duration = this.stateSeconds = 0;
      this.auto = true;
      this.left = false;
      this.log("Joined Willowbrook");
      this.command("Patrol");
    }
    log(text) {
      this.events.unshift({text, time:now});
      this.events.length = Math.min(3,this.events.length);
    }
    moveTo(target) {
      // Replan from either end of the current edge. Never cut through the scenery.
      const paths = [this.at, this.path[0]].filter(p=>p!=null).map(start=>{
        const r = route(start,target);
        const d = distance(this,points[start]);
        if (d>0) r.path.unshift(start);
        return {path:r.path, length:r.length+d};
      });
      this.path = paths.reduce((a,b)=> a.length <= b.length ? a : b).path;
      this.state = "Walking";
      if (!this.path.length) this.arrive();
    }
    command(action) {
      if (action==="Buy" && this.coins<price) return this.log("Need "+price+" coins to buy");
      if (action==="Eat" && !this.apples) return this.log("Buy an apple first");
      this.action = action;
      this.stateSeconds = this.duration = 0;
      if (action==="Patrol" || action==="Buy") {
        const buy = action==="Buy", target = buy ? shop : this.patrol[this.index];
        this.goal = buy ? "Buy an apple" : "Patrol · "+points[target].label;
        this.log(buy ? "Heading to market" : "Patrol to "+points[target].label);
        this.moveTo(target);
      } else {
        this.state = {Eat:"Eating",Rest:"Resting",Idle:"Idle"}[action];
        this.goal = {Eat:"Eat an apple",Rest:"Take a break",Idle:"Awaiting orders"}[action];
        this.duration = action==="Eat" ? 1.6 : 4;
        this.log(this.goal);
      }
    }
    setAuto(value) {
      this.auto = value;
      this.command(value ? "Patrol" : "Idle");
    }
    arrive() {
      this.stateSeconds = 0;
      if (this.action==="Buy") {
        this.state = "Purchasing";
        this.log("Trading with merchant");
        this.duration = 2;
      } else {
        this.index = (this.index+1)%this.patrol.length;
        if (this.coins<Math.max(12,price)) {
          this.coins++;
          this.log("Patrol earned 1 coin");
        }
        this.state = "Idle";
        this.duration = 1;
      }
    }
    tick(dt) {
      this.hunger = Math.min(100,this.hunger+hungerRate*dt);
      if (this.auto && this.action==="Patrol" && this.hunger>=threshold && (this.apples || this.coins>=price))
        this.command(this.apples ? "Eat" : "Buy");
      this.stateSeconds += dt;
      if (this.state==="Walking") {
        const p = points[this.path[0]], d = distance(this,p);
        if (p.x!==this.x) this.left = p.x<this.x;
        if (d <= dt*this.speed) {
          this.x = p.x; this.y = p.y;
          this.at = this.path.shift();
          if (!this.path.length) this.arrive();
        } else {
          this.x += (p.x-this.x)*(dt*this.speed)/d;
          this.y += (p.y-this.y)*(dt*this.speed)/d;
        }
        return;
      }
      if (this.action==="Idle" || this.stateSeconds<this.duration) return;
      if (this.action==="Buy") {
        this.coins -= price;
        this.apples++;
        this.log("Bought apple · −"+price+" coins");
      } else if (this.action==="Eat") {
        this.apples--;
        this.hunger = Math.max(0,this.hunger-55);
        this.log("Ate apple · −55 hunger");
      }
      if (this.auto && this.apples && this.hunger>=threshold) this.command("Eat");
      else this.command(this.auto || this.action==="Patrol" ? "Patrol" : "Idle");
    }
  }
  const villagers = config.villagers.map(data=>new Villager(data));
  return {villagers, get time(){return now;}, tick(dt) {
    now += dt;
    for (const v of villagers) v.tick(dt);
  }};
}
if (typeof module!=="undefined") module.exports=startVillage;
