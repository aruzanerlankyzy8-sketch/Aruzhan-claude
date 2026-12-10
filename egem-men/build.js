// node build.js -> renders slides/slide-XX.png (1080x1350) from the data below + photos/selfie.jpg
const { chromium } = require('playwright');
const fs = require('fs'), path = require('path');

const Q = [
  { q: 'Егер мен түс болсам?', a: 'Жылы карамель', e: '🤎', bg: ['#E7C29C', '#A8683D'], pat: '🍂', ink: '#fff' },
  { q: 'Егер мен сусын болсам?', a: 'Даршын қосылған латте', e: '☕', bg: ['#F1E3D1', '#B98A63'], pat: '🤍', ink: '#4A3426' },
  { q: 'Егер мен жыл мезгілі болсам?', a: 'Алғашқы қар жауған қыс', e: '❄️', bg: ['#EEF3F8', '#9DB4CB'], pat: '❄️', ink: '#2F4256' },
  { q: 'Егер мен ел болсам?', a: 'Қарлы тауларымен Швейцария', e: '🏔️', bg: ['#CFE2F3', '#6F93B8'], pat: '🏔️', ink: '#fff' },
  { q: 'Егер мен әшекей болсам?', a: 'Алтын сырға', e: '✨', bg: ['#F6E6B8', '#C4974A'], pat: '✨', ink: '#4A3518' },
  { q: 'Егер мен хобби болсам?', a: 'Саяхат пен фотография', e: '📸', bg: ['#F3D9CF', '#B9727A'], pat: '🗺️', ink: '#fff' },
  { q: 'Егер мен эмоция болсам?', a: 'Шын жүректен шыққан күлкі', e: '😊', bg: ['#FFF1C9', '#F0B35E'], pat: '☀️', ink: '#5A3A12' },
];

const css = `
@import url('https://fonts.googleapis.com/css2?family=Playfair+Display:ital,wght@0,600;1,500&display=swap');
*{box-sizing:border-box;margin:0;padding:0}
body{font-family:Inter,sans-serif;background:#999}
.s{width:1080px;height:1350px;position:relative;overflow:hidden;margin-bottom:20px}
.chat{background:#F7F1EA}
.chat .top{position:absolute;top:0;left:0;right:0;height:150px;display:flex;align-items:center;gap:22px;padding:0 64px;border-bottom:2px solid #EADFD2}
.av{width:72px;height:72px;border-radius:50%;background:linear-gradient(135deg,#C98B5E,#7D4E31);color:#fff;display:flex;align-items:center;justify-content:center;font-size:34px}
.chat .name{font-size:34px;font-weight:600;color:#3D2C21}.chat .st{font-size:24px;color:#9B8A7B;margin-top:4px}
.thread{position:absolute;left:64px;right:64px;top:52%;transform:translateY(-50%);display:flex;flex-direction:column;gap:46px}
.me{align-self:flex-end;max-width:760px;background:#7D4E31;color:#FFF6EE;font-size:46px;line-height:1.3;padding:34px 46px;border-radius:48px 48px 12px 48px}
.me img{display:block;width:100%;height:380px;object-fit:cover;object-position:68% 30%;border-radius:30px;margin-bottom:22px}
.ai{align-self:flex-start;max-width:860px;display:flex;gap:22px;align-items:flex-end}
.ai .av{flex:none;width:64px;height:64px;font-size:30px}
.ai .b{background:#fff;color:#2E241D;font-size:52px;font-weight:600;line-height:1.25;padding:36px 48px;border-radius:48px 48px 48px 12px;box-shadow:0 10px 30px rgba(90,60,30,.08)}
.chat .foot{position:absolute;bottom:60px;left:0;right:0;text-align:center;font-size:24px;letter-spacing:.2em;color:#B3A293;text-transform:uppercase}
.col .pat{position:absolute;inset:-60px;display:grid;grid-template-columns:repeat(7,1fr);font-size:64px;opacity:.22;align-content:space-around;justify-items:center;transform:rotate(-10deg)}
.col .arch{position:absolute;left:190px;top:150px;width:700px;height:860px;border-radius:350px 350px 40px 40px;overflow:hidden;border:14px solid rgba(255,255,255,.85);box-shadow:0 30px 70px rgba(0,0,0,.25)}
.col .arch img{width:100%;height:100%;object-fit:cover;object-position:70% 30%}
.col .badge{position:absolute;left:50%;top:935px;transform:translateX(-50%);width:150px;height:150px;border-radius:50%;background:#fff;display:flex;align-items:center;justify-content:center;font-size:80px;box-shadow:0 14px 34px rgba(0,0,0,.2)}
.col .cap{position:absolute;left:50%;transform:translateX(-50%);bottom:80px;width:max-content;max-width:900px;text-align:center;background:rgba(255,255,255,.88);color:#3A2A1E;padding:22px 54px;border-radius:70px;box-shadow:0 12px 30px rgba(0,0,0,.12);font-family:'Playfair Display',serif;font-size:58px;line-height:1.15;font-style:italic;font-weight:500}
.col .num{position:absolute;top:60px;left:0;right:0;text-align:center;font-size:26px;letter-spacing:.2em;text-transform:uppercase;font-weight:600}
`;

const pad = n => String(n).padStart(2, '0');
const chat = (inner, foot) => `<section class="s chat"><div class="top"><div class="av">✦</div><div><div class="name">Мен туралы сұрақтар</div><div class="st">қысқа әрі нақты жауап</div></div></div><div class="thread">${inner}</div><div class="foot">${foot}</div></section>`;

let html = chat(`<div class="me" style="max-width:640px"><img src="photos/selfie.jpg">Мына суретке қарашы. Мен туралы қысқа жауап берші 🤍</div><div class="ai"><div class="av">✦</div><div class="b">Қарадым. Сұрай бер ✨</div></div>`, 'Парақтаңыз →');
Q.forEach((x, k) => {
  html += chat(`<div class="me">${x.q}</div><div class="ai"><div class="av">✦</div><div class="b">${x.a}.&nbsp;${x.e}</div></div>`, `${pad(k + 1)} / ${pad(Q.length)}`);
  const pat = Array(56).fill(`<span>${x.pat}</span>`).join('');
  html += `<section class="s col" style="background:linear-gradient(160deg,${x.bg[0]},${x.bg[1]});color:${x.ink}"><div class="pat">${pat}</div><div class="num">${x.q.replace('?', '')}</div><div class="arch"><img src="photos/selfie.jpg"></div><div class="badge">${x.e}</div><div class="cap">${x.a}</div></section>`;
});
fs.writeFileSync(path.join(__dirname, 'index.html'), `<!DOCTYPE html><html lang="kk"><head><meta charset="utf-8"><title>Егер мен ... болсам?</title><style>${css}</style></head><body>${html}</body></html>`);

(async () => {
  const out = path.join(__dirname, 'slides'); fs.mkdirSync(out, { recursive: true });
  const b = await chromium.launch(); const p = await b.newPage({ viewport: { width: 1080, height: 1350 } });
  await p.goto('file://' + path.join(__dirname, 'index.html'), { waitUntil: 'networkidle' });
  await p.evaluate(() => document.fonts.ready);
  const s = await p.$$('.s');
  for (let i = 0; i < s.length; i++) await s[i].screenshot({ path: path.join(out, `slide-${pad(i + 1)}.png`) });
  await b.close(); console.log(s.length + ' slides');
})();
