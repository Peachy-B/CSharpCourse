const WEAPONS = window.GAME_DATA.WEAPONS;
const DIFFICULTIES = window.GAME_DATA.DIFFICULTIES;

const gameState = {
  scene: 'TITLE',
  difficulty: DIFFICULTIES.normal,
  round: 1,
  money: DIFFICULTIES.normal.startMoney,
  weapon: WEAPONS.usp,
  armor: 0,
  killsInRound: 0,
  roundWon: false,
  lastBonus: 0
};

const juice = { shake: 0, hitstop: 0, particles: [], decals: [], floatingTexts: [], shells: [] };
function addShake(amount) { juice.shake = Math.min(juice.shake + amount, 22); }
function spawnParticles(x, y, color, count, speed = 150) {
  for (let i = 0; i < count; i++) {
    const a = Math.random() * Math.PI * 2, s = (0.3 + Math.random() * 0.7) * speed;
    juice.particles.push({ x, y, vx: Math.cos(a) * s, vy: Math.sin(a) * s, life: 0.25 + Math.random() * 0.25, maxLife: 0.5, size: 2 + Math.random() * 3, color });
  }
}
function spawnShell(x, y, angle) {
  const ejectAngle = angle + Math.PI / 2 + (Math.random() - 0.5) * 0.4, spd = 70 + Math.random() * 50;
  juice.shells.push({ x, y, vx: Math.cos(ejectAngle) * spd, vy: Math.sin(ejectAngle) * spd, rot: Math.random() * Math.PI, vRot: (Math.random() - 0.5) * 15, life: 1.5 });
}
function spawnFloatingText(x, y, text, color) {
  juice.floatingTexts.push({ x, y, text, color, life: 0.8, vy: -45 });
}

const mapObstacles = [
  { x: 500, y: 10, w: 1000, h: 20, angle: 0, color: '#21262d' },
  { x: 500, y: 690, w: 1000, h: 20, angle: 0, color: '#21262d' },
  { x: 10, y: 350, w: 20, h: 700, angle: 0, color: '#21262d' },
  { x: 990, y: 350, w: 20, h: 700, angle: 0, color: '#21262d' },
  { x: 260, y: 200, w: 90, h: 55, angle: 0.25, color: '#8b5a2b' },
  { x: 260, y: 500, w: 90, h: 55, angle: -0.25, color: '#8b5a2b' },
  { x: 500, y: 350, w: 85, h: 85, angle: Math.PI / 4, color: '#6e4720' },
  { x: 740, y: 210, w: 50, h: 140, angle: 0, color: '#30363d' },
  { x: 740, y: 490, w: 50, h: 140, angle: 0, color: '#30363d' },
  { x: 500, y: 130, w: 130, h: 35, angle: 0, color: '#30363d' },
  { x: 500, y: 570, w: 130, h: 35, angle: 0, color: '#30363d' }
];
mapObstacles.forEach(obs => { obs.verts = SAT.getPolygonVertices(obs.x, obs.y, obs.w, obs.h, obs.angle); });

const canvas = document.getElementById('gameCanvas');
const ctx = canvas.getContext('2d');
const keys = {};
const mouse = { x: 500, y: 350, down: false };

window.addEventListener('keydown', e => {
  keys[e.code] = true;
  if (e.code === 'KeyR' && gameState.scene === 'GAME') player.reload();
});
window.addEventListener('keyup', e => keys[e.code] = false);
canvas.addEventListener('mousemove', e => {
  const rect = canvas.getBoundingClientRect();
  mouse.x = e.clientX - rect.left; mouse.y = e.clientY - rect.top;
});
canvas.addEventListener('mousedown', () => mouse.down = true);
window.addEventListener('mouseup', () => mouse.down = false);

let player = null, enemies = [], bullets = [];

