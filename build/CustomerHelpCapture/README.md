# Customer help Version 2 captures

Runs the actual Customer portal on loopback HTTPS port 7444 with fictional contract responses. `CaptureStartup` rewrites only the tool's host to the fictional company; none of its code is deployed in Customer.Web. The transport refuses writes and unknown calls. It uses an ephemeral signing key and data-protection keys, no personal browser profile and no real service or database.

The loopback fixture also supplies a fictional request-session cookie, so an isolated sandbox browser can open the actual pages without signing into any real account. On 2026-11-11 the announcement images were exported by that browser as page-only JPEGs with read-only control geometry. `annotate-captures.cjs <artifact-directory>` converts those exports to PNG and adds numbered SVG outlines/arrows. It updates only those three manifest entries and preserves the original six captures. Raw exports remain in ignored artifacts.

For tour verification, pass `--tour` to the compiled fixture. This mode permits only an in-memory tour dismissal; package, shipment, payment and all other writes remain refused. Normal screenshot mode keeps the tour dismissed so the help images show the task controls. This fixture does not establish durable database behavior.

Run `dotnet run --project build/CustomerHelpCapture/CustomerHelpCapture.csproj`, then `node build/CustomerHelpCapture/capture.cjs` with Playwright and Edge available. Only browser document content is captured. Numbered SVG overlays mark actual controls without replacing their text. The output manifest records language, selectors and SHA-256. Close the capture server after verification.
