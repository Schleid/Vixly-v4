// =========================================================
// FILE: vixly-return.js
// PURPOSE: A detail page's back link returns to the page it was
// opened from (owner, 2026-11-19): links and forms inside the
// signed-in workspace carry ?from= with the current page.
// NOTES:
// - Only inside <main data-vx-return>: never on sign-in pages,
//   the public website or other sites
// - A link to another page carries this page's address; a link
//   to this same page (a tab, a filter) keeps this page's origin
// - A form sent from a page keeps that page's origin, so after a
//   save the back link still returns to the list (the server
//   adds it to its redirect)
// - The link's own address is put back right after the click:
//   the page is never changed
// - The back link (to this page's own origin) is left as it is
// - Skipped: other sites, # links, downloads, files, sign-out,
//   language links, data-vx-return="off"
// - The server checks every origin again (VixlyReturnAddress):
//   this script only saves typing
// - Without script, back links go to their usual page
// =========================================================
(function () {
    "use strict";
    var KEY = "from";
    var MAX = 1500;

    function area(element) {
        var main = element && element.closest ? element.closest("main[data-vx-return]") : null;
        return main;
    }

    function ownOrigin() {
        try { return new URLSearchParams(window.location.search).get(KEY); } catch (e) { return null; }
    }

    function here() {
        var value = window.location.pathname + window.location.search;
        if (value.length <= MAX) { return value; }
        try {
            var url = new URL(value, window.location.origin);
            url.searchParams.delete(KEY);
            value = url.pathname + url.search;
        } catch (e) { return null; }
        return value.length <= MAX ? value : null;
    }

    function originFor(path) {
        return path === window.location.pathname ? ownOrigin() : here();
    }

    function skipped(url, element) {
        return url.origin !== window.location.origin
            || element.hasAttribute("download")
            || element.getAttribute("data-vx-return") === "off"
            || /\.[a-z0-9]{2,5}$/i.test(url.pathname)
            || url.pathname.indexOf("/culture/") === 0
            || /sign-?out/i.test(url.pathname)
            || url.searchParams.has(KEY)
            || url.searchParams.has("returnUrl");
    }

    function onLink(event) {
        var link = event.target && event.target.closest ? event.target.closest("a[href]") : null;
        if (!link || !area(link)) { return; }
        var written = link.getAttribute("href");
        if (!written || written.charAt(0) === "#") { return; }
        var url;
        try { url = new URL(link.href, window.location.href); } catch (e) { return; }
        if (skipped(url, link)) { return; }
        if (url.pathname === window.location.pathname && url.search === window.location.search) { return; }
        // The back link itself goes to this page's origin as it is: no new origin, no growing chain.
        if (url.pathname + url.search === ownOrigin()) { return; }
        var from = originFor(url.pathname);
        if (!from) { return; }
        url.searchParams.set(KEY, from);
        link.setAttribute("href", url.pathname + url.search + url.hash);
        window.setTimeout(function () { link.setAttribute("href", written); }, 0);
    }

    function onForm(event) {
        var form = event.target;
        if (!form || form.tagName !== "FORM" || !area(form)) { return; }
        var url;
        try { url = new URL(form.getAttribute("action") || window.location.href, window.location.href); } catch (e) { return; }
        var get = (form.getAttribute("method") || "get").toLowerCase() === "get";
        // A GET form replaces its address's query with its fields: only its path counts.
        if (get) { url.search = ""; }
        if (skipped(url, form)) { return; }
        if (get) {
            var from = originFor(url.pathname);
            if (!from || form.querySelector("input[name='" + KEY + "']")) { return; }
            var input = document.createElement("input");
            input.type = "hidden";
            input.name = KEY;
            input.value = from;
            form.appendChild(input);
            return;
        }
        var own = ownOrigin();
        if (!own) { return; }
        url.searchParams.set(KEY, own);
        form.setAttribute("action", url.pathname + url.search);
    }

    document.addEventListener("click", onLink, true);
    document.addEventListener("auxclick", onLink, true);
    document.addEventListener("submit", onForm, true);
})();