class Player {
  constructor() {
    this.x = 100; this.y = 350; this.r = 16; this.speed = 230;
    this.hp = 100; this.armor = gameState.armor; this.angle = 0;
    this.ammo = gameState.weapon.mag; this.fireTimer = 0;
    this.reloading = false; this.reloadTimer = 0;
    this.muzzleFlash = 0; this.recoilOffset = 0;
  }
  reload() {
    if (this.reloading || this.ammo === gameState.weapon.mag) return;
    this.reloading = true; this.reloadTimer = gameState.weapon.reload;
    playSound('reload'); updateHUD();
  }
  update(dt) {
    this.angle = Math.atan2(mouse.y - this.y, mouse.x - this.x);
    if (this.muzzleFlash > 0) this.muzzleFlash -= dt;
    if (this.recoilOffset > 0) this.recoilOffset = Math.max(0, this.recoilOffset - dt * 40);

    let dx = 0, dy = 0;
    if (keys['KeyW']) dy -= 1;
    if (keys['KeyS']) dy += 1;
    if (keys['KeyA']) dx -= 1;
    if (keys['KeyD']) dx += 1;
    if (dx !== 0 || dy !== 0) {
      const len = Math.hypot(dx, dy);
      this.x += (dx / len) * this.speed * dt;
      this.y += (dy / len) * this.speed * dt;
    }

    for (let obs of mapObstacles) {
      const mtv = SAT.checkCirclePoly(this, obs.verts);
      if (mtv) { this.x += mtv.axis.x * mtv.overlap; this.y += mtv.axis.y * mtv.overlap; }
    }

    if (this.reloading) {
      this.reloadTimer -= dt;
      if (this.reloadTimer <= 0) { this.reloading = false; this.ammo = gameState.weapon.mag; updateHUD(); }
      return;
    }

    if (this.fireTimer > 0) this.fireTimer -= dt;
    if (mouse.down && this.fireTimer <= 0) {
      if (this.ammo > 0) this.shoot();
      else this.reload();
    }
  }
  shoot() {
    const w = gameState.weapon;
    this.ammo--; this.fireTimer = w.rate; this.muzzleFlash = 0.05; this.recoilOffset = w.recoil;
    const spreadAngle = this.angle + (Math.random() - 0.5) * w.spread;
    const barrelX = this.x + Math.cos(this.angle) * 22, barrelY = this.y + Math.sin(this.angle) * 22;
    bullets.push({ x: barrelX, y: barrelY, vx: Math.cos(spreadAngle) * w.speed, vy: Math.sin(spreadAngle) * w.speed, dmg: w.dmg, owner: 'player', life: 1.5 });
    addShake(w.recoil * 0.6);
    spawnShell(this.x + Math.cos(this.angle) * 10, this.y + Math.sin(this.angle) * 10, this.angle);
    spawnParticles(barrelX, barrelY, '#ffa657', 4, 90);
    playSound(w.sound); updateHUD();
    if (this.ammo === 0) this.reload();
  }
  draw() {
    ctx.save(); ctx.translate(this.x, this.y); ctx.rotate(this.angle);
    ctx.fillStyle = '#8b949e'; ctx.fillRect(8 - this.recoilOffset, -3, 18, 6);
    if (this.muzzleFlash > 0) {
      ctx.fillStyle = '#ffdf5d'; ctx.beginPath(); ctx.arc(28, 0, 8 + Math.random() * 5, 0, Math.PI * 2); ctx.fill();
    }
    ctx.fillStyle = '#2f81f7'; ctx.beginPath(); ctx.arc(0, 0, this.r, 0, Math.PI * 2); ctx.fill();
    ctx.lineWidth = 2; ctx.strokeStyle = '#79c0ff'; ctx.stroke();
    ctx.restore();
  }
}

