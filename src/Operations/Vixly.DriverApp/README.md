# Driver app (Vixly Driver)

Driver and customer apps design 2026-12-10, section 13. The shared driver app for every company that is not white label; a white-label
company gets its own copy from the same project. It replaces Vixly Print (Slice 12E), which was never published: its printing is the
app's *Printer* screen.

## What it is

- The company's own staff pages (`/staff/drive`, sign-in, the route page) in a web view; a server change shows the same day.
- What a browser cannot do:
  - **Position while the route is out**, screen off or not: the route page calls `window.VixlyDriverApp.routeOut(route, token)`;
    an Android foreground service (type *location*, "while in use" permission only) posts to `/staff/delivery/routes/{id}/position`
    every 30 seconds with the web view's sign-in, until the server says stop.
  - **Navigate**: links to other places (Google Maps, Waze, Apple Maps, phone numbers) open in the phone's own apps.
  - **Camera**: the join code; the proof photo through the page's file field.
  - **Bluetooth printing**: *Printer* in the menu (Zebra Link-OS BLE, as Vixly Print).
- Not yet: push notifications (needs the Firebase file, `google-services.json`); the iPhone version (step 4: the bridge and the
  background service are Android only, the iPhone build opens the pages).

## Joining

1. On a staff computer: **Printers › Add a phone** (a QR code valid 10 minutes, once).
2. The app scans it (or the address and code are typed): it keeps the company's address and the print key in secure storage.
3. The location notice (once), then the company's sign-in page: badge, PIN or email, as on any staff phone.
4. Menu › *Leave this company* forgets the company, the sign-in, the printer and stops sending the position.

## Build

- .NET 10 MAUI workload for Android (`dotnet workload install maui-android`); iPhone needs a Mac with Xcode.
- Not part of the solutions (CI does not have the workloads): `dotnet build -f net10.0-android src/Operations/Vixly.DriverApp`.
- A test APK to install directly (no store): `dotnet publish -f net10.0-android -c Release -p:AndroidPackageFormat=apk` with your own
  signing key (`-p:AndroidKeyStore=true -p:AndroidSigningKeyStore=... -p:AndroidSigningKeyAlias=...`, passwords from environment variables).
- A white-label copy: `-p:DriverAppName="Galeo Driver" -p:DriverAppId=net.galeologistics.driver` and its own icon in `Resources/AppIcon`.
- The app's own words are in `Texts.cs` (en, fr, es); the pages' words come from the company's site.
