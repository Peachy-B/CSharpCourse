class TweenManager {
  constructor() { this.tweens = []; }
  to(target, props, duration, easing = 'easeOutBack', onComplete = null) {
    const startProps = {};
    for (let key in props) startProps[key] = parseFloat(target[key]) || 0;
    this.tweens.push({ target, startProps, endProps: props, duration, elapsed: 0, easing, onComplete });
  }
  update(dt) {
    for (let i = this.tweens.length - 1; i >= 0; i--) {
      const t = this.tweens[i];
      t.elapsed += dt;
      let progress = Math.min(t.elapsed / t.duration, 1);
      let ease = this.applyEasing(progress, t.easing);
      for (let key in t.endProps) t.target[key] = t.startProps[key] + (t.endProps[key] - t.startProps[key]) * ease;
      if (progress >= 1) {
        if (t.onComplete) t.onComplete();
        this.tweens.splice(i, 1);
      }
    }
  }
  applyEasing(x, type) {
    if (type === 'easeOutQuad') return 1 - (1 - x) * (1 - x);
    if (type === 'easeOutCubic') return 1 - Math.pow(1 - x, 3);
    if (type === 'easeOutBack') {
      const c1 = 1.70158, c3 = c1 + 1;
      return 1 + c3 * Math.pow(x - 1, 3) + c1 * Math.pow(x - 1, 2);
    }
    return x;
  }
}
const tweens = new TweenManager();

function animateScreenIn(screenEl) {
  document.querySelectorAll('.ui-screen').forEach(el => { el.classList.remove('active'); el.style.opacity = 0; });
  screenEl.classList.add('active');
  const proxy = { opacity: 0, y: 30, scale: 0.92 };
  const items = screenEl.querySelectorAll('.tween-item');
  items.forEach(item => { item.style.transform = `translateY(${proxy.y}px) scale(${proxy.scale})`; });
  tweens.to(proxy, { opacity: 1, y: 0, scale: 1 }, 0.45, 'easeOutBack');
  const syncInterval = setInterval(() => {
    screenEl.style.opacity = proxy.opacity;
    items.forEach(item => { item.style.transform = `translateY(${proxy.y}px) scale(${proxy.scale})`; });
    if (proxy.opacity >= 0.99) {
      screenEl.style.opacity = 1;
      items.forEach(item => item.style.transform = 'translateY(0px) scale(1)');
      clearInterval(syncInterval);
    }
  }, 16);
}