class Enemy {
  constructor(x, y, round, diff) {
    this.x = x; this.y = y; this.r = 16;
    this.hp = diff.enemyBaseHp + round * diff.enemyHpPerRound;
    this.maxHp = this.hp;
    this.speed = diff.enemyBaseSpeed + Math.min(round * diff.enemySpeedPerRound, 90);
    this.damage = diff.enemyBaseDamage + round * diff.enemyDamagePerRound;
    this.fireIntervalBase = diff.enemyFireIntervalBase;
    this.spread = diff.enemySpread;
    this.angle = Math.PI;
    this.fireTimer = 0.8 + Math.random();
    this.hitFlash = 0;
  }
  update(dt) {
    if (this.hitFlash > 0) this.hitFlash -= dt;
    const dx = player.x - this.x, dy = player.y - this.y, dist = Math.hypot(dx, dy);
    this.angle = Math.atan2(dy, dx);

    if (dist > 180) {
      this.x += (dx / dist) * this.speed * dt;
      this.y += (dy / dist) * this.speed * dt;
    }

    for (let obs of mapObstacles) {
      const mtv = SAT.checkCirclePoly(this, obs.verts);
      if (mtv) { this.x += mtv.axis.x * mtv.overlap; this.y += mtv.axis.y * mtv.overlap; }
    }

    for (let other of enemies) {
      if (other === this) continue;
      const d = Math.hypot(this.x - other.x, this.y - other.y);
      if (d < this.r + other.r && d > 0) {
        const push = (this.r + other.r - d) * 0.5;
        this.x += ((this.x - other.x) / d) * push; this.y += ((this.y - other.y) / d) * push;
      }
    }

    this.fireTimer -= dt;
    if (this.fireTimer <= 0 && dist < 550) {
      this.fireTimer = Math.max(0.35, this.fireIntervalBase - gameState.round * 0.08) + Math.random() * 0.35;
      const a = this.angle + (Math.random() - 0.5) * this.spread;
      bullets.push({ x: this.x + Math.cos(this.angle) * 20, y: this.y + Math.sin(this.angle) * 20, vx: Math.cos(a) * 650, vy: Math.sin(a) * 650, dmg: this.damage, owner: 'enemy', life: 1.5 });
      playSound('shoot');
    }
  }
  draw() {
    ctx.save(); ctx.translate(this.x, this.y); ctx.rotate(this.angle);
    ctx.fillStyle = '#6e7681'; ctx.fillRect(8, -3, 16, 6);
    ctx.fillStyle = this.hitFlash > 0 ? '#ffffff' : '#da3633';
    ctx.beginPath(); ctx.arc(0, 0, this.r, 0, Math.PI * 2); ctx.fill();
    ctx.lineWidth = 2; ctx.strokeStyle = '#ff7b72'; ctx.stroke();
    ctx.restore();

    const hpPct = Math.max(0, this.hp / this.maxHp);
    ctx.fillStyle = '#30363d'; ctx.fillRect(this.x - 16, this.y - 26, 32, 4);
    ctx.fillStyle = '#ff7b72'; ctx.fillRect(this.x - 16, this.y - 26, 32 * hpPct, 4);
  }
}

function switchScene(newScene) {
  gameState.scene = newScene;
  document.getElementById('hud').style.display = (newScene === 'GAME') ? 'block' : 'none';
  if (newScene === 'TITLE') animateScreenIn(document.getElementById('screen-title'));
  else if (newScene === 'SHOP') { renderShop(); animateScreenIn(document.getElementById('screen-shop')); }
  else if (newScene === 'GAME') {
    document.querySelectorAll('.ui-screen').forEach(el => { el.classList.remove('active'); el.style.opacity = 0; });
    startRound();
  } else if (newScene === 'RESULT') { renderResult(); animateScreenIn(document.getElementById('screen-result')); }
}

