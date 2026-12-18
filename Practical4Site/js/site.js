// «Ақылды емхана» — тапсырмаларды сайтта орындау.
// ▶ Орындау батырмасы /api/task/{n}/{syntax} мекенжайын шақырады: LINQ сұранысы C#-та (серверде) орындалады.
// Сервер жоқ болса (тек HTML нұсқасы), сол сұраныстың JavaScript баламасы браузерде орындалады.
{
  const $ = (s, r = document) => r.querySelector(s);
  const $$ = (s, r = document) => [...r.querySelectorAll(s)];
  const esc = v => String(v).replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
  const sleep = ms => new Promise(r => setTimeout(r, ms));

  // Көшіру батырмалары
  for (const b of $$('.copy')) b.addEventListener('click', async () => {
    try { await navigator.clipboard.writeText(b.closest('.term').querySelector('code').innerText); b.textContent = 'Көшірілді ✓'; }
    catch { b.textContent = 'Көшіру мүмкін емес'; }
    setTimeout(() => b.textContent = 'Көшіру', 1800);
  });

  const host = $('#task');
  if (host) {
    const task = +host.dataset.task;
    let min = +(host.dataset.min ?? 2);

    // ---------- JS баламасы (тек сервер жоқ кезде) ----------
    const COLORS = ['#ff6b5b', '#12b5a6', '#f5a623', '#4c7cf0', '#d6457a', '#7b61ff', '#2e9e4f'];
    function local(n, syntax) {
      const P = window.SEED || [];
      const t0 = performance.now();
      const order = [...new Set(P.map(p => p.doctor))];
      const map = d => ({ doctor: d.doctor, count: d.count, patients: d.patients, color: COLORS[Math.max(order.indexOf(d.doctor), 0) % COLORS.length], initial: d.doctor[0].toUpperCase() });
      const groups = Object.values(P.reduce((a, p) => ((a[p.doctor] ??= { doctor: p.doctor, count: 0, patients: [] }).count++, a[p.doctor].patients.push(p.name), a), {}));
      const max = groups.length ? Math.max(...groups.map(g => g.count)) : 0;
      const sorted = [...groups].sort((a, b) => b.count - a.count || a.doctor.localeCompare(b.doctor, 'kk'));
      let items = n === 1 ? groups : n === 2 ? groups.filter(g => g.count === max) : n === 3 ? groups.filter(g => g.count > min) : sorted;
      if (n === 2 || n === 3) items = items.map(g => ({ ...g, patients: [] }));
      const names = { 1: 'Task1', 2: 'Task2', 3: 'Task3', 4: 'Task4' };
      return {
        task: n, syntax: syntax === 'query' ? 'Query Syntax' : 'Method Syntax',
        call: `DoctorWorkloadService.${names[n]}_${syntax === 'query' ? 'Query' : 'Method'}(${n === 3 ? min : ''})`,
        engine: 'JavaScript баламасы (браузер)', elapsedMs: performance.now() - t0,
        totalPatients: P.length, groups: groups.length, max, min,
        items: items.map(map), all: sorted.map(map)
      };
    }

    async function fetchRun(syntax) {
      try {
        if (location.protocol === 'file:') throw 0;
        const r = await fetch(`/api/task/${task}/${syntax}?min=${min}`, { cache: 'no-store' });
        if (!r.ok) throw 0;
        return await r.json();
      } catch { return local(task, syntax); }
    }

    // ---------- Сызу ----------
    const bars = (items, scale, th) => {
      if (!items.length) return `<div class="empty"><svg viewBox="0 0 120 40"><path d="M0 20h120"/></svg><p>Нәтиже бос — шартқа сәйкес дәрігер жоқ.</p></div>`;
      scale = Math.max(scale, 1);
      const thLine = th == null ? '' : `<div class="th" style="left:calc(50px + (100% - 50px) * ${Math.min(th / scale, 1)})"><span>шек: ${th}</span></div>`;
      return `<div class="bars ${th == null ? '' : 'has-th'}">${thLine}${items.map((d, i) => `
        <div class="brow ${th == null || d.count > th ? '' : 'dim'}" style="--c:${esc(d.color)};--d:${i * 140}ms">
          <span class="ava">${esc(d.initial)}</span>
          <div class="bmain">
            <div class="bname"><b>${esc(d.doctor)}</b><span>${d.count} пациент</span></div>
            <div class="btrack"><i style="width:${d.count * 100 / scale}%"></i></div>
            ${d.patients?.length ? `<div class="chips">${d.patients.map(p => `<em>${esc(p)}</em>`).join('')}</div>` : ''}
          </div>
        </div>`).join('')}</div>`;
    };

    const visual = r => {
      const scale = Math.max(r.max, task === 3 ? min + 1 : 1);
      if (task === 1) return `<div class="docs">${r.items.map((d, i) => `
        <article class="doc pop" style="--c:${esc(d.color)};--d:${i * 150}ms">
          <span class="ava big">${esc(d.initial)}</span><h3>${esc(d.doctor)}</h3>
          <div class="ring" style="--p:${d.count * 100 / Math.max(r.max, 1)}"><b>${d.count}</b><small>пациент</small></div>
          <div class="chips">${d.patients.map(p => `<em>${esc(p)}</em>`).join('')}</div>
        </article>`).join('')}</div>`;
      if (task === 2) return r.items.length ? `<div class="winners">${r.items.map((d, i) => `
        <div class="winner pop" style="--c:${esc(d.color)};--d:${i * 200}ms"><span class="crown">♛</span>
          <span class="ava big">${esc(d.initial)}</span><b>${esc(d.doctor)}</b>
          <span class="score">${d.count} <small>пациент</small></span></div>`).join('')}</div>` : bars([], 1);
      if (task === 3) return bars(r.all, scale, min);
      const order = [1, 0, 2].filter(i => i < r.items.length);
      return `<div class="podium">${order.map(i => { const d = r.items[i], rank = i + 1; return `
        <div class="step r${rank}" style="--c:${esc(d.color)};--h:${25 + d.count * 50 / Math.max(r.max, 1) + (rank === 1 ? 20 : 0)}%">
          <span class="ava big">${esc(d.initial)}</span><b>${esc(d.doctor.replace(' дәрігер', ''))}</b>
          <div class="block"><span>${rank}</span><small>${d.count} пациент</small></div></div>`; }).join('')}</div>`;
    };

    const answer = r => {
      const it = r.items;
      if (task === 1) return it.map(d => `${d.doctor} — ${d.count}`).join(' · ');
      if (task === 2) return it.length ? `Max = ${r.max} · ${it.map(d => d.doctor).join(' және ')}` : 'Пациент жоқ';
      if (task === 3) return it.length ? it.map(d => `${d.doctor} — ${d.count}`).join(' · ') : `Пациент саны ${min}-ден көп дәрігер жоқ — ең көп жүктеме ${r.max} пациент.`;
      return it.map((d, i) => `${i + 1}. ${d.doctor} (${d.count})`).join(' → ');
    };

    const ops = { 1: ['GroupBy(p => p.Doctor)', 'Count()'], 2: ['GroupBy(p => p.Doctor)', 'Max(g => g.Count())', 'Where(Count == max)'], 3: [`GroupBy(p => p.Doctor)`, `Where(g => g.Count() > ${'MIN'})`], 4: ['GroupBy(p => p.Doctor)', 'Count()', 'OrderByDescending(PatientCount)', 'ThenBy(Doctor)'] };

    async function runLane(syntax) {
      const lane = $(`[data-lane="${syntax}"]`), con = $('.console', lane), out = $('.out', lane), btn = $('[data-run]', lane);
      btn.disabled = true; btn.textContent = '… орындалуда';
      lane.classList.add('running');
      con.innerHTML = '';
      const log = async (t, cls = '') => { con.insertAdjacentHTML('beforeend', `<div class="ln ${cls}">${t}</div>`); con.scrollTop = con.scrollHeight; await sleep(160); };
      const r = await fetchRun(syntax);
      await log(`$ ${esc(r.call)}`, 'cmd');
      await log(`  деректер: ${r.totalPatients} пациент · ${esc(r.engine)}`, 'dim');
      for (const o of ops[task]) await log(`  ↳ .${esc(o.replace('MIN', min))}`, 'op');
      await log(`  ✓ ${r.items.length} жазба · ${r.elapsedMs.toFixed(3)} мс`, 'ok');
      for (const d of r.items) await log(`    ${esc(d.doctor)} — ${d.count} пациент`);
      out.innerHTML = bars(r.items, Math.max(r.max, task === 3 ? min + 1 : 1));
      lane.classList.remove('running'); lane.classList.add('done');
      btn.disabled = false; btn.textContent = '↻ Қайта орындау';
      return r;
    }

    async function show(r) {
      const v = $('#visual'); v.innerHTML = visual(r);
      const a = $('#answer'); a.hidden = false; $('#answerText').textContent = answer(r);
      a.classList.remove('flash'); void a.offsetWidth; a.classList.add('flash');
    }

    for (const b of $$('[data-run]')) b.addEventListener('click', async () => show(await runLane(b.dataset.run)));
    const all = $('[data-run-all]');
    all?.addEventListener('click', async () => {
      all.disabled = true; all.textContent = '… орындалуда';
      const [r] = await Promise.all([runLane('method'), runLane('query')]);
      await show(r);
      all.disabled = false; all.textContent = '↻ Қайта орындау';
    });

    // 3-тапсырма: шекті ауыстыру
    const setMin = v => {
      min = v; $$('.minv').forEach(s => s.textContent = v);
      const l = $('#minLabel'); if (l) l.textContent = v;
      $$('.dial [data-min]').forEach(b => b.classList.toggle('on', +b.dataset.min === v));
    };
    setMin(min);
    for (const b of $$('.dial [data-min]')) b.addEventListener('click', () => { setMin(+b.dataset.min); all.click(); });
  }
}
