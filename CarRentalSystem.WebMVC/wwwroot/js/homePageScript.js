document.documentElement.classList.add('js');

(function () {
    const $ = (s, c = document) => c.querySelector(s);
    const $$ = (s, c = document) => [...c.querySelectorAll(s)];
    const reduce = matchMedia('(prefers-reduced-motion: reduce)').matches;

    // Прогрес при скрол и бутон "нагоре"
    const bar = $('#progress'), toTop = $('#toTop');
    let ticking = false;
    function onScroll() {
        const y = window.scrollY;
        const max = document.documentElement.scrollHeight - innerHeight;
        bar.style.transform = 'scaleX(' + (max > 0 ? y / max : 0) + ')';
        toTop.classList.toggle('show', y > 700);
        ticking = false;
    }
    addEventListener('scroll', () => { if (!ticking) { ticking = true; requestAnimationFrame(onScroll); } }, { passive: true });
    onScroll();
    toTop.addEventListener('click', () => scrollTo({ top: 0, behavior: reduce ? 'auto' : 'smooth' }));

    // Поява при скрол
    const io = new IntersectionObserver(entries => {
        entries.forEach(e => { if (e.isIntersecting) { e.target.classList.add('in'); io.unobserve(e.target); } });
    }, { threshold: .15 });
    $$('.reveal, .steps').forEach(el => io.observe(el));

    // Броячи
    function animateCount(el) {
        const target = +el.dataset.count, suffix = el.dataset.suffix || '', dur = 1600, t0 = performance.now();
        (function frame(t) {
            const p = Math.min((t - t0) / dur, 1), eased = 1 - Math.pow(1 - p, 3);
            el.textContent = Math.round(target * eased).toLocaleString('bg-BG') + suffix;
            if (p < 1) requestAnimationFrame(frame);
        })(t0);
    }
    const cio = new IntersectionObserver(entries => {
        entries.forEach(e => {
            if (!e.isIntersecting) return;
            if (reduce) e.target.textContent = (+e.target.dataset.count).toLocaleString('bg-BG') + (e.target.dataset.suffix || '');
            else animateCount(e.target);
            cio.unobserve(e.target);
        });
    }, { threshold: .6 });
    $$('.counter').forEach(el => cio.observe(el));

    // Филтър на автомобилите
    const btns = $$('.filter-btn'), cols = $$('.car-col');
    btns.forEach(btn => btn.addEventListener('click', () => {
        btns.forEach(b => b.classList.toggle('active', b === btn));
        const f = btn.dataset.filter;
        cols.forEach(col => {
            const card = $('.car-card', col), match = f === 'all' || col.dataset.cat === f;
            if (match && col.hidden) {
                col.hidden = false;
                card.classList.remove('is-leaving');
                card.classList.add('pop');
                setTimeout(() => card.classList.remove('pop'), 500);
            } else if (!match && !col.hidden) {
                card.classList.add('is-leaving');
                setTimeout(() => { col.hidden = true; card.classList.remove('is-leaving'); }, 250);
            }
        });
    }));

    // Лек паралакс в hero с мишката
    const hero = $('.hero');
    if (!reduce && matchMedia('(hover: hover)').matches) {
        hero.addEventListener('mousemove', e => {
            const r = hero.getBoundingClientRect();
            hero.style.setProperty('--mx', ((e.clientX - r.left) / r.width - .5) * 2);
            hero.style.setProperty('--my', ((e.clientY - r.top) / r.height - .5) * 2);
        });
    }

    // Дати във формата
    const from = $('#from'), to = $('#to');
    const iso = d => d.toISOString().slice(0, 10);
    const addDays = (d, n) => { const x = new Date(d); x.setDate(x.getDate() + n); return x; };
    const today = new Date();
    from.min = iso(today);
    from.value = iso(addDays(today, 1));
    to.min = from.value;
    to.value = iso(addDays(today, 4));
    from.addEventListener('change', () => {
        to.min = from.value;
        if (!to.value || to.value <= from.value) to.value = iso(addDays(new Date(from.value), 1));
    });
})();