function renderShop() {
  document.getElementById('shop-round').textContent = gameState.round;
  document.getElementById('shop-money').textContent = gameState.money;
  const container = document.getElementById('shop-items-container');
  container.innerHTML = '';

  const items = [
    { type: 'weapon', data: WEAPONS.mp5, desc: 'High fire rate SMG • $1200' },
    { type: 'weapon', data: WEAPONS.ak47, desc: 'High damage Assault Rifle • $2700' },
    { type: 'weapon', data: WEAPONS.awp, desc: 'One-shot Sniper Rifle • $4750' },
    { type: 'armor', name: 'KEVLAR VEST', price: 650, desc: 'Absorbs 50% incoming damage • $650' }
  ];

  items.forEach(item => {
    const div = document.createElement('div');
    div.className = 'shop-item';
    const isEquipped = (item.type === 'weapon' && gameState.weapon.id === item.data.id) || (item.type === 'armor' && gameState.armor >= 100);
    if (isEquipped) div.classList.add('equipped');

    const title = item.type === 'weapon' ? item.data.name : item.name;
    const price = item.type === 'weapon' ? item.data.price : item.price;

    div.innerHTML = `
      <div class="item-info"><h3>${title} ${isEquipped ? '(EQUIPPED)' : ''}</h3><p>${item.desc}</p></div>
      <div class="item-price">$${price}</div>
    `;
    div.onclick = () => {
      if (isEquipped || gameState.money < price) return;
      gameState.money -= price;
      if (item.type === 'weapon') gameState.weapon = item.data;
      if (item.type === 'armor') gameState.armor = 100;
      playSound('buy'); renderShop();
    };
    container.appendChild(div);
  });
}

function startRound() {
  const diff = gameState.difficulty;
  player = new Player();
  enemies = []; bullets = []; juice.decals = []; juice.particles = []; juice.shells = [];
  gameState.killsInRound = 0;

  const enemyCount = Math.floor(diff.baseEnemyCount + (gameState.round - 1) * diff.enemyCountPerRound);
  const spawnPoints = [
    { x: 880, y: 120 }, { x: 880, y: 350 }, { x: 880, y: 580 },
    { x: 640, y: 100 }, { x: 640, y: 600 }, { x: 820, y: 230 }, { x: 820, y: 470 }
  ];
  for (let i = 0; i < enemyCount; i++) {
    const sp = spawnPoints[i % spawnPoints.length];
    enemies.push(new Enemy(sp.x, sp.y, gameState.round, diff));
  }
  updateHUD();
}

function endRound(won) {
  const diff = gameState.difficulty;
  gameState.roundWon = won;
  gameState.armor = player.armor;
  const killReward = gameState.killsInRound * diff.killReward;
  const roundBonus = won ? diff.winBonus : diff.loseBonus;
  const totalEarned = killReward + roundBonus;
  gameState.money += totalEarned;

  if (won) gameState.round++;
  else { gameState.weapon = WEAPONS.usp; gameState.armor = 0; }

  gameState.lastBonus = totalEarned;
  switchScene('RESULT');
}

function renderResult() {
  const titleEl = document.getElementById('result-title');
  titleEl.textContent = gameState.roundWon ? 'COUNTER-TERRORISTS WIN' : 'ELIMINATED';
  titleEl.style.color = gameState.roundWon ? '#3fb950' : '#ff7b72';
  document.getElementById('res-kills').textContent = gameState.killsInRound;
  document.getElementById('res-bonus').textContent = `+$${gameState.lastBonus}`;
  document.getElementById('res-total-money').textContent = `$${gameState.money}`;
}

function updateHUD() {
  document.getElementById('hud-round').textContent = gameState.round;
  document.getElementById('hud-diff').textContent = gameState.difficulty.label;
  document.getElementById('hud-enemies').textContent = enemies.length;
  document.getElementById('hud-money').textContent = gameState.money;
  if (player) {
    document.getElementById('hud-hp').textContent = Math.max(0, Math.ceil(player.hp));
    document.getElementById('hud-armor').textContent = Math.ceil(player.armor);
    document.getElementById('hud-hp-bar').style.width = `${Math.max(0, player.hp)}%`;
    document.getElementById('hud-weapon').textContent = gameState.weapon.name;
    document.getElementById('hud-ammo').textContent = player.ammo;
    document.getElementById('hud-max-ammo').textContent = gameState.weapon.mag;
    document.getElementById('hud-reload').style.display = player.reloading ? 'block' : 'none';
  }
}

