# App review, 2026-11-08: bugs, security and stability

Owner, 2026-11-08: "review the application for bugs, security problem and anything that could make the app unstable. Fix them and always report your findings and fixes in the directory."

Every review is written here, in `docs/reviews/`, one file per review. [README.md](README.md) lists them.

## 1. What was checked

The whole code (Control, Platform API, Operations Web, Operations API, the customer portal, the public site, the shared libraries), looking for these kinds of fault:

| Area | What was looked for | Result |
|---|---|---|
| Stability | Background jobs that stop the site on an error; `async void`; waiting on a task without `await` (`.Result`, `.Wait()`) | Clean. Every job catches its errors and tries again next round. The only `.Result` reads are after the tasks have finished. |
| Stability | Two database queries running at once on the same connection | Clean. Work done in parallel (webhooks per company, training data) opens its own scope. |
| Stability | Calls to other sites with no time limit; a stopped site breaking a page | Every client has a time limit. The customer portal and the public site handle a stopped API. *Deployed versions* had faults, fixed (findings 1 and 2). |
| Stability | Caches that keep growing | Clean. Every cache entry has an expiry; the map tiles have a size limit. |
| Stability | Two people changing the same record at once | Handled in one place for each database (`OperationsUnitOfWork`, `PlatformUnitOfWork`). |
| Stability | Control pages: an error in a button ends the person's Control session | Clean. Every page goes through its presenter, which catches errors and shows a reference. |
| Security | SQL built from typed text (SQL injection) | Clean. Raw SQL is used in five places, all with parameters or fixed names. |
| Security | Text shown as HTML (cross-site scripting) | Clean. Three places: the report chart encodes its labels, the company site's structured data is encoded by the JSON writer, help articles are written by us and HTML in them is turned off. |
| Security | Forms that can be sent from another website (cross-site request forgery) | One gap, fixed (finding 3). All other forms check their token. |
| Security | Redirects to an address the visitor typed (open redirect) | Clean. Every redirect stays on the site. |
| Security | Endpoints anyone can call | Clean. The internal APIs refuse any endpoint not marked for them and any caller without a signed token. Webhooks and the company API check their own keys. |
| Security | Uploaded files: size, type, where they are saved | Clean. Sizes are limited per form; the type is read from the file itself (PDF, PNG, JPEG only); a file cannot leave its company's folder; files are sent with `nosniff`. |
| Security | Personal details or secrets written to the logs | Clean. |
| Security | Cookies | Clean. Secure, HttpOnly, SameSite=Lax; staff cookies are host-only. |
| Data privacy | Who sees what by place | Checked on 2026-11-07 ([who sees what](../operations/WHO-SEES-WHAT-2026-11-07.md)); claims checked again today: a claim is seen only where the person handles claims. |

## 2. Findings and fixes

### Finding 1. Deployed versions froze, and on a developer computer asked the live servers (fixed, 4.0.262)
- **What happened:** the page waited for every site before showing anything, up to 8 seconds per site, and twice (Blazor loads a page twice). On a developer computer Control asked `api.vixly.ltd` and `ops-internal.vixly.ltd`, because the two addresses were only in the server settings. A broken company address could turn the whole page into an error.
- **Fix:** the page shows at once and fills in; 3 seconds per site, all at the same time; a site that is stopped, slow or badly addressed shows *No answer* on its own line; `appsettings.Development.json` has the local addresses.
- **Release notes:** section 69.

### Finding 2. Visual Studio stopped on every failed or cancelled call (fixed, 4.0.263)
- **What happened:** every outgoing call goes through the call timing handler. When a call failed, the error passed back through it, and Visual Studio treated that as an error our code did not handle. Our code did handle it a step further up. Production was not affected, but the stops made testing hard and looked like crashes.
- **Fix:** the handler no longer waits on the call. It hands it straight back and adds the time when the call ends, failed calls included. On a developer computer, a company address such as `company.localhost:7404` (which Windows does not know) is asked at `localhost`.
- **Release notes:** section 70.

### Finding 3. "Send me a link" on the first-device page did not check its form token (fixed, 4.0.264)
- **What happened:** `/setup/first-device` (signed in, before the first device is approved) sends the person a link to approve their first device. The form carries a token, but the endpoint never checked it, because it reads no form field. Another website could make a signed-in person's browser send that request.
- **Risk:** low. The link goes only to the person's own email, and requests are rate-limited.
- **Fix:** the endpoint now checks the token like every staff form (`RequireFormToken`), and answers 400 without it. The guard now works on a single endpoint as well as on a group.
- **Test:** a post without a token is refused; a post with one sends the link.

## 3. Seen, first left as is (all three fixed later the same day, section 5)

- **Control, `/sign-in/enrol/passkey/options`:** checks no form token. It only returns the passkey options to the page that asked; another website cannot read them.
- **Customer portal:** if the Operations API is down, the portal shows its error page.
- **The top search box hint** ("Name, email, phone or code") says more than it can search.

## 4. Not covered by this review

- How fast pages are: that is the performance plan of 2026-11-04 (project document `vixly/planes/performance-plan-2026-11-04.md`).
- A test against the live servers (headers, TLS, Cloudflare). That needs the servers; it is on the handoff list.

## 5. Follow-up: the three items of section 3 (fixed, 4.0.265)

Owner, 2026-11-08: "You fix all 3".

### 5.1 The top search box promised a search by name (wording)
- **What happened:** the box at the top of every staff page opens the *Customer drop-off* search. That search finds a customer by phone, email or customer code only, for everyone, never by name. The hint said *Name, email, phone or code*. (The *Customers* list does search names and keeps that hint.)
- **Fix:** the top box has its own hint, *Phone, email or code*, in English, French and Spanish.

### 5.2 Control: the passkey set-up options did not check the form token (security, very low)
- **What happened:** the request reads no form field, so ASP.NET Core never checked its token (the same cause as finding 3). It does set a short cookie for the passkey step, so another website could replace that cookie in a signed-in person's browser and make their next passkey set-up fail. Nothing could be read or changed.
- **Fix:** checked like every form (`PlatformFormGuard.RequireFormToken`, the same guard as Operations). The page's script already sends the token, so nothing changes for staff. Every other Control post reads a form field, so it was already checked.
- **Test:** a request without the token is refused (400) and sets no cookie. The test fails without the fix.

### 5.3 Customer portal: a moment without Operations signed customers out (stability)
- **What happened:** looking closer than in section 3, the real fault was worse than an error page. The portal keeps the company's details for a while, so its pages keep opening when Operations stops answering. But the home page, *Profile*, the address page and the review page took "no answer" for "no session" and **signed the customer out**. *Stay signed in* did the same. The rates page showed raw technical text, and help a blank page.
- **Fix:** on those pages, "no answer" now shows *Please try again* (503, try again in a minute, not stored) with a **Try again** button that reloads the same page. The customer stays signed in; *Stay signed in* keeps the warning open so they can try again. A session is still ended only when Operations says it has ended.
- **Test:** a signed-in customer, Operations stops answering: home, profile, address and help answer 503 with *Try again* to the same page, the session cookie stays, *Stay signed in* answers 503; Operations back: the home page shows again.

**Release notes:** section 72.
