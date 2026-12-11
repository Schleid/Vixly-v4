/* Served through on a warehouse's page (owner, 2026-11-05, hub bundles H-1): a hub is served through nobody.
   While the hub role is ticked the field is greyed on "No hub (direct)" and its hint says why; the save keeps the same rule. */
(() => {
    'use strict';
    const select = document.querySelector('select[data-hub-select]');
    const role = select?.form?.querySelector('input[name="roles"][value="DispatchHub"]');
    if (!select || !role) return;
    const hints = select.form.querySelectorAll('[data-hub-hint]');
    const apply = () => {
        const hub = role.checked;
        if (hub) select.value = '';
        select.disabled = hub;
        hints.forEach(hint => { hint.hidden = (hint.dataset.hubHint === 'self') !== hub; });
    };
    role.addEventListener('change', apply);
    apply();
})();