document.querySelectorAll('.diff-btn').forEach(btn => {
  btn.onclick = () => {
    document.querySelectorAll('.diff-btn').forEach(b => b.classList.remove('active-diff'));
    btn.classList.add('active-diff');
    const diffKey = btn.dataset.diff;
    gameState.difficulty = DIFFICULTIES[diffKey];
    gameState.money = gameState.difficulty.startMoney;
    playSound('buy');
  };
});

document.getElementById('btn-start').onclick = () => switchScene('SHOP');
document.getElementById('btn-deploy').onclick = () => switchScene('GAME');
document.getElementById('btn-next-shop').onclick = () => switchScene('SHOP');

let lastTime = performance.now();

function updateGame(dt) {
  if (juice.hitstop > 0) { juice.hitstop -= dt; return; }
  player.update(dt);
  enemies.forEach(e => e.update(dt));

  for (let i = bullets.length - 1; i >= 0; i--) {
    const b = bullets[i];
    b.x += b.vx * dt; b.y += b.vy * dt; b.life -= dt;
    let hit = false;
    const bulletCircle = { x: b.x, y: b.y, r: 3 };

    for (let obs of mapObstacles) {
      if (SAT.checkCirclePoly(bulletCircle, obs.verts)) {
        hit = true; spawnParticles(b.x, b.y, '#8b949e', 5, 100); break;
      }
    }

    if (!hit && b.owner === 'player') {
      for (let j = enemies.length - 1; j >= 0; j--) {
        const e = enemies[j];
        if (Math.hypot(b.x - e.x, b.y - e.y) < e.r + 3) {
          hit = true; e.hp -= b.dmg; e.hitFlash = 0.06; playSound('hit');
          spawnParticles(b.x, b.y, '#da3633', 8, 160);
          spawnFloatingText(e.x, e.y - 20, `-${b.dmg}`, '#ffa657');
          juice.decals.push({ x: e.x + (Math.random()-0.5)*14, y: e.y + (Math.random()-0.5)*14, r: 4 + Math.random()*5 });
          if (e.hp <= 0) {
            spawnParticles(e.x, e.y, '#ff7b72', 18, 220); addShake(7); juice.hitstop = 0.035;
            enemies.splice(j, 1); gameState.killsInRound++; updateHUD();
          }
          break;
        }
      }
    }

    if (!hit && b.owner === 'enemy') {
      if (Math.hypot(b.x - player.x, b.y - player.y) < player.r + 3) {
        hit = true; let dmg = b.dmg;
        if (player.armor > 0) {
          const absorbed = Math.min(player.armor, dmg * 0.5);
          player.armor -= absorbed; dmg -= absorbed;
        }
        player.hp -= dmg; addShake(6);
        spawnParticles(player.x, player.y, '#ff7b72', 8, 140);
        spawnFloatingText(player.x, player.y - 20, `-${Math.ceil(dmg)}`, '#ff7b72');
        updateHUD();
        if (player.hp <= 0) { endRound(false); return; }
      }
    }
    if (hit || b.life <= 0) bullets.splice(i, 1);
  }
  if (enemies.length === 0) endRound(true);
}

