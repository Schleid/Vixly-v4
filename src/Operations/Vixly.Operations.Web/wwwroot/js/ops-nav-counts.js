// =========================================================
// FILE: ops-nav-counts.js
//
// PURPOSE:
// Keeps the menu's counts live: every 30 seconds while the tab is shown, the page asks again and updates them (owner, 2026-11-08).
//
// RESPONSIBILITIES:
// - Ask /staff/nav/counts and show, change or remove each count beside its menu item ([data-nav-section])
// - Ask at once when the tab comes back into view
//
// IMPORTANT NOTES:
// - The words for screen readers come from the menu (data-nav-waiting, "{count} waiting")
// - Stops when the answer is not a list of counts (signed out, or the page moved on)
// =========================================================
(function () {
    'use strict';
    var EVERY_MS = 30000;
    var nav = document.querySelector('[data-nav-waiting]');
    if (!nav || !window.fetch) {
        return;
    }
    var waiting = nav.getAttribute('data-nav-waiting') || '{count}';
    var stopped = false;
    var busy = false;

    function show(link, count) {
        var badge = link.querySelector('.vx-nav-count');
        if (!(count > 0)) {
            if (badge) {
                badge.remove();
            }
            return;
        }
        if (!badge) {
            badge = document.createElement('span');
            badge.className = 'vx-badge vx-badge--primary vx-nav-count';
            var number = document.createElement('span');
            number.setAttribute('aria-hidden', 'true');
            var words = document.createElement('span');
            words.className = 'ops-visually-hidden';
            badge.appendChild(number);
            badge.appendChild(words);
            link.appendChild(badge);
        }
        badge.children[0].textContent = String(count);
        badge.children[1].textContent = waiting.replace('{count}', String(count));
    }

    function ask() {
        if (stopped || busy || document.hidden) {
            return;
        }
        busy = true;
        fetch('/staff/nav/counts', { credentials: 'same-origin', headers: { Accept: 'application/json' }, cache: 'no-store', redirect: 'error' })
            .then(function (response) {
                if (!response.ok) {
                    throw new Error('stop');
                }
                return response.json();
            })
            .then(function (counts) {
                if (!counts || typeof counts !== 'object') {
                    throw new Error('stop');
                }
                var links = nav.querySelectorAll('[data-nav-section]');
                for (var i = 0; i < links.length; i++) {
                    var section = links[i].getAttribute('data-nav-section');
                    show(links[i], Object.prototype.hasOwnProperty.call(counts, section) ? Number(counts[section]) : 0);
                }
            })
            .catch(function () {
                stopped = true;
            })
            .then(function () {
                busy = false;
            });
    }

    window.setInterval(ask, EVERY_MS);
    document.addEventListener('visibilitychange', function () {
        if (!document.hidden) {
            ask();
        }
    });
}());
