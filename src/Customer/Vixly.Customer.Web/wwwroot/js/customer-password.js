// =========================================================
// FILE: customer-password.js
//
// PURPOSE:
// The eye inside a password box: shows what was typed, then hides it again (owner, 2026-11-08).
//
// RESPONSIBILITIES:
// - Show every [data-password-toggle] button and switch its box between hidden and shown
// - Keep the button's pressed state and words in step
//
// IMPORTANT NOTES:
// - The same behaviour as the staff sign-in page (ops-login.js)
// - The box goes back to hidden before its form is sent, so the browser never keeps it as plain text
// =========================================================
(function () {
    'use strict';
    var buttons = document.querySelectorAll('[data-password-toggle]');
    for (var i = 0; i < buttons.length; i++) {
        wire(buttons[i]);
    }

    function wire(button) {
        var box = document.getElementById(button.getAttribute('aria-controls'));
        if (!box) {
            return;
        }
        button.hidden = false;
        button.addEventListener('click', function () {
            set(button, box, box.type === 'password');
        });
        if (box.form) {
            box.form.addEventListener('submit', function () {
                set(button, box, false);
            });
        }
    }

    function set(button, box, show) {
        box.type = show ? 'text' : 'password';
        button.setAttribute('aria-pressed', String(show));
        var words = show ? button.dataset.hideLabel : button.dataset.showLabel;
        button.setAttribute('aria-label', words);
        button.setAttribute('title', words);
    }
}());