function updateJuice(dt) {
  if (juice.shake > 0) juice.shake = Math.max(0, juice.shake - dt * 45);
  for (let i = juice.particles.length - 1; i >= 0; i--) {
    const p = juice.particles[i]; p.x += p.vx * dt; p.y += p.vy * dt; p.vx *= 0.92; p.vy *= 0.92; p.life -= dt;
    if (p.life <= 0) juice.particles.splice(i, 1);
  }
  for (let i = juice.shells.length - 1; i >= 0; i--) {
    const s = juice.shells[i]; s.x += s.vx * dt; s.y += s.vy * dt; s.vx *= 0.88; s.vy *= 0.88; s.rot += s.vRot * dt; s.vRot *= 0.9; s.life -= dt;
    if (s.life <= 0) juice.shells.splice(i, 1);
  }
  for (let i = juice.floatingTexts.length - 1; i >= 0; i--) {
    const ft = juice.floatingTexts[i]; ft.y += ft.vy * dt; ft.life -= dt;
    if (ft.life <= 0) juice.floatingTexts.splice(i, 1);
  }
}

function drawGame() {
  ctx.save();
  if (juice.shake > 0) ctx.translate((Math.random() - 0.5) * juice.shake, (Math.random() - 0.5) * juice.shake);

  ctx.fillStyle = '#161b22'; ctx.fillRect(0, 0, canvas.width, canvas.height);
  ctx.strokeStyle = '#1f242c'; ctx.lineWidth = 1;
  for (let x = 0; x < canvas.width; x += 50) { ctx.beginPath(); ctx.moveTo(x, 0); ctx.lineTo(x, canvas.height); ctx.stroke(); }
  for (let y = 0; y < canvas.height; y += 50) { ctx.beginPath(); ctx.moveTo(0, y); ctx.lineTo(canvas.width, y); ctx.stroke(); }

  juice.decals.forEach(d => { ctx.fillStyle = 'rgba(180, 30, 30, 0.45)'; ctx.beginPath(); ctx.arc(d.x, d.y, d.r, 0, Math.PI * 2); ctx.fill(); });
  juice.shells.forEach(s => { ctx.save(); ctx.translate(s.x, s.y); ctx.rotate(s.rot); ctx.fillStyle = '#d29922'; ctx.fillRect(-2, -1, 4, 2); ctx.restore(); });

  mapObstacles.forEach(obs => {
    ctx.fillStyle = obs.color; ctx.beginPath();
    obs.verts.forEach((v, idx) => { if (idx === 0) ctx.moveTo(v.x, v.y); else ctx.lineTo(v.x, v.y); });
    ctx.closePath(); ctx.fill(); ctx.strokeStyle = '#484f58'; ctx.lineWidth = 2; ctx.stroke();
  });

  if (gameState.scene === 'GAME') {
    enemies.forEach(e => e.draw());
    player.draw();
    bullets.forEach(b => {
      ctx.strokeStyle = b.owner === 'player' ? '#ffdf5d' : '#ff7b72'; ctx.lineWidth = 3;
      ctx.beginPath(); ctx.moveTo(b.x, b.y); ctx.lineTo(b.x - b.vx * 0.025, b.y - b.vy * 0.025); ctx.stroke();
    });
  }

  juice.particles.forEach(p => { ctx.globalAlpha = Math.max(0, p.life / p.maxLife); ctx.fillStyle = p.color; ctx.beginPath(); ctx.arc(p.x, p.y, p.size, 0, Math.PI * 2); ctx.fill(); });
  ctx.globalAlpha = 1;
  juice.floatingTexts.forEach(ft => { ctx.globalAlpha = Math.max(0, ft.life / 0.8); ctx.fillStyle = ft.color; ctx.font = 'bold 15px sans-serif'; ctx.fillText(ft.text, ft.x - 10, ft.y); });
  ctx.globalAlpha = 1;
  ctx.restore();
}

function loop(now) {
  const dt = Math.min((now - lastTime) / 1000, 0.05);
  lastTime = now;
  tweens.update(dt);
  if (gameState.scene === 'GAME') updateGame(dt);
  updateJuice(dt);
  drawGame();
  requestAnimationFrame(loop);
}

animateScreenIn(document.getElementById('screen-title'));
requestAnimationFrame(loop);
