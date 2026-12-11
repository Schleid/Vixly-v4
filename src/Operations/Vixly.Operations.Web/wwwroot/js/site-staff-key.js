/* The company website's shortcut to the staff sign-in (owner, 2026-12-10): Alt + L opens /staff from any page.
   Not while typing in a field; not with Ctrl, Shift or the Mac's Cmd (AltGr is Ctrl + Alt on Windows, so it never triggers here).
   The footer's Staff login link stays for phones and for anyone who does not know the shortcut. */
(() => {
    'use strict';
    document.addEventListener('keydown', event => {
        if (!event.altKey || event.ctrlKey || event.shiftKey || event.metaKey || event.repeat || event.code !== 'KeyL') return;
        const target = event.target;
        if (target instanceof HTMLElement && (target.isContentEditable || /^(INPUT|TEXTAREA|SELECT)$/.test(target.tagName))) return;
        event.preventDefault();
        window.location.assign('/staff');
    });
})();
