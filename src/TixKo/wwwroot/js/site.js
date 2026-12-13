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
