/* Put a stop on the map by hand (driver and customer apps design 2026-12-10, section 4.1).
   A click on the map, or the phone's own place, fills the latitude and longitude fields; the form saves them.
   Tiles come through the site; the texts come from the page. */
(() => {
    'use strict';
    const form = document.querySelector('[data-stop-place]');
    if (!form) return;
    const lat = form.querySelector('[data-place-lat]');
    const lng = form.querySelector('[data-place-lng]');
    const here = form.querySelector('[data-place-here]');
    const status = form.querySelector('[data-place-status]');
    const box = form.querySelector('[data-place-map]');
    let marker = null;
    let map = null;
    const set = (latitude, longitude, zoom) => {
        lat.value = Number(latitude).toFixed(6);
        lng.value = Number(longitude).toFixed(6);
        if (!map) return;
        marker ? marker.setLatLng([latitude, longitude]) : (marker = window.L.marker([latitude, longitude]).addTo(map));
        if (zoom) map.setView([latitude, longitude], zoom);
    };
    if (box && window.L) {
        map = window.L.map(box, { attributionControl: true }).setView([0, 0], 2);
        window.L.tileLayer('/maps/tiles/{z}/{x}/{y}.png', { maxZoom: 18, attribution: box.dataset.attribution }).addTo(map);
        if (lat.value && lng.value) set(lat.value, lng.value, 17);
        map.on('click', event => set(event.latlng.lat, event.latlng.lng, 0));
        const typed = () => { if (lat.value && lng.value) set(lat.value, lng.value, map.getZoom() < 15 ? 17 : 0); };
        lat.addEventListener('change', typed);
        lng.addEventListener('change', typed);
    }
    if (here && navigator.geolocation) {
        here.hidden = false;
        here.addEventListener('click', () => {
            here.disabled = true;
            navigator.geolocation.getCurrentPosition(position => {
                here.disabled = false;
                status.textContent = '';
                set(position.coords.latitude, position.coords.longitude, 18);
            }, () => {
                here.disabled = false;
                status.textContent = here.dataset.failed;
            }, { enableHighAccuracy: true, timeout: 20000, maximumAge: 0 });
        });
    }
})();
