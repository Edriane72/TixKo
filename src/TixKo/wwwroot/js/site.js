/* TixKo shared UI helpers — Lucide icons, Turnstile QR Modal, password toggles */
(function () {
  function initIcons() {
    if (window.lucide && typeof window.lucide.createIcons === 'function') {
      window.lucide.createIcons();
    }
  }

  /* Deterministic scannable-style SVG QR matrix seeded from ticket code */
  function buildQrSvg(seedText) {
    const size = 21;
    let hash = 2166136261;
    const str = String(seedText || 'TXK-2026-00000');
    for (let i = 0; i < str.length; i++) {
      hash ^= str.charCodeAt(i);
      hash = Math.imul(hash, 16777619);
    }

    function nextBit() {
      hash ^= hash << 13;
      hash ^= hash >>> 17;
      hash ^= hash << 5;
      return (hash >>> 0) % 2 === 1;
    }

    function isFinder(r, c) {
      const topLeft = r < 7 && c < 7;
      const topRight = r < 7 && c >= size - 7;
      const bottomLeft = r >= size - 7 && c < 7;
      return topLeft || topRight || bottomLeft;
    }

    function drawFinder(ox, oy) {
      return `
        <rect x="${ox}" y="${oy}" width="7" height="7" rx="1.2" fill="#0b0c0e" />
        <rect x="${ox + 1}" y="${oy + 1}" width="5" height="5" rx="0.7" fill="#ffffff" />
        <rect x="${ox + 2}" y="${oy + 2}" width="3" height="3" rx="0.5" fill="#0b0c0e" />
      `;
    }

    let cells = '';
    cells += drawFinder(0, 0);
    cells += drawFinder(size - 7, 0);
    cells += drawFinder(0, size - 7);

    for (let r = 0; r < size; r++) {
      for (let c = 0; c < size; c++) {
        if (isFinder(r, c)) continue;
        // Leave quiet separator ring around finders
        if ((r === 7 && c <= 7) || (c === 7 && r <= 7) ||
            (r === 7 && c >= size - 8) || (c === size - 8 && r <= 7) ||
            (r === size - 8 && c <= 7) || (c === 7 && r >= size - 8)) {
          continue;
        }
        if (nextBit()) {
          cells += `<rect x="${c}" y="${r}" width="0.92" height="0.92" rx="0.22" fill="#0b0c0e" />`;
        }
      }
    }

    return `<svg viewBox="0 0 ${size} ${size}" width="144" height="144" role="img" aria-label="QR Code for ${str}">${cells}</svg>`;
  }

  window.TixKoQR = {
    open: function ({ code, title, meta }) {
      const modalEl = document.getElementById('tkQrModal');
      if (!modalEl || !window.bootstrap) return;

      const qrBox = document.getElementById('tkQrSvgBox');
      const titleEl = document.getElementById('tkQrTitle');
      const metaEl = document.getElementById('tkQrMeta');
      const codeEl = document.getElementById('tkQrCodeText');
      const copyBtn = document.getElementById('tkQrCopyBtn');

      if (qrBox) qrBox.innerHTML = buildQrSvg(code);
      if (titleEl) titleEl.textContent = title || 'PUP Boarding Pass';
      if (metaEl) metaEl.textContent = meta || '';
      if (codeEl) codeEl.textContent = code || '';
      if (copyBtn) {
        copyBtn.dataset.copyValue = code || '';
        copyBtn.title = 'Copy reference code';
      }

      const modal = window.bootstrap.Modal.getOrCreateInstance(modalEl);
      modal.show();
    }
  };

  document.addEventListener('DOMContentLoaded', function () {
    initIcons();

    // Subtle sticky navbar scroll state (Eventbrite-style settle)
    const nav = document.querySelector('.tk-nav');
    if (nav) {
      let ticking = false;
      const syncNavScroll = () => {
        nav.classList.toggle('tk-nav-scrolled', window.scrollY > 8);
        ticking = false;
      };
      syncNavScroll();
      window.addEventListener('scroll', function () {
        if (!ticking) {
          window.requestAnimationFrame(syncNavScroll);
          ticking = true;
        }
      }, { passive: true });
    }

    // Choreographed 2-3s opening buildup + flowy scroll-reveal
    const prefersReducedMotion = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    if (!prefersReducedMotion && 'IntersectionObserver' in window) {
      const hasRevealClass = (el) =>
        el.classList.contains('tk-flow-left') ||
        el.classList.contains('tk-wave-rise') ||
        el.classList.contains('tk-text-followup') ||
        el.classList.contains('tk-pop-followup') ||
        el.classList.contains('tk-reveal') ||
        el.classList.contains('tk-text-reveal') ||
        el.classList.contains('tk-pop-reveal') ||
        el.classList.contains('tk-row-reveal');

      const playOpening = (el, className, delayMs) => {
        if (!el || el.closest('.modal') || hasRevealClass(el)) return;
        el.style.setProperty('--tk-reveal-delay', `${delayMs}ms`);
        el.classList.add(className);
      };

      // --- PHASE 1 (0.05s - 1.65s): Opening Page Containers ---
      // 1A. Featured Express Hero Card (white backdrop with PUP Iskolar Tech) flows in from the LEFT
      const heroCard = document.querySelector('main > section.tk-card');
      if (heroCard) {
        playOpening(heroCard, 'tk-flow-left', 50);
      }

      // 1B. Campus Folders wave rise from LEFT to RIGHT (240ms -> 340ms -> 440ms -> 540ms)
      const campusSection = Array.from(document.querySelectorAll('main > section'))
        .find(sec => !sec.classList.contains('tk-card') && sec.querySelector('.tk-folder'));
      const campusFolders = campusSection
        ? Array.from(campusSection.querySelectorAll('.row > [class*="col-"] > .tk-folder'))
        : [];
      campusFolders.forEach((folder, idx) => {
        playOpening(folder, 'tk-wave-rise', 240 + idx * 100);
      });

      // 1C. Filter Bar below the folders follows their rise and lands right on time with the last folder
      const filterBar = document.querySelector('main > form.tk-filter-bar');
      if (filterBar) {
        const lastFolderDelay = campusFolders.length > 0 ? 240 + (campusFolders.length - 1) * 100 : 300;
        playOpening(filterBar, 'tk-wave-rise', Math.max(240, lastFolderDelay - 30));
      }

      // --- PHASE 2: Texts follow right behind their own containers (no awkward blank pause) ---
      if (heroCard) {
        const heroTexts = Array.from(heroCard.querySelectorAll(
          '.tk-pill-red-solid, .tk-mono.small.text-muted, .tk-page-title, .tk-page-title + p, .tk-btn, .tk-pill-primary, .tk-express-stub .tk-kicker-muted, .tk-express-stub .fw-bold'
        )).filter(el => !el.closest('.modal') && !hasRevealClass(el));

        heroTexts.forEach((el, idx) => {
          const isPop = el.matches('.tk-pill-red-solid, .tk-btn, .tk-pill-primary');
          playOpening(el, isPop ? 'tk-pop-followup' : 'tk-text-followup', 460 + idx * 28);
        });
      }

      if (campusSection) {
        const campusTexts = Array.from(campusSection.querySelectorAll(
          '.tk-section-title, .tk-campus-chip, .tk-kicker-muted, .tk-folder-body .fw-bold, .tk-folder-body .small'
        )).filter(el => !el.closest('.modal') && !hasRevealClass(el));

        campusTexts.forEach((el, idx) => {
          const isPop = el.matches('.tk-campus-chip');
          playOpening(el, isPop ? 'tk-pop-followup' : 'tk-text-followup', 680 + idx * 24);
        });
      }

      // --- PHASE 3: Scroll-Reveal Observer for Remaining / Below-the-Fold Elements & Other Pages ---
      const revealQueue = [];
      const observer = new IntersectionObserver((entries, obs) => {
        const visibleNow = entries
          .filter(entry => entry.isIntersecting)
          .sort((a, b) => a.boundingClientRect.top - b.boundingClientRect.top || a.boundingClientRect.left - b.boundingClientRect.left);

        const step = visibleNow.length > 1
          ? Math.min(95, Math.round(700 / (visibleNow.length - 1)))
          : 0;

        visibleNow.forEach((entry, batchIdx) => {
          const el = entry.target;
          const baseDelay = Number(el.dataset.tkBaseDelay || 0);
          el.style.setProperty('--tk-reveal-delay', `${baseDelay + batchIdx * step}ms`);
          requestAnimationFrame(() => el.classList.add('tk-in-view'));
          obs.unobserve(el);
        });
      }, { threshold: 0.05, rootMargin: '0px 0px -12px 0px' });

      const registerScrollGroup = (selector, className, baseDelayMs, allowInsideReveal = false) => {
        const els = Array.from(document.querySelectorAll(selector))
          .filter(el => !el.closest('.modal') && !hasRevealClass(el) && (allowInsideReveal || !el.parentElement?.closest('.tk-reveal, .tk-flow-left')));

        els.forEach(el => {
          el.dataset.tkBaseDelay = String(baseDelayMs);
          el.classList.add(className);
          revealQueue.push(el);
        });
      };

      registerScrollGroup(
        'main .tk-card, main .tk-folder, main .tk-kpi-card, main .tk-filter-bar, main .tk-wallet-deck, main .tk-org-id-card, main .tk-tab-group, main > div > a.tk-btn, main .tk-branch-mini, footer.tk-footer',
        'tk-reveal',
        40,
        false
      );

      registerScrollGroup(
        'main .tk-meta-tile, main .tk-stop-card, main .tk-stat-tile, main .tk-tier-option',
        'tk-reveal',
        90,
        true
      );

      registerScrollGroup(
        'main .tk-kicker, main .tk-page-title, main .tk-section-title, main .tk-kicker-muted, main .tk-page-title + p, main .tk-hero-banner h1, main .tk-hero-banner p',
        'tk-text-reveal',
        120,
        true
      );

      registerScrollGroup('main .tk-campus-chip, main .tk-punch-stamp', 'tk-pop-reveal', 120, true);
      registerScrollGroup('main .tk-stamp-row, main .tk-manifest-table tbody tr', 'tk-row-reveal', 80, true);

      requestAnimationFrame(() => {
        revealQueue.forEach(el => observer.observe(el));
      });

      // Scroll-triggered smooth capacity bar fill
      const barObserver = new IntersectionObserver((entries, obs) => {
        entries.forEach(entry => {
          if (entry.isIntersecting) {
            const bar = entry.target;
            const target = bar.dataset.tkTargetWidth;
            if (target) {
              setTimeout(() => {
                bar.style.width = target;
              }, 340);
            }
            obs.unobserve(bar);
          }
        });
      }, { threshold: 0.12 });

      document.querySelectorAll('.tk-capacity-fill').forEach(bar => {
        const targetWidth = bar.style.width;
        if (!targetWidth || targetWidth === '0%') return;
        bar.dataset.tkTargetWidth = targetWidth;
        bar.style.width = '0%';
        barObserver.observe(bar);
      });
    }

    // Reveal <main> only after all opening/scroll classes are attached (eliminates pre-animation flash)
    document.documentElement.classList.remove('tk-anim-prep');

    // Delegate QR trigger buttons anywhere in the app
    document.addEventListener('click', function (e) {
      const trigger = e.target.closest('[data-tk-qr-code]');
      if (trigger) {
        e.preventDefault();
        window.TixKoQR.open({
          code: trigger.dataset.tkQrCode,
          title: trigger.dataset.tkQrTitle,
          meta: trigger.dataset.tkQrMeta
        });
        return;
      }

      const copyBtn = e.target.closest('#tkQrCopyBtn');
      if (copyBtn) {
        const val = copyBtn.dataset.copyValue || '';
        if (!val) return;
        navigator.clipboard?.writeText(val).then(() => {
          const orig = copyBtn.innerHTML;
          copyBtn.innerHTML = '<i data-lucide="check" style="width:15px;height:15px;"></i>';
          initIcons();
          setTimeout(() => {
            copyBtn.innerHTML = orig;
            initIcons();
          }, 1500);
        });
        return;
      }

      const pwToggle = e.target.closest('[data-toggle-password]');
      if (pwToggle) {
        const targetId = pwToggle.dataset.togglePassword;
        const input = document.getElementById(targetId);
        if (!input) return;
        const isPassword = input.type === 'password';
        input.type = isPassword ? 'text' : 'password';
        pwToggle.innerHTML = isPassword
          ? '<i data-lucide="eye-off" style="width:16px;height:16px;"></i>'
          : '<i data-lucide="eye" style="width:16px;height:16px;"></i>';
        initIcons();
      }
    });
  });
})();
