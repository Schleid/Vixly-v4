/* The training data's progress bar (owner, 2026-12-10): asks every 2 seconds how far the load or reset is, and opens the result when it ends.
   While it runs, each answer counts as activity, so the inactivity sign-out waits, and leaving the page asks first (owner, 2026-12-10).
   The work itself runs on the server: it goes on even if the page is closed. */
(() => {
    'use strict';
    const box = document.querySelector('[data-training-progress]');
    if (!box) return;
    const bar = box.querySelector('[data-training-bar]');
    const percent = box.querySelector('[data-training-percent]');
    const label = box.querySelector('[data-training-label]');
    const left = box.querySelector('[data-training-left]');
    const hold = (event) => {
        event.preventDefault();
        event.returnValue = '';
    };
    window.addEventListener('beforeunload', hold);
    const ask = async () => {
        let data;
        try {
            const response = await fetch(box.dataset.trainingProgress, { credentials: 'same-origin', headers: { Accept: 'application/json' }, cache: 'no-store' });
            if (!response.ok) return;
            data = await response.json();
        } catch { return; }
        document.dispatchEvent(new CustomEvent('vx:active'));
        bar.value = data.percent;
        bar.textContent = data.percent + ' %';
        percent.textContent = data.percent + ' %';
        label.textContent = data.label;
        left.textContent = data.left || '';
        if (!data.running) {
            clearInterval(timer);
            window.removeEventListener('beforeunload', hold);
            window.location.assign(box.dataset.trainingDone);
        }
    };
    const timer = setInterval(ask, 2000);
})();
