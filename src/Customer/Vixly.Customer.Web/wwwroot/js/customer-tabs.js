/* Progressive section tabs for the Customer Portal.
   All panels remain accessible without JavaScript; selection syncs with the URL hash
   and preserves the active tab across static form submissions. */
(() => {
    'use strict';

    const storageKey = group => `vx-customer-tab:${group.dataset.customerTabs || 'tabs'}`;

    document.querySelectorAll('[data-customer-tabs]').forEach(group => {
        const panels = [...group.children].filter(panel =>
            panel.matches('section, form') && (panel.dataset.tabLabel || panel.querySelector('h2')));

        if (panels.length < 2) {
            return;
        }

        const bar = document.createElement('div');
        bar.className = 'customer-tabs__bar';
        bar.setAttribute('role', 'tablist');
        if (group.dataset.tabsLabel) {
            bar.setAttribute('aria-label', group.dataset.tabsLabel);
        }

        const buttons = panels.map((panel, index) => {
            const button = document.createElement('button');
            const heading = panel.querySelector('h2');
            const fallbackId = `${group.dataset.customerTabs || 'tab'}-${index + 1}`;
            panel.id ||= fallbackId;

            button.type = 'button';
            button.className = 'customer-tabs__tab';
            button.id = `${panel.id}-tab`;
            button.textContent = panel.dataset.tabLabel || heading?.textContent?.trim() || fallbackId;
            button.setAttribute('role', 'tab');
            button.setAttribute('aria-controls', panel.id);

            panel.setAttribute('role', 'tabpanel');
            panel.setAttribute('aria-labelledby', button.id);

            bar.append(button);
            return button;
        });

        const select = (index, updateUrl = false) => {
            panels.forEach((panel, position) => {
                const active = position === index;
                panel.hidden = !active;
                buttons[position].setAttribute('aria-selected', String(active));
                buttons[position].tabIndex = active ? 0 : -1;
            });

            if (updateUrl) {
                history.replaceState(null, '', `${location.pathname}${location.search}#${panels[index].id}`);
            }
        };

        buttons.forEach((button, index) => {
            button.addEventListener('click', () => select(index, true));
            button.addEventListener('keydown', event => {
                let next;
                if (event.key === 'ArrowRight') next = (index + 1) % panels.length;
                if (event.key === 'ArrowLeft') next = (index + panels.length - 1) % panels.length;
                if (event.key === 'Home') next = 0;
                if (event.key === 'End') next = panels.length - 1;
                if (next === undefined) return;
                event.preventDefault();
                select(next, true);
                buttons[next].focus();
            });
        });

        // Remember which tab's form was submitted so redirect/error returns to that same tab.
        panels.forEach(panel => {
            if (panel.matches('form')) {
                panel.addEventListener('submit', () => {
                    try {
                        sessionStorage.setItem(storageKey(group), panel.id);
                    } catch {
                        // Ignore storage failures in private/restricted browsers.
                    }
                });
            }
        });

        // Native validation must reveal an invalid field even if its tab is hidden.
        group.addEventListener('invalid', event => {
            const index = panels.findIndex(panel => panel.contains(event.target));
            if (index >= 0) {
                select(index);
            }
        }, true);

        const indexById = id => panels.findIndex(panel =>
            panel.id === id || [...panel.querySelectorAll('[id]')].some(child => child.id === id));

        const fromHash = () => {
            const raw = location.hash.replace(/^#/, '');
            return raw ? indexById(raw) : -1;
        };

        let initial = fromHash();
        if (initial < 0) {
            try {
                const remembered = sessionStorage.getItem(storageKey(group));
                if (remembered) {
                    sessionStorage.removeItem(storageKey(group));
                    initial = indexById(remembered);
                }
            } catch {
                // Ignore storage failures.
            }
        }

        const preferred = panels.findIndex(panel => panel.hasAttribute('data-tab-default'));
        select(initial >= 0 ? initial : Math.max(0, preferred));

        window.addEventListener('hashchange', () => {
            const index = fromHash();
            if (index >= 0) {
                select(index);
            }
        });

        group.insertBefore(bar, panels[0]);
        group.classList.add('customer-tabs--enhanced');
    });
})();
